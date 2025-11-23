using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Mega.Has.Commons;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace Mega.Has.Modules.UAS.Providers.Google
{
    public class OpenIdProvider : IIdentityProvider<OpenIdConfig>, IExternalProvider
    {
        public OpenIdProvider(ILoggerFactory loggerFactory, ApplicationDbContext context, IClusterConfiguration serverConfiguration)
        {
            this._context = context;
            this._serverConfiguration = serverConfiguration;
            this._loggerFactory = loggerFactory;
            this._logger = loggerFactory.CreateLogger(typeof(OpenIdProvider));
        }

        public bool Enabled { get; set; }

        public string DisplayName { get; set; }

        public string AuthenticationScheme { get; set; }

        public OpenIdConfig Configuration { get; set; } = new OpenIdConfig();

        public void Configure(AuthenticationBuilder builder)
        {
            IQueryable<ExternalProvider> entities = this._context.ExternalProviders.Where((ExternalProvider x) => x.Type == "OpenIdConfig");
            foreach (ExternalProvider externalProvider in entities)
            {
                if (externalProvider != null && externalProvider.Enabled)
                {
                    this.Configuration = externalProvider.GetConfiguration<OpenIdConfig>();
                    OpenIdConfig configuration = this.Configuration;
                    if (!string.IsNullOrEmpty((configuration != null) ? configuration.ClientId : null))
                    {
                        OpenIdConfig configuration2 = this.Configuration;
                        if (!string.IsNullOrEmpty((configuration2 != null) ? configuration2.ClientSecret : null) || !string.IsNullOrEmpty(this.Configuration.Thumbprint))
                        {
                            if (string.IsNullOrEmpty(this.Configuration.Audience) && !string.IsNullOrEmpty(this.Configuration.Thumbprint))
                            {
                                throw new ArgumentException("Please set Audience field when you activate OPENID Provider");
                            }
                            if (string.IsNullOrEmpty(this.Configuration.Authority))
                            {
                                throw new ArgumentException("Please set Authority field when you activate OPENID Provider");
                            }
                            this.configs.Add(externalProvider.DisplayName, this.Configuration);
                            builder.AddOpenIdConnect(externalProvider.DisplayName, delegate (OpenIdConnectOptions options)
                            {
                                this.Configuration = externalProvider.GetConfiguration<OpenIdConfig>();
                                this.AuthenticationScheme = externalProvider.DisplayName;
                                bool? noSsl = this._serverConfiguration.RuntimeClusterSettings.NoSsl;
                                bool flag = true;
                                options.RequireHttpsMetadata = !((noSsl.GetValueOrDefault() == flag) & (noSsl != null));
                                options.SignInScheme = "idsrv.external";
                                options.Authority = this.Configuration.Authority;
                                options.ResponseType = "code";
                                options.ResponseMode = "query";
                                options.ClientId = this.Configuration.ClientId;
                                if (this._serverConfiguration.RuntimeClusterSettings.PublicAddress.StartsWith("https:", StringComparison.OrdinalIgnoreCase))
                                {
                                    options.CorrelationCookie.SameSite = SameSiteMode.None;
                                    options.NonceCookie.SameSite = SameSiteMode.None;
                                    options.SaveTokens = true;
                                }
                                else
                                {
                                    options.NonceCookie.SameSite = SameSiteMode.Lax;
                                    options.CorrelationCookie.SameSite = SameSiteMode.Lax;
                                    options.ProtocolValidator.RequireNonce = false;
                                }
                                if (!string.IsNullOrEmpty(this.Configuration.Proxy))
                                {
                                    try
                                    {
                                        options.BackchannelHttpHandler = new HttpClientHandler
                                        {
                                            Proxy = new WebProxy(this.Configuration.Proxy)
                                        };
                                    }
                                    catch (Exception ex)
                                    {
                                        ILogger logger = this._logger;
                                        if (logger != null)
                                        {
                                            logger.LogError("Proxy Failure : " + ex.Message, Array.Empty<object>());
                                        }
                                    }
                                }
                                if (string.IsNullOrEmpty(this.Configuration.Thumbprint))
                                {
                                    options.ClientSecret = this.Configuration.ClientSecret;
                                }
                                options.CallbackPath = new PathString("/signin-" + this.AuthenticationScheme.ToLower());
                                if (!string.IsNullOrEmpty(this.Configuration.MetadataAddress))
                                {
                                    options.MetadataAddress = this.Configuration.MetadataAddress;
                                }
                                if (!string.IsNullOrEmpty(this.Configuration.Issuer))
                                {
                                    options.TokenValidationParameters = new TokenValidationParameters
                                    {
                                        ValidateIssuer = true,
                                        IssuerValidator = delegate (string issuer, SecurityToken token, TokenValidationParameters tvp)
                                        {
                                            if (issuer == this.Configuration.Issuer)
                                            {
                                                return issuer;
                                            }
                                            throw new SecurityTokenInvalidIssuerException("Invalid issuer");
                                        }
                                    };
                                }
                                options.Events.OnAuthorizationCodeReceived = delegate (AuthorizationCodeReceivedContext ctx)
                                {
                                    this.Configuration = this.configs[ctx.Scheme.Name];
                                    if (!string.IsNullOrEmpty(this.Configuration.Thumbprint))
                                    {
                                        ctx.TokenEndpointRequest.ClientAssertionType = "urn:ietf:params:oauth:client-assertion-type:jwt-bearer";
                                        ctx.TokenEndpointRequest.ClientAssertion = TokenGenerator.generateAuthJwt(this.Configuration.ClientId, this.Configuration.Audience, this.Configuration.Thumbprint);
                                    }
                                    return Task.CompletedTask;
                                };
                                options.Events.OnAuthenticationFailed = delegate (AuthenticationFailedContext ctx)
                                {
                                    ILogger logger2 = this._logger;
                                    if (logger2 != null)
                                    {
                                        logger2.LogError("Remote Failure : " + ctx.Exception.Message, Array.Empty<object>());
                                    }
                                    return Task.CompletedTask;
                                };
                                options.Events.OnRemoteFailure = delegate (RemoteFailureContext ctx)
                                {
                                    ILogger logger3 = this._logger;
                                    if (logger3 != null)
                                    {
                                        logger3.LogError("Remote Failure : " + ctx.Failure.Message, Array.Empty<object>());
                                    }
                                    return Task.CompletedTask;
                                };
                                options.Events.OnTicketReceived = async delegate (TicketReceivedContext ctxt)
                                {
                                    try
                                    {
                                        this.Configuration = this.configs[ctxt.Scheme.Name];
                                        ClaimsIdentity identity = ctxt.Principal.Identity as ClaimsIdentity;
                                        if (identity != null)
                                        {
                                            if (!string.IsNullOrEmpty(this.Configuration.GroupsAuthorized))
                                            {
                                                ctxt.Principal.FindAll((Claim x) => x.Type == this.Configuration.ClaimForRoles && !this.Configuration.GroupsAuthorized.Contains(x.Value)).ToList<Claim>().ForEach(new Action<Claim>(identity.RemoveClaim));
                                            }
                                            if (!string.IsNullOrEmpty(this.Configuration.ClaimForSub) && this.Configuration.ClaimForSub.ToLower() != "sub")
                                            {
                                                Claim claim2 = ctxt.Principal.Claims.FirstOrDefault((Claim x) => x.Type == this.Configuration.ClaimForSub);
                                                string value = ((claim2 != null) ? claim2.Value : null);
                                                if (value != null)
                                                {
                                                    ctxt.Principal.FindAll((Claim x) => x.Type == "sub").ToList<Claim>().ForEach(new Action<Claim>(identity.RemoveClaim));
                                                    identity.AddClaim(new Claim("sub", value));
                                                }
                                                else
                                                {
                                                    this._logger.LogInformation("The claim for sub " + this.Configuration.ClaimForSub + " not found!", Array.Empty<object>());
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(this.Configuration.ClaimForSub) && this.Configuration.ClaimForSub.ToLower() != "name" && ctxt.Principal.FindFirst("sub") != null)
                                            {
                                                identity.AddClaim(new Claim("UseSubAsLogin", "true"));
                                            }
                                        }
                                        StringBuilder sb = new StringBuilder("");
                                        foreach (Claim claim in ctxt.Principal.Claims)
                                        {
                                            sb.Append("{").Append(claim.ToString()).Append("}");
                                        }
                                        ILogger logger4 = this._logger;
                                        if (logger4 != null)
                                        {
                                            logger4.LogInformation("OnTicketReceived : " + sb.ToString(), Array.Empty<object>());
                                        }
                                    }
                                    catch (Exception ex2)
                                    {
                                        ILogger logger5 = this._logger;
                                        if (logger5 != null)
                                        {
                                            logger5.LogError("OnTicketReceived Failure : " + ex2.Message, Array.Empty<object>());
                                        }
                                    }
                                    await Task.Yield();
                                };
                                options.Events.OnTokenResponseReceived = delegate (TokenResponseReceivedContext ctx)
                                {
                                    JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                                    JwtSecurityToken jsonAccesToken = handler.ReadJwtToken(ctx.TokenEndpointResponse.AccessToken);
                                    ILogger logger6 = this._logger;
                                    if (logger6 != null)
                                    {
                                        DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
                                        defaultInterpolatedStringHandler.AppendLiteral("AccessToken : ");
                                        defaultInterpolatedStringHandler.AppendFormatted<JwtSecurityToken>(jsonAccesToken);
                                        logger6.LogInformation(defaultInterpolatedStringHandler.ToStringAndClear(), Array.Empty<object>());
                                    }
                                    return Task.CompletedTask;
                                };
                                options.Events.OnAccessDenied = (AccessDeniedContext ctx) => Task.CompletedTask;
                                options.Scope.Clear();
                                foreach (string scope in this.Configuration.Scope.Split(Array.Empty<char>()))
                                {
                                    options.Scope.Add(scope);
                                }
                            });
                            continue;
                        }
                    }
                    throw new ArgumentException("Please set ClientId or ClientSecret or Thumbprint field when you activate OPENID Provider");
                }
            }
        }

        public bool IsValid()
        {
            ExternalProvider externalProvider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => x.Type == "OpenIdConfig");
            OpenIdConfig configuration = ((externalProvider != null) ? externalProvider.GetConfiguration<OpenIdConfig>() : null);
            return !string.IsNullOrEmpty((configuration != null) ? configuration.ClientId : null) && !string.IsNullOrEmpty((configuration != null) ? configuration.ClientSecret : null) && !string.IsNullOrEmpty((configuration != null) ? configuration.Authority : null);
        }

        public const string Name = "OpenId";

        private readonly ILoggerFactory _loggerFactory;

        private readonly ApplicationDbContext _context;

        private readonly IClusterConfiguration _serverConfiguration;

        private readonly ILogger _logger;

        private readonly Dictionary<string, OpenIdConfig> configs = new Dictionary<string, OpenIdConfig>();
    }
}