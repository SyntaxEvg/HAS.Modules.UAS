using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000A3 RID: 163
	public class InputApiKeyViewModel
	{
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x000176AF File Offset: 0x000158AF
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x000176B7 File Offset: 0x000158B7
		[DisplayName("Token name")]
		[Required]
		public string TokenName { get; set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x000176C0 File Offset: 0x000158C0
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x000176C8 File Offset: 0x000158C8
		[DisplayName("Token Description")]
		public string Description { get; set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x000176D1 File Offset: 0x000158D1
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x000176D9 File Offset: 0x000158D9
		[DisplayName("Expiration date")]
		public string ExpirationDate { get; set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x000176E2 File Offset: 0x000158E2
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x000176EA File Offset: 0x000158EA
		public string Password { get; set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x000176F3 File Offset: 0x000158F3
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x000176FB File Offset: 0x000158FB
		[DisplayName("HOPEX Environment")]
		public string EnvironmentId { get; set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00017704 File Offset: 0x00015904
		// (set) Token: 0x060006EC RID: 1772 RVA: 0x0001770C File Offset: 0x0001590C
		[DisplayName("HOPEX Person")]
		public string UserName { get; set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x00017715 File Offset: 0x00015915
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x0001771D File Offset: 0x0001591D
		public string UserId { get; set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00017726 File Offset: 0x00015926
		// (set) Token: 0x060006F0 RID: 1776 RVA: 0x0001772E File Offset: 0x0001592E
		public string AssignableElementId { get; set; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00017737 File Offset: 0x00015937
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0001773F File Offset: 0x0001593F
		public string Login { get; set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00017748 File Offset: 0x00015948
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x00017750 File Offset: 0x00015950
		public string GuiLanguageId { get; set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00017759 File Offset: 0x00015959
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x00017761 File Offset: 0x00015961
		public string DataLanguageId { get; set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x0001776A File Offset: 0x0001596A
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x00017772 File Offset: 0x00015972
		[DisplayName("HOPEX Profile")]
		public string ProfileId { get; set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x0001777B File Offset: 0x0001597B
		// (set) Token: 0x060006FA RID: 1786 RVA: 0x00017783 File Offset: 0x00015983
		[DisplayName("HOPEX Repository Identifier")]
		public string RepositoryId { get; set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x0001778C File Offset: 0x0001598C
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x00017794 File Offset: 0x00015994
		[DisplayName("Connection mode")]
		public string ConnectionMode { get; set; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x0001779D File Offset: 0x0001599D
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x000177A5 File Offset: 0x000159A5
		[DisplayName("Session mode")]
		public string SessionMode { get; set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x000177AE File Offset: 0x000159AE
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x000177B6 File Offset: 0x000159B6
		public string CanOpenSession { get; set; } = "N";

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x000177BF File Offset: 0x000159BF
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x000177C7 File Offset: 0x000159C7
		public RolesViewModel Roles { get; internal set; } = new RolesViewModel();

		// Token: 0x04000501 RID: 1281
		public int Id;
	}
}
