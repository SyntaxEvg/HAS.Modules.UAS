using System;
using System.Collections.Generic;
using Mega.Has.Modules.UAS.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000A2 RID: 162
	public class AccessTokenViewModel : InputAccessTokenViewModel
	{
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00017674 File Offset: 0x00015874
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x0001767C File Offset: 0x0001587C
		public IEnumerable<SelectListItem> Environments { get; internal set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00017685 File Offset: 0x00015885
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x0001768D File Offset: 0x0001588D
		public bool IsExpired { get; set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00017696 File Offset: 0x00015896
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x0001769E File Offset: 0x0001589E
		public UasSettings Settings { get; set; }
	}
}
