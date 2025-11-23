using System;
using System.Linq;
using Mega.Has.Commons.Messaging;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Providers.Hopex;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
	// Token: 0x020000D8 RID: 216
	[Area("Admin")]
	[Authorize(Policy = "Administrator")]
	public class HopexController : BaseController
	{
		// Token: 0x0600088D RID: 2189 RVA: 0x0001AA18 File Offset: 0x00018C18
		public HopexController(ApplicationDbContext context)
		{
			this._context = context;
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0001AA28 File Offset: 0x00018C28
		public IActionResult Index()
		{
			ExternalProvider externalProvider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => x.Type == "HopexConfig");
			if (externalProvider == null)
			{
				return this.View(new HopexConfigViewModel());
			}
			bool flag = false;
			try
			{
				HopexConfig configuration = externalProvider.GetConfiguration<HopexConfig>();
				flag = configuration.Hidden;
			}
			catch (Exception ex)
			{
				Log.Error<Exception>("Could not load configuration for HopexProvider " + ex.Message + ".", ex);
			}
			HopexConfigViewModel hopexConfigViewModel = new HopexConfigViewModel
			{
				Enabled = externalProvider.Enabled,
				DisplayName = externalProvider.DisplayName,
				Hidden = flag
			};
			return this.View(hopexConfigViewModel);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0001AB18 File Offset: 0x00018D18
		[HttpPost]
		public IActionResult Index(HopexConfigViewModel configViewModel)
		{
			ExternalProvider externalProvider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => x.Type == "HopexConfig");
			if (externalProvider == null)
			{
				externalProvider = new ExternalProvider();
				this._context.ExternalProviders.Add(externalProvider);
			}
			externalProvider.Enabled = configViewModel.Enabled;
			externalProvider.DisplayName = configViewModel.DisplayName;
			externalProvider.IsLocale = true;
			externalProvider.SetConfiguration<HopexConfig>(new HopexConfig
			{
				Hidden = configViewModel.Hidden
			});
			this._context.SaveChanges();
			IEventManager requiredService = base.HttpContext.RequestServices.GetRequiredService<IEventManager>();
			if (requiredService != null)
			{
				requiredService.Notify("RESTART", "*", EventScope.Cluster);
			}
			return this.Redirect("/console/restart");
		}

		// Token: 0x040005C4 RID: 1476
		private readonly ApplicationDbContext _context;
	}
}
