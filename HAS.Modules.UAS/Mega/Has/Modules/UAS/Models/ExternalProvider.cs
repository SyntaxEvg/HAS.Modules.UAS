using System;
using System.Text.Json;
using Mega.Has.Commons;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x02000087 RID: 135
	public class ExternalProvider
	{
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000126D7 File Offset: 0x000108D7
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x000126DF File Offset: 0x000108DF
		public int Id { get; set; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x000126E8 File Offset: 0x000108E8
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x000126F0 File Offset: 0x000108F0
		public bool IsLocale { get; set; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x000126F9 File Offset: 0x000108F9
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x00012701 File Offset: 0x00010901
		public bool Enabled { get; set; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0001270A File Offset: 0x0001090A
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x00012712 File Offset: 0x00010912
		public string DisplayName { get; set; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0001271B File Offset: 0x0001091B
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x00012723 File Offset: 0x00010923
		public string AuthenticationScheme { get; set; }

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0001272C File Offset: 0x0001092C
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x00012734 File Offset: 0x00010934
		public string Type { get; set; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0001273D File Offset: 0x0001093D
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x00012745 File Offset: 0x00010945
		public string IconName { get; set; }

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001274E File Offset: 0x0001094E
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x00012756 File Offset: 0x00010956
		public string Configuration { get; set; }

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001275F File Offset: 0x0001095F
		public T GetConfiguration<T>() where T : new()
		{
			if (this.Configuration != null)
			{
				return JsonSerializer.Deserialize<T>(this.Configuration, JsonSerialization.Options);
			}
			return new T();
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001277F File Offset: 0x0001097F
		public void SetConfiguration<T>(T config)
		{
			this.Configuration = JsonSerializer.Serialize<T>(config, JsonSerialization.Options);
		}
	}
}
