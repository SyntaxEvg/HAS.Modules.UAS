using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000A5 RID: 165
	public class ClientInputViewModel
	{
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00017818 File Offset: 0x00015A18
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x00017820 File Offset: 0x00015A20
		[DisplayName("Client Type")]
		[JsonIgnore]
		public IEnumerable<SelectListItem> ClientTypes { get; set; } = new List<SelectListItem>();

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00017829 File Offset: 0x00015A29
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x00017831 File Offset: 0x00015A31
		[Required]
		public string ClientTypeId { get; set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0001783A File Offset: 0x00015A3A
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x00017842 File Offset: 0x00015A42
		[DisplayName("Client Identifier")]
		[Required]
		public string ClientId { get; set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x0001784B File Offset: 0x00015A4B
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x00017853 File Offset: 0x00015A53
		[DisplayName("Client Name")]
		[Required]
		public string ClientName { get; set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x0001785C File Offset: 0x00015A5C
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x00017864 File Offset: 0x00015A64
		[DisplayName("Client password")]
		public string ClientSecret { get; set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x0001786D File Offset: 0x00015A6D
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x00017875 File Offset: 0x00015A75
		[Required]
		[DisplayName("Description")]
		public string Description { get; set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x0001787E File Offset: 0x00015A7E
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x00017886 File Offset: 0x00015A86
		[DisplayName("Active")]
		public bool Enabled { get; set; } = true;

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x0001788F File Offset: 0x00015A8F
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x00017897 File Offset: 0x00015A97
		[DisplayName("Scopes")]
		public string Scopes { get; set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x000178A0 File Offset: 0x00015AA0
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x000178A8 File Offset: 0x00015AA8
		[DisplayName("PathPrefix")]
		public string ClientUri { get; set; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x000178B1 File Offset: 0x00015AB1
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x000178B9 File Offset: 0x00015AB9
		[DisplayName("Allowed Cors origins")]
		public string Cors { get; set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x000178C2 File Offset: 0x00015AC2
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x000178CA File Offset: 0x00015ACA
		public int Id { get; set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x000178D3 File Offset: 0x00015AD3
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x000178DB File Offset: 0x00015ADB
		public bool IsAttached { get; set; }
	}
}
