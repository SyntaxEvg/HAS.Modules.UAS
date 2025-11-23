using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HAS.Modules.UAS.ViewModels
{
	// Token: 0x020000B5 RID: 181
	public class PasswordViewModel
	{
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x000181C1 File Offset: 0x000163C1
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x000181C9 File Offset: 0x000163C9
		public string Token { get; set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x000181D2 File Offset: 0x000163D2
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x000181DA File Offset: 0x000163DA
		public string Message { get; set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x000181E3 File Offset: 0x000163E3
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x000181EB File Offset: 0x000163EB
		[Required]
		public string Password1 { get; set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x000181F4 File Offset: 0x000163F4
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x000181FC File Offset: 0x000163FC
		[Required]
		public string Password2 { get; set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00018205 File Offset: 0x00016405
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0001820D File Offset: 0x0001640D
		public string Environment { get; set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00018216 File Offset: 0x00016416
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x0001821E File Offset: 0x0001641E
		[Required]
		public string Question { get; set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x00018227 File Offset: 0x00016427
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x0001822F File Offset: 0x0001642F
		public IEnumerable<SelectListItem> SecretQuestions { get; set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00018238 File Offset: 0x00016438
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x00018240 File Offset: 0x00016440
		[Required]
		public string Answer { get; set; }
	}
}
