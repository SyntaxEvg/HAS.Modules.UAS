using System;

namespace Mega.Has.Modules.UAS.ViewModels
{
	// Token: 0x02000058 RID: 88
	public class LoggedOutViewModel : GlobalViewModel
	{
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0000F85E File Offset: 0x0000DA5E
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x0000F866 File Offset: 0x0000DA66
		public string PostLogoutRedirectUri { get; set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0000F86F File Offset: 0x0000DA6F
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x0000F877 File Offset: 0x0000DA77
		public string ClientName { get; set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000F880 File Offset: 0x0000DA80
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000F888 File Offset: 0x0000DA88
		public string SignOutIframeUrl { get; set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000F891 File Offset: 0x0000DA91
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x0000F899 File Offset: 0x0000DA99
		public bool AutomaticRedirectAfterSignOut { get; set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000F8A2 File Offset: 0x0000DAA2
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x0000F8AA File Offset: 0x0000DAAA
		public string LogoutId { get; set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000F8B3 File Offset: 0x0000DAB3
		public bool TriggerExternalSignout
		{
			get
			{
				return this.ExternalAuthenticationScheme != null;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000F8BE File Offset: 0x0000DABE
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x0000F8C6 File Offset: 0x0000DAC6
		public string ExternalAuthenticationScheme { get; set; }
	}
}
