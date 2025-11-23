using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using IdentityServer4.Models;
using Mega.Has.Commons;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Models;

namespace Mega.Has.Modules.UAS
{
	// Token: 0x02000050 RID: 80
	public static class DefaultConfiguration
	{
		// Token: 0x060003AE RID: 942 RVA: 0x0000DB68 File Offset: 0x0000BD68
		public static IEnumerable<AccessToken> GetAccessTokens(ICryptoService cryptoService = null)
		{
			yield return new AccessToken
			{
				Description = "HAS administrator ",
				TokenName = "admin",
				Password = ((cryptoService != null) ? cryptoService.HashPassword("Hopex") : "Hopex"),
				Id = 0,
				Kind = TokenKind.UserAccount,
				UserClaims = new List<AccessTokenClaim>
				{
					new AccessTokenClaim
					{
						Type = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role",
						Value = HASDefaultRoles.Admin
					},
					new AccessTokenClaim
					{
						Type = "has.mustChangePassword",
						Value = ((cryptoService == null) ? bool.FalseString : bool.TrueString)
					}
				},
				ProviderName = "Hopex"
			};
			yield break;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000DB78 File Offset: 0x0000BD78
		public static IEnumerable<IdentityResource> GetIdentityResources()
		{
			return new List<IdentityResource>
			{
				new IdentityResources.OpenId(),
				new IdentityResources.Profile(),
				new IdentityResource("hopex", "Hopex profile", new string[]
				{
					"has.guiLanguageId", "has.environmentId", "has.dataLanguageId", "has.login", "has.profileId", "has.repositoryid", "has.userId", "has.sessionGuid", "has.connectionMode", "has.sessionMode",
					"has.baseline"
				})
			};
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000DC18 File Offset: 0x0000BE18
		public static IEnumerable<ApiScope> GetApiScopes()
		{
			return new List<ApiScope>
			{
				new ApiScope("hopex_mapping"),
				new ApiScope
				{
					Name = "hopex_api",
					UserClaims = 
					{
						"has.guiLanguageId", "has.environmentId", "has.dataLanguageId", "has.login", "has.profileId", "has.repositoryid", "has.userId", "has.sessionGuid", "has.connectionMode", "has.sessionMode",
						"has.baseline"
					}
				}
			};
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000DD00 File Offset: 0x0000BF00
		public static IEnumerable<ApiResource> GetApiResources()
		{
			return new List<ApiResource>
			{
				new ApiResource
				{
					Name = "hopex",
					UserClaims = 
					{
						"has.guiLanguageId", "has.environmentId", "has.dataLanguageId", "has.login", "has.profileId", "has.repositoryid", "has.userId", "has.sessionGuid", "has.connectionMode", "has.sessionMode",
						"has.baseline"
					},
					Scopes = { "hopex_api" }
				},
				new ApiResource
				{
					Name = "hopex_mapping",
					DisplayName = "Hopex Mapping",
					Scopes = { "hopex_mapping" }
				}
			};
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000DE1C File Offset: 0x0000C01C
		public static IEnumerable<Client> GetClients(IClusterSettings settings)
		{
			return new List<Client>
			{
				new Client
				{
					ClientId = "has.console",
					Enabled = true,
					ClientName = "HAS console",
					Description = "HAS console",
					RequireConsent = false,
					AllowedGrantTypes = GrantTypes.Code,
					RequirePkce = true,
					AlwaysIncludeUserClaimsInIdToken = true,
					RedirectUris = { settings.PublicAddress + "/console/signin-oidc" },
					PostLogoutRedirectUris = { settings.PublicAddress + "/console/signout-callback-oidc" },
					FrontChannelLogoutUri = settings.PublicAddress + "/console/signout-oidc",
					AllowedScopes = { "openid", "hopex" },
					AllowOfflineAccess = true,
					RequireClientSecret = false
				},
				new Client
				{
					ClientId = "has",
					Enabled = true,
					ClientName = "Hopex Application Server",
					Description = "Hopex Application Server (internal use)",
					RequireConsent = false,
					AllowRememberConsent = false,
					AllowedGrantTypes = GrantTypes.Code,
					RequirePkce = true,
					AlwaysIncludeUserClaimsInIdToken = true,
					AllowedScopes = { "openid", "hopex" },
					RequireClientSecret = false,
					AllowOfflineAccess = true
				},
				new Client
				{
					ClientId = "has.uas",
					Enabled = true,
					ClientName = "UAS",
					Description = "Unified Authenticated Service Administration",
					AllowedGrantTypes = GrantTypes.Code,
					RequirePkce = true,
					AlwaysIncludeUserClaimsInIdToken = true,
					AllowOfflineAccess = true,
					RequireConsent = false,
					RedirectUris = { settings.PublicAddress + "/uas/signin-oidc" },
					PostLogoutRedirectUris = { settings.PublicAddress + "/uas/signout-callback-oidc" },
					FrontChannelLogoutUri = settings.PublicAddress + "/uas/signout-oidc",
					AllowedScopes = { "openid", "hopex" },
					RequireClientSecret = false
				}
			};
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000E050 File Offset: 0x0000C250
		public static IEnumerable<ExternalProvider> GetExternalProviders()
		{
			yield return new ExternalProvider
			{
				Enabled = true,
				DisplayName = "Hopex",
				AuthenticationScheme = "Hopex",
				IsLocale = true,
				IconName = "mega",
				Type = "HopexConfig"
			};
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				yield return new ExternalProvider
				{
					Enabled = false,
					DisplayName = "Windows",
					AuthenticationScheme = "Windows",
					IconName = "windows",
					Type = "WindowsConfig"
				};
			}
			yield break;
		}
	}
}
