using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;

namespace HAS.Modules.UAS.Middlewares
{
	// Token: 0x020000C7 RID: 199
	public class ETagMiddleware
	{
		// Token: 0x06000841 RID: 2113 RVA: 0x00018FFC File Offset: 0x000171FC
		public ETagMiddleware(RequestDelegate next)
		{
			this._next = next;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0001900C File Offset: 0x0001720C
		public async Task InvokeAsync(HttpContext context)
		{
			HttpResponse response = context.Response;
			Stream originalStream = response.Body;
			using (MemoryStream ms = new MemoryStream())
			{
				response.Body = ms;
				await this._next(context);
				if (ETagMiddleware.IsEtagSupported(response))
				{
					string text = ETagMiddleware.CalculateChecksum(ms);
					response.Headers[HeaderNames.ETag] = text;
					StringValues stringValues;
					if (context.Request.Headers.TryGetValue(HeaderNames.IfNoneMatch, out stringValues) && text == stringValues)
					{
						response.StatusCode = 304;
						return;
					}
				}
				ms.Position = 0L;
				await ms.CopyToAsync(originalStream);
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00019057 File Offset: 0x00017257
		private static bool IsEtagSupported(HttpResponse response)
		{
			return response.StatusCode == 200 && response.Body.Length <= 204800L && !response.Headers.ContainsKey(HeaderNames.ETag);
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00019094 File Offset: 0x00017294
		private static string CalculateChecksum(MemoryStream ms)
		{
			string text2;
			using (SHA1 sha = SHA1.Create())
			{
				ms.Position = 0L;
				byte[] array = sha.ComputeHash(ms);
				string text = "\"" + WebEncoders.Base64UrlEncode(array) + "\"";
				text2 = text;
			}
			return text2;
		}

		// Token: 0x040005AA RID: 1450
		private readonly RequestDelegate _next;
	}
}
