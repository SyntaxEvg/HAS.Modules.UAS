using System;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000A6 RID: 166
	public class ClientViewModel
	{
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x000178FE File Offset: 0x00015AFE
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x00017906 File Offset: 0x00015B06
		public string Id { get; set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x0001790F File Offset: 0x00015B0F
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x00017917 File Offset: 0x00015B17
		public string ClientId { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00017920 File Offset: 0x00015B20
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x00017928 File Offset: 0x00015B28
		public string ClientName { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00017931 File Offset: 0x00015B31
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x00017939 File Offset: 0x00015B39
		public string Description { get; set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00017942 File Offset: 0x00015B42
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x0001794A File Offset: 0x00015B4A
		public bool NonEditable { get; set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00017953 File Offset: 0x00015B53
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x0001795B File Offset: 0x00015B5B
		public bool Enabled { get; set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00017964 File Offset: 0x00015B64
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x0001796C File Offset: 0x00015B6C
		public string ClientUri { get; set; }
	}
}
