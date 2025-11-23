using System;
using System.Text;
using System.Text.Json;
using System.Web;
using Mega.Has.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace HAS.Modules.UAS.Extensions
{
    public static class HttpRequestExtensions
    {
        public static HopexIdentity GetLastConnectionCookie(this HttpRequest request)
        {
            HopexIdentity hopexIdentity = new HopexIdentity();
            string text;
            if (request.Cookies.TryGetValue("LastCnx", out text))
            {
                try
                {
                    HopexIdentity.IdentityCookieStruct identityCookieStruct = JsonSerializer.Deserialize<HopexIdentity.IdentityCookieStruct>(text, JsonSerialization.Options);
                    hopexIdentity.EnvironmentId = identityCookieStruct.EnvironmentId;
                    hopexIdentity.ProfileId = identityCookieStruct.ProfileId;
                    hopexIdentity.DatabaseId = identityCookieStruct.DatabaseId;
                }
                catch
                {
                }
            }
            return hopexIdentity;
        }

        public static bool IsHopexLogin(this HttpRequest request, string returnUrl = null)
        {
            if (returnUrl != null)
            {
                string currentScope = HttpRequestExtensions.GetCurrentScope(returnUrl);
                return currentScope.Contains("hopex_mapping");
            }
            return request.QueryString.Value.Contains("hopex_mapping");
        }

        public static (string userName, string password) GetBasicAuthCredentials(this HttpRequest request)
        {
            StringValues authorization = request.Headers.Authorization;
            if (!string.IsNullOrEmpty(authorization))
            {
                string[] array = authorization.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (array.Length == 2 && array[0] == "Basic")
                {
                    byte[] array2 = Convert.FromBase64String(array[1]);
                    string @string = Encoding.UTF8.GetString(array2);
                    string[] array3 = @string.Split(':', StringSplitOptions.None);
                    if (array3.Length == 2)
                    {
                        return (array3[0], array3[1]);
                    }
                }
            }
            return (string.Empty, string.Empty);
        }

        private static string GetCurrentScope(string returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl))
            {
                int num = returnUrl.IndexOf('?');
                if (num > 0)
                {
                    return HttpUtility.ParseQueryString(returnUrl.Substring(num + 1)).Get("scope");
                }
            }
            return null;
        }
    }
}