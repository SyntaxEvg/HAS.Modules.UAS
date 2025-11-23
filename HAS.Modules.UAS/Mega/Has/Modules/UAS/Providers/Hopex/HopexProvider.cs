using System;
using Microsoft.AspNetCore.Authentication;

namespace Mega.Has.Modules.UAS.Providers.Hopex
{
	// Token: 0x02000080 RID: 128
	public class HopexProvider : IIdentityProvider<HopexConfig>, IExternalProvider
	{
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0001240E File Offset: 0x0001060E
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x00012416 File Offset: 0x00010616
		public bool Enabled { get; set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0001241F File Offset: 0x0001061F
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x00012427 File Offset: 0x00010627
		public string DisplayName { get; set; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x00012430 File Offset: 0x00010630
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x00012438 File Offset: 0x00010638
		public string AuthenticationScheme { get; set; } = "Hopex";

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00012441 File Offset: 0x00010641
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x00012449 File Offset: 0x00010649
		public HopexConfig Configuration { get; set; } = new HopexConfig();

		// Token: 0x06000571 RID: 1393 RVA: 0x00012452 File Offset: 0x00010652
		public void Configure(AuthenticationBuilder builder)
		{
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00012454 File Offset: 0x00010654
		public bool IsValid()
		{
			return true;
		}

		// Token: 0x04000444 RID: 1092
		public const string Name = "Hopex";
	}
}
