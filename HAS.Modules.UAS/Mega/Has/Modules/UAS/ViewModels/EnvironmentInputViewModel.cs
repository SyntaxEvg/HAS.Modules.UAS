using System;

namespace Mega.Has.Modules.UAS.ViewModels
{
	// Token: 0x02000054 RID: 84
	public class EnvironmentInputViewModel : GlobalViewModel
	{
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000F6FC File Offset: 0x0000D8FC
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0000F704 File Offset: 0x0000D904
		public string ReturnUrl { get; set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000F70D File Offset: 0x0000D90D
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0000F715 File Offset: 0x0000D915
		public string Login { get; set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0000F71E File Offset: 0x0000D91E
		// (set) Token: 0x060003DD RID: 989 RVA: 0x0000F726 File Offset: 0x0000D926
		public string UserName { get; set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000F72F File Offset: 0x0000D92F
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000F737 File Offset: 0x0000D937
		public string UserId { get; set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000F740 File Offset: 0x0000D940
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0000F748 File Offset: 0x0000D948
		public bool NeedMapping { get; set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000F751 File Offset: 0x0000D951
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0000F759 File Offset: 0x0000D959
		public string EnvironmentId { get; set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000F762 File Offset: 0x0000D962
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0000F76A File Offset: 0x0000D96A
		public string Provider { get; set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000F773 File Offset: 0x0000D973
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x0000F77B File Offset: 0x0000D97B
		public string ClaimForRoles { get; set; }
	}
}
