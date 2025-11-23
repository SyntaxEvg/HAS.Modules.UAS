using System;

namespace Mega.Has.Modules.UAS.Providers.Hopex
{
	// Token: 0x0200007F RID: 127
	public class HopexConfig : IProviderConfig
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x000123D9 File Offset: 0x000105D9
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x000123E1 File Offset: 0x000105E1
		public string ClaimForRoles { get; set; } = "role";

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x000123EA File Offset: 0x000105EA
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x000123F2 File Offset: 0x000105F2
		public bool Hidden { get; set; }
	}
}
