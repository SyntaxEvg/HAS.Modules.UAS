using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000AA RID: 170
	public class Saml2ConfigViewModel
	{
		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00017B49 File Offset: 0x00015D49
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x00017B51 File Offset: 0x00015D51
		public string PublicOrigin { get; set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00017B5A File Offset: 0x00015D5A
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x00017B62 File Offset: 0x00015D62
		[DisplayName("Active")]
		public bool Enabled { get; set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x00017B6B File Offset: 0x00015D6B
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x00017B73 File Offset: 0x00015D73
		[Required]
		[DisplayName("Display name")]
		public string DisplayName { get; set; } = "Saml2";

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00017B7C File Offset: 0x00015D7C
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x00017B84 File Offset: 0x00015D84
		public string ModulePath { get; set; } = "AuthServices";

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00017B8D File Offset: 0x00015D8D
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x00017B95 File Offset: 0x00015D95
		[DisplayName("Groups Authorized")]
		public string GroupsAuthorized { get; set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x00017B9E File Offset: 0x00015D9E
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x00017BA6 File Offset: 0x00015DA6
		[DisplayName("Entity Identifier")]
		public string EntityId { get; set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00017BAF File Offset: 0x00015DAF
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x00017BB7 File Offset: 0x00015DB7
		[DisplayName("Authenticate Request Signing Behavior")]
		public string AuthenticateRequestSigningBehavior { get; set; } = "IfIdpWantAuthnRequestsSigned";

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00017BC0 File Offset: 0x00015DC0
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x00017BC8 File Offset: 0x00015DC8
		[DisplayName("Allow unsolicited AuthnResponse")]
		public bool AllowUnsolicitedAuthnResponse { get; set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00017BD1 File Offset: 0x00015DD1
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x00017BD9 File Offset: 0x00015DD9
		[DisplayName("Metadata location")]
		public string MetadataLocation { get; set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00017BE2 File Offset: 0x00015DE2
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x00017BEA File Offset: 0x00015DEA
		[DisplayName("Certificate friendly name")]
		public string CertificateName { get; set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x00017BF3 File Offset: 0x00015DF3
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x00017BFB File Offset: 0x00015DFB
		[DisplayName("Want assertion signed")]
		public bool WantAssertionSigned { get; set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00017C04 File Offset: 0x00015E04
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x00017C0C File Offset: 0x00015E0C
		public string BindingType { get; set; } = "HttpPost";

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x00017C15 File Offset: 0x00015E15
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x00017C1D File Offset: 0x00015E1D
		[DisplayName("Mininum incoming signing algorithm")]
		public string MinIncomingSigningAlgorithm { get; set; } = "SHA1";

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00017C26 File Offset: 0x00015E26
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x00017C2E File Offset: 0x00015E2E
		[DisplayName("Outbound signing algorithm")]
		public string OutboundSigningAlgorithm { get; set; } = "SHA256";

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x00017C37 File Offset: 0x00015E37
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x00017C3F File Offset: 0x00015E3F
		[DisplayName("Validate certificates")]
		public bool ValidateCertificates { get; set; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x00017C48 File Offset: 0x00015E48
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x00017C50 File Offset: 0x00015E50
		[DisplayName("Want AuthnRequests signed")]
		public bool WantAuthnRequestsSigned { get; set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00017C59 File Offset: 0x00015E59
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x00017C61 File Offset: 0x00015E61
		[DisplayName("Certificate use")]
		public string CertificateUse { get; set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00017C6A File Offset: 0x00015E6A
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x00017C72 File Offset: 0x00015E72
		[DisplayName("Email")]
		public string ContactEmail { get; set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x00017C7B File Offset: 0x00015E7B
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x00017C83 File Offset: 0x00015E83
		[DisplayName("Type")]
		public string ContactType { get; set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00017C8C File Offset: 0x00015E8C
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x00017C94 File Offset: 0x00015E94
		[DisplayName("Name")]
		public string OrganizationName { get; set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x00017C9D File Offset: 0x00015E9D
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x00017CA5 File Offset: 0x00015EA5
		[DisplayName("Email")]
		public string OrganizationEmail { get; set; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x00017CAE File Offset: 0x00015EAE
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x00017CB6 File Offset: 0x00015EB6
		[DisplayName("Url")]
		public string OrganizationUrl { get; set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x00017CBF File Offset: 0x00015EBF
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x00017CC7 File Offset: 0x00015EC7
		[DisplayName("ClaimForRoles")]
		public string ClaimForRoles { get; set; } = "http://schemas.xmlsoap.org/claims/Group";

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00017CD0 File Offset: 0x00015ED0
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x00017CD8 File Offset: 0x00015ED8
		[DisplayName("ClaimForSub")]
		public string ClaimForSub { get; set; } = "sub";

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00017CE1 File Offset: 0x00015EE1
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x00017CE9 File Offset: 0x00015EE9
		public int Id { get; set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00017CF2 File Offset: 0x00015EF2
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x00017CFA File Offset: 0x00015EFA
		public IEnumerable<SelectListItem> SigningBehaviors { get; set; } = new List<SelectListItem>();

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x00017D03 File Offset: 0x00015F03
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x00017D0B File Offset: 0x00015F0B
		public IEnumerable<SelectListItem> SigninAlgorithms { get; set; } = new List<SelectListItem>();

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x00017D14 File Offset: 0x00015F14
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x00017D1C File Offset: 0x00015F1C
		public IEnumerable<SelectListItem> CertificateUses { get; set; } = new List<SelectListItem>();

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x00017D25 File Offset: 0x00015F25
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x00017D2D File Offset: 0x00015F2D
		public IEnumerable<SelectListItem> ContactTypes { get; set; } = new List<SelectListItem>();
	}
}
