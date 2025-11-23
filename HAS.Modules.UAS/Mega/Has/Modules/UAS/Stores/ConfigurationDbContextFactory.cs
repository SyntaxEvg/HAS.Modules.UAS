using System;
using IdentityServer4.EntityFramework.DbContexts;
using IdentityServer4.EntityFramework.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Mega.Has.Modules.UAS.Stores
{
	// Token: 0x02000064 RID: 100
	public class ConfigurationDbContextFactory : IDesignTimeDbContextFactory<ConfigurationDbContext>
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x0000FF44 File Offset: 0x0000E144
		public ConfigurationDbContext CreateDbContext(string[] args)
		{
			DbContextOptionsBuilder<ConfigurationDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<ConfigurationDbContext>();
			SqlServerDbContextOptionsExtensions.UseSqlServer<ConfigurationDbContext>(dbContextOptionsBuilder, ".\\sqlexpress", delegate(SqlServerDbContextOptionsBuilder x)
			{
				x.MigrationsAssembly(typeof(Startup).Assembly.GetName().Name);
				x.MigrationsHistoryTable("_uasConfigurationMigrationsHistory", null);
				x.UseQuerySplittingBehavior(0);
			});
			return new ConfigurationDbContext(dbContextOptionsBuilder.Options, new ConfigurationStoreOptions());
		}
	}
}
