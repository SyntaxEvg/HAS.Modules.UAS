using System;
using System.Linq;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.AspNetCore.Authentication;

namespace Mega.Has.Modules.UAS.Providers.Windows
{
	// Token: 0x02000075 RID: 117
	public class WindowsProvider : IIdentityProvider<WindowsConfig>, IExternalProvider
	{
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00010BFF File Offset: 0x0000EDFF
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x00010C07 File Offset: 0x0000EE07
		public bool Enabled { get; set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00010C10 File Offset: 0x0000EE10
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00010C18 File Offset: 0x0000EE18
		public string DisplayName { get; set; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00010C21 File Offset: 0x0000EE21
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00010C29 File Offset: 0x0000EE29
		public string AuthenticationScheme { get; set; } = "Windows";

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00010C32 File Offset: 0x0000EE32
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00010C3A File Offset: 0x0000EE3A
		public WindowsConfig Configuration { get; set; } = new WindowsConfig();

		// Token: 0x060004DA RID: 1242 RVA: 0x00010C43 File Offset: 0x0000EE43
		public WindowsProvider(ApplicationDbContext context)
		{
			this._context = context;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00010C68 File Offset: 0x0000EE68
		public void Configure(AuthenticationBuilder builder)
		{
			ExternalProvider externalProvider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => x.Type == "WindowsConfig");
			if (externalProvider == null || !externalProvider.Enabled)
			{
				return;
			}
			this.Configuration = externalProvider.GetConfiguration<WindowsConfig>();
			if (this.Configuration == null || !externalProvider.Enabled)
			{
				return;
			}
			if (!string.IsNullOrEmpty(this.Configuration.WindowsRole))
			{
				AccountOptions.WindowsGroupsAuthorized = this.Configuration.WindowsRole;
				AccountOptions.IncludeWindowsGroups = true;
			}
			else
			{
				AccountOptions.IncludeWindowsGroups = false;
			}
			AccountOptions.WindowsSourceIdentifier = this.Configuration.WindowsSourceIdentifier;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00010D44 File Offset: 0x0000EF44
		public bool IsValid()
		{
			ExternalProvider externalProvider = this._context.ExternalProviders.FirstOrDefault((ExternalProvider x) => x.Type == "WindowsConfig");
			return externalProvider != null && externalProvider.Enabled;
		}

		// Token: 0x040003FD RID: 1021
		public const string Name = "Windows";

		// Token: 0x040003FE RID: 1022
		private readonly ApplicationDbContext _context;
	}
}
