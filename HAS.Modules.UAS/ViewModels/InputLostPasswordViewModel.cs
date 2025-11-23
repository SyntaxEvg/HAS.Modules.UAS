using System;
using System.ComponentModel.DataAnnotations;
using Mega.Has.Modules.UAS.ViewModels;

namespace HAS.Modules.UAS.ViewModels
{
	// Token: 0x020000B3 RID: 179
	public class InputLostPasswordViewModel : GlobalViewModel
	{
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0001813A File Offset: 0x0001633A
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x00018142 File Offset: 0x00016342
		public string Answer { get; set; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0001814B File Offset: 0x0001634B
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x00018153 File Offset: 0x00016353
		[Required]
		public string EnvironmentId { get; set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0001815C File Offset: 0x0001635C
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x00018164 File Offset: 0x00016364
		[Required]
		public string UserName { get; set; }
	}
}
