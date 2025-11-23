using System;
using System.ComponentModel.DataAnnotations;

namespace Mega.Has.Modules.UAS.Admin.Models
{
	// Token: 0x020000B0 RID: 176
	public class CreateApiKeyInfo : UserInfo
	{
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x0001804F File Offset: 0x0001624F
		// (set) Token: 0x060007C1 RID: 1985 RVA: 0x00018057 File Offset: 0x00016257
		[RegularExpression("RWP?|ROT?", ErrorMessage = "Only RW (ReadWrite) RO (ReadOnly) are accepted.")]
		public string ConnectionMode { get; set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00018060 File Offset: 0x00016260
		// (set) Token: 0x060007C3 RID: 1987 RVA: 0x00018068 File Offset: 0x00016268
		[RegularExpression("SS|MS", ErrorMessage = "Only MS (MultiSession) or SS (SingleSession) are accepted.")]
		public string SessionMode { get; set; }
	}
}
