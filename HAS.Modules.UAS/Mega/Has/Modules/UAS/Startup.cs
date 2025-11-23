using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Threading.Tasks;
using HAS.Modules.UAS.Middlewares;
using HAS.Modules.UAS.Services;
using HAS.Modules.UAS.Services.Factories;
using HAS.Server.Commons.Supervision;
using HAS.Server.Commons.Time;
using IdentityServer4.Configuration;
using IdentityServer4.EntityFramework.Options;
using IdentityServer4.ResponseHandling;
using IdentityServer4.Services;
using IdentityServer4.Test;
using Mega.Has.Commons;
using Mega.Has.Commons.Security;
using Mega.Has.Instrumentation;
using Mega.Has.Modules.UAS.Hopex;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Providers;
using Mega.Has.Modules.UAS.Providers.Google;
using Mega.Has.Modules.UAS.Providers.Saml2;
using Mega.Has.Modules.UAS.Services;
using Mega.Has.Modules.UAS.Stores;
using Mega.Has.WebSite;
using Mega.Has.WebSite.LoginWorkflow;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Headers;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Serilog;

namespace Mega.Has.Modules.UAS
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.All;
                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });
            services.AddApplicationSetting<UasSettings>("UAS settings", false, null);
            //services.AddApplicationSetting("UAS settings", false, null);
            services.AddSingleton<IHopexSSPClient, HopexSSPCLient>();

            var cryptoService = services.AddHASModule(null, opts =>
            {
                opts.ConfigureAuthorization = options =>
                {
                    options.AddPolicy("Administrator", policy =>
                    {
                        policy.RequireAuthenticatedUser().RequireAssertion(ctx =>
                        {
                            try
                            {
                                return ctx.User.Identity.AuthenticationType == "InternalApiKeyScheme" ||
                                       ctx.User.IsAuthorizedForModule("has.uas") ||
                                       string.Compare(ctx.User.FindFirstValue("sub"), "admin", StringComparison.OrdinalIgnoreCase) == 0;
                            }
                            catch
                            {
                                return false;
                            }
                        });
                    });
                };
            });

            services.AddControllersWithViews()
                .AddViewLocalization()
                .AddDataAnnotationsLocalization()
                .AddMvcOptions(options =>
                {
                    options.Filters.Add(new ResponseCacheAttribute
                    {
                        NoStore = true,
                        Location = ResponseCacheLocation.None
                    });
                });

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                ConfigureWindowsAuthentication(services);
            }

            ConfigureUAS(services, cryptoService);
            services.AddTransient<IViewModelFactory, ViewModelFactory>();
        }

        private static void ConfigureWindowsAuthentication(IServiceCollection services)
        {
            services.AddAuthentication("Windows");

            var requireWindowsProviderPolicy = new AuthorizationPolicyBuilder()
                .RequireClaim("http://schemas.microsoft.com/identity/claims/identityprovider", "Windows")
                .Build();

            services.AddAuthorization(options =>
            {
                options.AddPolicy("RequireWindowsProviderPolicy", requireWindowsProviderPolicy);
            });
        }

        public void Configure(
            IApplicationBuilder app,
            IModuleConfiguration hopexConfiguration,
            ITraceInstrumentation traceInstrumentation)
        {
            app.UseForwardedHeaders();

            var publicAddress = hopexConfiguration.ClusterConfiguration.RuntimeClusterSettings.PublicAddress;
            var uri = publicAddress.Split("://", StringSplitOptions.None);

            if (uri.Length == 2)
            {
                app.Use((context, next) =>
                {
                    context.Request.Protocol = uri[0];
                    context.Request.Host = new HostString(uri[1]);
                    return next();
                });
            }

            app.UseHASModule(hopexConfiguration, traceInstrumentation);

            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = context =>
                {
                    if (hopexConfiguration.ClusterConfiguration.StartingArguments.IsDevelopmentMode != true)
                    {
                        var typedHeaders = context.Context.Response.GetTypedHeaders();
                        typedHeaders.CacheControl = new CacheControlHeaderValue
                        {
                            Public = true,
                            MaxAge = TimeSpan.FromDays(30.0)
                        };
                    }
                }
            });

            app.UseETagger();
            app.UseRouting();
            app.UseIdentityServer();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapAreaControllerRoute(
                    name: "Admin",
                    areaName: "admin",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            });
        }

        private void ConfigureUAS(IServiceCollection services, ICryptoService cryptoService)
        {
            var serverConfigurations = cryptoService.Configuration;

            services.AddDbContext<ApplicationDbContext>((_, options) =>
            {
                ResolveDbOptions(_, options, "application");
            }, ServiceLifetime.Scoped, ServiceLifetime.Scoped);

            services.AddSingleton<ILoginResolver, LoginResolver>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IExternalProviderService, ExternalProviderService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IAccessTokenService, AccessTokenService>();
            services.AddSingleton<ICurrentDateTimeProvider, CurrentDateTimeProvider>();
            services.AddSingleton<ISupervisionServices, SupervisionServices>();
            services.AddSingleton<IAuthenticationFailureRepository, AuthenticationFailureRepository>();
            services.AddSingleton<IAuthenticationFailureHandlingService, AuthenticationFailureHandlingService>();
            services.AddScoped<ITokenRevocationResponseGenerator, UasTokenRevocationResponseGenerator>();
            services.AddSingleton<ICorsPolicyService, CorsPolicyService>();
            services.AddHostedService<CorsOriginsService>();

            var identityServerBuilder = services.AddIdentityServer(options =>
            {
                options.Events.RaiseErrorEvents = true;
                options.Events.RaiseInformationEvents = true;
                options.Events.RaiseFailureEvents = true;
                options.Events.RaiseSuccessEvents = true;
                options.Csp.AddDeprecatedHeader = false;
                options.IssuerUri = cryptoService.Configuration.RuntimeClusterSettings.GetValidIssuer();
                options.Cors.CorsPaths.Add("/Account/ExternalLogin");
                options.Cors.CorsPaths.Add("/Account/Login");
                options.UserInteraction.ErrorUrl = "/account/error";
            })
            .AddConfigurationStore(options =>
            {
                options.ResolveDbContextOptions = (_, o) => ResolveDbOptions(_, o, "uasConfiguration");
            })
            .AddOperationalStore(options =>
            {
                options.ResolveDbContextOptions = (_, o) => ResolveDbOptions(_, o, "uasGrant");
                options.EnableTokenCleanup = true;
                options.TokenCleanupBatchSize = 500;
            })
            .AddSigningCredential(new SigningCredentials(new RsaSecurityKey(cryptoService.PrivateKey), "RS256"))
            .AddHopexUsers();

            if (ShouldUseInMemoryDatabase(serverConfigurations))
            {
                identityServerBuilder
                    .AddInMemoryApiResources(DefaultConfiguration.GetApiResources())
                    .AddInMemoryApiScopes(DefaultConfiguration.GetApiScopes())
                    .AddInMemoryClients(DefaultConfiguration.GetClients(cryptoService.Configuration.RuntimeClusterSettings))
                    .AddInMemoryIdentityResources(DefaultConfiguration.GetIdentityResources())
                    .AddTestUsers(DefaultConfiguration.GetAccessTokens(null)
                        .Select(u => new TestUser
                        {
                            ProviderName = u.ProviderName,
                            Username = u.TokenName,
                            SubjectId = u.TokenName,
                            IsActive = true,
                            Claims = u.Claims.ToList(),
                            Password = u.Password
                        })
                        .ToList());
                return;
            }

            if (ModuleConfiguration.Instance.RunningInHASContext)
            {
                var authenticationBuilder = services.AddAuthentication();
                services.AddScoped<IExternalProvider, OpenIdProvider>();
                services.AddScoped<IExternalProvider, Saml2Provider>();

                var serviceProvider = services.BuildServiceProvider();
                using (serviceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope())
                {
                    SeedData.EnsureSeedData(services, cryptoService.Configuration, authenticationBuilder);
                    ConfigureExternalProviders(services, serviceProvider, serverConfigurations, authenticationBuilder);
                }
            }
        }

        private void ResolveDbOptions(IServiceProvider serviceProvider, DbContextOptionsBuilder options, string contextName)
        {
            // Implementation would resolve database options based on context name
            // This is typically handled by the HAS framework
        }

        private static void ConfigureExternalProviders(
            IServiceCollection serviceCollection,
            ServiceProvider services,
            IClusterConfiguration serverConfigurations,
            AuthenticationBuilder authenticationBuilder)
        {
            var providers = services.GetServices<IExternalProvider>();

            if (providers != null)
            {
                foreach (var externalProvider in providers)
                {
                    try
                    {
                        Log.Information($"Using external provider {externalProvider.GetType().Name}");
                        externalProvider.Configure(authenticationBuilder);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, $"Provider {externalProvider?.GetType().Name} configuration failed.");
                        if (externalProvider != null)
                        {
                            externalProvider.Enabled = false;
                        }
                    }
                }
            }
        }

        internal static bool ShouldUseInMemoryDatabase(IClusterConfiguration serverConfigurations)
        {
            if ((serverConfigurations.StartingArguments.TestMode == true || !serverConfigurations.IsInitialized) &&
                serverConfigurations.StartingArguments.Standalone != true)
            {
                return true;
            }

            return false;
        }
    }
}