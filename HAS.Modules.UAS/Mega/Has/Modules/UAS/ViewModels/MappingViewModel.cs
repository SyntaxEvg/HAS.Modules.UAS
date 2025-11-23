using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mega.Has.Modules.UAS.ViewModels
{
	// Token: 0x0200005E RID: 94
	public class MappingViewModel : MappingInputViewModel
	{
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0000FC65 File Offset: 0x0000DE65
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0000FC6D File Offset: 0x0000DE6D
		public IEnumerable<SelectListItem> Environments { get; internal set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0000FC76 File Offset: 0x0000DE76
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0000FC7E File Offset: 0x0000DE7E
		public string ErrorMessage { get; set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000FC87 File Offset: 0x0000DE87
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0000FC8F File Offset: 0x0000DE8F
		public bool PolicyAccepted { get; set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000FC98 File Offset: 0x0000DE98
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0000FCA0 File Offset: 0x0000DEA0
		public bool RequireValidation { get; set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000FCA9 File Offset: 0x0000DEA9
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0000FCB1 File Offset: 0x0000DEB1
		public bool NoRepository { get; set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000FCBA File Offset: 0x0000DEBA
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		public string ModuleFriendlyName { get; set; }
	}
}
