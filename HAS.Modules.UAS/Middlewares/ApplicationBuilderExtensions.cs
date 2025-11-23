using System;
using Microsoft.AspNetCore.Builder;

namespace HAS.Modules.UAS.Middlewares
{
	// Token: 0x020000C8 RID: 200
	public static class ApplicationBuilderExtensions
	{
		// Token: 0x06000845 RID: 2117 RVA: 0x000190F4 File Offset: 0x000172F4
		//public static void UseETagger(this IApplicationBuilder app)
		//{
		//	app.UseMiddleware(Array.Empty<object>());
		//}
        public static void UseETagger(this IApplicationBuilder app)
        {
            app.UseMiddleware<ETagMiddleware>();
        }
    }
}
