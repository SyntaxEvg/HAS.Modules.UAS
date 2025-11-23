using System;
using System.Collections.Generic;
using System.Linq;
using Easy_Password_Validator.Interfaces;

namespace Mega.Has.Modules.UAS.Hopex
{
	// Token: 0x0200009B RID: 155
	internal sealed class TestReservedWords : IPasswordTest
	{
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00016697 File Offset: 0x00014897
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0001669F File Offset: 0x0001489F
		public int ScoreModifier { get; set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x000166A8 File Offset: 0x000148A8
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x000166B0 File Offset: 0x000148B0
		public string FailureMessage { get; set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x000166B9 File Offset: 0x000148B9
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x000166C1 File Offset: 0x000148C1
		public IPasswordRequirements Settings { get; set; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x000166CA File Offset: 0x000148CA
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x000166D2 File Offset: 0x000148D2
		public IEnumerable<string> BadList { get; set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x000166DB File Offset: 0x000148DB
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x000166E3 File Offset: 0x000148E3
		public IEnumerable<string> ReservedWords { get; set; } = new string[] { "Hopex", "Mega", "Console", "Admin" };

		// Token: 0x0600067B RID: 1659 RVA: 0x000166EC File Offset: 0x000148EC
		public TestReservedWords(IEnumerable<string> contextualWords)
		{
			this.ReservedWords = this.ReservedWords.Concat(from cw in contextualWords.SelectMany((string cw) => cw.Split(new char[] { '/', '-', '.', '_', ' ' }))
				where cw.Length > 3
				select cw);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00016788 File Offset: 0x00014988
		public bool TestAndScore(string password)
		{
			this.FailureMessage = null;
			this.ScoreModifier = 0;
			if (this.ReservedWords.Any((string rw) => password.Contains(rw, StringComparison.OrdinalIgnoreCase)))
			{
				this.FailureMessage = "Must not rely of contextual words";
				return false;
			}
			return true;
		}

		// Token: 0x040004C3 RID: 1219
		private const int SmallWordsLength = 3;
	}
}
