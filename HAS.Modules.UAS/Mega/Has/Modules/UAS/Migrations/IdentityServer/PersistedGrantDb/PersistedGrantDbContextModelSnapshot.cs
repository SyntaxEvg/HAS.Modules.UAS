using System;
using IdentityServer4.EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mega.Has.Modules.UAS.Migrations.IdentityServer.PersistedGrantDb
{
	// Token: 0x0200008F RID: 143
	[DbContext(typeof(PersistedGrantDbContext))]
	internal class PersistedGrantDbContextModelSnapshot : ModelSnapshot
	{
		// Token: 0x06000648 RID: 1608 RVA: 0x0001323C File Offset: 0x0001143C
		protected override void BuildModel(ModelBuilder modelBuilder)
		{
			modelBuilder.HasAnnotation("ProductVersion", "3.1.9").HasAnnotation("Relational:MaxIdentifierLength", 128).HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.DeviceFlowCodes", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("UserCode"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClientId").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreationTime"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Data").IsRequired(true), "nvarchar(max)").HasMaxLength(50000);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DeviceCode").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("Expiration").IsRequired(true), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SessionId"), "nvarchar(100)").HasMaxLength(100);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SubjectId"), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "UserCode" });
				b.HasIndex(new string[] { "DeviceCode" }).IsUnique(true);
				b.HasIndex(new string[] { "Expiration" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "DeviceCodes");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.PersistedGrant", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Key"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClientId").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("ConsumedTime"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreationTime"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Data").IsRequired(true), "nvarchar(max)").HasMaxLength(50000);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("Expiration"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SessionId"), "nvarchar(100)").HasMaxLength(100);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SubjectId"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").IsRequired(true), "nvarchar(50)").HasMaxLength(50);
				b.HasKey(new string[] { "Key" });
				b.HasIndex(new string[] { "Expiration" });
				b.HasIndex(new string[] { "SubjectId", "ClientId", "Type" });
				b.HasIndex(new string[] { "SubjectId", "SessionId", "Type" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "PersistedGrants");
			});
		}
	}
}
