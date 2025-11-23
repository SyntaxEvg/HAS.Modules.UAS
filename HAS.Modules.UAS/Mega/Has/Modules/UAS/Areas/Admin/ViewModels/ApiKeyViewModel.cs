using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000A4 RID: 164
	public class ApiKeyViewModel : InputApiKeyViewModel
	{
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x000177EE File Offset: 0x000159EE
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x000177F6 File Offset: 0x000159F6
		public IEnumerable<SelectListItem> Environments { get; internal set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x000177FF File Offset: 0x000159FF
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00017807 File Offset: 0x00015A07
		public bool IsExpired { get; set; }
	}
}
