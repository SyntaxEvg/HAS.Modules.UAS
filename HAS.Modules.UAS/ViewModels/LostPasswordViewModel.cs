using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HAS.Modules.UAS.ViewModels
{
	// Token: 0x020000B4 RID: 180
	public class LostPasswordViewModel : InputLostPasswordViewModel
	{
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00018175 File Offset: 0x00016375
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x0001817D File Offset: 0x0001637D
		public string ConfirmationMessage { get; set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00018186 File Offset: 0x00016386
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x0001818E File Offset: 0x0001638E
		public IEnumerable<SelectListItem> Environments { get; set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00018197 File Offset: 0x00016397
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x0001819F File Offset: 0x0001639F
		public string ErrorMessage { get; set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x000181A8 File Offset: 0x000163A8
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x000181B0 File Offset: 0x000163B0
		public string Question { get; set; }
	}
}
