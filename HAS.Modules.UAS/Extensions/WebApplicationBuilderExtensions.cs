using System;
using System.Linq;
using System.Runtime.InteropServices;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Providers.Windows;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.HttpSys;
using Microsoft.Extensions.DependencyInjection;

namespace HAS.Modules.UAS.Extensions
{
	// Token: 0x020000CE RID: 206
	public static class WebApplicationBuilderExtensions
	{
		// Token: 0x06000859 RID: 2137 RVA: 0x00019870 File Offset: 0x00017A70
		public static WebApplicationBuilder ConfigureWindowsAuthenticationSchemes(this WebApplicationBuilder builder)
		{
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				ServiceProvider serviceProvider = ServiceCollectionContainerBuilderExtensions.BuildServiceProvider(builder.Services);
				using (IServiceScope serviceScope = serviceProvider.CreateScope())
				{
					ApplicationDbContext requiredService = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
					ExternalProvider externalProvider = requiredService.ExternalProviders.FirstOrDefault((ExternalProvider p) => p.Type == "WindowsConfig");
					WindowsConfig windowsConfiguration = ((externalProvider != null) ? externalProvider.GetConfiguration<WindowsConfig>() : null) ?? new WindowsConfig();
					WebHostBuilderHttpSysExtensions.UseHttpSys(builder.WebHost, delegate(HttpSysOptions options)
					{
						options.Authentication.Schemes = windowsConfiguration.AuthenticationScheme;
						options.Authentication.AllowAnonymous = true;
					});
				}
			}
			return builder;
		}
	}
}
