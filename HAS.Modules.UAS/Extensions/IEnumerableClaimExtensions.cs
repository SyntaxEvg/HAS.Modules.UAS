using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace HAS.Modules.UAS.Extensions
{
	// Token: 0x020000CC RID: 204
	public static class IEnumerableClaimExtensions
	{
		// Token: 0x06000853 RID: 2131 RVA: 0x00019454 File Offset: 0x00017654
		public static string SerializeToString(this IEnumerable<Claim> claims)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Claim claim in claims)
			{
				stringBuilder.Append("{").Append(claim.ToString()).Append("}");
			}
			return stringBuilder.ToString();
		}
	}
}
