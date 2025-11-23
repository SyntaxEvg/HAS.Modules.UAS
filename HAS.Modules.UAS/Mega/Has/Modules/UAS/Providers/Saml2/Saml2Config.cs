using Sustainsys.Saml2.Metadata;
using System;

namespace Mega.Has.Modules.UAS.Providers.Saml2
{
	// Token: 0x02000076 RID: 118
	public class Saml2Config : ProviderConfigBase, IProviderConfig
	{
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00010E01 File Offset: 0x0000F001
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x00010E09 File Offset: 0x0000F009
		public string ModulePath { get; set; } = "AuthServices";

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00010E12 File Offset: 0x0000F012
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00010E1A File Offset: 0x0000F01A
		public string EntityId { get; set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00010E23 File Offset: 0x0000F023
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00010E2B File Offset: 0x0000F02B
		public string AuthenticateRequestSigningBehavior { get; set; } = "IfIdpWantAuthnRequestsSigned";

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00010E34 File Offset: 0x0000F034
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00010E3C File Offset: 0x0000F03C
		public bool AllowUnsolicitedAuthnResponse { get; set; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00010E45 File Offset: 0x0000F045
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00010E4D File Offset: 0x0000F04D
		public string MetadataLocation { get; set; } = "";

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00010E56 File Offset: 0x0000F056
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00010E5E File Offset: 0x0000F05E
		public string RequestedAttributes { get; set; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00010E67 File Offset: 0x0000F067
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x00010E6F File Offset: 0x0000F06F
		public string CertificateName { get; set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00010E78 File Offset: 0x0000F078
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00010E80 File Offset: 0x0000F080
		public UasOrganization Organization { get; set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00010E89 File Offset: 0x0000F089
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x00010E91 File Offset: 0x0000F091
		public bool WantAssertionSigned { get; set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00010E9A File Offset: 0x0000F09A
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00010EA2 File Offset: 0x0000F0A2
		public ContactPerson ContactPerson { get; set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00010EAB File Offset: 0x0000F0AB
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00010EB3 File Offset: 0x0000F0B3
		public string BindingType { get; set; } = "HttpPost";

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00010EBC File Offset: 0x0000F0BC
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00010EC4 File Offset: 0x0000F0C4
		public string MinIncomingSigningAlgorithm { get; set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00010ECD File Offset: 0x0000F0CD
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00010ED5 File Offset: 0x0000F0D5
		public string OutboundSigningAlgorithm { get; set; } = "";

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00010EDE File Offset: 0x0000F0DE
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00010EE6 File Offset: 0x0000F0E6
		public bool ValidateCertificates { get; set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00010EEF File Offset: 0x0000F0EF
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00010EF7 File Offset: 0x0000F0F7
		public bool WantAuthnRequestsSigned { get; set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00010F00 File Offset: 0x0000F100
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00010F08 File Offset: 0x0000F108
		public string CertificateUse { get; set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00010F11 File Offset: 0x0000F111
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00010F19 File Offset: 0x0000F119
		public string GroupsAuthorized { get; set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00010F22 File Offset: 0x0000F122
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00010F2A File Offset: 0x0000F12A
		public string ClaimForSub { get; set; }
	}
}
