using System;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HAS.Modules.UAS.Migrations.ApplicationDb
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20230906133336_OldPassword")]
    public class OldPassword : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OldPasswords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccessTokenId = table.Column<int>(type: "int", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OldPasswords", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OldPasswords_AccessTokenId",
                table: "OldPasswords",
                column: "AccessTokenId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable("OldPasswords");
        }

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "6.0.18")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessToken", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<string>("Description")
                    .HasColumnType("nvarchar(max)");

                b.Property<DateTime?>("ExpirationDate")
                    .HasColumnType("datetime2");

                b.Property<int>("Kind")
                    .HasColumnType("int");

                b.Property<string>("Name")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("Password")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<DateTime?>("PasswordExpirationDate")
                    .HasColumnType("datetime2");

                b.Property<string>("ProviderName")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("SubjectId")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("TokenName")
                    .HasColumnType("nvarchar(max)");

                b.Property<string>("UserName")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.HasKey("Id");

                b.ToTable("AccessTokens");
            });

            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessTokenClaim", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<int>("AccessTokenId")
                    .HasColumnType("int");

                b.Property<int>("TokenId")
                    .HasColumnType("int");

                b.Property<string>("Type")
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnType("nvarchar(250)");

                b.Property<string>("Value")
                    .IsRequired()
                    .HasMaxLength(2000)
                    .HasColumnType("nvarchar(2000)");

                b.HasKey("Id");

                b.HasIndex("AccessTokenId");

                b.ToTable("AccessTokenClaims");
            });

            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.ExternalProvider", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<string>("AuthenticationScheme")
                    .HasColumnType("nvarchar(max)");

                b.Property<string>("Configuration")
                    .HasColumnType("nvarchar(max)");

                b.Property<string>("DisplayName")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<bool>("Enabled")
                    .HasColumnType("bit");

                b.Property<string>("IconName")
                    .HasColumnType("nvarchar(max)");

                b.Property<bool>("IsLocale")
                    .HasColumnType("bit");

                b.Property<string>("Type")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.HasKey("Id");

                b.ToTable("ExternalProviders");
            });

            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.OldPassword", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<int>("AccessTokenId")
                    .HasColumnType("int");

                b.Property<DateTime>("CreationDate")
                    .HasColumnType("datetime2");

                b.Property<string>("Password")
                    .HasColumnType("nvarchar(max)");

                b.HasKey("Id");

                b.HasIndex("AccessTokenId");

                b.ToTable("OldPasswords");
            });

            modelBuilder.Entity("Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<string>("Email")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("Type")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.HasKey("Id");

                b.HasIndex("Email");

                b.ToTable("ContactPerson");
            });

            modelBuilder.Entity("Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<string>("DisplayName")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("Email")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("Language")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("Name")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("Url")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.HasKey("Id");

                b.HasIndex("Email");

                b.ToTable("Organization");
            });

            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessTokenClaim", b =>
            {
                b.HasOne("Mega.Has.Modules.UAS.Models.AccessToken", "AccessToken")
                    .WithMany("UserClaims")
                    .HasForeignKey("AccessTokenId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("AccessToken");
            });

            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessToken", b =>
            {
                b.Navigation("UserClaims");
            });
        }
    }
}