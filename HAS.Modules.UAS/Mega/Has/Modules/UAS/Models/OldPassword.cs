using System;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x02000089 RID: 137
	public class OldPassword
	{
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000127D5 File Offset: 0x000109D5
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x000127DD File Offset: 0x000109DD
		public int Id { get; set; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x000127E6 File Offset: 0x000109E6
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x000127EE File Offset: 0x000109EE
		public int AccessTokenId { get; set; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x000127F7 File Offset: 0x000109F7
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x000127FF File Offset: 0x000109FF
		public string Password { get; set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00012808 File Offset: 0x00010A08
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x00012810 File Offset: 0x00010A10
		public DateTime CreationDate { get; set; }
	}
}
