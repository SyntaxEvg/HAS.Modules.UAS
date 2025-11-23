using System;
using System.Linq;
using Mega.Has.Commons.Messaging;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Providers.Windows;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
	// Token: 0x020000DC RID: 220
	[Area("Admin")]
	[Authorize(Policy = "Administrator")]
	public class WindowsController : BaseController
	{
		// Token: 0x0600089D RID: 2205 RVA: 0x0001B59F File Offset: 0x0001979F
		public WindowsController(ApplicationDbContext context)
		{
			this._context = context;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0001B5B0 File Offset: 0x000197B0
		public IActionResult Index()
		{
			ExternalProvider externalProvider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => x.Type == "WindowsConfig");
			if (externalProvider == null)
			{
				return this.View(new WindowsConfigViewModel());
			}
			WindowsConfig configuration = externalProvider.GetConfiguration<WindowsConfig>();
			WindowsConfigViewModel windowsConfigViewModel = new WindowsConfigViewModel
			{
				Enabled = externalProvider.Enabled,
				DisplayName = externalProvider.DisplayName,
				WindowsRole = configuration.WindowsRole,
				WindowsSourceIdentifier = configuration.WindowsSourceIdentifier,
				ClaimForRoles = configuration.ClaimForRoles,
				AuthenticationScheme = configuration.AuthenticationScheme
			};
			return this.View(windowsConfigViewModel);
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0001B68C File Offset: 0x0001988C
		[HttpPost]
		public IActionResult Index(WindowsConfigViewModel configViewModel)
		{
			if (configViewModel.Enabled && !base.ModelState.IsValid)
			{
				return this.View(configViewModel);
			}
			ExternalProvider externalProvider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => x.Type == "WindowsConfig");
			WindowsConfig windowsConfig;
			if (externalProvider == null)
			{
				if (this._context.ExternalProviders.FirstOrDefault((ExternalProvider e) => e.DisplayName == configViewModel.DisplayName) != null)
				{
					base.ModelState.AddModelError("DisplayName", "Duplicate display name");
					return this.View(configViewModel);
				}
				externalProvider = new ExternalProvider();
				this._context.ExternalProviders.Add(externalProvider);
				windowsConfig = new WindowsConfig();
			}
			else
			{
				if (this._context.ExternalProviders.FirstOrDefault((ExternalProvider e) => e.DisplayName == configViewModel.DisplayName && e.Type != "WindowsConfig") != null)
				{
					base.ModelState.AddModelError("DisplayName", "Duplicate display name");
					return this.View(configViewModel);
				}
				windowsConfig = externalProvider.GetConfiguration<WindowsConfig>();
			}
			externalProvider.Enabled = configViewModel.Enabled;
			externalProvider.DisplayName = configViewModel.DisplayName;
			windowsConfig.WindowsRole = configViewModel.WindowsRole;
			windowsConfig.WindowsSourceIdentifier = configViewModel.WindowsSourceIdentifier;
			windowsConfig.ClaimForRoles = configViewModel.ClaimForRoles;
			windowsConfig.AuthenticationScheme = configViewModel.AuthenticationScheme;
			externalProvider.SetConfiguration<WindowsConfig>(windowsConfig);
			this._context.SaveChanges();
			IEventManager requiredService = base.HttpContext.RequestServices.GetRequiredService<IEventManager>();
			if (requiredService != null)
			{
				requiredService.Notify("RESTART", "*", EventScope.Cluster);
			}
			return this.Redirect("/console/restart");
		}

		// Token: 0x040005D0 RID: 1488
		private readonly ApplicationDbContext _context;
	}
}
