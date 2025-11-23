using System;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HAS.Modules.UAS.Migrations.ApplicationDb
{
	// Token: 0x020000C6 RID: 198
	[DbContext(typeof(ApplicationDbContext))]
	[Migration("20240311145607_RemoveSecrets")]
	public class RemoveSecrets : Migration
	{
		// Token: 0x0600083D RID: 2109 RVA: 0x00018E40 File Offset: 0x00017040
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.Sql("\r\nIF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Clients')  \r\nBEGIN  \r\nupdate dbo.Clients set RequireClientSecret = 0 where ClientId in ('has.console', 'has', 'has.uas')\r\nEND \r\n", false);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00018E4F File Offset: 0x0001704F
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.Sql("update dbo.Clients set RequireClientSecret = 1 where ClientId in ('has.console', 'has', 'has.uas')", false);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00018E60 File Offset: 0x00017060
		protected override void BuildTargetModel(ModelBuilder modelBuilder)
		{
			modelBuilder.HasAnnotation("ProductVersion", "6.0.18").HasAnnotation("Relational:MaxIdentifierLength", 128);
			SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder, 1L, 1);
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessToken", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
				SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("ExpirationDate"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Kind"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Password").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("PasswordExpirationDate"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ProviderName").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SubjectId").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TokenName"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("UserName").HasMaxLength(200), "nvarchar(200)");
				b.HasKey(new string[] { "Id" });
				b.ToTable("AccessTokens");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessTokenClaim", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
				SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AccessTokenId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("TokenId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").IsRequired(true).HasMaxLength(250), "nvarchar(250)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value").IsRequired(true).HasMaxLength(2000), "nvarchar(2000)");
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "AccessTokenId" });
				b.ToTable("AccessTokenClaims");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.ExternalProvider", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
				SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AuthenticationScheme"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Configuration"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DisplayName").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Enabled"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("IconName"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsLocale"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").HasMaxLength(200), "nvarchar(200)");
				b.HasKey(new string[] { "Id" });
				b.ToTable("ExternalProviders");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.OldPassword", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
				SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AccessTokenId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreationDate"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Password"), "nvarchar(max)");
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "AccessTokenId" });
				b.ToTable("OldPasswords");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
				SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").HasMaxLength(200), "nvarchar(200)");
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "Email" });
				b.ToTable("ContactPerson");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
				SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DisplayName").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Language").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").HasMaxLength(200), "nvarchar(200)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Url").HasMaxLength(200), "nvarchar(200)");
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "Email" });
				b.ToTable("Organization");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessTokenClaim", delegate(EntityTypeBuilder b)
			{
				b.HasOne("Mega.Has.Modules.UAS.Models.AccessToken", "AccessToken").WithMany("UserClaims").HasForeignKey(new string[] { "AccessTokenId" })
					.OnDelete(DeleteBehavior.Cascade)
                    .IsRequired(true);
				b.Navigation("AccessToken");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessToken", delegate(EntityTypeBuilder b)
			{
				b.Navigation("UserClaims");
			});
		}
	}
}
