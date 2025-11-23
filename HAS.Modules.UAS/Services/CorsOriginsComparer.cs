using System;
using System.Collections.Generic;

namespace HAS.Modules.UAS.Services
{
	// Token: 0x020000BB RID: 187
	public class CorsOriginsComparer : IEqualityComparer<string>
	{
		// Token: 0x0600081A RID: 2074 RVA: 0x0001850C File Offset: 0x0001670C
		public bool Equals(string x, string y)
		{
			bool flag = false;
			if (x != null && y != null)
			{
				x = x.TrimEnd('/');
				y = y.TrimEnd('/');
				flag = string.Compare(x, y, StringComparison.OrdinalIgnoreCase) == 0;
			}
			return flag;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00018542 File Offset: 0x00016742
		public int GetHashCode(string obj)
		{
			return 0;
		}
	}
}
