using System;
using Mega.Extensions.Forms;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x0200008C RID: 140
	public class UasSettings
	{
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x00012C85 File Offset: 0x00010E85
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x00012C8D File Offset: 0x00010E8D
		[FormRenderGroup("defaultSettings", Title = "Default settings")]
		[FormField("Default database", Description = "Database used at connection if none in URL")]
		public string DefaultDb { get; set; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00012C96 File Offset: 0x00010E96
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00012C9E File Offset: 0x00010E9E
		[FormRenderGroup("defaultSettings", Title = "Default settings")]
		[FormField("Default profile", Description = "Profile by default at connection if none in URL")]
		public string DefaultProfile { get; set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00012CA7 File Offset: 0x00010EA7
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00012CAF File Offset: 0x00010EAF
		[FormRenderGroup("defaultSettings", Title = "Default settings")]
		[FormField("Login language", Description = "Empty or \"browser\": to use browser language. Else \"en\", \"fr\", \"it\", \"de\" : to force a specific language")]
		public string LoginLang { get; set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00012CB8 File Offset: 0x00010EB8
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00012CC0 File Offset: 0x00010EC0
		[FormRenderGroup("defaultSettings", Title = "Default settings")]
		[FormField("Hide module name", Description = "Module name will be hidden on login page")]
		public bool HideModuleName { get; set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x00012CC9 File Offset: 0x00010EC9
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x00012CD1 File Offset: 0x00010ED1
		[FormRenderGroup("passwordRequirements", Title = "Password requirements")]
		[FormField("Required length", Description = "Minimum length a of the passwords.")]
		public int RequiredLength { get; set; } = 8;

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x00012CDA File Offset: 0x00010EDA
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x00012CE2 File Offset: 0x00010EE2
		[FormRenderGroup("passwordRequirements", Title = "Password requirements")]
		[FormField("Required unique characters", Description = "Minimum number of unique chars that must compose the passwords.")]
		public int RequiredUniqueChars { get; set; } = 1;

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x00012CEB File Offset: 0x00010EEB
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x00012CF3 File Offset: 0x00010EF3
		[FormRenderGroup("passwordRequirements", Title = "Password requirements")]
		[FormField("Require non alphanumeric", Description = "Passwords must contain a non-alphanumeric character.")]
		public bool RequireNonAlphanumeric { get; set; } = true;

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00012CFC File Offset: 0x00010EFC
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00012D04 File Offset: 0x00010F04
		[FormRenderGroup("passwordRequirements", Title = "Password requirements")]
		[FormField("Require lower case", Description = "Passwords must contain a lower case ASCII character.")]
		public bool RequireLowercase { get; set; } = true;

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00012D0D File Offset: 0x00010F0D
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x00012D15 File Offset: 0x00010F15
		[FormRenderGroup("passwordRequirements", Title = "Password requirements")]
		[FormField("Require upper case", Description = "Passwords must contain a upper case ASCII character.")]
		public bool RequireUppercase { get; set; } = true;

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00012D1E File Offset: 0x00010F1E
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x00012D26 File Offset: 0x00010F26
		[FormRenderGroup("passwordRequirements", Title = "Password requirements")]
		[FormField("Require digit", Description = "passwords must contain a digit.")]
		public bool RequireDigit { get; set; } = true;
	}
}
