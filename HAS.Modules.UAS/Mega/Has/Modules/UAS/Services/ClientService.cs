using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel;
using IdentityServer4.EntityFramework.DbContexts;
using IdentityServer4.EntityFramework.Entities;
using IdentityServer4.EntityFramework.Mappers;
using IdentityServer4.Models;
using Mega.Has.Commons;
using Mega.Has.Modules.UAS.Areas.Admin.Models;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Mega.Has.Modules.UAS.Services
{
    public class ClientService : IClientService
    {
        private readonly ConfigurationDbContext _dbContext;
        private readonly IClusterConfiguration _configurations;
        private readonly AsyncLock _lock = new AsyncLock();

        public ClientService(ConfigurationDbContext dbContext, IClusterConfiguration configurations)
        {
            _dbContext = dbContext;
            _configurations = configurations;
        }

        public async Task SaveClient(ClientInputViewModel model, IdentityServer4.Models.Client client)
        {
            var clientEntity = client.ToEntity();

            if (!clientEntity.NonEditable)
            {
                UpdateCommonProperties(model, client);

                if (model.ClientTypeId == ClientType.WebApi.ToString())
                {
                    UpdateWebApiProperties(model, client);
                }

                if (model.ClientTypeId == ClientType.Website.ToString())
                {
                    UpdateWebsiteProperties(model, client);
                }

                if (model.ClientTypeId == ClientType.WebApplication.ToString())
                {
                    UpdateWebAppProperties(model, client);
                }
            }

            UpdateClientAllowedCorsOrigins(model, client);
            UpdateClientAllowedScopes(model, client);

            var c = client.ToEntity();

            using (await _lock.LockAsync())
            {
                var existingClient = _dbContext.Clients.FirstOrDefault(x => x.ClientId == client.ClientId);

                if (existingClient != null)
                {
                    _dbContext.Clients.Remove(existingClient);
                }

                _dbContext.Clients.Add(c);
                await _dbContext.SaveChangesAsync();
            }
        }

        private void UpdateCommonProperties(ClientInputViewModel model, IdentityServer4.Models.Client client)
        {
            client.ClientId = model.ClientId;
            client.Enabled = client.Enabled || model.Enabled;
            client.ClientName = model.ClientName;
            client.Description = model.Description;
            client.RequireConsent = false;
            client.ClientUri = model.ClientUri;

            if (string.IsNullOrEmpty(model.ClientSecret))
            {
                client.RequireClientSecret = false;
                client.ClientSecrets.Clear();
            }
            else
            {
                client.RequireClientSecret = true;

                if (!client.ClientSecrets.Any())
                {
                    client.ClientSecrets.Add(new IdentityServer4.Models.Secret(model.ClientSecret.ToSha256()));
                }
            }
        }

        private static void UpdateWebApiProperties(ClientInputViewModel model, IdentityServer4.Models.Client client)
        {
            if (model.ClientTypeId != ClientType.WebApi.ToString())
            {
                return;
            }

            var grantTypes = GrantTypes.ResourceOwnerPasswordAndClientCredentials;

            foreach (var grantType in grantTypes.Where(g => !client.AllowedGrantTypes.Contains(g)))
            {
                client.AllowedGrantTypes.Add(grantType);
            }
        }

        private void UpdateWebsiteProperties(ClientInputViewModel model, IdentityServer4.Models.Client client)
        {
            if (model.ClientTypeId != ClientType.Website.ToString())
            {
                return;
            }

            UpdatePropertiesForWebSitesAndWebApps(model, client);

            client.AlwaysIncludeUserClaimsInIdToken = true;

            var path = model.ClientUri.Trim('/');
            var publicAddress = _configurations.RuntimeClusterSettings.PublicAddress;

            client.RedirectUris.Add($"{publicAddress}/{path}/signin-oidc");
            client.PostLogoutRedirectUris.Add($"{publicAddress}/{path}/signout-callback-oidc");
            client.FrontChannelLogoutUri = $"{publicAddress}/{path}/signout-oidc";
        }

        private void UpdateWebAppProperties(ClientInputViewModel model, IdentityServer4.Models.Client client)
        {
            if (model.ClientTypeId != ClientType.WebApplication.ToString())
            {
                return;
            }

            UpdatePropertiesForWebSitesAndWebApps(model, client);

            client.RequireClientSecret = false;

            var path = model.ClientUri.Trim('/');
            var publicAddress = _configurations.RuntimeClusterSettings.PublicAddress;

            client.RedirectUris.Add($"{publicAddress}/{path}/authentication/login-callback");
            client.PostLogoutRedirectUris.Add($"{publicAddress}/{path}/authentication/logout-callback");
            client.AllowedScopes.Add(model.ClientId);
        }

        private void UpdatePropertiesForWebSitesAndWebApps(ClientInputViewModel model, IdentityServer4.Models.Client client)
        {
            if (model.ClientTypeId != ClientType.Website.ToString() &&
                model.ClientTypeId != ClientType.WebApplication.ToString())
            {
                return;
            }

            if (string.IsNullOrEmpty(model.ClientUri))
            {
                throw new Exception("PathPrefix is required.");
            }

            client.AllowedGrantTypes = GrantTypes.Code;
            client.RequirePkce = true;
            client.AllowAccessTokensViaBrowser = true;
            client.AllowOfflineAccess = true;
            client.RedirectUris.Clear();
            client.PostLogoutRedirectUris.Clear();
        }

        public void UpdateClientAllowedCorsOrigins(ClientInputViewModel model, IdentityServer4.Models.Client client)
        {
            client.AllowedCorsOrigins.Clear();

            if (model.Cors != null)
            {
                var origins = model.Cors.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                foreach (var origin in origins.Where(c => !client.AllowedCorsOrigins.Contains(c)))
                {
                    client.AllowedCorsOrigins.Add(origin);
                }
            }
        }

        private void UpdateClientAllowedScopes(ClientInputViewModel model, IdentityServer4.Models.Client client)
        {
            client.AllowedScopes.Clear();

            if (!string.IsNullOrWhiteSpace(model.Scopes))
            {
                if (model.Scopes.Contains(' '))
                {
                    var scopes = model.Scopes.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    foreach (var scope in scopes.Where(s => !client.AllowedScopes.Contains(s)))
                    {
                        client.AllowedScopes.Add(scope);
                    }
                }
                else
                {
                    if (!client.AllowedScopes.Contains(model.Scopes))
                    {
                        client.AllowedScopes.Add(model.Scopes);
                    }
                }
            }

            var defaultScopes = new[] { "hopex", "hopex_mapping", "openid", "profile", "offline_access" };

            foreach (var scope in defaultScopes.Where(s => !client.AllowedScopes.Contains(s)))
            {
                client.AllowedScopes.Add(scope);
            }
        }

        public async Task<IdentityServer4.EntityFramework.Entities.Client> GetClientByClientId(string clientId)
        {
            var client = _dbContext.Clients
                .Include(x => x.AllowedGrantTypes)
                .Include(x => x.AllowedScopes)
                .Include(x => x.ClientSecrets)
                .Include(x => x.AllowedCorsOrigins)
                .Include(x => x.Claims)
                .Include(x => x.IdentityProviderRestrictions)
                .Include(x => x.PostLogoutRedirectUris)
                .Include(x => x.RedirectUris)
                .Include(x => x.Properties)
                .FirstOrDefault(c => c.ClientId == clientId);

            return await Task.FromResult(client);
        }

        public async Task<IdentityServer4.EntityFramework.Entities.Client> GetClientById(string id)
        {
            var client = _dbContext.Clients
                .Include(x => x.AllowedGrantTypes)
                .Include(x => x.AllowedScopes)
                .Include(x => x.ClientSecrets)
                .Include(x => x.AllowedCorsOrigins)
                .Include(x => x.Claims)
                .Include(x => x.IdentityProviderRestrictions)
                .Include(x => x.PostLogoutRedirectUris)
                .Include(x => x.RedirectUris)
                .Include(x => x.Properties)
                .FirstOrDefault(x => x.Id.ToString() == id);

            return await Task.FromResult(client ?? new IdentityServer4.EntityFramework.Entities.Client());
        }

        public async Task Delete(string clientId)
        {
            var client = _dbContext.Clients.FirstOrDefault(c => c.ClientId == clientId);

            if (client != null)
            {
                _dbContext.Clients.Remove(client);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<IdentityServer4.EntityFramework.Entities.Client>> GetClients()
        {
            var clients = _dbContext.Clients
                .Include(x => x.AllowedGrantTypes)
                .Include(x => x.AllowedScopes)
                .Include(x => x.ClientSecrets)
                .Include(x => x.AllowedCorsOrigins)
                .Include(x => x.Claims)
                .Include(x => x.IdentityProviderRestrictions)
                .Include(x => x.PostLogoutRedirectUris)
                .Include(x => x.RedirectUris)
                .Include(x => x.Properties);

            return await Task.FromResult(clients);
        }
    }
}