using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000A1 RID: 161
	public class InputAccessTokenViewModel
	{
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x000174AB File Offset: 0x000156AB
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x000174B3 File Offset: 0x000156B3
		[DisplayName("Token name")]
		[RegularExpression("[-a-zA-Z0-9]*", ErrorMessage = "Can contains only alphanumeric or -")]
		[Required]
		public string TokenName { get; set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x000174BC File Offset: 0x000156BC
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x000174C4 File Offset: 0x000156C4
		[DisplayName("Token Description")]
		public string Description { get; set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x000174CD File Offset: 0x000156CD
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x000174D5 File Offset: 0x000156D5
		[DisplayName("Token password")]
		[Required]
		public string Password { get; set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x000174DE File Offset: 0x000156DE
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x000174E6 File Offset: 0x000156E6
		[DisplayName("Current admin password")]
		[Required]
		public string CurrentAdminPassword { get; set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x000174EF File Offset: 0x000156EF
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x000174F7 File Offset: 0x000156F7
		[DisplayName("Expiration date")]
		public string ExpirationDate { get; set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00017500 File Offset: 0x00015700
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x00017508 File Offset: 0x00015708
		public string CanOpenSession { get; set; } = "N";

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00017511 File Offset: 0x00015711
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x00017519 File Offset: 0x00015719
		public RolesViewModel Roles { get; set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00017522 File Offset: 0x00015722
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x0001752A File Offset: 0x0001572A
		[DisplayName("HOPEX Environment")]
		public string EnvironmentId { get; set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00017533 File Offset: 0x00015733
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x0001753B File Offset: 0x0001573B
		[DisplayName("HOPEX Person")]
		public string UserName { get; set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00017544 File Offset: 0x00015744
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x0001754C File Offset: 0x0001574C
		public string UserId { get; set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00017555 File Offset: 0x00015755
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x0001755D File Offset: 0x0001575D
		public string AssignableElementId { get; set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00017566 File Offset: 0x00015766
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x0001756E File Offset: 0x0001576E
		public string Login { get; set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00017577 File Offset: 0x00015777
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0001757F File Offset: 0x0001577F
		public string GuiLanguageId { get; set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00017588 File Offset: 0x00015788
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x00017590 File Offset: 0x00015790
		public string DataLanguageId { get; set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00017599 File Offset: 0x00015799
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x000175A1 File Offset: 0x000157A1
		[DisplayName("HOPEX Profile")]
		public string ProfileId { get; set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x000175AA File Offset: 0x000157AA
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x000175B2 File Offset: 0x000157B2
		[DisplayName("HOPEX Repository Identifier")]
		public string RepositoryId { get; set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x000175BB File Offset: 0x000157BB
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x000175C3 File Offset: 0x000157C3
		[DisplayName("Session mode")]
		public string SessionMode { get; set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x000175CC File Offset: 0x000157CC
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x000175D4 File Offset: 0x000157D4
		public Dictionary<string, string> SessionModes { get; set; } = new Dictionary<string, string>
		{
			{ "MS", "Multi" },
			{ "SS", "Single" }
		};

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x000175DD File Offset: 0x000157DD
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x000175E5 File Offset: 0x000157E5
		[DisplayName("Connection mode")]
		public string ConnectionMode { get; set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x000175EE File Offset: 0x000157EE
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x000175F6 File Offset: 0x000157F6
		public Dictionary<string, string> ConnectionModes { get; set; } = new Dictionary<string, string>
		{
			{ "RW", "Read/Write" },
			{ "RO", "Read only" }
		};

		// Token: 0x040004E9 RID: 1257
		public int Id;
	}
}
