using System;

namespace Mega.Has.Modules.UAS.Providers
{
	// Token: 0x02000070 RID: 112
	public interface IIdentityProvider<T> where T : IProviderConfig
	{
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060004BD RID: 1213
		// (set) Token: 0x060004BE RID: 1214
		bool Enabled { get; set; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060004BF RID: 1215
		// (set) Token: 0x060004C0 RID: 1216
		string DisplayName { get; set; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060004C1 RID: 1217
		string AuthenticationScheme { get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060004C2 RID: 1218
		// (set) Token: 0x060004C3 RID: 1219
		T Configuration { get; set; }
	}
}
