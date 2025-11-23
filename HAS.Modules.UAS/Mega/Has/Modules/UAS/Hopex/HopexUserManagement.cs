using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CSharpFunctionalExtensions;
using HAS.Server.Hopex.Module.Adapter.SSP.Models;
using IdentityServer4.EntityFramework.Entities;
using Mega.Has.Commons;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Services;
using Mega.Has.Modules.UAS.Stores;
using Mega.Has.WebSite;
using Mega.Has.WebSite.LoginWorkflow;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Mega.Has.Modules.UAS.Hopex
{
	// Token: 0x02000097 RID: 151
	public class HopexUserManagement
	{
		// Token: 0x0600065F RID: 1631 RVA: 0x00015F73 File Offset: 0x00014173
		public HopexUserManagement(IAccessTokenService accesssTokenService, IHopexSSPClient service, ICryptoService cryptoService, UasSettings settings, ApplicationDbContext identityServerStoreContext, ILogger<HopexUserManagement> logger, IClientService clientService)
		{
			this._accesssTokenService = accesssTokenService;
			this._service = service;
			this._cryptoService = cryptoService;
			this._identityServerStoreContext = identityServerStoreContext;
			this._logger = logger;
			this._clientService = clientService;
			this._settings = settings;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00015FB0 File Offset: 0x000141B0
		public async Task<Result<AccessToken>> GetCredential(string username, string password, string environmentId)
		{
			Result<AccessToken> result = await this.FindByAccessToken(username, password);
			Result<AccessToken> result2 = result;
			Result<AccessToken> result3;
			if (result2.IsFailure)
			{
				result3 = result2;
			}
			else
			{
				AccessToken accessToken = result2.Value;
				if (accessToken == null)
				{
					if (environmentId == null)
					{
						try
						{
							IEnumerable<HopexEnvironmentInfo> enumerable = await this._service.GetEnvironments();
							if (enumerable != null && enumerable.Count<HopexEnvironmentInfo>() == 1)
							{
								environmentId = enumerable.First<HopexEnvironmentInfo>().Id;
							}
						}
						catch
						{
						}
					}
					if (environmentId == null)
					{
						result3 = null;
					}
					else
					{
						accessToken = await this.FindHopexUser(environmentId, username, password);
						result3 = accessToken;
					}
				}
				else
				{
					result3 = accessToken;
				}
			}
			return result3;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001600C File Offset: 0x0001420C
		private async Task<AccessToken> FindHopexUser(string environmentId, string username, string password)
		{
			AuthenticationResult authenticationResult = await this._service.AuthenticateAsync(new AuthenticationParameters(environmentId, username, password));
			AuthenticationResult authenticationResult2 = authenticationResult;
			AccessToken accessToken;
			if (authenticationResult2 != null && authenticationResult2.IsAuthenticated)
			{
				accessToken = new AccessToken
				{
					ProviderName = "Hopex",
					ExpirationDate = new DateTime?(DateTime.UtcNow.AddYears(1)),
					TokenName = authenticationResult2.AuthenticatedLogin,
					UserClaims = 
					{
						new AccessTokenClaim
						{
							Type = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name",
							Value = authenticationResult2.AuthenticatedWebUser
						}
					}
				};
			}
			else
			{
				accessToken = null;
			}
			return accessToken;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00016068 File Offset: 0x00014268
		private async Task<Result<AccessToken>> FindByAccessToken(string tokenName, string password)
		{
			AccessToken accessToken = await this._accesssTokenService.GetTokenAsync(tokenName);
			AccessToken accessToken2 = accessToken;
			Result<AccessToken> result2;
			if (accessToken2 == null || string.IsNullOrWhiteSpace(accessToken2.Password))
			{
				if (string.Compare(tokenName, "admin", StringComparison.OrdinalIgnoreCase) == 0 && password == "Hopex")
				{
					if (accessToken2 != null)
					{
						Result result = this.ResetAdminPassword();
						if (result.IsFailure)
						{
							result2 = result.ConvertFailure<AccessToken>();
						}
						else
						{
							result2 = accessToken2;
						}
					}
					else
					{
						int cx = 1;
						result2 = DefaultConfiguration.GetAccessTokens(null).Select(delegate(AccessToken a)
						{
							int cx2 = cx;
							cx = cx2 + 1;
							a.Id = cx2;
							int num = 1;
							foreach (AccessTokenClaim accessTokenClaim in a.UserClaims)
							{
								accessTokenClaim.Id = num++;
							}
							return a;
						}).First((AccessToken a) => a.TokenName == "admin");
					}
				}
				else
				{
					result2 = null;
				}
			}
			else if (accessToken2 != null && password != null && (accessToken2.PasswordExpirationDate == null || accessToken2.PasswordExpirationDate > DateTime.UtcNow) && this._cryptoService.VerifyPassword(accessToken2.Password, password))
			{
				result2 = accessToken2;
			}
			else
			{
				result2 = null;
			}
			return result2;
		}

        internal async Task<(bool pass, int score)> TestPassword(string userName, string password)
        {
            string text = string.Empty;
            AccessToken accessToken = null;
            if (!string.IsNullOrEmpty(userName))
            {
                accessToken = this._identityServerStoreContext.AccessTokens.Include((AccessToken u) => u.UserClaims).FirstOrDefault((AccessToken u) => u.TokenName == userName);
                text = accessToken.Password;
            }
            return await this.ValidatePassword(userName, password, text, (accessToken != null) ? new int?(accessToken.Id) : null);
        }
        // Token: 0x06000664 RID: 1636 RVA: 0x00016110 File Offset: 0x00014310
        internal async Task<string> ChangePassword(string userName, string password)
		{
			AccessToken user = EntityFrameworkQueryableExtensions.Include<AccessToken, ICollection<AccessTokenClaim>>(this._identityServerStoreContext.AccessTokens, (AccessToken u) => u.UserClaims).FirstOrDefault((AccessToken u) => u.TokenName == userName);
			string oldPassword = user.Password;
			ValueTuple<bool, int> valueTuple = await this.ValidatePassword(userName, password, oldPassword, new int?(user.Id));
			string text;
			if (!valueTuple.Item1)
			{
				text = "Password doesn't respect policy";
			}
			else
			{
				try
				{
					user.UserClaims = user.UserClaims.Where((AccessTokenClaim c) => c.Type != "has.mustChangePassword").ToList<AccessTokenClaim>();
					user.Password = this._cryptoService.HashPassword(password);
					user.PasswordExpirationDate = null;
					this._identityServerStoreContext.AccessTokens.Update(user);
					this._accesssTokenService.InsertCurrentPasswordInOldPasswordsList(user.Id, oldPassword);
					this._identityServerStoreContext.SaveChanges();
					text = null;
				}
				catch (Exception ex)
				{
					text = ex.Message;
				}
			}
			return text;
		}

        public async Task<(bool pass, int score)> ValidatePassword(string userName, string password, string oldPassword, int? tokenId)
        {
            if (string.IsNullOrEmpty(password))
            {
                return (false, 0);
            }

            PasswordValidator validator = new PasswordValidator();
            try
            {
                if (tokenId != null)
                {
                    IEnumerable<string> enumerable = (from op in (from op in this._identityServerStoreContext.OldPasswords
                                                                  where (int?)op.AccessTokenId == tokenId
                                                                  orderby op.CreationDate descending
                                                                  select op).Take(4)
                                                      select op.Password).ToList<string>().Append(oldPassword);
                    if (enumerable.Any((string op) => this._cryptoService.VerifyPassword(op, password)))
                    {
                        return (false, 0);
                    }
                }
                IEnumerable<Client> enumerable2 = await this._clientService.GetClients();
                IEnumerable<Client> enumerable3 = enumerable2;
                string[] array = enumerable3.Select((Client c) => c.ClientName).ToArray<string>();
                IEnumerable<string> enumerable4 = new string[] { userName }.Concat(array);
                return validator.Validate(password, enumerable4, this._settings);
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Could not check previous passwords or validate", Array.Empty<object>());
                return (false, 0);
            }
        }

        // Token: 0x06000666 RID: 1638 RVA: 0x000161C8 File Offset: 0x000143C8
        internal bool IsInvalidPasswordForUser(string userName, string checkedPassword)
		{
			if (string.IsNullOrEmpty(checkedPassword))
			{
				return true;
			}
			AccessToken accessToken = this._identityServerStoreContext.AccessTokens.First((AccessToken u) => u.TokenName == userName);
			if (HopexUserManagement.IsPasswordlessAdmin(accessToken))
			{
				return HopexUserManagement.IsNotDefaultPassword(checkedPassword);
			}
			return !this._cryptoService.VerifyPassword(accessToken.Password, checkedPassword);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001627E File Offset: 0x0001447E
		private static bool IsPasswordlessAdmin(AccessToken user)
		{
			return string.Equals(user.TokenName, "admin", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(user.Password);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x000162A0 File Offset: 0x000144A0
		private static bool IsNotDefaultPassword(string password)
		{
			return password != "Hopex";
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000162B0 File Offset: 0x000144B0
		private Result ResetAdminPassword()
		{
			Result result;
			try
			{
				AccessToken accessToken = EntityFrameworkQueryableExtensions.Include<AccessToken, ICollection<AccessTokenClaim>>(this._identityServerStoreContext.AccessTokens, (AccessToken u) => u.UserClaims).FirstOrDefault((AccessToken u) => u.TokenName == "admin");
				if (!accessToken.UserClaims.Any((AccessTokenClaim uc) => uc.Type == "has.mustChangePassword"))
				{
					accessToken.UserClaims.Add(new AccessTokenClaim
					{
						Type = "has.mustChangePassword",
						Value = bool.TrueString
					});
				}
				accessToken.UserClaims = accessToken.UserClaims.ToList<AccessTokenClaim>();
				accessToken.Password = this._cryptoService.HashPassword("Hopex");
				this._identityServerStoreContext.AccessTokens.Update(accessToken);
				this._identityServerStoreContext.SaveChanges();
				result = Result.Success();
			}
			catch (Exception ex)
			{
				LoggerExtensions.LogError(this._logger, ex, ex.Message, Array.Empty<object>());
				result = Result.Failure(ex.Message);
			}
			return result;
		}

		// Token: 0x040004BA RID: 1210
		private const string DefaultPassword = "Hopex";

		// Token: 0x040004BB RID: 1211
		private const string AdminName = "admin";

		// Token: 0x040004BC RID: 1212
		private readonly IAccessTokenService _accesssTokenService;

		// Token: 0x040004BD RID: 1213
		private readonly IHopexSSPClient _service;

		// Token: 0x040004BE RID: 1214
		private readonly ICryptoService _cryptoService;

		// Token: 0x040004BF RID: 1215
		private readonly ApplicationDbContext _identityServerStoreContext;

		// Token: 0x040004C0 RID: 1216
		private readonly ILogger<HopexUserManagement> _logger;

		// Token: 0x040004C1 RID: 1217
		private readonly IClientService _clientService;

		// Token: 0x040004C2 RID: 1218
		private readonly UasSettings _settings;
	}
}
