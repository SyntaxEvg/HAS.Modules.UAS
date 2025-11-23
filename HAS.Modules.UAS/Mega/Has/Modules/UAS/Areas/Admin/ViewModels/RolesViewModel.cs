using System;
using System.Collections.Generic;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x0200009F RID: 159
	public class RolesViewModel
	{
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0001741F File Offset: 0x0001561F
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00017427 File Offset: 0x00015627
		public string IsAdministrator { get; set; } = "N";

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00017430 File Offset: 0x00015630
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00017438 File Offset: 0x00015638
		public List<RoleViewModel> Items { get; set; } = new List<RoleViewModel>();
	}
}
