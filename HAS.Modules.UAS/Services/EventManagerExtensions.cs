using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IdentityServer4.EntityFramework.Entities;
using Mega.Has.Commons.Messaging;
using Mega.Has.Modules.UAS.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Serilog;

namespace HAS.Modules.UAS.Services
{
	// Token: 0x020000BD RID: 189
	internal static class EventManagerExtensions
	{
		// Token: 0x06000820 RID: 2080 RVA: 0x000185B0 File Offset: 0x000167B0
		public static async Task NotifyCientOriginsAsync(this IEventManager eventManager, IClientService clientService)
		{
			try
			{
				IEnumerable<Client> enumerable = await clientService.GetClients();
				IEnumerable<Client> enumerable2 = enumerable;
				CorsPolicyBuilder corsPolicyBuilder = new CorsPolicyBuilder((from c in enumerable2.SelectMany((Client c) => c.AllowedCorsOrigins)
					select c.Origin).ToArray<string>());
				CorsPolicy corsPolicy = corsPolicyBuilder.Build();
				await eventManager.Notify("UAS_CORS_ORIGINS_UPDATED", corsPolicy.Origins, EventScope.Cluster);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Cors origin notification failed");
			}
		}
	}
}
