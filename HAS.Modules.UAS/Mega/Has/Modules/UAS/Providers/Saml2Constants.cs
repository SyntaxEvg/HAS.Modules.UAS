using System;

namespace Mega.Has.Modules.UAS.Providers
{
	// Token: 0x02000073 RID: 115
	public struct Saml2Constants
	{
		// Token: 0x040003F9 RID: 1017
		public const string ProviderName = "Saml2";

		// Token: 0x020001B7 RID: 439
		public struct BindingType
		{
			// Token: 0x0400095F RID: 2399
			public const string HttpPost = "HttpPost";

			// Token: 0x04000960 RID: 2400
			public const string Artifact = "Artifact";

			// Token: 0x04000961 RID: 2401
			public const string HttpRedirect = "HttpRedirect";
		}

		// Token: 0x020001B8 RID: 440
		public struct RequestSigningBehavior
		{
			// Token: 0x04000962 RID: 2402
			public const string IfIdpWantAuthnRequestsSigned = "IfIdpWantAuthnRequestsSigned";

			// Token: 0x04000963 RID: 2403
			public const string Always = "Always";

			// Token: 0x04000964 RID: 2404
			public const string Never = "Never";
		}

		// Token: 0x020001B9 RID: 441
		public struct CertificateUse
		{
			// Token: 0x04000965 RID: 2405
			public const string Both = "Both";

			// Token: 0x04000966 RID: 2406
			public const string Signing = "Signing";

			// Token: 0x04000967 RID: 2407
			public const string Encryption = "Encryption";
		}

		// Token: 0x020001BA RID: 442
		public struct SigninAlgorithms
		{
			// Token: 0x04000968 RID: 2408
			public const string SHA256 = "SHA256";

			// Token: 0x04000969 RID: 2409
			public const string SHA512 = "SHA512";
		}
	}
}
