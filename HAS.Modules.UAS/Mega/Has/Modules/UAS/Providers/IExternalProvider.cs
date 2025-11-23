using System;
using Microsoft.AspNetCore.Authentication;

namespace Mega.Has.Modules.UAS.Providers
{
	// Token: 0x0200006F RID: 111
	public interface IExternalProvider
	{
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060004B9 RID: 1209
		// (set) Token: 0x060004BA RID: 1210
		bool Enabled { get; set; }

		// Token: 0x060004BB RID: 1211
		void Configure(AuthenticationBuilder builder);

		// Token: 0x060004BC RID: 1212
		bool IsValid();
	}
}
