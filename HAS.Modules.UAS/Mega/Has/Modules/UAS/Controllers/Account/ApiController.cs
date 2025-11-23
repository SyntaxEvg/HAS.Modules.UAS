using System;
using System.Threading.Tasks;
using HAS.Modules.UAS.Helpers;
using HAS.Modules.UAS.Services;
using HAS.Server.SiteModule.Attributes;
using IdentityServer4.EntityFramework.Entities;
using IdentityServer4.Models;
using Mega.Has.Commons;
using Mega.Has.Commons.Messaging;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Mega.Has.Modules.UAS.Services;
using Mega.Has.Modules.UAS.ViewModels;
using Mega.Has.WebSite;
using Mega.Has.WebSite.LoginWorkflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Mega.Has.Modules.UAS.Controllers.Account
{
	// Token: 0x0200009E RID: 158
	[ApiSecurityHeaders]
	public class ApiController : ControllerBase
	{
		// Token: 0x0600069C RID: 1692 RVA: 0x00017263 File Offset: 0x00015463
		public ApiController(ILogger<ApiController> logger, IHopexSSPClient hopexGlobalService, IClientService clientService, IModuleConfiguration moduleConfiguration, IEventManager eventManager, IAuthorizationService authorizationService)
		{
			this._logger = logger;
			this._hopexGlobalService = hopexGlobalService;
			this._moduleConfiguration = moduleConfiguration;
			this._eventManager = eventManager;
			this._authorizationService = authorizationService;
			this._clientService = clientService;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00017298 File Offset: 0x00015498
		[HttpPost]
		public async Task<ActionResult<GetPersonGroupsResult>> GetPersonGroups([FromBody] MappingInputViewModel args)
		{
			await this.ThrowIfUserNotAuthorizedForAction(args);
			ActionResult<GetPersonGroupsResult> actionResult;
			try
			{
				actionResult = this.Ok(await this._hopexGlobalService.GetPersonGroups(new GetPersonGroupsArgs
				{
					ClaimForRoles = args.ClaimForRoles,
					EnvironmentId = args.EnvironmentId,
					Db = args.RepositoryId,
					Profile = args.ProfileId,
					Provider = args.Provider,
					UserName = args.UserName
				}, base.User.Claims));
			}
			catch (Exception ex)
			{
				actionResult = this.BadRequest(ex.Message);
			}
			return actionResult;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000172E4 File Offset: 0x000154E4
		private async Task ThrowIfUserNotAuthorizedForAction(MappingInputViewModel args)
		{
			AuthorizationResult authorizationResult = await AuthorizationServiceExtensions.AuthorizeAsync(this._authorizationService, base.User, "Administrator");
			AuthorizationResult authorizationResult2 = authorizationResult;
			bool flag = !authorizationResult2.Succeeded;
			if (flag)
			{
				flag = !(await MappingHelper.TryValidateUserData(this._hopexGlobalService, args, base.User.Claims));
			}
			if (flag)
			{
				throw new HttpException(403);
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00017330 File Offset: 0x00015530
		[HttpPost]
		public async Task<GetProfilesResult> GetProfiles([FromBody] MappingInputViewModel args)
		{
			await this.ThrowIfUserNotAuthorizedForAction(args);
			return await this._hopexGlobalService.GetProfiles(new GetProfilesArgs
			{
				AssignableElementId = args.AssignableElementId,
				EnvironmentId = args.EnvironmentId,
				Login = args.Login,
				Person = args.Person,
				RepositoryId = args.RepositoryId,
				UserName = args.UserName
			});
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0001737C File Offset: 0x0001557C
		[HttpPost]
		public async Task<GetRolesResult> GetRoles([FromBody] MappingInputViewModel args)
		{
			await this.ThrowIfUserNotAuthorizedForAction(args);
			return await this._hopexGlobalService.GetRoles(new GetRolesArgs
			{
				AssignableElementId = args.AssignableElementId,
				EnvironmentId = args.EnvironmentId,
				Login = args.Login,
				UserName = args.UserName,
				Person = args.Person
			}, NetworkHelper.CreateFingerprint(base.HttpContext));
		}

        // Token: 0x060006A1 RID: 1697 RVA: 0x000173C8 File Offset: 0x000155C8
        [HttpPost]
        [Authorize(AuthenticationSchemes = "InternalApiKeyScheme", Policy = "Internal")]
        public async Task<ActionResult> RegisterClient([FromBody] ClientInputViewModel client)
        {
            ActionResult actionResult;
            if (string.IsNullOrEmpty(client.ClientId))
            {
                actionResult = new BadRequestResult();
            }
            else
            {
                if (string.Compare(client.ClientId, this._moduleConfiguration.Manifest.Id, StringComparison.OrdinalIgnoreCase) != 0)
                {
                    using (AsyncLock asyncLock = await ApiController._asyncLock.LockAsync())
                    {
                        try
                        {
                            IdentityServer4.EntityFramework.Entities.Client client2 = await this._clientService.GetClientByClientId(client.ClientId);
                            IdentityServer4.Models.Client client3 = new IdentityServer4.Models.Client();
                            client3.Enabled = true;
                            await this._clientService.SaveClient(client, client3);
                            await this._eventManager.NotifyCientOriginsAsync(this._clientService);
                            LoggerExtensions.LogInformation(this._logger, "Client " + client.ClientId + " registered by UAS with path " + client.ClientUri, Array.Empty<object>());
                        }
                        catch (Exception ex)
                        {
                            LoggerExtensions.LogError(this._logger, (ex.InnerException ?? ex).Message, new object[] { "Registering client error for " + client.ClientId });
                            return this.BadRequest((ex.InnerException ?? ex).Message);
                        }
                    }
                }
                actionResult = this.Ok();
            }
            return actionResult;
        }

        // Token: 0x040004DC RID: 1244
        private static readonly AsyncLock _asyncLock = new AsyncLock();

		// Token: 0x040004DD RID: 1245
		private readonly IClientService _clientService;

		// Token: 0x040004DE RID: 1246
		private readonly IEventManager _eventManager;

		// Token: 0x040004DF RID: 1247
		private readonly IHopexSSPClient _hopexGlobalService;

		// Token: 0x040004E0 RID: 1248
		private readonly ILogger<ApiController> _logger;

		// Token: 0x040004E1 RID: 1249
		private readonly IModuleConfiguration _moduleConfiguration;

		// Token: 0x040004E2 RID: 1250
		private readonly IAuthorizationService _authorizationService;
	}
}
