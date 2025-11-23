using System;
using System.Collections.Generic;
using Mega.Has.Modules.UAS.Models;

namespace Mega.Has.Modules.UAS.Services
{
	// Token: 0x0200006C RID: 108
	public interface IExternalProviderService
	{
		// Token: 0x060004B4 RID: 1204
		IEnumerable<ExternalProvider> GetExternalProviders();
	}
}
