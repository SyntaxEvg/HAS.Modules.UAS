using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
	// Token: 0x020000D7 RID: 215
	[Area("Admin")]
	[Authorize(Policy = "Administrator")]
	public class HomeController : BaseController
	{
		// Token: 0x0600088B RID: 2187 RVA: 0x0001AA03 File Offset: 0x00018C03
		public IActionResult Index()
		{
			return this.Redirect("/uas/admin/accesstoken");
		}
	}
}
