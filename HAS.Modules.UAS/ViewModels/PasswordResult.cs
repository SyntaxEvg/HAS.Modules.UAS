using System;
using System.Text.Json.Serialization;

namespace HAS.Modules.UAS.ViewModels
{
	// Token: 0x020000B7 RID: 183
	public class PasswordResult
	{
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x000182BF File Offset: 0x000164BF
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x000182C7 File Offset: 0x000164C7
		[JsonPropertyName("PasswdInfo")]
		public string PasswordInfo { get; set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x000182D0 File Offset: 0x000164D0
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x000182D8 File Offset: 0x000164D8
		[JsonPropertyName("SecQuests")]
		public SecretQuestion[] SecretQuestions { get; set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x000182E1 File Offset: 0x000164E1
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x000182E9 File Offset: 0x000164E9
		public string Error { get; set; }
	}
}
