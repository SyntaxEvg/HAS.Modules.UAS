using System;
using System.Linq;
using System.Threading.Tasks;
using IdentityServer4.Models;
using IdentityServer4.Services;
using Microsoft.Extensions.Logging;

namespace Mega.Has.Modules.UAS.Hopex
{
	// Token: 0x02000095 RID: 149
	public class HopexProfileService : IProfileService
	{
		// Token: 0x0600065A RID: 1626 RVA: 0x00015E54 File Offset: 0x00014054
		public HopexProfileService(HopexUserManagement users, ILogger<HopexProfileService> logger)
		{
			this.Users = users;
			this.Logger = logger;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00015E6C File Offset: 0x0001406C
		public virtual Task GetProfileDataAsync(ProfileDataRequestContext context)
		{
			ProfileDataRequestContextExtensions.LogProfileRequest(context, this.Logger);
			if (context.RequestedResources.Resources.IdentityResources.Any((IdentityResource r) => r.Name == "hopex"))
			{
				context.IssuedClaims.AddRange(context.Subject.Claims);
			}
			ProfileDataRequestContextExtensions.LogIssuedClaims(context, this.Logger);
			return Task.CompletedTask;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00015EE2 File Offset: 0x000140E2
		public virtual Task IsActiveAsync(IsActiveContext context)
		{
			LoggerExtensions.LogDebug(this.Logger, "IsActive called from: {caller}", new object[] { context.Caller });
			context.IsActive = true;
			return Task.CompletedTask;
		}

		// Token: 0x040004B6 RID: 1206
		protected readonly ILogger Logger;

		// Token: 0x040004B7 RID: 1207
		protected readonly HopexUserManagement Users;
	}
}
