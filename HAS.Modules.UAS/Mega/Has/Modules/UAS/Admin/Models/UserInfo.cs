using System;
using System.ComponentModel.DataAnnotations;

namespace Mega.Has.Modules.UAS.Admin.Models
{
	// Token: 0x020000B1 RID: 177
	public class UserInfo : PasswordInfo
	{
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00018079 File Offset: 0x00016279
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x00018081 File Offset: 0x00016281
		[Required]
		public string Description { get; set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0001808A File Offset: 0x0001628A
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x00018092 File Offset: 0x00016292
		[Required]
		public string Login { get; set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x0001809B File Offset: 0x0001629B
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x000180A3 File Offset: 0x000162A3
		public string EnvironmentId { get; set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x000180AC File Offset: 0x000162AC
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x000180B4 File Offset: 0x000162B4
		public string RepositoryId { get; set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x000180BD File Offset: 0x000162BD
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x000180C5 File Offset: 0x000162C5
		public string ProfileId { get; set; }
	}
}
