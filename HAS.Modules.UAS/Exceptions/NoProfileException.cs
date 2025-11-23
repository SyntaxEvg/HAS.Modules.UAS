using System;
using System.Runtime.Serialization;

namespace HAS.Modules.UAS.Exceptions
{
	// Token: 0x020000CF RID: 207
	public class NoProfileException : Exception
	{
		// Token: 0x0600085A RID: 2138 RVA: 0x00019968 File Offset: 0x00017B68
		public NoProfileException()
		{
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00019970 File Offset: 0x00017B70
		public NoProfileException(string message)
			: base(message)
		{
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00019979 File Offset: 0x00017B79
		public NoProfileException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00019983 File Offset: 0x00017B83
		protected NoProfileException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
