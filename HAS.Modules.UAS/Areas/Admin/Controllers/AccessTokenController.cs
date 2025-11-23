using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Threading.Tasks;
using HAS.Server.Hopex.Module.Adapter.SSP.Models;
using IdentityServer4.Extensions;
using Mega.Has.Commons;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Admin;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Mega.Has.Modules.UAS.Hopex;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Services;
using Mega.Has.WebSite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing;
using Serilog;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
	// Token: 0x020000D1 RID: 209
	[Area("Admin")]
	[Authorize(Policy = "Administrator")]
	public class AccessTokenController : BaseController
	{
		// Token: 0x06000860 RID: 2144 RVA: 0x000199E7 File Offset: 0x00017BE7
		public AccessTokenController(IAccessTokenService accessTokenService, ICryptoService cryptoService, IHopexSSPClient hopex, IClusterAdminClient clusterAdminClient, HopexUserManagement hopexUserManagement, UasSettings settings)
		{
			this._accessTokenService = accessTokenService;
			this._cryptoService = cryptoService;
			this._hopex = hopex;
			this._clusterAdminClient = clusterAdminClient;
			this._hopexUserManagement = hopexUserManagement;
			this._settings = settings;
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00019A1C File Offset: 0x00017C1C
		public async Task<IActionResult> Index()
		{
			IEnumerable<AccessTokenViewModel> enumerable = await this.BuildAccessTokenViewModel();
			IEnumerable<AccessTokenViewModel> enumerable2 = enumerable;
			return this.View(enumerable2);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00019A60 File Offset: 0x00017C60
		public async Task<IActionResult> Create()
		{
			IEnumerable<HopexEnvironmentInfo> environments = null;
			try
			{
				IEnumerable<HopexEnvironmentInfo> enumerable = await this._hopex.GetEnvironments();
				environments = enumerable;
			}
			catch
			{
			}
			AccessTokenViewModel accessTokenViewModel = new AccessTokenViewModel();
			AccessTokenViewModel accessTokenViewModel2 = accessTokenViewModel;
			IEnumerable<HopexEnvironmentInfo> enumerable2 = environments;
			IEnumerable<SelectListItem> enumerable3;
			if (enumerable2 == null)
			{
				enumerable3 = null;
			}
			else
			{
				enumerable3 = enumerable2.Select((HopexEnvironmentInfo e) => new SelectListItem(e.Name, e.Id));
			}
			accessTokenViewModel2.Environments = enumerable3;
			accessTokenViewModel.SessionMode = "MS";
			accessTokenViewModel.ConnectionMode = "RW";
			AccessTokenViewModel accessTokenViewModel3 = accessTokenViewModel;
			accessTokenViewModel3.Roles = await this.BuildRolesViewModel(null);
			accessTokenViewModel.Settings = this._settings;
			AccessTokenViewModel accessTokenViewModel4 = accessTokenViewModel;
			accessTokenViewModel3 = null;
			accessTokenViewModel = null;
			return this.View(accessTokenViewModel4);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00019AA4 File Offset: 0x00017CA4
		[HttpPost]
		public async Task<IActionResult> Create(AccessTokenViewModel accessToken)
		{
			return await this.ProcessToken(accessToken, "Create", null);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00019AF0 File Offset: 0x00017CF0
		[HttpPost]
		public IActionResult GeneratePassword()
		{
			IActionResult actionResult;
			try
			{
				Mega.Has.Modules.UAS.Hopex.PasswordGenerator passwordGenerator = new Mega.Has.Modules.UAS.Hopex.PasswordGenerator();
				string text = passwordGenerator.Generate(null, 20);
				actionResult = this.Content(text);
			}
			catch (Exception ex)
			{
				Log.Logger.Error(ex, "Could not genrate a new password");
				actionResult = this.Problem("The password geneation failed", null, null, null, null);
			}
			return actionResult;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00019B54 File Offset: 0x00017D54
		public async Task<IActionResult> Edit(int id)
		{
			AccessToken accessToken2 = await this._accessTokenService.GetTokenByIdAsync(id);
			AccessToken accessToken = accessToken2;
			IActionResult actionResult;
			if (accessToken == null)
			{
				actionResult = this.BadRequest();
			}
			else
			{
				IEnumerable<HopexEnvironmentInfo> environments = null;
				try
				{
					environments = await this._hopex.GetEnvironments();
				}
				catch
				{
				}
				Claim claim = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.assignableElementId");
				string text = ((claim != null) ? claim.Value : null);
				Claim claim2 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.login");
				string text2 = ((claim2 != null) ? claim2.Value : null);
				Claim claim3 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.loginName");
				string text3 = ((claim3 != null) ? claim3.Value : null);
				Claim claim4 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.environmentId");
				string text4 = ((claim4 != null) ? claim4.Value : null);
				Claim claim5 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.repositoryid");
				string text5 = ((claim5 != null) ? claim5.Value : null);
				Claim claim6 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.profileId");
				string text6 = ((claim6 != null) ? claim6.Value : null);
				AccessTokenViewModel accessTokenViewModel = new AccessTokenViewModel();
				accessTokenViewModel.AssignableElementId = text;
				accessTokenViewModel.Id = id;
				accessTokenViewModel.TokenName = accessToken.TokenName;
				accessTokenViewModel.Password = accessToken.Password;
				accessTokenViewModel.Description = accessToken.Description;
				accessTokenViewModel.Login = text2;
				accessTokenViewModel.UserName = text3 ?? text2;
				InputAccessTokenViewModel inputAccessTokenViewModel = accessTokenViewModel;
				Claim claim7 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.userId");
				inputAccessTokenViewModel.UserId = ((claim7 != null) ? claim7.Value : null);
				AccessTokenViewModel accessTokenViewModel2 = accessTokenViewModel;
				IEnumerable<HopexEnvironmentInfo> enumerable = environments;
				IEnumerable<SelectListItem> enumerable2;
				if (enumerable == null)
				{
					enumerable2 = null;
				}
				else
				{
					enumerable2 = enumerable.Select((HopexEnvironmentInfo e) => new SelectListItem(e.Name, e.Id));
				}
				accessTokenViewModel2.Environments = enumerable2;
				accessTokenViewModel.EnvironmentId = text4;
				accessTokenViewModel.RepositoryId = text5;
				accessTokenViewModel.ProfileId = text6;
				InputAccessTokenViewModel inputAccessTokenViewModel2 = accessTokenViewModel;
				Claim claim8 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.guiLanguageId");
				inputAccessTokenViewModel2.GuiLanguageId = ((claim8 != null) ? claim8.Value : null);
				InputAccessTokenViewModel inputAccessTokenViewModel3 = accessTokenViewModel;
				Claim claim9 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.dataLanguageId");
				inputAccessTokenViewModel3.DataLanguageId = ((claim9 != null) ? claim9.Value : null);
				InputAccessTokenViewModel inputAccessTokenViewModel4 = accessTokenViewModel;
				Claim claim10 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.sessionMode");
				inputAccessTokenViewModel4.SessionMode = ((claim10 != null) ? claim10.Value : null);
				InputAccessTokenViewModel inputAccessTokenViewModel5 = accessTokenViewModel;
				Claim claim11 = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "has.connectionMode");
				inputAccessTokenViewModel5.ConnectionMode = ((claim11 != null) ? claim11.Value : null);
				AccessTokenViewModel accessTokenViewModel3 = accessTokenViewModel;
				accessTokenViewModel3.Roles = await this.BuildRolesViewModel(accessToken);
				accessTokenViewModel.Settings = this._settings;
				AccessTokenViewModel accessTokenViewModel4 = accessTokenViewModel;
				accessTokenViewModel3 = null;
				accessTokenViewModel = null;
				accessTokenViewModel4.CanOpenSession = ((accessTokenViewModel4.Login != null) ? "Y" : "N");
				actionResult = this.View(accessTokenViewModel4);
			}
			return actionResult;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00019BA0 File Offset: 0x00017DA0
		[HttpPost]
		public async Task<IActionResult> Edit(AccessTokenViewModel accessToken)
		{
			int num;
			if (!int.TryParse(base.Request.HttpContext.GetRouteData().Values["id"].ToString(), out num))
			{
				throw new ArgumentException("Invalid id");
			}
			AccessToken accessToken2 = await this._accessTokenService.GetTokenByIdAsync(num);
			AccessToken accessToken3 = accessToken2;
			return await this.ProcessToken(accessToken, "Edit", accessToken3);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00019BEC File Offset: 0x00017DEC
		public async Task<IActionResult> Delete(int id)
		{
			await this._accessTokenService.DeleteToken(id);
			return this.Redirect("/uas/admin/accesstoken");
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00019C38 File Offset: 0x00017E38
		public async Task<IActionResult> CheckName(string tokenName)
		{
			AccessToken accessToken = await this._accessTokenService.GetTokenAsync(tokenName);
			AccessToken accessToken2 = accessToken;
			IActionResult actionResult;
			if (accessToken2 != null)
			{
				actionResult = this.BadRequest();
			}
			else
			{
				actionResult = this.Ok();
			}
			return actionResult;
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00019C84 File Offset: 0x00017E84
		public async Task<IActionResult> ProcessToken(AccessTokenViewModel accessTokenViewModel, string viewName, AccessToken accessToken = null)
		{
			if (base.ModelState.IsValid)
			{
				try
				{
					bool keepPassword = accessToken != null && accessToken.Password == accessTokenViewModel.Password;
					string text;
					if (keepPassword)
					{
						text = null;
					}
					else
					{
						AccessToken accessToken2 = accessToken;
						text = ((accessToken2 != null) ? accessToken2.Password : null);
					}
					string oldPassword = text;
					if (!keepPassword)
					{
						AccessToken accessToken3 = await this._accessTokenService.GetTokenAsync(base.HttpContext.User.Identity.GetSubjectId());
						AccessToken accessToken4 = accessToken3;
						if (!this._cryptoService.VerifyPassword(accessToken4.Password, accessTokenViewModel.CurrentAdminPassword))
						{
							base.ModelState.AddModelError("CurrentAdminPassword", "The password is not correct");
							throw new Exception("");
						}
						HopexUserManagement hopexUserManagement = this._hopexUserManagement;
						string tokenName = accessTokenViewModel.TokenName;
						string password = accessTokenViewModel.Password;
						string text2 = oldPassword;
						AccessToken accessToken5 = accessToken;
						if (!(await hopexUserManagement.ValidatePassword(tokenName, password, text2, (accessToken5 != null) ? new int?(accessToken5.Id) : null)).Item1)
						{
							base.ModelState.AddModelError("Password", "The password did not pass validation");
							throw new Exception("");
						}
					}
					if (accessToken != null)
					{
						accessToken.TokenName = accessTokenViewModel.TokenName;
						accessToken.Description = accessTokenViewModel.Description;
						if (accessToken.TokenName != "admin")
						{
							AccessTokenController.SaveClaims(accessTokenViewModel, accessToken, !keepPassword);
						}
						accessToken.Password = accessTokenViewModel.Password;
						if (!keepPassword && AccessTokenController.PasswordShouldExpire(accessTokenViewModel) && (accessToken.PasswordExpirationDate == null || accessToken.PasswordExpirationDate < DateTime.UtcNow))
						{
							accessToken.PasswordExpirationDate = new DateTime?(DateTime.UtcNow.AddDays(2.0));
						}
                        if (!keepPassword && PasswordShouldExpire(accessTokenViewModel) &&
					(accessToken.PasswordExpirationDate == null || accessToken.PasswordExpirationDate < DateTime.UtcNow))
                        {
                            accessToken.PasswordExpirationDate = DateTime.UtcNow.AddDays(2.0);
                        }
                        await this._accessTokenService.UpdateToken(accessToken, oldPassword);
					}
					else
					{
						accessToken = new AccessToken
						{
							PasswordExpirationDate = (AccessTokenController.PasswordShouldExpire(accessTokenViewModel) ? new DateTime?(DateTime.UtcNow.AddDays(2.0)) : null),
							TokenName = accessTokenViewModel.TokenName,
							Password = accessTokenViewModel.Password,
							Description = accessTokenViewModel.Description,
							ProviderName = "Hopex",
							Kind = TokenKind.UserAccount,
							UserClaims = new List<AccessTokenClaim>()
						};
						AccessTokenController.SaveClaims(accessTokenViewModel, accessToken, true);
						AccessTokenViewModel accessTokenViewModel2 = accessTokenViewModel;
						accessTokenViewModel2.Id = await this._accessTokenService.SaveToken(accessToken);
						accessTokenViewModel2 = null;
					}
					return this.Redirect("/uas/admin/accesstoken");
				}
				catch (Exception ex)
				{
					base.ModelState.AddModelError("", ex.Message);
				}
			}
			IEnumerable<HopexEnvironmentInfo> environments = null;
			try
			{
				environments = await this._hopex.GetEnvironments();
			}
			catch
			{
			}
			AccessTokenViewModel accessTokenViewModel3 = new AccessTokenViewModel();
			accessTokenViewModel3.UserName = accessTokenViewModel.UserName;
			accessTokenViewModel3.AssignableElementId = accessTokenViewModel.AssignableElementId;
			accessTokenViewModel3.ConnectionMode = accessTokenViewModel.ConnectionMode;
			accessTokenViewModel3.SessionMode = accessTokenViewModel.SessionMode;
			accessTokenViewModel3.TokenName = accessTokenViewModel.TokenName;
			accessTokenViewModel3.Description = accessTokenViewModel.Description;
			accessTokenViewModel3.ProfileId = accessTokenViewModel.ProfileId;
			accessTokenViewModel3.RepositoryId = accessTokenViewModel.RepositoryId;
			accessTokenViewModel3.EnvironmentId = accessTokenViewModel.EnvironmentId;
			IEnumerable<HopexEnvironmentInfo> enumerable = environments;
			IEnumerable<SelectListItem> enumerable2;
			if (enumerable == null)
			{
				enumerable2 = null;
			}
			else
			{
				enumerable2 = enumerable.Select((HopexEnvironmentInfo e) => new SelectListItem(e.Name, e.Id));
			}
			accessTokenViewModel3.Environments = enumerable2;
			accessTokenViewModel3.Roles = accessTokenViewModel.Roles;
			accessTokenViewModel3.Settings = this._settings;
			AccessTokenViewModel accessTokenViewModel4 = accessTokenViewModel3;
			return this.View(viewName, accessTokenViewModel4);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00019CE0 File Offset: 0x00017EE0
		private async Task<RolesViewModel> BuildRolesViewModel(AccessToken accessToken)
		{
			RolesViewModel vm = new RolesViewModel();
			bool flag;
			if (accessToken == null)
			{
				flag = null != null;
			}
			else
			{
				flag = accessToken.Claims.FirstOrDefault((Claim c) => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" && c.Value == HASDefaultRoles.Admin) != null;
			}
			if (flag)
			{
				vm.IsAdministrator = "Y";
			}
			await RolesInjector.InjectModuleRoles((accessToken != null) ? accessToken.Claims : null, vm, this._clusterAdminClient);
			return vm;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00019D2C File Offset: 0x00017F2C
		private static void SaveClaims(AccessTokenViewModel vm, AccessToken token, bool MustChangePassword)
		{
			foreach (AccessTokenClaim accessTokenClaim in token.UserClaims.ToArray<AccessTokenClaim>())
			{
				token.UserClaims.Remove(accessTokenClaim);
			}
			AccessTokenController.SaveClaim(token, "Provider", token.ProviderName);
			if (MustChangePassword)
			{
				AccessTokenController.SaveClaim(token, "has.mustChangePassword", true.ToString());
			}
			if (vm.CanOpenSession == "Y")
			{
				if (!string.IsNullOrEmpty(vm.EnvironmentId))
				{
					AccessTokenController.SaveClaim(token, "has.environmentId", vm.EnvironmentId);
				}
				if (!string.IsNullOrEmpty(vm.DataLanguageId))
				{
					AccessTokenController.SaveClaim(token, "has.dataLanguageId", vm.DataLanguageId);
				}
				if (!string.IsNullOrEmpty(vm.GuiLanguageId))
				{
					AccessTokenController.SaveClaim(token, "has.guiLanguageId", vm.GuiLanguageId);
				}
				if (!string.IsNullOrEmpty(vm.ProfileId))
				{
					AccessTokenController.SaveClaim(token, "has.profileId", vm.ProfileId);
				}
				if (!string.IsNullOrEmpty(vm.RepositoryId))
				{
					AccessTokenController.SaveClaim(token, "has.repositoryid", vm.RepositoryId);
				}
				if (!string.IsNullOrEmpty(vm.AssignableElementId))
				{
					AccessTokenController.SaveClaim(token, "has.assignableElementId", vm.AssignableElementId);
				}
				if (!string.IsNullOrEmpty(vm.UserId))
				{
					AccessTokenController.SaveClaim(token, "has.userId", vm.UserId);
				}
				if (!string.IsNullOrEmpty(vm.Login))
				{
					AccessTokenController.SaveClaim(token, "has.login", vm.Login);
				}
				if (!string.IsNullOrEmpty(vm.UserName))
				{
					AccessTokenController.SaveClaim(token, "has.loginName", vm.UserName);
				}
				AccessTokenController.SaveClaim(token, "has.connectionMode", vm.ConnectionMode);
				AccessTokenController.SaveClaim(token, "has.sessionMode", vm.SessionMode);
			}
			if (vm.Roles.IsAdministrator == "Y")
			{
				AccessTokenController.SaveClaim(token, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", HASDefaultRoles.Admin);
				return;
			}
			foreach (RoleViewModel roleViewModel in vm.Roles.Items)
			{
				if (roleViewModel.IsSelected)
				{
					AccessTokenController.SaveClaim(token, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "module_" + roleViewModel.ModuleId);
					AccessTokenController.SaveClaim(token, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", roleViewModel.Name);
				}
			}
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00019F78 File Offset: 0x00018178
		private static void SaveClaim(AccessToken token, string claimType, string value)
		{
			if (token.UserClaims.FirstOrDefault((AccessTokenClaim x) => x.Type == claimType && x.Value == value) != null)
			{
				return;
			}
			token.UserClaims.Add(new AccessTokenClaim
			{
				Type = claimType,
				Value = value
			});
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00019FDC File Offset: 0x000181DC
		private async Task<IEnumerable<AccessTokenViewModel>> BuildAccessTokenViewModel()
		{
			List<AccessTokenViewModel> vms = new List<AccessTokenViewModel>();
			IEnumerable<AccessToken> enumerable = await this._accessTokenService.GetAllTokens(TokenKind.UserAccount);
			IEnumerable<AccessToken> enumerable2 = enumerable;
			foreach (AccessToken accessToken in enumerable2)
			{
				AccessTokenViewModel accessTokenViewModel = new AccessTokenViewModel();
				accessTokenViewModel.Id = accessToken.Id;
				accessTokenViewModel.TokenName = accessToken.TokenName;
				accessTokenViewModel.Description = accessToken.Description;
				accessTokenViewModel.Settings = this._settings;
				if (accessToken.ExpirationDate != null)
				{
					accessTokenViewModel.ExpirationDate = accessToken.ExpirationDate.Value.ToLongDateString();
					accessTokenViewModel.IsExpired = accessToken.ExpirationDate.Value <= DateTime.UtcNow;
				}
				if (accessToken.UserClaims.Any<AccessTokenClaim>())
				{
					AccessTokenClaim accessTokenClaim = accessToken.UserClaims.FirstOrDefault((AccessTokenClaim c) => c.Type == "has.profileId");
					accessTokenViewModel.ProfileId = ((accessTokenClaim != null) ? accessTokenClaim.Value : null);
					AccessTokenClaim accessTokenClaim2 = accessToken.UserClaims.FirstOrDefault((AccessTokenClaim c) => c.Type == "has.environmentId");
					accessTokenViewModel.EnvironmentId = ((accessTokenClaim2 != null) ? accessTokenClaim2.Value : null);
					AccessTokenClaim accessTokenClaim3 = accessToken.UserClaims.FirstOrDefault((AccessTokenClaim c) => c.Type == "has.userId");
					accessTokenViewModel.UserId = ((accessTokenClaim3 != null) ? accessTokenClaim3.Value : null);
				}
				if (!string.IsNullOrEmpty(accessToken.Password))
				{
					accessTokenViewModel.Password = accessToken.Password;
				}
				vms.Add(accessTokenViewModel);
			}
			return vms.ToArray();
		}

		internal static bool PasswordShouldExpire(AccessTokenViewModel accessTokenViewModel)
		{
			return accessTokenViewModel.CanOpenSession == "N" || accessTokenViewModel.Roles.IsAdministrator == "Y";
		}

		// Token: 0x040005B0 RID: 1456
		private readonly IAccessTokenService _accessTokenService;

		// Token: 0x040005B1 RID: 1457
		private readonly ICryptoService _cryptoService;

		// Token: 0x040005B2 RID: 1458
		private readonly IHopexSSPClient _hopex;

		// Token: 0x040005B3 RID: 1459
		private readonly IClusterAdminClient _clusterAdminClient;

		// Token: 0x040005B4 RID: 1460
		private readonly HopexUserManagement _hopexUserManagement;

		// Token: 0x040005B5 RID: 1461
		private readonly UasSettings _settings;
	}
}
