using System;
using System.Threading.Tasks;
using IdentityServer4.Services;

namespace Mega.Has.Modules.UAS.Services
{
	// Token: 0x02000068 RID: 104
	public class CorsPolicyService : ICorsPolicyService
	{
		// Token: 0x060004A3 RID: 1187 RVA: 0x00010A7B File Offset: 0x0000EC7B
		public Task<bool> IsOriginAllowedAsync(string origin)
		{
			return Task.FromResult<bool>(true);
		}
	}
}
