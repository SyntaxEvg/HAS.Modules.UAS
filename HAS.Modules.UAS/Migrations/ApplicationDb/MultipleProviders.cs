using System;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HAS.Modules.UAS.Migrations.ApplicationDb
{
	// Token: 0x020000C3 RID: 195
	[DbContext(typeof(ApplicationDbContext))]
	[Migration("20211102091321_MultipleProviders")]
	public class MultipleProviders : Migration
	{
		// Token: 0x06000831 RID: 2097 RVA: 0x00018874 File Offset: 0x00016A74
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.AddColumn<string>("Configuration", "ExternalProviders", null, null, null, false, null, true, null, null, null, null, null, null, null, null, null);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x000188D1 File Offset: 0x00016AD1
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropColumn("Configuration", "ExternalProviders", null);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000188E8 File Offset: 0x00016AE8
		protected override void BuildTargetModel(ModelBuilder modelBuilder)
		{
			modelBuilder.HasAnnotation("ProductVersion", "3.1.9").HasAnnotation("Relational:MaxIdentifierLength", 128).HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessToken", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("ExpirationDate"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Kind"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Password"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ProviderName"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SubjectId"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TokenName"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("UserName"), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "AccessTokens");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessTokenClaim", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AccessTokenId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("TokenId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value").IsRequired(true), "nvarchar(2000)").HasMaxLength(2000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "AccessTokenId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "AccessTokenClaims");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.ExternalProvider", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AuthenticationScheme"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClaimForRoles"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Configuration"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DisplayName"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Enabled"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("IconName"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsLocale"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("WindowsRole"), "nvarchar(max)");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("WindowsSourceIdentifier"), "nvarchar(max)");
				b.HasKey(new string[] { "Id" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ExternalProviders");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type"), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "Email" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ContactPerson");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DisplayName"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Language"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Url"), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "Email" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "Organization");
			});
			modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessTokenClaim", delegate(EntityTypeBuilder b)
			{
				b.HasOne("Mega.Has.Modules.UAS.Models.AccessToken", "AccessToken").WithMany("UserClaims").HasForeignKey(new string[] { "AccessTokenId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
		}
	}
}
