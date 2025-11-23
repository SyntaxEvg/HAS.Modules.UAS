using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mega.Has.Modules.UAS.Admin.Models;
using Mega.Has.WebSite;
using Mega.Has.WebSite.LoginWorkflow;
using Mega.Has.WebSite.LoginWorkflow.Models;

namespace Mega.Has.Modules.UAS.Services
{
	// Token: 0x0200006E RID: 110
	internal class LoginResolver : ILoginResolver
	{
		// Token: 0x060004B6 RID: 1206 RVA: 0x00010B04 File Offset: 0x0000ED04
		public LoginResolver(IHopexSSPClient sspClient)
		{
			this._sspClient = sspClient;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00010B14 File Offset: 0x0000ED14
		public async Task<CompleteUserInfo> ResolveAsync(UserInfo userInfo)
		{
			CompleteUserInfo completeUserInfo;
			try
			{
				GetPersonGroupsResult getPersonGroupsResult = await this._sspClient.GetPersonGroups(new GetPersonGroupsArgs
				{
					EnvironmentId = userInfo.EnvironmentId,
					UserName = userInfo.Login
				}, null);
				GetPersonGroupsResult getPersonGroupsResult2 = getPersonGroupsResult;
				CompleteUserInfo completeInfo = new CompleteUserInfo(userInfo);
				if (getPersonGroupsResult2 == null || (getPersonGroupsResult2.AssignableElementId == null && (getPersonGroupsResult2.PersonGroups == null || getPersonGroupsResult2.PersonGroups.Count<PersonGroup>() == 0)))
				{
					completeUserInfo = completeInfo;
				}
				else
				{
					if (getPersonGroupsResult2.PersonGroups != null && getPersonGroupsResult2.PersonGroups.Count<PersonGroup>() > 0)
					{
						throw new Exception("Multiple person groups found");
					}
					completeInfo.Person = getPersonGroupsResult2.Person;
					completeInfo.Login = getPersonGroupsResult2.Login;
					completeInfo.AssignableElementId = getPersonGroupsResult2.AssignableElementId;
					GetProfilesArgs args = new GetProfilesArgs
					{
						AssignableElementId = completeInfo.AssignableElementId,
						Login = completeInfo.Login,
						EnvironmentId = completeInfo.EnvironmentId,
						UserName = completeInfo.Name,
						Person = getPersonGroupsResult2.Person
					};
					GetRolesResult getRolesResult = await this._sspClient.GetRoles(args, null);
					IEnumerable<GetRolesRepository> repositories = getRolesResult.Repositories;
					if (repositories != null && repositories.Count<GetRolesRepository>() > 0)
					{
						string marker = userInfo.RepositoryId + "$";
						GetRolesRepository getRolesRepository = getRolesResult.Repositories.FirstOrDefault((GetRolesRepository r) => r.Id.StartsWith(marker));
						if (getRolesRepository == null)
						{
							throw new Exception("Invalid RepositoryId");
						}
						this.SetRepositoryInfo(completeInfo, getRolesRepository.Id);
					}
					else if (getRolesResult.RepositoryId != null)
					{
						this.SetRepositoryInfo(completeInfo, getRolesResult.RepositoryId);
					}
					if (completeInfo.RepositoryId != userInfo.RepositoryId)
					{
						throw new Exception("Invalid RepositoryId");
					}
					args.RepositoryId = userInfo.RepositoryId;
					GetProfilesResult getProfilesResult = await this._sspClient.GetProfiles(args);
					IEnumerable<GetProfileResult> profiles = getProfilesResult.Profiles;
					if (profiles != null && profiles.Count<GetProfileResult>() > 0)
					{
						GetProfileResult getProfileResult = getProfilesResult.Profiles.FirstOrDefault((GetProfileResult r) => r.Id == userInfo.ProfileId);
						if (getProfileResult == null)
						{
							throw new Exception("Invalid ProfileId");
						}
						completeInfo.ProfileId = getProfileResult.Id;
					}
					else if (getProfilesResult.ProfileId != null)
					{
						completeInfo.ProfileId = getProfilesResult.ProfileId;
					}
					if (completeInfo.ProfileId != userInfo.ProfileId)
					{
						throw new Exception("Invalid ProfileId");
					}
					completeUserInfo = completeInfo;
				}
			}
			catch
			{
				throw new Exception("SSP requests failed");
			}
			return completeUserInfo;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00010B60 File Offset: 0x0000ED60
		private void SetRepositoryInfo(CompleteUserInfo userInfo, string id)
		{
			string[] array = id.Split('$', StringSplitOptions.None);
			userInfo.RepositoryId = array[0];
			userInfo.DataLanguageId = array[1];
			userInfo.GuiLanguageId = array[2];
		}

		// Token: 0x040003F6 RID: 1014
		private readonly IHopexSSPClient _sspClient;
	}
}
