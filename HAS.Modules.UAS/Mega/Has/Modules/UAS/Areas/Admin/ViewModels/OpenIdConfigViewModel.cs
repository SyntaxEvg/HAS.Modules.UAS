using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000A9 RID: 169
	public class OpenIdConfigViewModel
	{
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x000179D1 File Offset: 0x00015BD1
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x000179D9 File Offset: 0x00015BD9
		public string PublicOrigin { get; set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x000179E2 File Offset: 0x00015BE2
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x000179EA File Offset: 0x00015BEA
		public int Id { get; set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x000179F3 File Offset: 0x00015BF3
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x000179FB File Offset: 0x00015BFB
		[DisplayName("Active")]
		public bool Enabled { get; set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00017A04 File Offset: 0x00015C04
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x00017A0C File Offset: 0x00015C0C
		[DisplayName("Display name")]
		[Required]
		public string DisplayName { get; set; } = "openid";

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x00017A15 File Offset: 0x00015C15
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x00017A1D File Offset: 0x00015C1D
		[DisplayName("Client Identifier")]
		[Required]
		public string ClientId { get; set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x00017A26 File Offset: 0x00015C26
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x00017A2E File Offset: 0x00015C2E
		[DisplayName("Client secret")]
		public string ClientSecret { get; set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x00017A37 File Offset: 0x00015C37
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x00017A3F File Offset: 0x00015C3F
		public string CallBackPath { get; set; } = "/signin-openid";

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x00017A48 File Offset: 0x00015C48
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x00017A50 File Offset: 0x00015C50
		[DisplayName("Scopes")]
		[Required]
		public string Scope { get; set; } = "openid email profile";

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00017A59 File Offset: 0x00015C59
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x00017A61 File Offset: 0x00015C61
		[DisplayName("Authority server url")]
		public string Authority { get; set; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00017A6A File Offset: 0x00015C6A
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x00017A72 File Offset: 0x00015C72
		[DisplayName("Proxy url")]
		public string Proxy { get; set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00017A7B File Offset: 0x00015C7B
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x00017A83 File Offset: 0x00015C83
		[DisplayName("Response type")]
		public string ResponseType { get; set; } = "code id_token";

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00017A8C File Offset: 0x00015C8C
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x00017A94 File Offset: 0x00015C94
		[DisplayName("ClaimForRoles")]
		public string ClaimForRoles { get; set; } = "http://schemas.xmlsoap.org/claims/Group";

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00017A9D File Offset: 0x00015C9D
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x00017AA5 File Offset: 0x00015CA5
		[DisplayName("MetadataAddress server url")]
		public string MetadataAddress { get; set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00017AAE File Offset: 0x00015CAE
		// (set) Token: 0x06000756 RID: 1878 RVA: 0x00017AB6 File Offset: 0x00015CB6
		[DisplayName("Groups Authorized")]
		public string GroupsAuthorized { get; set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x00017ABF File Offset: 0x00015CBF
		// (set) Token: 0x06000758 RID: 1880 RVA: 0x00017AC7 File Offset: 0x00015CC7
		[DisplayName("Thumbprint")]
		public string Thumbprint { get; set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00017AD0 File Offset: 0x00015CD0
		// (set) Token: 0x0600075A RID: 1882 RVA: 0x00017AD8 File Offset: 0x00015CD8
		[DisplayName("Audience (The token endpoint of your IdentityServer)")]
		public string Audience { get; set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00017AE1 File Offset: 0x00015CE1
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x00017AE9 File Offset: 0x00015CE9
		[DisplayName("ClaimForSub")]
		public string ClaimForSub { get; set; } = "sub";
	}
}
