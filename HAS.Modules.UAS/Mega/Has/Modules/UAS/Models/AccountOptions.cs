using System;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x02000084 RID: 132
	public class AccountOptions
	{
		// Token: 0x0400045A RID: 1114
		public static bool AllowLocalLogin = true;

		// Token: 0x0400045B RID: 1115
		public static bool AllowRememberLogin = true;

		// Token: 0x0400045C RID: 1116
		public static bool ShowLogoutPrompt = false;

		// Token: 0x0400045D RID: 1117
		public static bool AutomaticRedirectAfterSignOut = true;

		// Token: 0x0400045E RID: 1118
		public static readonly string WindowsAuthenticationSchemeName = "Windows";

		// Token: 0x0400045F RID: 1119
		public static readonly string ExternalAuthenticationSchemeName = "External";

		// Token: 0x04000460 RID: 1120
		public static bool IncludeWindowsGroups = true;

		// Token: 0x04000461 RID: 1121
		public static string WindowsGroupsAuthorized = "";

		// Token: 0x04000462 RID: 1122
		public static string WindowsSourceIdentifier = "";

		// Token: 0x04000463 RID: 1123
		public static string ClaimForRoles = "";
	}
}
