using System;
using System.Text.Json.Serialization;

namespace HAS.Modules.UAS.ViewModels
{
	// Token: 0x020000B6 RID: 182
	public class PasswordArgs
	{
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x00018251 File Offset: 0x00016451
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x00018259 File Offset: 0x00016459
		[JsonPropertyName("cmd")]
		public string Command { get; set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x00018262 File Offset: 0x00016462
		// (set) Token: 0x060007FD RID: 2045 RVA: 0x0001826A File Offset: 0x0001646A
		public string Password { get; set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x00018273 File Offset: 0x00016473
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x0001827B File Offset: 0x0001647B
		[JsonPropertyName("SecQuest")]
		public string SecretQuestion { get; set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x00018284 File Offset: 0x00016484
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x0001828C File Offset: 0x0001648C
		[JsonPropertyName("SecAns")]
		public string SecretAnswer { get; set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x00018295 File Offset: 0x00016495
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x0001829D File Offset: 0x0001649D
		public string InitTok { get; set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x000182A6 File Offset: 0x000164A6
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x000182AE File Offset: 0x000164AE
		public string ContextHash { get; set; }
	}
}
