using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HAS.Modules.UAS.Extensions;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Services;
using Microsoft.AspNetCore.Mvc;

namespace HAS.Modules.UAS.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CredentialsController : ControllerBase
    {
        private readonly IAccessTokenService _accessTokenService;
        private readonly ICryptoService _cryptoService;

        public CredentialsController(IAccessTokenService accessTokenService, ICryptoService cryptoService)
        {
            _accessTokenService = accessTokenService;
            _cryptoService = cryptoService;
        }

        [HttpPost("validate")]
        public async Task<IActionResult> ValidateCredentials()
        {
            var (username, password) = Request.GetBasicAuthCredentials();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return Unauthorized();
            }

            var accessToken = await _accessTokenService.GetTokenAsync(username);

            if (accessToken == null)
            {
                return Unauthorized();
            }

            var isPasswordValid = _cryptoService.VerifyPassword(accessToken.Password, password);

            if (!isPasswordValid)
            {
                return Unauthorized();
            }

            var claims = accessToken.Claims?
                .Select(c => new KeyValuePair<string, string>(c.Type, c.Value))
                .ToList();

            if (claims != null && claims.Any())
            {
                return Ok(new Dictionary<string, string>(claims));
            }

            return NoContent();
        }
    }
}