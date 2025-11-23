using System;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Providers.Saml2;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sustainsys.Saml2.Metadata;
using ContactPerson = Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson;

namespace Mega.Has.Modules.UAS.Stores
{
	// Token: 0x02000062 RID: 98
	public class ApplicationDbContext : DbContext
	{
		// Token: 0x06000479 RID: 1145 RVA: 0x0000FD73 File Offset: 0x0000DF73
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0000FD7C File Offset: 0x0000DF7C
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0000FD84 File Offset: 0x0000DF84
		public DbSet<AccessToken> AccessTokens { get; set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000FD8D File Offset: 0x0000DF8D
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0000FD95 File Offset: 0x0000DF95
		public DbSet<OldPassword> OldPasswords { get; set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0000FD9E File Offset: 0x0000DF9E
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x0000FDA6 File Offset: 0x0000DFA6
		public DbSet<ExternalProvider> ExternalProviders { get; set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0000FDAF File Offset: 0x0000DFAF
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x0000FDB7 File Offset: 0x0000DFB7
		public DbSet<ContactPerson> ContactPerson { get; set; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0000FDC0 File Offset: 0x0000DFC0
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x0000FDC8 File Offset: 0x0000DFC8
		public DbSet<UasOrganization> Organization { get; set; }

		// Token: 0x06000484 RID: 1156 RVA: 0x0000FDD1 File Offset: 0x0000DFD1
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			this.OnConfigurationModelCreating(modelBuilder);
			this.OnExternalProviderModelCreating(modelBuilder);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
		protected void OnConfigurationModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<AccessToken>(delegate(EntityTypeBuilder<AccessToken> b)
			{
				b.Property<int>("Id").ValueGeneratedOnAdd();
				b.Property<string>("SubjectId").HasMaxLength(200);
				b.Property<string>("Name").HasMaxLength(200);
				b.Property<string>("UserName").HasMaxLength(200);
				b.Property<string>("Password").HasMaxLength(200);
				b.Property<string>("ProviderName").HasMaxLength(200);
				b.Property<DateTime?>("ExpirationDate");
				b.HasKey(new string[] { "Id" });
				RelationalEntityTypeBuilderExtensions.ToTable<AccessToken>(b, "AccessTokens");
			});
			modelBuilder.Entity<AccessTokenClaim>(delegate(EntityTypeBuilder<AccessTokenClaim> b)
			{
				b.Property<int>("Id").ValueGeneratedOnAdd();
				b.Property<int>("AccessTokenId");
				b.Property<string>("Type").IsRequired(true).HasMaxLength(250);
				b.Property<string>("Value").IsRequired(true).HasMaxLength(2000);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "AccessTokenId" });
				RelationalEntityTypeBuilderExtensions.ToTable<AccessTokenClaim>(b, "AccessTokenClaims");
			});
			modelBuilder.Entity<OldPassword>(delegate(EntityTypeBuilder<OldPassword> b)
			{
				b.Property<int>("Id").ValueGeneratedOnAdd();
				b.Property<int>("AccessTokenId");
				b.Property<DateTime>("CreationDate");
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "AccessTokenId" });
				RelationalEntityTypeBuilderExtensions.ToTable<OldPassword>(b, "OldPasswords");
			});
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0000FE68 File Offset: 0x0000E068
		protected void OnExternalProviderModelCreating(ModelBuilder builder)
		{
			builder.Entity<ExternalProvider>(delegate(EntityTypeBuilder<ExternalProvider> b)
			{
				b.Property<int>("Id").ValueGeneratedOnAdd();
				b.Property<string>("DisplayName").HasMaxLength(200);
				b.Property<bool>("Enabled");
				b.Property<string>("Type").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				RelationalEntityTypeBuilderExtensions.ToTable<ExternalProvider>(b, "ExternalProviders");
			});
			builder.Entity<ContactPerson>(delegate(EntityTypeBuilder<ContactPerson> b)
			{
				b.Property<int>("Id").ValueGeneratedOnAdd();
				b.Property<string>("Email").HasMaxLength(200);
				b.Property<string>("Type").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "Email" });
				RelationalEntityTypeBuilderExtensions.ToTable<ContactPerson>(b, "ContactPerson");
			});
			builder.Entity<UasOrganization>(delegate(EntityTypeBuilder<UasOrganization> b)
			{
				b.Property<int>("Id").ValueGeneratedOnAdd();
				b.Property<string>("Language").HasMaxLength(200);
				b.Property<string>("DisplayName").HasMaxLength(200);
				b.Property<string>("Name").HasMaxLength(200);
				b.Property<string>("Email").HasMaxLength(200);
				b.Property<string>("Url").HasMaxLength(200);
				b.HasKey(new string[] { "Id" });
				b.HasIndex(new string[] { "Email" });
				RelationalEntityTypeBuilderExtensions.ToTable<UasOrganization>(b, "Organization");
			});
			base.OnModelCreating(builder);
		}
	}
}
