using System;
using System.Threading.Tasks;
using HAS.Modules.UAS.Services.Factories;
using HAS.Modules.UAS.ViewModels;
using HAS.Server.SiteModule.Attributes;
using Mega.Has.Commons;
using Mega.Has.WebSite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace Mega.Has.Modules.UAS.Controllers
{
	// Token: 0x0200009D RID: 157
	[DefaultSecurityHeaders]
	public class PasswordController : Controller
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x000171B7 File Offset: 0x000153B7
		public PasswordController(IHopexSSPClient ssp, IStringLocalizer<PasswordController> stringLocalizer, IViewModelFactory viewModelFactory)
		{
			this._ssp = ssp;
			this.S = stringLocalizer;
			this._viewModelFactory = viewModelFactory;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x000171D4 File Offset: 0x000153D4
		[HttpGet]
		[AllowAnonymous]
		public async Task<IActionResult> LostPassword()
		{
			LostPasswordViewModel lostPasswordViewModel = await this._viewModelFactory.BuildLostPasswordViewModel();
			LostPasswordViewModel lostPasswordViewModel2 = lostPasswordViewModel;
			return this.View(lostPasswordViewModel2);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00017218 File Offset: 0x00015418
		[HttpPost]
		[ValidateAntiForgeryToken]
		[AllowAnonymous]
		public async Task<IActionResult> LostPassword(InputLostPasswordViewModel model)
		{
			IActionResult actionResult;
			if (!base.ModelState.IsValid)
			{
				LostPasswordViewModel lostPasswordViewModel = await this._viewModelFactory.BuildLostPasswordViewModel();
				actionResult = this.View(lostPasswordViewModel);
			}
			else if (!string.IsNullOrEmpty(model.Answer))
			{
				UserQuestionResult userQuestionResult = await this._ssp.ExecuteMacro<UserQuestionResult>(model.EnvironmentId, "0A4F0BB14F904E13", new
				{
					cmd = "ExecPasswdRecovery",
					Login = model.UserName,
					SecAnswer = model.Answer
				});
				LostPasswordViewModel lostPasswordViewModel2 = await this._viewModelFactory.BuildLostPasswordViewModel();
				lostPasswordViewModel2.ConfirmationMessage = this.S["Your request has been taken into account. If datas are correct, you will receive an email. If any problem occurs, please contact your administrator."];
				actionResult = this.View(lostPasswordViewModel2);
			}
			else
			{
				UserQuestionResult response = await this._ssp.ExecuteMacro<UserQuestionResult>(model.EnvironmentId, "0A4F0BB14F904E13", new
				{
					cmd = "GetUserQuest",
					Login = model.UserName
				});
				if (response == null || !string.IsNullOrEmpty(response.Error))
				{
					LostPasswordViewModel lostPasswordViewModel2 = await this._viewModelFactory.BuildLostPasswordViewModel();
					LostPasswordViewModel lostPasswordViewModel3 = lostPasswordViewModel2;
					UserQuestionResult userQuestionResult2 = response;
					lostPasswordViewModel3.ErrorMessage = ((userQuestionResult2 != null) ? userQuestionResult2.Error : null) ?? this.S["No such login, or no security question defined for this login, or the configuration of your login does not allow you to reinitialize your password. Check the login you entered or contact your HOPEX Administrator"];
					actionResult = this.View(lostPasswordViewModel2);
				}
				else
				{
					LostPasswordViewModel lostPasswordViewModel2 = await this._viewModelFactory.BuildLostPasswordViewModel();
					lostPasswordViewModel2.EnvironmentId = model.EnvironmentId;
					lostPasswordViewModel2.UserName = model.UserName;
					lostPasswordViewModel2.Question = response.Question;
					lostPasswordViewModel2.Environments = new SelectListItem[]
					{
						new SelectListItem("", model.EnvironmentId)
					};
					actionResult = this.View(lostPasswordViewModel2);
				}
			}
			return actionResult;
		}

		// Token: 0x040004D9 RID: 1241
		private readonly IHopexSSPClient _ssp;

		// Token: 0x040004DA RID: 1242
		private readonly IStringLocalizer<PasswordController> S;

		// Token: 0x040004DB RID: 1243
		private readonly IViewModelFactory _viewModelFactory;
	}
}
