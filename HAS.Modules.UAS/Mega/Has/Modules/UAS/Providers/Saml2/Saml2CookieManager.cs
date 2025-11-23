using System;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Mega.Has.Modules.UAS.Providers.Saml2
{
	// Token: 0x0200007A RID: 122
	internal class Saml2CookieManager : ICookieManager
	{
		// Token: 0x06000519 RID: 1305 RVA: 0x00010FF3 File Offset: 0x0000F1F3
		public Saml2CookieManager(ILogger logger)
		{
			this._cookieManager = new ChunkingCookieManager();
			this._logger = logger;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00011010 File Offset: 0x0000F210
		public void AppendResponseCookie(HttpContext context, string key, string value, CookieOptions options)
		{
			int num = 300;
			IHeaderDictionary headers = context.Response.Headers;
			string text = "set-cookie";
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 3);
			defaultInterpolatedStringHandler.AppendFormatted(key);
			defaultInterpolatedStringHandler.AppendLiteral("=");
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral("; path=/; SameSite=None; Secure; HttpOnly;Max-Age=");
			defaultInterpolatedStringHandler.AppendFormatted<int>(num);
			headers.Append(text, defaultInterpolatedStringHandler.ToStringAndClear());
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00011080 File Offset: 0x0000F280
		public void DeleteCookie(HttpContext context, string key, CookieOptions options)
		{
			options.Secure = true;
			try
			{
				this._cookieManager.DeleteCookie(context, key, options);
				context.Response.Cookies.Delete(key, options);
			}
			catch
			{
				LoggerExtensions.LogError(this._logger, "Error On DeleteCookie " + key, Array.Empty<object>());
			}
			LoggerExtensions.LogInformation(this._logger, "DeleteCookie " + key, Array.Empty<object>());
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00011100 File Offset: 0x0000F300
		public string GetRequestCookie(HttpContext context, string key)
		{
			return this._cookieManager.GetRequestCookie(context, key);
		}

		// Token: 0x0400041E RID: 1054
		private readonly ChunkingCookieManager _cookieManager;

		// Token: 0x0400041F RID: 1055
		private readonly ILogger _logger;
	}
}
