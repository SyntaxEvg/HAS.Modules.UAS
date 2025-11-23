using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HAS.Modules.UAS.Services;
using IdentityServer4.EntityFramework.Entities;
using IdentityServer4.EntityFramework.Mappers;
using IdentityServer4.Models;
using Mega.Has.Commons.Messaging;
using Mega.Has.Modules.UAS.Areas.Admin.Models;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Mega.Has.Modules.UAS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Client = IdentityServer4.EntityFramework.Entities.Client;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
	// Token: 0x020000D6 RID: 214
	[Area("Admin")]
	[Authorize(Policy = "Administrator")]
	public class ClientController : BaseController
	{
		// Token: 0x06000884 RID: 2180 RVA: 0x0001A7DC File Offset: 0x000189DC
		public ClientController(IClientService clientService, IEventManager eventManager)
		{
			this._clientService = clientService;
			this._eventManager = eventManager;
			this._items = new List<SelectListItem>
			{
				new SelectListItem("WebSite", ClientType.Website.ToString()),
				new SelectListItem("WebAPI", ClientType.WebApi.ToString()),
				new SelectListItem("Application", ClientType.WebApplication.ToString())
			};
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0001A868 File Offset: 0x00018A68
		public async Task<IActionResult> Index()
		{
			IEnumerable<Client> enumerable = await this._clientService.GetClients();
			IEnumerable<Client> enumerable2 = enumerable;
			List<ClientViewModel> list = new List<ClientViewModel>();
			foreach (Client client in enumerable2)
			{
				list.Add(new ClientViewModel
				{
					ClientId = client.ClientId,
					ClientName = client.ClientName,
					ClientUri = client.ClientUri,
					Id = client.Id.ToString(),
					Description = client.Description,
					Enabled = client.Enabled,
					NonEditable = client.NonEditable
				});
			}
			return this.View(list);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0001A8AC File Offset: 0x00018AAC
		public IActionResult Create()
		{
			ClientInputViewModel clientInputViewModel = new ClientInputViewModel
			{
				ClientTypes = this._items
			};
			return this.View(clientInputViewModel);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0001A8D4 File Offset: 0x00018AD4
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(ClientInputViewModel model)
		{
			if (string.IsNullOrWhiteSpace(model.ClientSecret))
			{
				base.ModelState.AddModelError("ClientSecret", "Password is required");
			}
			Client client2 = await this._clientService.GetClientByClientId(model.ClientId);
			Client client3 = client2;
			if (client3 != null)
			{
				base.ModelState.AddModelError("ClientId", "A client with the same name already exists");
			}
			else if (base.ModelState.IsValid)
			{
                IdentityServer4.Models.Client client = new IdentityServer4.Models.Client();
				await this._clientService.SaveClient(model, client);
				await this._eventManager.Notify("UAS_CORS_ORIGINS_UPDATED", client.AllowedCorsOrigins, EventScope.Cluster);
				return this.Redirect("/uas/admin/client");
			}
			model.ClientTypes = this._items;
			return this.View(model);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0001A920 File Offset: 0x00018B20
		public async Task<IActionResult> Edit(string clientId)
		{
			Client client = await this._clientService.GetClientByClientId(clientId);
			Client client2 = client;
			ClientInputViewModel clientInputViewModel = new ClientInputViewModel();
			clientInputViewModel.ClientId = client2.ClientId;
			clientInputViewModel.ClientName = client2.ClientName;
			clientInputViewModel.Id = client2.Id;
			clientInputViewModel.ClientUri = client2.ClientUri;
			clientInputViewModel.Description = client2.Description;
			clientInputViewModel.Enabled = client2.Enabled;
			string text;
			if (client2.AllowedCorsOrigins != null)
			{
				text = string.Join<string>(',', client2.AllowedCorsOrigins.Select((ClientCorsOrigin c) => c.Origin));
			}
			else
			{
				text = "";
			}
			clientInputViewModel.Cors = text;
			ClientSecret clientSecret = client2.ClientSecrets.FirstOrDefault<ClientSecret>();
			clientInputViewModel.ClientSecret = ((clientSecret != null) ? clientSecret.Value : null);
			clientInputViewModel.Scopes = string.Join(" ", client2.AllowedScopes.Select((ClientScope c) => c.Scope));
			clientInputViewModel.ClientTypes = this._items;
			clientInputViewModel.ClientTypeId = (client2.AllowedGrantTypes.Any((ClientGrantType c) => c.GrantType == "hopex_mapping") ? ClientType.Website : ClientType.WebApi).ToString();
			ClientInputViewModel clientInputViewModel2 = clientInputViewModel;
			return this.View(clientInputViewModel2);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0001A96C File Offset: 0x00018B6C
		public async Task<IActionResult> Delete(string id)
		{
			await this._clientService.Delete(id);
			return this.Redirect("/uas/admin/client");
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0001A9B8 File Offset: 0x00018BB8
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(ClientInputViewModel model)
		{
			model.ClientTypes = this._items;
			try
			{
				Client client = await this._clientService.GetClientByClientId(model.ClientId);
				Client client2 = client;
				if (model.ClientSecret == null)
				{
					model.ClientSecret = client2.ClientSecrets.First<ClientSecret>().Value;
				}
				if (base.ModelState.IsValid)
				{
					await this._clientService.SaveClient(model, ClientMappers.ToModel(client2));
					await this._eventManager.NotifyCientOriginsAsync(this._clientService);
					return this.Redirect("/uas/admin/client");
				}
			}
			catch (Exception ex)
			{
				base.ModelState.AddModelError(string.Empty, (ex.InnerException ?? ex).Message);
			}
			return this.View(model);
		}

		// Token: 0x040005C1 RID: 1473
		private readonly IEventManager _eventManager;

		// Token: 0x040005C2 RID: 1474
		private readonly IClientService _clientService;

		// Token: 0x040005C3 RID: 1475
		private readonly IEnumerable<SelectListItem> _items;
	}
}
