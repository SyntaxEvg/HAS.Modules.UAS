using System;
using Microsoft.Extensions.DependencyInjection;

namespace Mega.Has.Modules.UAS.Hopex
{
	// Token: 0x02000098 RID: 152
	public static class IdentityServerBuilderExtensions
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x00016440 File Offset: 0x00014640
		public static IIdentityServerBuilder AddHopexUsers(this IIdentityServerBuilder builder)
		{
			builder.Services.AddScoped<HopexUserManagement>();
			IdentityServerBuilderExtensionsAdditional.AddProfileService<HopexProfileService>(builder);
			IdentityServerBuilderExtensionsAdditional.AddResourceOwnerValidator<HopexResourceOwnerPasswordValidator>(builder);
			return builder;
		}
	}
}
