using System;
using Microsoft.EntityFrameworkCore;

namespace Mega.Has.Modules.UAS.Stores
{
	// Token: 0x02000061 RID: 97
	public class ApplicationDbOptions
	{
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0000FD5A File Offset: 0x0000DF5A
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x0000FD62 File Offset: 0x0000DF62
		public Action<IServiceProvider, DbContextOptionsBuilder> ResolveDbContextOptions { get; set; }
	}
}
