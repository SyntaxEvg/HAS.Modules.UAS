using System;
using Mega.Has.Modules.UAS.Models;

namespace Mega.Has.Modules.UAS.ViewModels
{
	// Token: 0x02000053 RID: 83
	public class ChangePasswordViewModel : GlobalViewModel
	{
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000F66C File Offset: 0x0000D86C
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x0000F674 File Offset: 0x0000D874
		public string CurrentPassword { get; set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000F67D File Offset: 0x0000D87D
		// (set) Token: 0x060003CA RID: 970 RVA: 0x0000F685 File Offset: 0x0000D885
		public string Password1 { get; set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0000F68E File Offset: 0x0000D88E
		// (set) Token: 0x060003CC RID: 972 RVA: 0x0000F696 File Offset: 0x0000D896
		public string Password2 { get; set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0000F69F File Offset: 0x0000D89F
		// (set) Token: 0x060003CE RID: 974 RVA: 0x0000F6A7 File Offset: 0x0000D8A7
		public string ErrorMessage { get; set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0000F6B0 File Offset: 0x0000D8B0
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x0000F6B8 File Offset: 0x0000D8B8
		public string ReturnUrl { get; set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x0000F6C1 File Offset: 0x0000D8C1
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x0000F6C9 File Offset: 0x0000D8C9
		public string UserName { get; set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0000F6D2 File Offset: 0x0000D8D2
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x0000F6DA File Offset: 0x0000D8DA
		public bool Success { get; set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0000F6E3 File Offset: 0x0000D8E3
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x0000F6EB File Offset: 0x0000D8EB
		public UasSettings Settings { get; set; }
	}
}
