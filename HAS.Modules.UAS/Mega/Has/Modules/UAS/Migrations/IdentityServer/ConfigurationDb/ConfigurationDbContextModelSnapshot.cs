using System;
using IdentityServer4.EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mega.Has.Modules.UAS.Migrations.IdentityServer.ConfigurationDb
{
	// Token: 0x02000092 RID: 146
	[DbContext(typeof(ConfigurationDbContext))]
	internal class ConfigurationDbContextModelSnapshot : ModelSnapshot
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x00015270 File Offset: 0x00013470
		protected override void BuildModel(ModelBuilder modelBuilder)
		{
			modelBuilder.HasAnnotation("ProductVersion", "3.1.9").HasAnnotation("Relational:MaxIdentifierLength", 128).HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResource", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AllowedAccessTokenSigningAlgorithms"), "nvarchar(100)").HasMaxLength(100);
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("Created"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(1000)").HasMaxLength(1000);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DisplayName"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Enabled"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("LastAccessed"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("NonEditable"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("ShowInDiscoveryDocument"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("Updated"), "datetime2");
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "Name" }).IsUnique(true);
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ApiResources");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceClaim", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ApiResourceId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ApiResourceId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ApiResourceClaims");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceProperty", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ApiResourceId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Key").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value").IsRequired(true), "nvarchar(2000)").HasMaxLength(2000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ApiResourceId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ApiResourceProperties");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceScope", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ApiResourceId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Scope").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ApiResourceId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ApiResourceScopes");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceSecret", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ApiResourceId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("Created"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(1000)").HasMaxLength(1000);
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("Expiration"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value").IsRequired(true), "nvarchar(4000)").HasMaxLength(4000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ApiResourceId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ApiResourceSecrets");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiScope", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(1000)").HasMaxLength(1000);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DisplayName"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Emphasize"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Enabled"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Required"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("ShowInDiscoveryDocument"), "bit");
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "Name" }).IsUnique(true);
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ApiScopes");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiScopeClaim", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ScopeId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ScopeId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ApiScopeClaims");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiScopeProperty", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Key").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ScopeId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value").IsRequired(true), "nvarchar(2000)").HasMaxLength(2000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ScopeId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ApiScopeProperties");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.Client", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AbsoluteRefreshTokenLifetime"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AccessTokenLifetime"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AccessTokenType"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("AllowAccessTokensViaBrowser"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("AllowOfflineAccess"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("AllowPlainTextPkce"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("AllowRememberConsent"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AllowedIdentityTokenSigningAlgorithms"), "nvarchar(100)").HasMaxLength(100);
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("AlwaysIncludeUserClaimsInIdToken"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("AlwaysSendClientClaims"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AuthorizationCodeLifetime"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("BackChannelLogoutSessionRequired"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("BackChannelLogoutUri"), "nvarchar(2000)").HasMaxLength(2000);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClientClaimsPrefix"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClientId").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClientName"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClientUri"), "nvarchar(2000)").HasMaxLength(2000);
				RelationalPropertyBuilderExtensions.HasColumnType<int?>(b.Property<int?>("ConsentLifetime"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("Created"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(1000)").HasMaxLength(1000);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("DeviceCodeLifetime"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("EnableLocalLogin"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Enabled"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("FrontChannelLogoutSessionRequired"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("FrontChannelLogoutUri"), "nvarchar(2000)").HasMaxLength(2000);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("IdentityTokenLifetime"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IncludeJwtId"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("LastAccessed"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("LogoUri"), "nvarchar(2000)").HasMaxLength(2000);
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("NonEditable"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PairWiseSubjectSalt"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ProtocolType").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("RefreshTokenExpiration"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("RefreshTokenUsage"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("RequireClientSecret"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("RequireConsent"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("RequirePkce"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("RequireRequestObject"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("SlidingRefreshTokenLifetime"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("UpdateAccessTokenClaimsOnRefresh"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("Updated"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("UserCodeType"), "nvarchar(100)").HasMaxLength(100);
				RelationalPropertyBuilderExtensions.HasColumnType<int?>(b.Property<int?>("UserSsoLifetime"), "int");
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" }).IsUnique(true);
				RelationalEntityTypeBuilderExtensions.ToTable(b, "Clients");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientClaim", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ClientId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ClientClaims");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientCorsOrigin", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ClientId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Origin").IsRequired(true), "nvarchar(150)").HasMaxLength(150);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ClientCorsOrigins");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientGrantType", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ClientId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("GrantType").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ClientGrantTypes");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientIdPRestriction", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ClientId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Provider").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ClientIdPRestrictions");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientPostLogoutRedirectUri", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ClientId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PostLogoutRedirectUri").IsRequired(true), "nvarchar(2000)").HasMaxLength(2000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ClientPostLogoutRedirectUris");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientProperty", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ClientId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Key").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value").IsRequired(true), "nvarchar(2000)").HasMaxLength(2000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ClientProperties");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientRedirectUri", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ClientId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("RedirectUri").IsRequired(true), "nvarchar(2000)").HasMaxLength(2000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ClientRedirectUris");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientScope", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ClientId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Scope").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ClientScopes");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientSecret", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ClientId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("Created"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(2000)").HasMaxLength(2000);
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("Expiration"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value").IsRequired(true), "nvarchar(4000)").HasMaxLength(4000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "ClientId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "ClientSecrets");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.IdentityResource", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("Created"), "datetime2");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Description"), "nvarchar(1000)").HasMaxLength(1000);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DisplayName"), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Emphasize"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Enabled"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("NonEditable"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("Required"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("ShowInDiscoveryDocument"), "bit");
				RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("Updated"), "datetime2");
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "Name" }).IsUnique(true);
				RelationalEntityTypeBuilderExtensions.ToTable(b, "IdentityResources");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.IdentityResourceClaim", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("IdentityResourceId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Type").IsRequired(true), "nvarchar(200)").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "IdentityResourceId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "IdentityResourceClaims");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.IdentityResourceProperty", delegate(EntityTypeBuilder b)
			{
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int").HasAnnotation("SqlServer:ValueGenerationStrategy", 2);
				RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("IdentityResourceId"), "int");
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Key").IsRequired(true), "nvarchar(250)").HasMaxLength(250);
				RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value").IsRequired(true), "nvarchar(2000)").HasMaxLength(2000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "IdentityResourceId" });
				RelationalEntityTypeBuilderExtensions.ToTable(b, "IdentityResourceProperties");
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceClaim", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.ApiResource", "ApiResource").WithMany("UserClaims").HasForeignKey(new string[] { "ApiResourceId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceProperty", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.ApiResource", "ApiResource").WithMany("Properties").HasForeignKey(new string[] { "ApiResourceId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceScope", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.ApiResource", "ApiResource").WithMany("Scopes").HasForeignKey(new string[] { "ApiResourceId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiResourceSecret", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.ApiResource", "ApiResource").WithMany("Secrets").HasForeignKey(new string[] { "ApiResourceId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiScopeClaim", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.ApiScope", "Scope").WithMany("UserClaims").HasForeignKey(new string[] { "ScopeId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ApiScopeProperty", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.ApiScope", "Scope").WithMany("Properties").HasForeignKey(new string[] { "ScopeId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientClaim", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.Client", "Client").WithMany("Claims").HasForeignKey(new string[] { "ClientId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientCorsOrigin", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.Client", "Client").WithMany("AllowedCorsOrigins").HasForeignKey(new string[] { "ClientId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientGrantType", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.Client", "Client").WithMany("AllowedGrantTypes").HasForeignKey(new string[] { "ClientId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientIdPRestriction", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.Client", "Client").WithMany("IdentityProviderRestrictions").HasForeignKey(new string[] { "ClientId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientPostLogoutRedirectUri", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.Client", "Client").WithMany("PostLogoutRedirectUris").HasForeignKey(new string[] { "ClientId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientProperty", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.Client", "Client").WithMany("Properties").HasForeignKey(new string[] { "ClientId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientRedirectUri", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.Client", "Client").WithMany("RedirectUris").HasForeignKey(new string[] { "ClientId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientScope", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.Client", "Client").WithMany("AllowedScopes").HasForeignKey(new string[] { "ClientId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.ClientSecret", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.Client", "Client").WithMany("ClientSecrets").HasForeignKey(new string[] { "ClientId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.IdentityResourceClaim", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.IdentityResource", "IdentityResource").WithMany("UserClaims").HasForeignKey(new string[] { "IdentityResourceId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
			modelBuilder.Entity("IdentityServer4.EntityFramework.Entities.IdentityResourceProperty", delegate(EntityTypeBuilder b)
			{
				b.HasOne("IdentityServer4.EntityFramework.Entities.IdentityResource", "IdentityResource").WithMany("Properties").HasForeignKey(new string[] { "IdentityResourceId" })
					.OnDelete(DeleteBehavior.Cascade)
					.IsRequired(true);
			});
		}
	}
}
