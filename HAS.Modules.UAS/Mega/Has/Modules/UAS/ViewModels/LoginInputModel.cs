using System;
using System.ComponentModel.DataAnnotations;

namespace Mega.Has.Modules.UAS.ViewModels
{
	// Token: 0x02000059 RID: 89
	public class LoginInputModel : GlobalViewModel
	{
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000F8D7 File Offset: 0x0000DAD7
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x0000F8DF File Offset: 0x0000DADF
		[Required]
		public string UserName { get; set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0000F8E8 File Offset: 0x0000DAE8
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x0000F8F0 File Offset: 0x0000DAF0
		[Required]
		public string Password { get; set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000F8F9 File Offset: 0x0000DAF9
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x0000F901 File Offset: 0x0000DB01
		public string EnvironmentId { get; set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000F90A File Offset: 0x0000DB0A
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x0000F912 File Offset: 0x0000DB12
		public bool RememberLogin { get; set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0000F91B File Offset: 0x0000DB1B
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x0000F923 File Offset: 0x0000DB23
		public string ReturnUrl { get; set; }
	}
}
