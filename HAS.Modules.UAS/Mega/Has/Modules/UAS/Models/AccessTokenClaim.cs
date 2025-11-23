using System;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x02000083 RID: 131
	public class AccessTokenClaim
	{
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0001259E File Offset: 0x0001079E
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x000125A6 File Offset: 0x000107A6
		public int Id { get; set; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x000125AF File Offset: 0x000107AF
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x000125B7 File Offset: 0x000107B7
		public string Type { get; set; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x000125C0 File Offset: 0x000107C0
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x000125C8 File Offset: 0x000107C8
		public string Value { get; set; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x000125D1 File Offset: 0x000107D1
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x000125D9 File Offset: 0x000107D9
		public int TokenId { get; set; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x000125E2 File Offset: 0x000107E2
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x000125EA File Offset: 0x000107EA
		public AccessToken AccessToken { get; set; }
	}
}
