using System;
using System.Threading.Tasks;
using Mega.Has.Modules.UAS.Admin.Models;

namespace Mega.Has.Modules.UAS.Services
{
	// Token: 0x0200006D RID: 109
	public interface ILoginResolver
	{
		// Token: 0x060004B5 RID: 1205
		Task<CompleteUserInfo> ResolveAsync(UserInfo userInfo);
	}
}
