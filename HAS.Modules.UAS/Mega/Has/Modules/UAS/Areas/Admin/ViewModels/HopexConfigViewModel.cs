using System;
using System.ComponentModel;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000A8 RID: 168
	public class HopexConfigViewModel
	{
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x00017996 File Offset: 0x00015B96
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x0001799E File Offset: 0x00015B9E
		[DisplayName("Is enabled")]
		public bool Enabled { get; set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x000179A7 File Offset: 0x00015BA7
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x000179AF File Offset: 0x00015BAF
		[DisplayName("Is hidden")]
		public bool Hidden { get; set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x000179B8 File Offset: 0x00015BB8
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x000179C0 File Offset: 0x00015BC0
		public string DisplayName { get; set; }
	}
}
