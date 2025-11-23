using System;
using System.ComponentModel.DataAnnotations;

namespace Mega.Has.Modules.UAS.Admin.Models
{
	// Token: 0x020000AE RID: 174
	public class ApiKeyInfo
	{
		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x00017FB7 File Offset: 0x000161B7
		// (set) Token: 0x060007AF RID: 1967 RVA: 0x00017FBF File Offset: 0x000161BF
		[Required]
		public string Name { get; set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00017FC8 File Offset: 0x000161C8
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x00017FD0 File Offset: 0x000161D0
		public DateTime ExpireAt { get; set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00017FD9 File Offset: 0x000161D9
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00017FE1 File Offset: 0x000161E1
		[Required]
		public string Description { get; set; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00017FEA File Offset: 0x000161EA
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x00017FF2 File Offset: 0x000161F2
		[Required]
		public string Login { get; set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00017FFB File Offset: 0x000161FB
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x00018003 File Offset: 0x00016203
		[Required]
		public string EnvironmentId { get; set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0001800C File Offset: 0x0001620C
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x00018014 File Offset: 0x00016214
		[Required]
		public string Repository { get; set; }
	}
}
