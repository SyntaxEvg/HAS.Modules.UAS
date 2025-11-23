using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Mega.Has.Modules.UAS.Stores
{
	// Token: 0x02000063 RID: 99
	public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x0000FEF0 File Offset: 0x0000E0F0
		public ApplicationDbContext CreateDbContext(string[] args)
		{
			DbContextOptionsBuilder<ApplicationDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
			SqlServerDbContextOptionsExtensions.UseSqlServer<ApplicationDbContext>(dbContextOptionsBuilder, ".\\sqlexpress", delegate(SqlServerDbContextOptionsBuilder sql)
			{
				sql.MigrationsHistoryTable("_ApplicationMigrationsHistory", null).UseQuerySplittingBehavior(0);
			});
			return new ApplicationDbContext(dbContextOptionsBuilder.Options);
		}
	}
}
