using System;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HAS.Modules.UAS.Migrations.ApplicationDb
{
    // Token: 0x020000C4 RID: 196
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20230427065610_PasswordExpirationDate")]
    public class PasswordExpirationDate : Migration
    {
        // Token: 0x06000835 RID: 2101 RVA: 0x00018A34 File Offset: 0x00016C34
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(name: "PasswordExpirationDate", table: "AccessTokens", type: "datetime2", nullable: true);
        }

        // Token: 0x06000836 RID: 2102 RVA: 0x00018A95 File Offset: 0x00016C95
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "PasswordExpirationDate", table: "AccessTokens");
        }

        // Token: 0x06000837 RID: 2103 RVA: 0x00018AAC File Offset: 0x00016CAC
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "6.0.4").HasAnnotation("Relational:MaxIdentifierLength", 128);
            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder, 1L, 1);
            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessToken", delegate (EntityTypeBuilder b)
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
            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessTokenClaim", delegate (EntityTypeBuilder b)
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
            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.ExternalProvider", delegate (EntityTypeBuilder b)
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
            modelBuilder.Entity("Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson", delegate (EntityTypeBuilder b)
            {
                RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
                RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email").HasMaxLength(200), "nvarchar(200)");
                RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").HasMaxLength(200), "nvarchar(200)");
                b.HasKey(new string[] { "Id" });
                b.HasIndex(new string[] { "Email" });
                b.ToTable("ContactPerson");
            });
            modelBuilder.Entity("Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization", delegate (EntityTypeBuilder b)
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
            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessTokenClaim", delegate (EntityTypeBuilder b)
            {
                b.HasOne("Mega.Has.Modules.UAS.Models.AccessToken", "AccessToken").WithMany("UserClaims").HasForeignKey(new string[] { "AccessTokenId" })
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired(true);
                b.Navigation("AccessToken");
            });
            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessToken", delegate (EntityTypeBuilder b)
            {
                b.Navigation("UserClaims");
            });
        }
    }
}