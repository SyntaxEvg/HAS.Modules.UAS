using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using HAS.Modules.UAS.Exceptions;
using HAS.Modules.UAS.Extensions;
using HAS.Modules.UAS.Helpers;
using HAS.Modules.UAS.ViewModels;
using HAS.Server.Hopex.Module.Adapter.SSP.Models;
using IdentityServer4.Extensions;
using IdentityServer4.Models;
using IdentityServer4.Services;
using IdentityServer4.Stores;
using Mega.Has.Commons;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Providers.Hopex;
using Mega.Has.Modules.UAS.Providers.Windows;
using Mega.Has.Modules.UAS.Services;
using Mega.Has.Modules.UAS.ViewModels;
using Mega.Has.WebSite;
using Mega.Has.WebSite.LoginWorkflow;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace HAS.Modules.UAS.Services.Factories
{
    internal class ViewModelFactory : IViewModelFactory
    {
        private readonly IClientStore _clientStore;
        private readonly IClusterAdminClient _clusterAdminClient;
        private readonly IClusterConfiguration _clusterConfiguration;
        private readonly IExternalProviderService _externalProviderService;
        private readonly IHopexSSPClient _hopexSSPClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IIdentityServerInteractionService _interactionService;
        private readonly ILogger<ViewModelFactory> _logger;
        private readonly IStringLocalizer S;

        public ViewModelFactory(
            IHopexSSPClient hopexSSPClient,
            IIdentityServerInteractionService interactionService,
            IExternalProviderService externalProviderService,
            IClusterConfiguration clusterConfiguration,
            IHttpContextAccessor httpContextAccessor,
            ILogger<ViewModelFactory> logger,
            IClusterAdminClient clusterAdminClient,
            IClientStore clientStore,
            IStringLocalizer<ViewModelFactory> s)
        {
            _hopexSSPClient = hopexSSPClient;
            _interactionService = interactionService;
            _externalProviderService = externalProviderService;
            _clusterConfiguration = clusterConfiguration;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _clusterAdminClient = clusterAdminClient;
            _clientStore = clientStore;
            S = s;
        }

        public async Task<LoggedOutViewModel> BuildLoggedOutViewModelAsync(string logoutId)
        {
            var logout = await _interactionService.GetLogoutContextAsync(logoutId);

            if (logout == null)
            {
                throw new Exception("Logout context cannot be null.");
            }

            var automaticRedirectAfterSignOut = AccountOptions.AutomaticRedirectAfterSignOut;

            if (automaticRedirectAfterSignOut)
            {
                var providers = _externalProviderService.GetExternalProviders().ToList();
                var hopexProvider = providers.FirstOrDefault(x => x.AuthenticationScheme == "Hopex");
                var hopexProviderEnabled = hopexProvider == null || hopexProvider.Enabled;

                var hopexProviderVisible = hopexProviderEnabled &&
                    (hopexProvider == null || !hopexProvider.GetConfiguration<HopexConfig>()?.Hidden == true);

                var otherProviders = providers.Where(x => x.Enabled && x.AuthenticationScheme != "Hopex");

                var noOtherEnabledProviders = !hopexProviderEnabled || otherProviders.Count(ep => ep.Enabled) == 0;

                if (otherProviders.Count() == 1 && (!noOtherEnabledProviders || !hopexProviderVisible))
                {
                    automaticRedirectAfterSignOut = false;
                }
            }

            var client = await _clientStore.FindEnabledClientByIdAsync(logout.ClientId);
            if (client == null)
            {
                throw new Exception($"No client {logout.ClientId} found.");
            }

            var clientName = string.IsNullOrEmpty(client.Description)
                ? (string.IsNullOrEmpty(logout.ClientName) ? logout.ClientId : logout.ClientName)
                : client.Description;

            var postLogoutRedirectUri = string.IsNullOrEmpty(logout.PostLogoutRedirectUri)
                ? _clusterConfiguration.RuntimeClusterSettings.PublicAddress
                : logout.PostLogoutRedirectUri;

            var vm = new LoggedOutViewModel
            {
                AutomaticRedirectAfterSignOut = automaticRedirectAfterSignOut,
                PostLogoutRedirectUri = logout.PostLogoutRedirectUri ?? _clusterConfiguration.RuntimeClusterSettings.PublicAddress,
                ClientName = client.Description ?? (string.IsNullOrEmpty(logout.ClientName) ? logout.ClientId : logout.ClientName),
                SignOutIframeUrl = logout.SignOutIFrameUrl,
                LogoutId = logoutId
            };

            var user = _httpContextAccessor.HttpContext.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                var idp = _httpContextAccessor.HttpContext.User.FindFirst("idp")?.Value;

                if (idp != null && idp != "local" && await _httpContextAccessor.HttpContext.GetSchemeSupportsSignOutAsync(idp))
                {
                    if (vm.LogoutId == null)
                    {
                        vm.LogoutId = await _interactionService.CreateLogoutContextAsync();
                    }
                    vm.ExternalAuthenticationScheme = idp;
                }
            }

            return vm;
        }

        public async Task<(string error, LoginViewModel viewModel)> BuildLoginViewModelAsync(
            string returnUrl,
            string environmentId,
            bool hideModuleName = false)
        {
            string error = string.Empty;
            var providers = _externalProviderService.GetExternalProviders().ToList();

            var hopexProvider = providers.FirstOrDefault(x => x.AuthenticationScheme == "Hopex");
            var hopexProviderEnabled = hopexProvider == null || hopexProvider.Enabled;
            var hopexProviderVisible = hopexProviderEnabled &&
                (hopexProvider == null || !hopexProvider.GetConfiguration<HopexConfig>()?.Hidden == true);

            bool hasNoSsoParam = false;
            try
            {
                var queryParams = HttpUtility.ParseQueryString(HttpUtility.UrlDecode(returnUrl));
                var noSsoValue = queryParams["no_sso"];
                hasNoSsoParam = noSsoValue == "1" ||
                    (noSsoValue?.Equals(bool.TrueString, StringComparison.OrdinalIgnoreCase) == true) ||
                    queryParams.GetValues(null)?.Contains("no_sso") == true;
            }
            catch (Exception)
            {
                // Ignore parsing errors
            }

            var vm = new LoginViewModel
            {
                HopexProviderEnabled = hopexProviderEnabled,
                ShowBasicSignin = false
            };

            var allowLocal = true;
            var isEnvironmentsRequired = false;
            IEnumerable<HopexEnvironmentInfo> environments = null;

            var context = await _interactionService.GetAuthorizationContextAsync(returnUrl);

            if (context != null)
            {
                if (!string.IsNullOrEmpty(context.IdP) && !context.IdP.Equals("local"))
                {
                    allowLocal = false;
                    providers = providers.Where(provider => provider.AuthenticationScheme == context.IdP).ToList();
                }

                if (!hideModuleName)
                {
                    vm.ModuleFriendlyName = await ModuleHelper.GetModuleFriendlyName(_clusterAdminClient, returnUrl);
                }

                if (hopexProviderEnabled)
                {
                    try
                    {
                        environments = await _hopexSSPClient.GetEnvironments();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Unable to retrieve environments");
                        error = "Unable to retrieve environments.";
                    }
                }

                if (context.Client?.ClientId != null)
                {
                    var client = await _clientStore.FindEnabledClientByIdAsync(context.Client.ClientId);
                    if (client != null)
                    {
                        allowLocal = client.EnableLocalLogin;
                        if (client.IdentityProviderRestrictions?.Any() == true)
                        {
                            providers = providers.Where(provider =>
                                client.IdentityProviderRestrictions.Contains(provider.AuthenticationScheme)).ToList();
                        }
                    }
                }

                var windowsProvider = providers.FirstOrDefault(c => c.AuthenticationScheme == "Windows");
                if (windowsProvider != null)
                {
                    var windowsConfig = windowsProvider.GetConfiguration<WindowsConfig>();
                    AccountOptions.IncludeWindowsGroups = true;
                    AccountOptions.WindowsGroupsAuthorized = windowsConfig.WindowsRole;
                    AccountOptions.WindowsSourceIdentifier = windowsConfig.WindowsSourceIdentifier;
                    AccountOptions.ClaimForRoles = windowsConfig.ClaimForRoles;
                }
            }

            vm.IsEnvironmentsRequired = isEnvironmentsRequired;
            vm.EnvironmentId = environmentId;
            vm.AllowRememberLogin = AccountOptions.AllowRememberLogin;
            vm.IsSetupMode = !_clusterConfiguration.IsInitialized;
            vm.ReturnUrl = returnUrl;
            vm.Environments = environments?.Select(e => new SelectListItem(e.Name, e.Id));
            vm.UserName = context?.LoginHint;
            vm.ExternalProviders = providers?.ToArray() ?? Enumerable.Empty<ExternalProvider>();
            vm.ShowBasicSignin |= allowLocal && AccountOptions.AllowLocalLogin &&
                vm.HopexProviderEnabled && (hopexProviderVisible || hasNoSsoParam);

            return (error, vm);
        }

        public async Task<LostPasswordViewModel> BuildLostPasswordViewModel()
        {
            var vm = new LostPasswordViewModel();
            var environments = await _hopexSSPClient.GetEnvironments();

            if (environments == null || !environments.Any())
            {
                vm.Environments = null;
            }
            else
            {
                vm.Environments = environments.Select(e => new SelectListItem(e.Name, e.Id));
            }

            return vm;
        }

        public async Task<MappingViewModel> BuildMappingViewModelAsync(
            string environmentId,
            string userName,
            string returnUrl,
            string provider,
            string claimForRoles,
            IEnumerable<Claim> claims)
        {
            GetPersonGroupsResult personGroupsResult = null;
            var queryParams = HttpUtility.ParseQueryString(HttpUtility.UrlDecode(returnUrl));

            var vm = new MappingViewModel
            {
                PersonGroups = personGroupsResult,
                EnvironmentId = environmentId,
                ReturnUrl = returnUrl,
                UserName = userName,
                RepositoryId = queryParams.Get("Db") ?? claims.FirstOrDefault(c => c.Type == "has.repositoryid")?.Value,
                ProfileId = queryParams.Get("Profile") ?? claims.FirstOrDefault(c => c.Type == "has.profileId")?.Value,
                UserId = claims.FirstOrDefault(c => c.Type == "has.userId")?.Value,
                AssignableElementId = claims.FirstOrDefault(c => c.Type == "has.assignableElementId")?.Value,
                DataLanguageId = claims.FirstOrDefault(c => c.Type == "has.dataLanguageId")?.Value,
                GuiLanguageId = claims.FirstOrDefault(c => c.Type == "has.guiLanguageId")?.Value,
                Login = claims.FirstOrDefault(c => c.Type == "has.login")?.Value,
                Provider = provider,
                ClaimForRoles = claimForRoles
            };

            var environments = await _hopexSSPClient.GetEnvironments();
            vm.Environments = environments.Select(e => new SelectListItem(e.Name, e.Id));

            vm.ModuleFriendlyName = await ModuleHelper.GetModuleFriendlyName(_clusterAdminClient, returnUrl);

            if (vm.EnvironmentId == null && vm.Environments.Count() == 1)
            {
                vm.EnvironmentId = vm.Environments.First().Value;
            }

            try
            {
                personGroupsResult = await _hopexSSPClient.GetPersonGroups(new GetPersonGroupsArgs
                {
                    EnvironmentId = vm.EnvironmentId,
                    UserName = userName,
                    Provider = provider,
                    Db = vm.RepositoryId,
                    Profile = vm.ProfileId,
                    ClaimForRoles = claimForRoles
                }, claims);
            }
            catch (Exception)
            {
                vm.ErrorMessage = "Login is not possible.<br/>Please contact your HOPEX administrator to check logs.";
            }

            vm.PersonGroups = personGroupsResult;

            _logger.LogInformation($"Claims and Roles From Provider [ {claims.SerializeToString()} ]");

            if (_httpContextAccessor.HttpContext.Request.Path.HasValue &&
                _httpContextAccessor.HttpContext.Request.Path.Value.Contains("MappingSubmit"))
            {
                throw new NoProfileException(string.Format(
                    S["No profile is configured for the user {0}. Please contact your administrator."],
                    vm.UserName));
            }

            return vm;
        }
    }
}