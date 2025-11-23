using System;
using System.Collections.Generic;
using System.Linq;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.Extensions.DependencyInjection;

namespace Mega.Has.Modules.UAS.Services
{
	// Token: 0x02000069 RID: 105
	public class ExternalProviderService : IExternalProviderService
	{
		// Token: 0x060004A5 RID: 1189 RVA: 0x00010A8B File Offset: 0x0000EC8B
		public ExternalProviderService(IServiceProvider serviceProvider)
		{
			this._serviceProvider = serviceProvider;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00010A9C File Offset: 0x0000EC9C
		public IEnumerable<ExternalProvider> GetExternalProviders()
		{
			if (this._externalProviders == null)
			{
				using (IServiceScope serviceScope = this._serviceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope())
				{
					ApplicationDbContext service = serviceScope.ServiceProvider.GetService<ApplicationDbContext>();
					this._externalProviders = service.ExternalProviders.ToList<ExternalProvider>();
				}
			}
			return this._externalProviders;
		}

		// Token: 0x040003F4 RID: 1012
		private readonly IServiceProvider _serviceProvider;

		// Token: 0x040003F5 RID: 1013
		private IEnumerable<ExternalProvider> _externalProviders;
	}
}
