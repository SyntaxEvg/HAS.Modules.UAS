using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mega.Has.Modules.UAS.ViewModels
{
	// Token: 0x02000055 RID: 85
	public class EnvironmentViewModel : EnvironmentInputViewModel
	{
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0000F78C File Offset: 0x0000D98C
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0000F794 File Offset: 0x0000D994
		public IEnumerable<SelectListItem> Environments { get; set; }
	}
}
