using System;
using System.Collections.Generic;
using Mega.Has.Modules.UAS.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mega.Has.Modules.UAS.ViewModels
{
	// Token: 0x0200005A RID: 90
	public class LoginViewModel : LoginInputModel
	{
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000F934 File Offset: 0x0000DB34
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x0000F93C File Offset: 0x0000DB3C
		public IEnumerable<SelectListItem> Environments { get; set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0000F945 File Offset: 0x0000DB45
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x0000F94D File Offset: 0x0000DB4D
		public bool IsSetupMode { get; set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000F956 File Offset: 0x0000DB56
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x0000F95E File Offset: 0x0000DB5E
		public bool AllowRememberLogin { get; set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000F967 File Offset: 0x0000DB67
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x0000F96F File Offset: 0x0000DB6F
		public bool ShowBasicSignin { get; set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0000F978 File Offset: 0x0000DB78
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x0000F980 File Offset: 0x0000DB80
		public IEnumerable<ExternalProvider> ExternalProviders { get; set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000F989 File Offset: 0x0000DB89
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x0000F991 File Offset: 0x0000DB91
		public bool HopexProviderEnabled { get; set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000F99A File Offset: 0x0000DB9A
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0000F9A2 File Offset: 0x0000DBA2
		public IEnumerable<ExternalProvider> VisibleExternalProviders { get; set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0000F9AB File Offset: 0x0000DBAB
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x0000F9B3 File Offset: 0x0000DBB3
		public bool IsExternalLoginOnly { get; set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000F9BC File Offset: 0x0000DBBC
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
		public string ExternalLoginScheme { get; set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000F9CD File Offset: 0x0000DBCD
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x0000F9D5 File Offset: 0x0000DBD5
		public bool IsEnvironmentsRequired { get; set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000F9DE File Offset: 0x0000DBDE
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0000F9E6 File Offset: 0x0000DBE6
		public string Message { get; internal set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0000F9EF File Offset: 0x0000DBEF
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x0000F9F7 File Offset: 0x0000DBF7
		public bool HideFriendlyName { get; internal set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0000FA00 File Offset: 0x0000DC00
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x0000FA08 File Offset: 0x0000DC08
		public string ModuleFriendlyName { get; internal set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0000FA11 File Offset: 0x0000DC11
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x0000FA19 File Offset: 0x0000DC19
		public bool IsInitialized { get; internal set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0000FA22 File Offset: 0x0000DC22
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0000FA2A File Offset: 0x0000DC2A
		public bool IsLoginDisabled { get; internal set; }
	}
}
