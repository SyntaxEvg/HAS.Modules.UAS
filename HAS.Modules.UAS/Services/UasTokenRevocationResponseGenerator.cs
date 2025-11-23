using System;
using System.Linq;
using System.Threading.Tasks;
using HAS.Server.Commons.Supervision;
using IdentityServer4.Models;
using IdentityServer4.ResponseHandling;
using IdentityServer4.Stores;
using IdentityServer4.Validation;
using Microsoft.Extensions.Logging;

namespace HAS.Modules.UAS.Services
{
    public class UasTokenRevocationResponseGenerator : ITokenRevocationResponseGenerator
    {
        private readonly TokenRevocationResponseGenerator _tokenRevocationResponseGenerator;
        private readonly IRefreshTokenStore _refreshTokenStore;
        private readonly ISupervisionServices _supervisionServices;

        public UasTokenRevocationResponseGenerator(
            IReferenceTokenStore referenceTokenStore,
            IRefreshTokenStore refreshTokenStore,
            ILogger<TokenRevocationResponseGenerator> logger,
            ISupervisionServices supervisionServices)
        {
            _refreshTokenStore = refreshTokenStore;
            _supervisionServices = supervisionServices;
            _tokenRevocationResponseGenerator = new TokenRevocationResponseGenerator(
                referenceTokenStore,
                refreshTokenStore,
                logger);
        }

        public async Task<TokenRevocationResponse> ProcessAsync(TokenRevocationRequestValidationResult validationResult)
        {
            if (!validationResult.IsError)
            {
                await RaiseEvent(validationResult);
            }

            return await _tokenRevocationResponseGenerator.ProcessAsync(validationResult);
        }

        private async Task RaiseEvent(TokenRevocationRequestValidationResult validationResult)
        {
            if (!validationResult.Client.PostLogoutRedirectUris.Any())
            {
                return;
            }

            var token = await _refreshTokenStore.GetRefreshTokenAsync(validationResult.Token);

            if (token != null)
            {
                // Fire-and-forget background task
                _ = Task.Factory.StartNew(async () =>
                {
                    // Supervision service call would be here based on the actual API
                    // The obfuscated code doesn't reveal the exact method name
                    await Task.CompletedTask;
                }, TaskCreationOptions.LongRunning);
            }
        }
    }
}