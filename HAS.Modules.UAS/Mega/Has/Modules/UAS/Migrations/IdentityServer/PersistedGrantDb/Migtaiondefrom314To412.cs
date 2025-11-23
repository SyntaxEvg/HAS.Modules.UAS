using System;
using IdentityServer4.EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Mega.Has.Modules.UAS.Migrations.IdentityServer.PersistedGrantDb
{
	// Token: 0x0200008E RID: 142
	[DbContext(typeof(PersistedGrantDbContext))]
	[Migration("20211018201457_Migtaiondefrom3.1.4To4.1.2")]
	public class Migtaiondefrom314To412 : Migration
	{
		// Token: 0x06000644 RID: 1604 RVA: 0x00012F44 File Offset: 0x00011144
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			string text = "ConsumedTime";
			string text2 = "PersistedGrants";
			string text3 = null;
			bool? flag = null;
			int? num = null;
			bool flag2 = false;
			string text4 = null;
			bool flag3 = true;
			object obj = null;
			string text5 = null;
			string text6 = null;
			bool? flag4 = null;
			string text7 = null;
			string text8 = null;
			int? num2 = null;
			int? num3 = null;
			migrationBuilder.AddColumn<DateTime>(text, text2, text3, flag, num, flag2, text4, flag3, obj, text5, text6, flag4, text7, text8, num2, num3, null);
			string text9 = "Description";
			string text10 = "PersistedGrants";
			string text11 = null;
			num3 = new int?(200);
			migrationBuilder.AddColumn<string>(text9, text10, text11, null, num3, false, null, true, null, null, null, null, null, null, null, null, null);
			string text12 = "SessionId";
			string text13 = "PersistedGrants";
			string text14 = null;
			num3 = new int?(100);
			migrationBuilder.AddColumn<string>(text12, text13, text14, null, num3, false, null, true, null, null, null, null, null, null, null, null, null);
			string text15 = "Description";
			string text16 = "DeviceCodes";
			string text17 = null;
			num3 = new int?(200);
			migrationBuilder.AddColumn<string>(text15, text16, text17, null, num3, false, null, true, null, null, null, null, null, null, null, null, null);
			string text18 = "SessionId";
			string text19 = "DeviceCodes";
			string text20 = null;
			num3 = new int?(100);
			migrationBuilder.AddColumn<string>(text18, text19, text20, null, num3, false, null, true, null, null, null, null, null, null, null, null, null);
			migrationBuilder.CreateIndex("IX_PersistedGrants_SubjectId_SessionId_Type", "PersistedGrants", new string[] { "SubjectId", "SessionId", "Type" }, null, false, null);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00013120 File Offset: 0x00011320
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropIndex("IX_PersistedGrants_SubjectId_SessionId_Type", "PersistedGrants", null);
			migrationBuilder.DropColumn("ConsumedTime", "PersistedGrants", null);
			migrationBuilder.DropColumn("Description", "PersistedGrants", null);
			migrationBuilder.DropColumn("SessionId", "PersistedGrants", null);
			migrationBuilder.DropColumn("Description", "DeviceCodes", null);
			migrationBuilder.DropColumn("SessionId", "DeviceCodes", null);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001319C File Offset: 0x0001139C
		protected override void BuildTargetModel(ModelBuilder modelBuilder)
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
