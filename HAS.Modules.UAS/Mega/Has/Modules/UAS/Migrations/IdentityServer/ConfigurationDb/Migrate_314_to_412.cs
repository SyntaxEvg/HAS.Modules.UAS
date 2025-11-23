using IdentityServer4.EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using System;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Mega.Has.Modules.UAS.Migrations.IdentityServer.ConfigurationDb
{
    [DbContext(typeof(ConfigurationDbContext))]
    [Migration("20211018165011_Migrate_3.1.4_to_4.1.2")]
    public class Migrate_314_to_412 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey("FK_ApiClaims_ApiResources_ApiResourceId", "ApiClaims");
            migrationBuilder.DropForeignKey("FK_ApiProperties_ApiResources_ApiResourceId", "ApiProperties");
            migrationBuilder.DropForeignKey("FK_ApiScopeClaims_ApiScopes_ApiScopeId", "ApiScopeClaims");
            migrationBuilder.DropForeignKey("FK_ApiScopes_ApiResources_ApiResourceId", "ApiScopes");
            migrationBuilder.DropForeignKey("FK_IdentityProperties_IdentityResources_IdentityResourceId", "IdentityProperties");
            migrationBuilder.DropTable("ApiSecrets");
            migrationBuilder.DropTable("IdentityClaims");
            migrationBuilder.DropIndex("IX_ApiScopes_ApiResourceId", "ApiScopes");
            migrationBuilder.DropIndex("IX_ApiScopeClaims_ApiScopeId", "ApiScopeClaims");
            migrationBuilder.DropPrimaryKey("PK_IdentityProperties", "IdentityProperties");
            migrationBuilder.DropPrimaryKey("PK_ApiProperties", "ApiProperties");
            migrationBuilder.DropPrimaryKey("PK_ApiClaims", "ApiClaims");
            migrationBuilder.DropColumn("ApiResourceId", "ApiScopes");
            migrationBuilder.RenameColumn("ApiScopeId", "ApiScopeClaims", "ScopeId");
            migrationBuilder.RenameTable("IdentityProperties", null, "IdentityResourceProperties");
            migrationBuilder.RenameTable("ApiProperties", null, "ApiResourceProperties");
            migrationBuilder.RenameTable("ApiClaims", null, "ApiResourceClaims");
            migrationBuilder.RenameIndex("IX_IdentityProperties_IdentityResourceId", "IX_IdentityResourceProperties_IdentityResourceId", "IdentityResourceProperties");
            migrationBuilder.RenameIndex("IX_ApiProperties_ApiResourceId", "IX_ApiResourceProperties_ApiResourceId", "ApiResourceProperties");
            migrationBuilder.RenameIndex("IX_ApiClaims_ApiResourceId", "IX_ApiResourceClaims_ApiResourceId", "ApiResourceClaims");

            migrationBuilder.AddColumn<string>(
                name: "AllowedIdentityTokenSigningAlgorithms",
                table: "Clients",
                type: null,
                nullable: true,
                maxLength: 100);

            migrationBuilder.AddColumn<bool>(
                name: "RequireRequestObject",
                table: "Clients",
                type: null,
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Enabled",
                table: "ApiScopes",
                type: null,
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "AllowedAccessTokenSigningAlgorithms",
                table: "ApiResources",
                type: null,
                nullable: true,
                maxLength: 100);

            migrationBuilder.AddColumn<bool>(
                name: "ShowInDiscoveryDocument",
                table: "ApiResources",
                type: null,
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddPrimaryKey("PK_IdentityResourceProperties", "IdentityResourceProperties", "Id");
            migrationBuilder.AddPrimaryKey("PK_ApiResourceProperties", "ApiResourceProperties", "Id");
            migrationBuilder.AddPrimaryKey("PK_ApiResourceClaims", "ApiResourceClaims", "Id");

            migrationBuilder.CreateTable(
                name: "ApiResourceScopes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Scope = table.Column<string>(maxLength: 200, nullable: false),
                    ApiResourceId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiResourceScopes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApiResourceScopes_ApiResources_ApiResourceId",
                        column: x => x.ApiResourceId,
                        principalTable: "ApiResources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApiResourceSecrets",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(maxLength: 1000, nullable: true),
                    Value = table.Column<string>(maxLength: 4000, nullable: false),
                    Expiration = table.Column<DateTime>(nullable: true),
                    Type = table.Column<string>(maxLength: 250, nullable: false),
                    Created = table.Column<DateTime>(nullable: false),
                    ApiResourceId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiResourceSecrets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApiResourceSecrets_ApiResources_ApiResourceId",
                        column: x => x.ApiResourceId,
                        principalTable: "ApiResources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApiScopeProperties",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(maxLength: 250, nullable: false),
                    Value = table.Column<string>(maxLength: 2000, nullable: false),
                    ScopeId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiScopeProperties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApiScopeProperties_ApiScopes_ScopeId",
                        column: x => x.ScopeId,
                        principalTable: "ApiScopes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IdentityResourceClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(maxLength: 200, nullable: false),
                    IdentityResourceId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdentityResourceClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IdentityResourceClaims_IdentityResources_IdentityResourceId",
                        column: x => x.IdentityResourceId,
                        principalTable: "IdentityResources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApiScopeClaims_ScopeId",
                table: "ApiScopeClaims",
                column: "ScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApiResourceScopes_ApiResourceId",
                table: "ApiResourceScopes",
                column: "ApiResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ApiResourceSecrets_ApiResourceId",
                table: "ApiResourceSecrets",
                column: "ApiResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ApiScopeProperties_ScopeId",
                table: "ApiScopeProperties",
                column: "ScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_IdentityResourceClaims_IdentityResourceId",
                table: "IdentityResourceClaims",
                column: "IdentityResourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApiResourceClaims_ApiResources_ApiResourceId",
                table: "ApiResourceClaims",
                column: "ApiResourceId",
                principalTable: "ApiResources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApiResourceProperties_ApiResources_ApiResourceId",
                table: "ApiResourceProperties",
                column: "ApiResourceId",
                principalTable: "ApiResources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApiScopeClaims_ApiScopes_ScopeId",
                table: "ApiScopeClaims",
                column: "ScopeId",
                principalTable: "ApiScopes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityResourceProperties_IdentityResources_IdentityResourceId",
                table: "IdentityResourceProperties",
                column: "IdentityResourceId",
                principalTable: "IdentityResources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey("FK_ApiResourceClaims_ApiResources_ApiResourceId", "ApiResourceClaims");
            migrationBuilder.DropForeignKey("FK_ApiResourceProperties_ApiResources_ApiResourceId", "ApiResourceProperties");
            migrationBuilder.DropForeignKey("FK_ApiScopeClaims_ApiScopes_ScopeId", "ApiScopeClaims");
            migrationBuilder.DropForeignKey("FK_IdentityResourceProperties_IdentityResources_IdentityResourceId", "IdentityResourceProperties");
            migrationBuilder.DropTable("ApiResourceScopes");
            migrationBuilder.DropTable("ApiResourceSecrets");
            migrationBuilder.DropTable("ApiScopeProperties");
            migrationBuilder.DropTable("IdentityResourceClaims");
            migrationBuilder.DropPrimaryKey("PK_IdentityResourceProperties", "IdentityResourceProperties");
            migrationBuilder.DropPrimaryKey("PK_ApiResourceProperties", "ApiResourceProperties");
            migrationBuilder.DropPrimaryKey("PK_ApiResourceClaims", "ApiResourceClaims");

            migrationBuilder.DropColumn("AllowedIdentityTokenSigningAlgorithms", "Clients");
            migrationBuilder.DropColumn("RequireRequestObject", "Clients");
            migrationBuilder.DropColumn("Enabled", "ApiScopes");
            migrationBuilder.DropColumn("AllowedAccessTokenSigningAlgorithms", "ApiResources");
            migrationBuilder.DropColumn("ShowInDiscoveryDocument", "ApiResources");

            migrationBuilder.RenameTable("IdentityResourceProperties", null, "IdentityProperties");
            migrationBuilder.RenameTable("ApiResourceProperties", null, "ApiProperties");
            migrationBuilder.RenameTable("ApiResourceClaims", null, "ApiClaims");
            migrationBuilder.RenameColumn("ScopeId", "ApiScopeClaims", "ApiScopeId");
            migrationBuilder.RenameIndex("IX_IdentityResourceProperties_IdentityResourceId", "IX_IdentityProperties_IdentityResourceId", "IdentityProperties");
            migrationBuilder.RenameIndex("IX_ApiResourceProperties_ApiResourceId", "IX_ApiProperties_ApiResourceId", "ApiProperties");
            migrationBuilder.RenameIndex("IX_ApiResourceClaims_ApiResourceId", "IX_ApiClaims_ApiResourceId", "ApiClaims");

            migrationBuilder.AddColumn<int>(
                name: "ApiResourceId",
                table: "ApiScopes",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey("PK_IdentityProperties", "IdentityProperties", "Id");
            migrationBuilder.AddPrimaryKey("PK_ApiProperties", "ApiProperties", "Id");
            migrationBuilder.AddPrimaryKey("PK_ApiClaims", "ApiClaims", "Id");

            migrationBuilder.CreateIndex("IX_ApiScopes_ApiResourceId", "ApiScopes", "ApiResourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApiClaims_ApiResources_ApiResourceId",
                table: "ApiClaims",
                column: "ApiResourceId",
                principalTable: "ApiResources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApiProperties_ApiResources_ApiResourceId",
                table: "ApiProperties",
                column: "ApiResourceId",
                principalTable: "ApiResources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApiScopeClaims_ApiScopes_ApiScopeId",
                table: "ApiScopeClaims",
                column: "ApiScopeId",
                principalTable: "ApiScopes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApiScopes_ApiResources_ApiResourceId",
                table: "ApiScopes",
                column: "ApiResourceId",
                principalTable: "ApiResources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityProperties_IdentityResources_IdentityResourceId",
                table: "IdentityProperties",
                column: "IdentityResourceId",
                principalTable: "IdentityResources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "5.0.6")
                .HasAnnotation("Relational:MaxIdentifierLength", 128)
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResource", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

                b.Property<string>("AllowedAccessTokenSigningAlgorithms")
                    .HasMaxLength(100)
                    .HasColumnType("nvarchar(100)");

                b.Property<DateTime>("Created")
                    .HasColumnType("datetime2");

                b.Property<string>("Description")
                    .HasMaxLength(1000)
                    .HasColumnType("nvarchar(1000)");

                b.Property<string>("DisplayName")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<bool>("Enabled")
                    .HasColumnType("bit");

                b.Property<DateTime?>("LastAccessed")
                    .HasColumnType("datetime2");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<bool>("NonEditable")
                    .HasColumnType("bit");

                b.Property<bool>("ShowInDiscoveryDocument")
                    .HasColumnType("bit");

                b.Property<DateTime?>("Updated")
                    .HasColumnType("datetime2");

                b.HasKey("Id");
                b.HasIndex("Name").IsUnique();
                b.ToTable("ApiResources");
            });

            modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceClaim", b =>
            {
                b.HasOne("IdentityServer4.EntityFramework.Entities.ApiResource", "ApiResource")
                    .WithMany("UserClaims")
                    .HasForeignKey("ApiResourceId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceProperty", b =>
            {
                b.HasOne("IdentityServer4.EntityFramework.Entities.ApiResource", "ApiResource")
                    .WithMany("Properties")
                    .HasForeignKey("ApiResourceId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceScope", b =>
            {
                b.HasOne("IdentityServer4.EntityFramework.Entities.ApiResource", "ApiResource")
                    .WithMany("Scopes")
                    .HasForeignKey("ApiResourceId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceSecret", b =>
            {
                b.HasOne("IdentityServer4.EntityFramework.Entities.ApiResource", "ApiResource")
                    .WithMany("Secrets")
                    .HasForeignKey("ApiResourceId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiScopeClaim", b =>
            {
                b.HasOne("IdentityServer4.EntityFramework.Entities.ApiScope", "Scope")
                    .WithMany("UserClaims")
                    .HasForeignKey("ScopeId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiScopeProperty", b =>
            {
                b.HasOne("IdentityServer4.EntityFramework.Entities.ApiScope", "Scope")
                    .WithMany("Properties")
                    .HasForeignKey("ScopeId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.IdentityResourceClaim", b =>
            {
                b.HasOne("IdentityServer4.EntityFramework.Entities.IdentityResource", "IdentityResource")
                    .WithMany("UserClaims")
                    .HasForeignKey("IdentityResourceId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.IdentityResourceProperty", b =>
            {
                b.HasOne("IdentityServer4.EntityFramework.Entities.IdentityResource", "IdentityResource")
                    .WithMany("Properties")
                    .HasForeignKey("IdentityResourceId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });
        }
    }
}