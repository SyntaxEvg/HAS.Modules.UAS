using System;

namespace Mega.Has.Modules.UAS.Admin.Models
{
	// Token: 0x020000B2 RID: 178
	public class CompleteUserInfo : UserInfo
	{
		// Token: 0x060007D0 RID: 2000 RVA: 0x000180D6 File Offset: 0x000162D6
		public CompleteUserInfo(UserInfo userInfo)
		{
			base.EnvironmentId = userInfo.EnvironmentId;
			base.Name = userInfo.Name;
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x000180F6 File Offset: 0x000162F6
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x000180FE File Offset: 0x000162FE
		public string AssignableElementId { get; set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00018107 File Offset: 0x00016307
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x0001810F File Offset: 0x0001630F
		public string DataLanguageId { get; set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00018118 File Offset: 0x00016318
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x00018120 File Offset: 0x00016320
		public string GuiLanguageId { get; set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x00018129 File Offset: 0x00016329
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x00018131 File Offset: 0x00016331
		public string Person { get; internal set; }
	}
}
