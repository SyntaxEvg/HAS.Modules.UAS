using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Admin.Models;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Services;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
    [ApiController]
    public class ApiController : BaseController
    {
        private readonly ILogger<ApiController> _logger;
        private readonly ICryptoService _cryptoService;
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoginResolver _loginResolver;

        public ApiController(
            ILogger<ApiController> logger,
            ICryptoService cryptoService,
            ApplicationDbContext applicationDbContext,
            ILoginResolver loginResolver)
        {
            _logger = logger;
            _cryptoService = cryptoService;
            _applicationDbContext = applicationDbContext;
            _loginResolver = loginResolver;
        }

        [Route("admin/api/userpasswords")]
        [HttpPost]
        [Authorize(AuthenticationSchemes = "InternalApiKeyScheme,PublicApiKeyScheme,BasicAuthScheme", Policy = "Administrator")]
        public async Task<ActionResult> ChangePassword([FromBody] PasswordInfo user)
        {
            if (!ModelState.IsValid)
            {
                return new BadRequestObjectResult(ModelState);
            }

            try
            {
                var accessToken = await _applicationDbContext.AccessTokens
                    .Include(t => t.UserClaims)
                    .FirstOrDefaultAsync(t => t.TokenName == user.Name && t.Kind == TokenKind.UserAccount);

                if (accessToken == null)
                {
                    return BadRequest();
                }

                var mustChangePasswordClaim = accessToken.UserClaims
                    .FirstOrDefault(c => c.Type == "has.mustChangePassword");

                if (mustChangePasswordClaim != null)
                {
                    accessToken.UserClaims.Remove(mustChangePasswordClaim);
                }

                accessToken.Password = _cryptoService.HashPassword(user.Password);
                await _applicationDbContext.SaveChangesAsync();

                _logger.LogInformation($"User password for {user.Name} changed");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to change password for user {user.Name}");
                return new StatusCodeResult(500);
            }
        }

        [Route("admin/api/users")]
        [HttpPost]
        [Authorize(AuthenticationSchemes = "InternalApiKeyScheme,PublicApiKeyScheme,BasicAuthScheme", Policy = "Administrator")]
        public async Task<ActionResult> CreateUser([FromBody] UserInfo user)
        {
            if (!ModelState.IsValid)
            {
                return new BadRequestObjectResult(ModelState);
            }

            try
            {
                var existingToken = await _applicationDbContext.AccessTokens
                    .FirstOrDefaultAsync(t => t.TokenName == user.Name);

                if (existingToken != null)
                {
                    return BadRequest("User or api key already exists with the same name");
                }

                await ProcessCreateAsync(user, TokenKind.UserAccount);
                _logger.LogInformation($"User {user.Name} created");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to create user {user.Name}");
                return new StatusCodeResult(500);
            }
        }

        [Route("admin/api/keys")]
        [HttpPost]
        [Authorize(AuthenticationSchemes = "InternalApiKeyScheme,PublicApiKeyScheme,BasicAuthScheme", Policy = "Administrator")]
        public async Task<ActionResult> CreateApikeys([FromBody] CreateApiKeyInfo user)
        {
            if (!ModelState.IsValid)
            {
                return new BadRequestObjectResult(ModelState);
            }

            try
            {
                var existingToken = await _applicationDbContext.AccessTokens
                    .FirstOrDefaultAsync(t => t.TokenName == user.Name);

                if (existingToken != null)
                {
                    return BadRequest("User or api key already exists with the same name");
                }

                await ProcessCreateAsync(user, TokenKind.ApiKey);
                _logger.LogInformation($"Api key {user.Name} created");

                return Content(_cryptoService.Encrypt($"{user.Name}:{user.Password}"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to create api keys {user.Name}");
                return new StatusCodeResult(500);
            }
        }

        private async Task ProcessCreateAsync(UserInfo user, TokenKind kind)
        {
            var token = new AccessToken
            {
                Description = user.Description,
                ProviderName = "Hopex",
                TokenName = user.Name,
                Password = user.Password,
                Kind = kind
            };

            token.UserClaims.Add(new AccessTokenClaim
            {
                Type = "Provider",
                Value = "Hopex"
            });

            var connectionMode = "RW";
            var sessionMode = "MS";

            if (kind == TokenKind.ApiKey && user is CreateApiKeyInfo createApiKeyInfo)
            {
                connectionMode = createApiKeyInfo.ConnectionMode ?? connectionMode;
                sessionMode = createApiKeyInfo.SessionMode ?? sessionMode;
            }

            if (user.EnvironmentId != null)
            {
                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.loginName",
                    Value = user.Login
                });

                var completeUserInfo = await _loginResolver.ResolveAsync(user);

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.login",
                    Value = completeUserInfo.Login
                });

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.environmentId",
                    Value = user.EnvironmentId
                });

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.profileId",
                    Value = completeUserInfo.ProfileId
                });

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.repositoryid",
                    Value = completeUserInfo.RepositoryId
                });

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.dataLanguageId",
                    Value = completeUserInfo.DataLanguageId
                });

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.guiLanguageId",
                    Value = completeUserInfo.GuiLanguageId
                });

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.assignableElementId",
                    Value = completeUserInfo.AssignableElementId
                });

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.userId",
                    Value = completeUserInfo.AssignableElementId
                });

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.connectionMode",
                    Value = connectionMode
                });

                token.UserClaims.Add(new AccessTokenClaim
                {
                    Type = "has.sessionMode",
                    Value = sessionMode
                });
            }

            token.Password = _cryptoService.HashPassword(token.Password);
            await _applicationDbContext.AccessTokens.AddAsync(token);
            await _applicationDbContext.SaveChangesAsync();
        }
    }
}