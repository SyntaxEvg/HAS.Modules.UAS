using System;
using System.ComponentModel.DataAnnotations;

namespace Mega.Has.Modules.UAS.Admin.Models
{
	// Token: 0x020000AF RID: 175
	public class PasswordInfo
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x00018025 File Offset: 0x00016225
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x0001802D File Offset: 0x0001622D
		[Required]
		public string Name { get; set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x00018036 File Offset: 0x00016236
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x0001803E File Offset: 0x0001623E
		[Required]
		public string Password { get; set; }
	}
}
