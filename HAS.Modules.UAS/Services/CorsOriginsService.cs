using System;
using System.Threading;
using System.Threading.Tasks;
using Mega.Has.Commons.Messaging;
using Mega.Has.Modules.UAS.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HAS.Modules.UAS.Services
{
	// Token: 0x020000BC RID: 188
	public class CorsOriginsService : IHostedService
	{
		// Token: 0x0600081D RID: 2077 RVA: 0x0001854D File Offset: 0x0001674D
		public CorsOriginsService(IEventManager eventManager, IServiceScopeFactory serviceScopeFactory)
		{
			this._eventManager = eventManager;
			this._serviceScopeFactory = serviceScopeFactory;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00018564 File Offset: 0x00016764
		public async Task StartAsync(CancellationToken cancellationToken)
		{
			using (IServiceScope scope = this._serviceScopeFactory.CreateScope())
			{
				IClientService service = scope.ServiceProvider.GetService<IClientService>();
				await this._eventManager.NotifyCientOriginsAsync(service);
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x000185A7 File Offset: 0x000167A7
		public Task StopAsync(CancellationToken cancellationToken)
		{
			return Task.CompletedTask;
		}

		// Token: 0x0400059C RID: 1436
		private readonly IEventManager _eventManager;

		// Token: 0x0400059D RID: 1437
		private readonly IServiceScopeFactory _serviceScopeFactory;
	}
}
