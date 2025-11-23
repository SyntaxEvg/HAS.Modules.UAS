using System;
using System.Threading.Tasks;
using HAS.Modules.UAS.Extensions;
using HAS.Modules.UAS.Services.Factories;
using Mega.Has.Commons;
using Mega.Has.Instrumentation;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.WebSite;
using Mega.Has.WebSite.LoginWorkflow;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Net.Http.Headers;

public class Program
{
    private static async Task Main(string[] args)
    {
        var moduleConfiguration = await ModuleConfiguration.CreateAsync(args, null) ?? new ModuleConfiguration(args, null);

        var webApplicationOptions = new WebApplicationOptions
        {
            Args = args,
            ContentRootPath = moduleConfiguration.Folder
        };

        var builder = WebApplication.CreateBuilder(webApplicationOptions);

        builder.WebHost
            .UseHASInstrumentation(moduleConfiguration)
            .UseUrls(moduleConfiguration.ServerInstanceUrl)
            .UseKestrel(options =>
            {
                options.AddServerHeader = false;
            });

        builder.Services.ConfigureForwardedHeaders();
        builder.Services.AddApplicationSetting<UasSettings>("UAS settings", false);
        builder.Services.AddSingleton<IHopexSSPClient, HopexSSPCLient>();

        builder.Services.AddControllersWithViews()
            .AddViewLocalization()
            .AddDataAnnotationsLocalization()
            .AddMvcOptions(options =>
            {
                options.Filters.Add(new ResponseCacheAttribute
                {
                    NoStore = true,
                    Location = ResponseCacheLocation.None
                });
            });

        builder.Services.ConfigureWindowsAuthentication();
        builder.Services.ConfigureUAS();
        builder.Services.AddTransient<IViewModelFactory, ViewModelFactory>();
        builder.ConfigureWindowsAuthenticationSchemes();

        var app = builder.Build();

        var hopexConfiguration = app.Services.GetRequiredService<IModuleConfiguration>();
        var traceInstrumentation = app.Services.GetRequiredService<ITraceInstrumentation>();

        app.UseForwardedHeaders();

        var publicAddress = hopexConfiguration.ClusterConfiguration.RuntimeClusterSettings.PublicAddress;
        var uri = publicAddress.Split("://");

        if (uri.Length == 2)
        {
            app.Use((context, next) =>
            {
                context.Request.Protocol = uri[0];
                context.Request.Host = new HostString(uri[1]);
                return next();
            });
        }

        app.UseHASModule();

        app.UseStaticFiles(new StaticFileOptions
        {
            OnPrepareResponse = context =>
            {
                if (hopexConfiguration.ClusterConfiguration.StartingArguments.IsDevelopmentMode != true)
                {
                    var headers = context.Context.Response.GetTypedHeaders();
                    headers.CacheControl = new CacheControlHeaderValue
                    {
                        Public = true,
                        MaxAge = TimeSpan.FromDays(2.0)
                    };
                }
            }
        });

        app.UseRouting();
        app.UseIdentityServer();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
            endpoints.MapAreaControllerRoute("Admin", "admin", "{area:exists}/{controller=Home}/{action=Index}/{id?}");
        });

        await app.RunAsync();
    }
}