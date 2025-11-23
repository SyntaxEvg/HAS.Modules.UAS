using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HAS.Server.Hopex.Module.Adapter.SSP.Models;
using Mega.Has.Commons;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Admin;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Services;
using Mega.Has.WebSite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
	// Token: 0x020000D3 RID: 211
	[Area("Admin")]
	[Authorize(Policy = "Administrator")]
	public class ApiKeyController : BaseController
	{
		// Token: 0x06000874 RID: 2164 RVA: 0x0001A1A7 File Offset: 0x000183A7
		public ApiKeyController(IAccessTokenService accessTokenService, ICryptoService cryptoService, IHopexSSPClient hopex, IClusterAdminClient clusterAdminClient)
		{
			this._accessTokenService = accessTokenService;
			this._cryptoService = cryptoService;
			this._hopex = hopex;
			this._clusterAdminClient = clusterAdminClient;
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0001A1CC File Offset: 0x000183CC
		public async Task<IActionResult> Index()
		{
			IEnumerable<ApiKeyViewModel> enumerable = await this.BuildAccessTokensViewModel();
			IEnumerable<ApiKeyViewModel> enumerable2 = enumerable;
			return this.View(enumerable2);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0001A210 File Offset: 0x00018410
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
			IActionResult actionResult;
			try
			{
				ApiKeyViewModel apiKeyViewModel = new ApiKeyViewModel();
				ApiKeyViewModel apiKeyViewModel2 = apiKeyViewModel;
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
				apiKeyViewModel2.Environments = enumerable3;
				apiKeyViewModel.SessionMode = "MS";
				apiKeyViewModel.ConnectionMode = "RW";
				ApiKeyViewModel apiKeyViewModel3 = apiKeyViewModel;
				apiKeyViewModel3.Roles = await this.BuildRolesViewModel(null);
				ApiKeyViewModel apiKeyViewModel4 = apiKeyViewModel;
				apiKeyViewModel3 = null;
				apiKeyViewModel = null;
				actionResult = this.View(apiKeyViewModel4);
			}
			catch (Exception ex)
			{
				HttpException ex2 = ex as HttpException;
				actionResult = new StatusCodeResult((ex2 != null) ? ex2.StatusCode : 500);
			}
			return actionResult;
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0001A254 File Offset: 0x00018454
		[HttpPost]
		public async Task<IActionResult> Create(ApiKeyViewModel accessToken)
		{
			if (base.ModelState.IsValid)
			{
				AccessToken accessToken2 = await this._accessTokenService.GetTokenAsync(accessToken.TokenName);
				AccessToken accessToken3 = accessToken2;
				if (accessToken3 != null)
				{
					base.ModelState.AddModelError("TokenName", "Name already exists");
				}
				else
				{
					try
					{
						AccessToken accessToken4 = new AccessToken();
						accessToken4.Description = accessToken.Description;
						accessToken4.ProviderName = "Hopex";
						accessToken4.TokenName = accessToken.TokenName;
						accessToken4.UserClaims = new List<AccessTokenClaim>();
						if (accessToken.ExpirationDate != null)
						{
							accessToken4.ExpirationDate = new DateTime?(DateTime.ParseExact(accessToken.ExpirationDate, "yyyy/MM/dd", CultureInfo.InvariantCulture).ToUniversalTime());
						}
						ApiKeyController.SaveClaims(accessToken, accessToken4);
						accessToken4.Password = Guid.NewGuid().ToString("N");
						accessToken4.Kind = TokenKind.ApiKey;
						accessToken.Password = this._cryptoService.Encrypt(accessToken.TokenName + ":" + accessToken4.Password);
						ApiKeyViewModel apiKeyViewModel = accessToken;
						apiKeyViewModel.Id = await this._accessTokenService.SaveToken(accessToken4);
						apiKeyViewModel = null;
					}
					catch (Exception ex)
					{
						base.ModelState.AddModelError("", ex.Message);
					}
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
			ApiKeyViewModel apiKeyViewModel2 = new ApiKeyViewModel();
			apiKeyViewModel2.UserName = accessToken.UserName;
			apiKeyViewModel2.AssignableElementId = accessToken.AssignableElementId;
			apiKeyViewModel2.ConnectionMode = accessToken.ConnectionMode;
			apiKeyViewModel2.SessionMode = accessToken.SessionMode;
			apiKeyViewModel2.TokenName = accessToken.TokenName;
			apiKeyViewModel2.Password = accessToken.Password;
			apiKeyViewModel2.Description = accessToken.Description;
			apiKeyViewModel2.ExpirationDate = accessToken.ExpirationDate;
			apiKeyViewModel2.ProfileId = accessToken.ProfileId;
			apiKeyViewModel2.RepositoryId = accessToken.RepositoryId;
			apiKeyViewModel2.EnvironmentId = accessToken.EnvironmentId;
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
			apiKeyViewModel2.Environments = enumerable2;
			ApiKeyViewModel apiKeyViewModel3 = apiKeyViewModel2;
			return this.View(apiKeyViewModel3);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0001A2A0 File Offset: 0x000184A0
		private async Task<IEnumerable<ApiKeyViewModel>> BuildAccessTokensViewModel()
		{
			List<ApiKeyViewModel> vms = new List<ApiKeyViewModel>();
			IEnumerable<AccessToken> enumerable = await this._accessTokenService.GetAllTokens(TokenKind.ApiKey);
			IEnumerable<AccessToken> enumerable2 = enumerable;
			foreach (AccessToken accessToken in enumerable2)
			{
				ApiKeyViewModel apiKeyViewModel = new ApiKeyViewModel();
				apiKeyViewModel.Id = accessToken.Id;
				apiKeyViewModel.TokenName = accessToken.TokenName;
				apiKeyViewModel.Description = accessToken.Description;
				if (accessToken.ExpirationDate != null)
				{
					apiKeyViewModel.ExpirationDate = accessToken.ExpirationDate.Value.ToLongDateString();
					apiKeyViewModel.IsExpired = accessToken.ExpirationDate.Value <= DateTime.UtcNow;
				}
				if (accessToken.UserClaims.Any<AccessTokenClaim>())
				{
					AccessTokenClaim accessTokenClaim = accessToken.UserClaims.FirstOrDefault((AccessTokenClaim c) => c.Type == "has.profileId");
					apiKeyViewModel.ProfileId = ((accessTokenClaim != null) ? accessTokenClaim.Value : null);
					AccessTokenClaim accessTokenClaim2 = accessToken.UserClaims.FirstOrDefault((AccessTokenClaim c) => c.Type == "has.environmentId");
					apiKeyViewModel.EnvironmentId = ((accessTokenClaim2 != null) ? accessTokenClaim2.Value : null);
					AccessTokenClaim accessTokenClaim3 = accessToken.UserClaims.FirstOrDefault((AccessTokenClaim c) => c.Type == "has.userId");
					apiKeyViewModel.UserId = ((accessTokenClaim3 != null) ? accessTokenClaim3.Value : null);
				}
				vms.Add(apiKeyViewModel);
			}
			return vms.ToArray();
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0001A2E4 File Offset: 0x000184E4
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

		// Token: 0x0600087A RID: 2170 RVA: 0x0001A330 File Offset: 0x00018530
		public async Task<IActionResult> Delete(int id)
		{
			await this._accessTokenService.DeleteToken(id);
			return this.Redirect("/uas/admin/apikey");
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0001A37C File Offset: 0x0001857C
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

		// Token: 0x0600087C RID: 2172 RVA: 0x0001A3C8 File Offset: 0x000185C8
		private static void SaveClaims(ApiKeyViewModel vm, AccessToken token)
		{
			foreach (AccessTokenClaim accessTokenClaim in token.UserClaims.ToArray<AccessTokenClaim>())
			{
				token.UserClaims.Remove(accessTokenClaim);
			}
			ApiKeyController.SaveClaim(token, "Provider", token.ProviderName);
			if (vm.CanOpenSession == "Y")
			{
				if (!string.IsNullOrEmpty(vm.EnvironmentId))
				{
					ApiKeyController.SaveClaim(token, "has.environmentId", vm.EnvironmentId);
				}
				if (!string.IsNullOrEmpty(vm.DataLanguageId))
				{
					ApiKeyController.SaveClaim(token, "has.dataLanguageId", vm.DataLanguageId);
				}
				if (!string.IsNullOrEmpty(vm.GuiLanguageId))
				{
					ApiKeyController.SaveClaim(token, "has.guiLanguageId", vm.GuiLanguageId);
				}
				if (!string.IsNullOrEmpty(vm.ProfileId))
				{
					ApiKeyController.SaveClaim(token, "has.profileId", vm.ProfileId);
				}
				if (!string.IsNullOrEmpty(vm.RepositoryId))
				{
					ApiKeyController.SaveClaim(token, "has.repositoryid", vm.RepositoryId);
				}
				if (!string.IsNullOrEmpty(vm.AssignableElementId))
				{
					ApiKeyController.SaveClaim(token, "has.assignableElementId", vm.AssignableElementId);
				}
				if (!string.IsNullOrEmpty(vm.UserId))
				{
					ApiKeyController.SaveClaim(token, "has.userId", vm.UserId);
				}
				if (!string.IsNullOrEmpty(vm.Login))
				{
					ApiKeyController.SaveClaim(token, "has.login", vm.Login);
				}
				if (!string.IsNullOrEmpty(vm.UserName))
				{
					ApiKeyController.SaveClaim(token, "has.loginName", vm.UserName);
				}
				ApiKeyController.SaveClaim(token, "has.connectionMode", vm.ConnectionMode);
				ApiKeyController.SaveClaim(token, "has.sessionMode", vm.SessionMode);
			}
			if (vm.Roles.IsAdministrator == "Y")
			{
				ApiKeyController.SaveClaim(token, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", HASDefaultRoles.Admin);
				return;
			}
			foreach (RoleViewModel roleViewModel in vm.Roles.Items)
			{
				if (roleViewModel.IsSelected)
				{
					ApiKeyController.SaveClaim(token, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "module_" + roleViewModel.ModuleId);
					ApiKeyController.SaveClaim(token, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", roleViewModel.Name);
				}
			}
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0001A5FC File Offset: 0x000187FC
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

		// Token: 0x040005BA RID: 1466
		private readonly IAccessTokenService _accessTokenService;

		// Token: 0x040005BB RID: 1467
		private readonly ICryptoService _cryptoService;

		// Token: 0x040005BC RID: 1468
		private readonly IHopexSSPClient _hopex;

		// Token: 0x040005BD RID: 1469
		private readonly IClusterAdminClient _clusterAdminClient;
	}
}
