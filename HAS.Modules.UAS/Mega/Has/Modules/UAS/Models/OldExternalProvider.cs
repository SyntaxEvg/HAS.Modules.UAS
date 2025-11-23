using System;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x02000088 RID: 136
	internal class OldExternalProvider : ExternalProvider
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001279A File Offset: 0x0001099A
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x000127A2 File Offset: 0x000109A2
		public string ClaimForRoles { get; set; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x000127AB File Offset: 0x000109AB
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x000127B3 File Offset: 0x000109B3
		public string WindowsSourceIdentifier { get; set; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x000127BC File Offset: 0x000109BC
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x000127C4 File Offset: 0x000109C4
		public string WindowsRole { get; set; }
	}
}
