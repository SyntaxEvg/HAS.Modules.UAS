using Mega.Has.Modules.UAS.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Mega.Has.Modules.UAS.Migrations.Application
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20200512145632_InitialApplicationDbMigration")]
    public class InitialApplicationDbMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccessTokens",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(nullable: true),
                    TokenName = table.Column<string>(nullable: true),
                    Password = table.Column<string>(maxLength: 200, nullable: true),
                    ProviderName = table.Column<string>(maxLength: 200, nullable: true),
                    ExpirationDate = table.Column<DateTime>(nullable: true),
                    Kind = table.Column<int>(nullable: false),
                    Name = table.Column<string>(maxLength: 200, nullable: true),
                    SubjectId = table.Column<string>(maxLength: 200, nullable: true),
                    UserName = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactPerson",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(maxLength: 200, nullable: true),
                    Email = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactPerson", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalProviders",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(maxLength: 200, nullable: true),
                    DisplayName = table.Column<string>(maxLength: 200, nullable: true),
                    Configuration = table.Column<string>(nullable: true),
                    AuthenticationScheme = table.Column<string>(nullable: true),
                    Enabled = table.Column<bool>(nullable: false),
                    IsLocale = table.Column<bool>(nullable: false),
                    IconName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalProviders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Organization",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 200, nullable: true),
                    DisplayName = table.Column<string>(maxLength: 200, nullable: true),
                    Url = table.Column<string>(maxLength: 200, nullable: true),
                    Language = table.Column<string>(maxLength: 200, nullable: true),
                    Email = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organization", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AccessTokenClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(maxLength: 250, nullable: false),
                    Value = table.Column<string>(maxLength: 2000, nullable: false),
                    AccessTokenId = table.Column<int>(nullable: false),
                    TokenId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessTokenClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccessTokenClaims_AccessTokens_AccessTokenId",
                        column: x => x.AccessTokenId,
                        principalTable: "AccessTokens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccessTokenClaims_AccessTokenId",
                table: "AccessTokenClaims",
                column: "AccessTokenId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactPerson_Email",
                table: "ContactPerson",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Organization_Email",
                table: "Organization",
                column: "Email");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable("AccessTokenClaims");
            migrationBuilder.DropTable("AccessTokens");
            migrationBuilder.DropTable("ContactPerson");
            migrationBuilder.DropTable("ExternalProviders");
            migrationBuilder.DropTable("Organization");
        }

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "3.1.3")
                .HasAnnotation("Relational:MaxIdentifierLength", 128)
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            modelBuilder.Entity("Mega.Has.Modules.UAS.Models.AccessToken", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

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
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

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
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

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

            modelBuilder.Entity("Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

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
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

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