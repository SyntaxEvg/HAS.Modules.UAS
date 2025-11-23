using System;
using System.ComponentModel;
using Microsoft.AspNetCore.Server.HttpSys;

namespace Mega.Has.Modules.UAS.Providers.Windows
{
	// Token: 0x02000074 RID: 116
	public class WindowsConfig : ProviderConfigBase, IProviderConfig
	{
		// Token: 0x060004CB RID: 1227 RVA: 0x00010BBC File Offset: 0x0000EDBC
		public WindowsConfig()
		{
            this.AuthenticationScheme = AuthenticationSchemes.Basic | AuthenticationSchemes.Negotiate;
        }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00010BCC File Offset: 0x0000EDCC
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x00010BD4 File Offset: 0x0000EDD4
		[DisplayName("Windows roles")]
		public string WindowsRole { get; set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x00010BDD File Offset: 0x0000EDDD
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x00010BE5 File Offset: 0x0000EDE5
		[DisplayName("Windows Source Identifier")]
		public string WindowsSourceIdentifier { get; set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00010BEE File Offset: 0x0000EDEE
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x00010BF6 File Offset: 0x0000EDF6
		[DisplayName("Authentication scheme")]
		public AuthenticationSchemes AuthenticationScheme { get; set; }
	}
}
