using System;

namespace Mega.Has.Modules.UAS.Providers.Google
{
	// Token: 0x0200007C RID: 124
	public class OpenIdConfig : ProviderConfigBase, IProviderConfig
	{
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00011D06 File Offset: 0x0000FF06
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x00011D0E File Offset: 0x0000FF0E
		public string ClientId { get; set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00011D17 File Offset: 0x0000FF17
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x00011D1F File Offset: 0x0000FF1F
		public string ClientSecret { get; set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00011D28 File Offset: 0x0000FF28
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x00011D30 File Offset: 0x0000FF30
		public string CallBackPath { get; set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00011D39 File Offset: 0x0000FF39
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00011D41 File Offset: 0x0000FF41
		public string Scope { get; set; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00011D4A File Offset: 0x0000FF4A
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00011D52 File Offset: 0x0000FF52
		public string Authority { get; set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00011D5B File Offset: 0x0000FF5B
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x00011D63 File Offset: 0x0000FF63
		public string ResponseType { get; internal set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00011D6C File Offset: 0x0000FF6C
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00011D74 File Offset: 0x0000FF74
		public string MetadataAddress { get; set; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00011D7D File Offset: 0x0000FF7D
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00011D85 File Offset: 0x0000FF85
		public string GroupsAuthorized { get; set; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00011D8E File Offset: 0x0000FF8E
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x00011D96 File Offset: 0x0000FF96
		public string Thumbprint { get; set; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00011D9F File Offset: 0x0000FF9F
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00011DA7 File Offset: 0x0000FFA7
		public string Audience { get; set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00011DB0 File Offset: 0x0000FFB0
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x00011DB8 File Offset: 0x0000FFB8
		public string Issuer { get; set; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00011DC1 File Offset: 0x0000FFC1
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00011DC9 File Offset: 0x0000FFC9
		public string Proxy { get; set; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00011DD2 File Offset: 0x0000FFD2
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00011DDA File Offset: 0x0000FFDA
		public string ClaimForSub { get; set; }
	}
}
