using System;
using System.Linq;
using System.Threading.Tasks;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Providers;
using Mega.Has.Modules.UAS.Providers.Google;
using Mega.Has.Modules.UAS.Providers.Saml2;
using Mega.Has.Modules.UAS.Providers.Windows;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
    [ApiController]
    public class ApiSSOController : BaseController
    {
        private readonly ILogger<ApiSSOController> _logger;
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ICryptoService _cryptoService;

        public ApiSSOController(
            ILogger<ApiSSOController> logger,
            ICryptoService cryptoService,
            ApplicationDbContext applicationDbContext)
        {
            _logger = logger;
            _cryptoService = cryptoService;
            _applicationDbContext = applicationDbContext;
        }

        [Route("admin/api/sso/saml2")]
        [HttpPost]
        [Authorize(AuthenticationSchemes = "InternalApiKeyScheme,PublicApiKeyScheme", Policy = "Administrator")]
        public async Task<ActionResult> CreateSaml2Provider([FromBody] Saml2Config config)
        {
            if (string.IsNullOrEmpty(config.DisplayName))
            {
                return BadRequest();
            }

            try
            {
                var existingProvider = await _applicationDbContext.ExternalProviders
                    .FirstOrDefaultAsync(e => e.DisplayName == config.DisplayName);

                if (existingProvider != null)
                {
                    return new StatusCodeResult(409);
                }

                var provider = new ExternalProvider
                {
                    AuthenticationScheme = "Saml2",
                    IconName = "saml2",
                    Type = "Saml2Config",
                    Enabled = true,
                    DisplayName = config.DisplayName
                };

                provider.SetConfiguration<Saml2Config>(config);
                _applicationDbContext.ExternalProviders.Add(provider);
                await _applicationDbContext.SaveChangesAsync();

                _logger.LogInformation($"Saml2 provider {config.DisplayName} created");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to create Saml2 provider {config.DisplayName}");
                return new StatusCodeResult(500);
            }
        }

        [Route("admin/api/sso/openid")]
        [HttpPost]
        [Authorize(AuthenticationSchemes = "InternalApiKeyScheme,PublicApiKeyScheme", Policy = "Administrator")]
        public async Task<ActionResult> CreateOpenIdProvider([FromBody] OpenIdConfig config)
        {
            if (string.IsNullOrEmpty(config.DisplayName))
            {
                return BadRequest();
            }

            try
            {
                var existingProvider = await _applicationDbContext.ExternalProviders
                    .FirstOrDefaultAsync(e => e.DisplayName == config.DisplayName);

                if (existingProvider != null)
                {
                    return new StatusCodeResult(409);
                }

                var provider = new ExternalProvider
                {
                    Enabled = true,
                    AuthenticationScheme = "OpenId",
                    IconName = "openid",
                    Type = "OpenIdConfig"
                };

                provider.SetConfiguration<OpenIdConfig>(config);
                _applicationDbContext.ExternalProviders.Add(provider);
                await _applicationDbContext.SaveChangesAsync();

                _logger.LogInformation($"Saml2 provider {config.DisplayName} created");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to create Saml2 provider {config.DisplayName}");
                return new StatusCodeResult(500);
            }
        }

        [Route("admin/api/sso/windows")]
        [HttpPost]
        [Authorize(AuthenticationSchemes = "InternalApiKeyScheme,PublicApiKeyScheme", Policy = "Administrator")]
        public async Task<ActionResult> CreateWindowsProvider([FromBody] WindowsConfig config)
        {
            if (string.IsNullOrEmpty(config.DisplayName))
            {
                return BadRequest();
            }

            try
            {
                var provider = await _applicationDbContext.ExternalProviders
                    .FirstOrDefaultAsync(x => x.Type == "WindowsConfig");

                if (provider == null)
                {
                    provider = new ExternalProvider
                    {
                        DisplayName = "Windows",
                        AuthenticationScheme = "Windows",
                        IconName = "windows",
                        Type = "WindowsConfig"
                    };
                    _applicationDbContext.ExternalProviders.Add(provider);
                }

                provider.Enabled = true;
                provider.SetConfiguration<WindowsConfig>(config);
                await _applicationDbContext.SaveChangesAsync();

                _logger.LogInformation($"Windows provider {config.DisplayName} created");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to create Windows provider {config.DisplayName}");
                return new StatusCodeResult(500);
            }
        }
    }
}