using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using HAS.Server.Commons;
using Mega.Has.Commons;
using Mega.Has.Commons.Messaging;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Providers.Google;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
	// Token: 0x020000DA RID: 218
	[Area("Admin")]
	[Authorize(Policy = "Administrator")]
	public class OpenIdController : BaseController
	{
		// Token: 0x06000893 RID: 2195 RVA: 0x0001AC36 File Offset: 0x00018E36
		public OpenIdController(ApplicationDbContext context, IServiceProvider services, IEventManager eventManager)
		{
			this._context = context;
			this._services = services;
			this._eventManager = eventManager;
		}

        // Token: 0x06000894 RID: 2196 RVA: 0x0001AC54 File Offset: 0x00018E54
        public async Task<IActionResult> Index()
        {
            List<OpenIdConfigViewModel> list = new List<OpenIdConfigViewModel>();
            List<ExternalProvider> list2 = await this._context.ExternalProviders.Where((ExternalProvider e) => e.Type == "OpenIdConfig").ToListAsync();
            foreach (ExternalProvider externalProvider in list2)
            {
                OpenIdConfig configuration = externalProvider.GetConfiguration<OpenIdConfig>();
                list.Add(new OpenIdConfigViewModel
                {
                    Enabled = externalProvider.Enabled,
                    DisplayName = externalProvider.DisplayName,
                    Id = externalProvider.Id,
                    ClientId = configuration.ClientId,
                    ClientSecret = configuration.ClientSecret,
                    CallBackPath = configuration.CallBackPath,
                    Scope = configuration.Scope,
                    Authority = configuration.Authority,
                    Proxy = configuration.Proxy,
                    ResponseType = configuration.ResponseType,
                    MetadataAddress = configuration.MetadataAddress,
                    GroupsAuthorized = configuration.GroupsAuthorized,
                    Thumbprint = configuration.Thumbprint,
                    Audience = configuration.Audience,
                    ClaimForRoles = configuration.ClaimForRoles,
                    ClaimForSub = configuration.ClaimForSub
                });
            }
            return this.View(list);
        }
        // Token: 0x06000895 RID: 2197 RVA: 0x0001AC98 File Offset: 0x00018E98
        public IActionResult Edit(int? id)
		{
			ICryptoService requiredService = this._services.GetRequiredService<ICryptoService>();
			OpenIdConfigViewModel openIdConfigViewModel = new OpenIdConfigViewModel();
			string text;
			if (requiredService == null)
			{
				text = null;
			}
			else
			{
				IClusterConfiguration configuration = requiredService.Configuration;
				if (configuration == null)
				{
					text = null;
				}
				else
				{
					IClusterSettings runtimeClusterSettings = configuration.RuntimeClusterSettings;
					text = ((runtimeClusterSettings != null) ? runtimeClusterSettings.PublicAddress : null);
				}
			}
			openIdConfigViewModel.PublicOrigin = text;
			OpenIdConfigViewModel openIdConfigViewModel2 = openIdConfigViewModel;
			if (id == null)
			{
				return this.View(openIdConfigViewModel2);
			}
			ExternalProvider externalProvider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => (int?)x.Id == id);
			if (externalProvider == null)
			{
				return this.View(openIdConfigViewModel2);
			}
			openIdConfigViewModel2.Id = id.Value;
			openIdConfigViewModel2.Enabled = externalProvider.Enabled;
			openIdConfigViewModel2.DisplayName = externalProvider.DisplayName;
			OpenIdConfig configuration2 = externalProvider.GetConfiguration<OpenIdConfig>();
			openIdConfigViewModel2.ClaimForRoles = configuration2.ClaimForRoles;
			openIdConfigViewModel2.ClientId = configuration2.ClientId;
			openIdConfigViewModel2.ClientSecret = string.Empty;
			openIdConfigViewModel2.CallBackPath = configuration2.CallBackPath;
			openIdConfigViewModel2.Scope = configuration2.Scope;
			openIdConfigViewModel2.Authority = configuration2.Authority;
			openIdConfigViewModel2.Proxy = configuration2.Proxy;
			openIdConfigViewModel2.ResponseType = configuration2.ResponseType;
			openIdConfigViewModel2.MetadataAddress = configuration2.MetadataAddress;
			openIdConfigViewModel2.GroupsAuthorized = configuration2.GroupsAuthorized;
			openIdConfigViewModel2.Thumbprint = configuration2.Thumbprint;
			openIdConfigViewModel2.Audience = configuration2.Audience;
			openIdConfigViewModel2.ClaimForRoles = configuration2.ClaimForRoles;
			openIdConfigViewModel2.ClaimForSub = configuration2.ClaimForSub;
			return this.View(openIdConfigViewModel2);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0001AE7C File Offset: 0x0001907C
		[HttpPost]
		public async Task<IActionResult> Edit(OpenIdConfigViewModel vm)
		{
			IActionResult actionResult;
			if (vm.Enabled && !base.ModelState.IsValid)
			{
				actionResult = this.View(vm);
			}
			else
			{
				OpenIdConfig config;
				ExternalProvider provider;
				if (vm.Id == 0)
				{
					if (this._context.ExternalProviders.FirstOrDefault((ExternalProvider e) => e.DisplayName == vm.DisplayName) != null)
					{
						base.ModelState.AddModelError("DisplayName", "Duplicate display name");
						return this.View(vm);
					}
					config = new OpenIdConfig();
					provider = new ExternalProvider
					{
						Id = vm.Id,
						AuthenticationScheme = "OpenId",
						IconName = "openid",
						Type = "OpenIdConfig"
					};
					this._context.ExternalProviders.Add(provider);
				}
				else
				{
					if (this._context.ExternalProviders.FirstOrDefault((ExternalProvider e) => e.DisplayName == vm.DisplayName && e.Id != vm.Id) != null)
					{
						base.ModelState.AddModelError("DisplayName", "Duplicate display name");
						return this.View(vm);
					}
					provider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => x.Id == vm.Id);
					config = provider.GetConfiguration<OpenIdConfig>();
				}
				provider.Enabled = vm.Enabled;
				provider.DisplayName = vm.DisplayName;
				config.ClaimForRoles = vm.ClaimForRoles;
				config.ClientId = vm.ClientId;
				if (!string.IsNullOrEmpty(vm.ClientSecret))
				{
					config.ClientSecret = vm.ClientSecret;
				}
				config.CallBackPath = vm.CallBackPath;
				config.Scope = vm.Scope;
				config.Authority = vm.Authority;
				config.Proxy = vm.Proxy;
				config.ResponseType = vm.ResponseType;
				config.MetadataAddress = vm.MetadataAddress;
				config.GroupsAuthorized = vm.GroupsAuthorized;
				config.Thumbprint = vm.Thumbprint;
				config.ClaimForRoles = vm.ClaimForRoles;
				config.ClaimForSub = vm.ClaimForSub;
				if (string.IsNullOrEmpty(config.ClaimForSub))
				{
					base.ModelState.AddModelError("ClaimForSub", "ClaimForSub Is Mandatory");
					actionResult = this.View(vm);
				}
				else
				{
					config.Audience = vm.Audience;
					if (!string.IsNullOrEmpty(config.Audience) && string.IsNullOrEmpty(config.Thumbprint))
					{
						base.ModelState.AddModelError("Thumbprint", "Please set Thumbprint field");
						actionResult = this.View(vm);
					}
					else if (string.IsNullOrEmpty(config.Audience) && !string.IsNullOrEmpty(config.Thumbprint))
					{
						base.ModelState.AddModelError("Audience", "Please set Audience field");
						actionResult = this.View(vm);
					}
					else
					{
						if (!string.IsNullOrEmpty(config.Thumbprint))
						{
							try
							{
								await this._eventManager.Notify("CHECK_CERTIFICATE", new CheckCertificateEvent
								{
									Thumbprint = config.Thumbprint
								},  EventScope.Cluster);
							}
							catch (Exception ex)
							{
								base.ModelState.AddModelError("Thumbprint", ex.Message);
								return this.View(vm);
							}
						}
						provider.SetConfiguration<OpenIdConfig>(config);
						this._context.SaveChanges();
						IEventManager requiredService = this._services.GetRequiredService<IEventManager>();
						if (requiredService != null)
						{
							requiredService.Notify("RESTART", "*", EventScope.Cluster);
						}
						actionResult = this.Redirect("/console/restart");
					}
				}
			}
			return actionResult;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0001AEC8 File Offset: 0x000190C8
		public IActionResult Delete(int id)
		{
			ExternalProvider externalProvider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => x.Id == id && x.Type == "OpenIdConfig");
			if (externalProvider == null)
			{
				return this.NotFound();
			}
			this._context.ExternalProviders.Remove(externalProvider);
			this._context.SaveChanges();
			IEventManager requiredService = this._services.GetRequiredService<IEventManager>();
			if (requiredService != null)
			{
				requiredService.Notify("RESTART", "*", EventScope.Cluster);
			}
			return this.Redirect("/console/restart");
		}

		// Token: 0x040005C5 RID: 1477
		private readonly ApplicationDbContext _context;

		// Token: 0x040005C6 RID: 1478
		private readonly IServiceProvider _services;

		// Token: 0x040005C7 RID: 1479
		private readonly IEventManager _eventManager;
	}
}
