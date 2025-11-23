using System;
using IdentityServer4.EntityFramework.DbContexts;
using IdentityServer4.EntityFramework.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Mega.Has.Modules.UAS.Stores
{
	// Token: 0x02000065 RID: 101
	public class PersistedGrantDbContextFactory : IDesignTimeDbContextFactory<PersistedGrantDbContext>
	{
		// Token: 0x0600048B RID: 1163 RVA: 0x0000FF9C File Offset: 0x0000E19C
		public PersistedGrantDbContext CreateDbContext(string[] args)
		{
			DbContextOptionsBuilder<PersistedGrantDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<PersistedGrantDbContext>();
			SqlServerDbContextOptionsExtensions.UseSqlServer<PersistedGrantDbContext>(dbContextOptionsBuilder, ".\\sqlexpress", delegate(SqlServerDbContextOptionsBuilder x)
			{
				x.MigrationsAssembly(typeof(Startup).Assembly.GetName().Name);
				x.MigrationsHistoryTable("_uasGrantMigrationsHistory", null);
				x.UseQuerySplittingBehavior(0);
			});
			return new PersistedGrantDbContext(dbContextOptionsBuilder.Options, new OperationalStoreOptions());
		}
	}
}
