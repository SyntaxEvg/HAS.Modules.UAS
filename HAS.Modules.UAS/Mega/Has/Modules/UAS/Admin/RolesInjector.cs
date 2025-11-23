using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Mega.Extensions.Packages;
using Mega.Has.Commons;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;

namespace Mega.Has.Modules.UAS.Admin
{
	// Token: 0x020000AD RID: 173
	public static class RolesInjector
	{
		// Token: 0x060007AD RID: 1965 RVA: 0x00017F64 File Offset: 0x00016164
		public static async Task InjectModuleRoles(IEnumerable<Claim> claims, RolesViewModel vm, IClusterAdminClient clusterAdminClient)
		{
			IEnumerable<ModuleInformation> enumerable = await clusterAdminClient.GetNodeModulesAsync();
			IEnumerable<ModuleInformation> enumerable2 = enumerable;
			foreach (ModuleInformation moduleInformation in enumerable2)
			{
				ModuleManifest description = moduleInformation.Description;
				if (((description != null) ? description.Roles : null) != null)
				{
					ModuleRoleInfo[] roles = moduleInformation.Description.Roles;
					for (int i = 0; i < roles.Length; i++)
					{
						ModuleRoleInfo roleInfo = roles[i];
						bool flag = false;
						if (((claims != null) ? claims.FirstOrDefault((Claim c) => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" && c.Value == roleInfo.Name) : null) != null)
						{
							flag = true;
						}
						vm.Items.Add(new RoleViewModel
						{
							Name = roleInfo.Name,
							Title = roleInfo.Title,
							IsSelected = flag,
							ModuleId = moduleInformation.Description.Id
						});
					}
				}
			}
		}
	}
}
