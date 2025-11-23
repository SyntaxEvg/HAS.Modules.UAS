using System;
using System.Threading.Tasks;
using IdentityServer4.Models;
using IdentityServer4.Stores;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x02000086 RID: 134
	public static class Extensions
	{
		// Token: 0x06000597 RID: 1431 RVA: 0x0001268C File Offset: 0x0001088C
		public static async Task<bool> IsPkceClientAsync(this IClientStore store, string client_id)
		{
			bool flag;
			if (!string.IsNullOrWhiteSpace(client_id))
			{
				Client client = await IClientStoreExtensions.FindEnabledClientByIdAsync(store, client_id);
				Client client2 = client;
				flag = client2 != null && client2.RequirePkce;
			}
			else
			{
				flag = false;
			}
			return flag;
		}
	}
}
