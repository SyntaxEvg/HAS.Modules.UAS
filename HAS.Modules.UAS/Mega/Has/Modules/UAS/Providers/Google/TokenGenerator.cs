using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using Microsoft.IdentityModel.Tokens;

namespace Mega.Has.Modules.UAS.Providers.Google
{
	// Token: 0x0200007D RID: 125
	public static class TokenGenerator
	{
		// Token: 0x06000550 RID: 1360 RVA: 0x00011DEC File Offset: 0x0000FFEC
		public static string generateAuthJwt(string issuer, string audience, string thumbprint)
		{
			JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler
			{
				TokenLifetimeInMinutes = 5
			};
			X509Store x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
			x509Store.Open(OpenFlags.ReadOnly);
			X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, false);
			if (x509Certificate2Collection.Count == 0)
			{
				throw new Exception("OpenIdProvider - Unable to found certificate");
			}
			X509Certificate2 x509Certificate = x509Certificate2Collection[0];
			SigningCredentials signingCredentials = new X509SigningCredentials(x509Certificate);
			JwtSecurityTokenHandler jwtSecurityTokenHandler2 = jwtSecurityTokenHandler;
			ClaimsIdentity claimsIdentity = new ClaimsIdentity(new List<Claim>
			{
				new Claim("sub", issuer),
				new Claim("jti", issuer)
			});
			SigningCredentials signingCredentials2 = signingCredentials;
			JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler2.CreateJwtSecurityToken(issuer, audience, claimsIdentity, null, null, null, signingCredentials2);
			x509Store.Close();
			return jwtSecurityTokenHandler.WriteToken(jwtSecurityToken);
		}
	}
}
