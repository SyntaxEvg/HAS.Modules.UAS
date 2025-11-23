using System;
using System.Collections.Generic;
using IdentityServer4.EntityFramework.Entities;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x0200008B RID: 139
	public class UasClient
	{
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001288F File Offset: 0x00010A8F
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00012897 File Offset: 0x00010A97
		public int Id { get; set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x000128A0 File Offset: 0x00010AA0
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x000128A8 File Offset: 0x00010AA8
		public bool Enabled { get; set; } = true;

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000128B1 File Offset: 0x00010AB1
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x000128B9 File Offset: 0x00010AB9
		public string ClientId { get; set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x000128C2 File Offset: 0x00010AC2
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x000128CA File Offset: 0x00010ACA
		public string ProtocolType { get; set; } = "oidc";

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x000128D3 File Offset: 0x00010AD3
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x000128DB File Offset: 0x00010ADB
		public string ClientSecret { get; set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x000128E4 File Offset: 0x00010AE4
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x000128EC File Offset: 0x00010AEC
		public bool RequireClientSecret { get; set; } = true;

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x000128F5 File Offset: 0x00010AF5
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x000128FD File Offset: 0x00010AFD
		public string ClientName { get; set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x00012906 File Offset: 0x00010B06
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0001290E File Offset: 0x00010B0E
		public string Description { get; set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00012917 File Offset: 0x00010B17
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x0001291F File Offset: 0x00010B1F
		public string ClientUri { get; set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00012928 File Offset: 0x00010B28
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x00012930 File Offset: 0x00010B30
		public string LogoUri { get; set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00012939 File Offset: 0x00010B39
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x00012941 File Offset: 0x00010B41
		public bool RequireConsent { get; set; } = true;

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0001294A File Offset: 0x00010B4A
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x00012952 File Offset: 0x00010B52
		public bool AllowRememberConsent { get; set; } = true;

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0001295B File Offset: 0x00010B5B
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00012963 File Offset: 0x00010B63
		public bool AlwaysIncludeUserClaimsInIdToken { get; set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0001296C File Offset: 0x00010B6C
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x00012974 File Offset: 0x00010B74
		public bool RequirePkce { get; set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0001297D File Offset: 0x00010B7D
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x00012985 File Offset: 0x00010B85
		public bool AllowPlainTextPkce { get; set; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001298E File Offset: 0x00010B8E
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00012996 File Offset: 0x00010B96
		public bool AllowAccessTokensViaBrowser { get; set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001299F File Offset: 0x00010B9F
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x000129A7 File Offset: 0x00010BA7
		public string RedirectUris { get; set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x000129B0 File Offset: 0x00010BB0
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x000129B8 File Offset: 0x00010BB8
		public string PostLogoutRedirectUris { get; set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x000129C1 File Offset: 0x00010BC1
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x000129C9 File Offset: 0x00010BC9
		public string FrontChannelLogoutUri { get; set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x000129D2 File Offset: 0x00010BD2
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x000129DA File Offset: 0x00010BDA
		public bool FrontChannelLogoutSessionRequired { get; set; } = true;

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x000129E3 File Offset: 0x00010BE3
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x000129EB File Offset: 0x00010BEB
		public string BackChannelLogoutUri { get; set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x000129F4 File Offset: 0x00010BF4
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x000129FC File Offset: 0x00010BFC
		public bool BackChannelLogoutSessionRequired { get; set; } = true;

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00012A05 File Offset: 0x00010C05
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x00012A0D File Offset: 0x00010C0D
		public bool AllowOfflineAccess { get; set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00012A16 File Offset: 0x00010C16
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00012A1E File Offset: 0x00010C1E
		public string AllowedScopes { get; set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00012A27 File Offset: 0x00010C27
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x00012A2F File Offset: 0x00010C2F
		public int IdentityTokenLifetime { get; set; } = 300;

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00012A38 File Offset: 0x00010C38
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x00012A40 File Offset: 0x00010C40
		public int AccessTokenLifetime { get; set; } = 3600;

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00012A49 File Offset: 0x00010C49
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00012A51 File Offset: 0x00010C51
		public int AuthorizationCodeLifetime { get; set; } = 300;

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00012A5A File Offset: 0x00010C5A
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00012A62 File Offset: 0x00010C62
		public int? ConsentLifetime { get; set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00012A6B File Offset: 0x00010C6B
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x00012A73 File Offset: 0x00010C73
		public int AbsoluteRefreshTokenLifetime { get; set; } = 2592000;

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00012A7C File Offset: 0x00010C7C
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x00012A84 File Offset: 0x00010C84
		public int SlidingRefreshTokenLifetime { get; set; } = 1296000;

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00012A8D File Offset: 0x00010C8D
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x00012A95 File Offset: 0x00010C95
		public int RefreshTokenUsage { get; set; } = 1;

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x00012A9E File Offset: 0x00010C9E
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x00012AA6 File Offset: 0x00010CA6
		public bool UpdateAccessTokenClaimsOnRefresh { get; set; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00012AAF File Offset: 0x00010CAF
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x00012AB7 File Offset: 0x00010CB7
		public int RefreshTokenExpiration { get; set; } = 1;

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x00012AC0 File Offset: 0x00010CC0
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x00012AC8 File Offset: 0x00010CC8
		public bool EnableLocalLogin { get; set; } = true;

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x00012AD1 File Offset: 0x00010CD1
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x00012AD9 File Offset: 0x00010CD9
		public List<ClientIdPRestriction> IdentityProviderRestrictions { get; set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00012AE2 File Offset: 0x00010CE2
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x00012AEA File Offset: 0x00010CEA
		public bool IncludeJwtId { get; set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00012AF3 File Offset: 0x00010CF3
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x00012AFB File Offset: 0x00010CFB
		public List<ClientClaim> Claims { get; set; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x00012B04 File Offset: 0x00010D04
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x00012B0C File Offset: 0x00010D0C
		public bool AlwaysSendClientClaims { get; set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00012B15 File Offset: 0x00010D15
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x00012B1D File Offset: 0x00010D1D
		public string ClientClaimsPrefix { get; set; } = "client_";

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00012B26 File Offset: 0x00010D26
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x00012B2E File Offset: 0x00010D2E
		public string PairWiseSubjectSalt { get; set; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00012B37 File Offset: 0x00010D37
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x00012B3F File Offset: 0x00010D3F
		public List<ClientCorsOrigin> AllowedCorsOrigins { get; set; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00012B48 File Offset: 0x00010D48
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x00012B50 File Offset: 0x00010D50
		public List<ClientProperty> Properties { get; set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00012B59 File Offset: 0x00010D59
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x00012B61 File Offset: 0x00010D61
		public DateTime Created { get; set; } = DateTime.UtcNow;

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x00012B6A File Offset: 0x00010D6A
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x00012B72 File Offset: 0x00010D72
		public DateTime? Updated { get; set; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00012B7B File Offset: 0x00010D7B
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00012B83 File Offset: 0x00010D83
		public DateTime? LastAccessed { get; set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00012B8C File Offset: 0x00010D8C
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x00012B94 File Offset: 0x00010D94
		public int? UserSsoLifetime { get; set; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x00012B9D File Offset: 0x00010D9D
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x00012BA5 File Offset: 0x00010DA5
		public string UserCodeType { get; set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x00012BAE File Offset: 0x00010DAE
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x00012BB6 File Offset: 0x00010DB6
		public int DeviceCodeLifetime { get; set; } = 300;

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x00012BBF File Offset: 0x00010DBF
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x00012BC7 File Offset: 0x00010DC7
		public bool NonEditable { get; set; }
	}
}
