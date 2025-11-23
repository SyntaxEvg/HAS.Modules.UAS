using System;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x0200008A RID: 138
	public class ServerOption
	{
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00012821 File Offset: 0x00010A21
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x00012829 File Offset: 0x00010A29
		public string IssuerUri { get; set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00012832 File Offset: 0x00010A32
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x0001283A File Offset: 0x00010A3A
		public string PublicOrigin { get; set; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00012843 File Offset: 0x00010A43
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0001284B File Offset: 0x00010A4B
		public bool RaiseSuccessEvents { get; set; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00012854 File Offset: 0x00010A54
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0001285C File Offset: 0x00010A5C
		public bool RaiseFailureEvents { get; set; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00012865 File Offset: 0x00010A65
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x0001286D File Offset: 0x00010A6D
		public bool RaiseInformationEvents { get; set; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00012876 File Offset: 0x00010A76
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0001287E File Offset: 0x00010A7E
		public bool RaiseErrorEvents { get; set; }
	}
}
