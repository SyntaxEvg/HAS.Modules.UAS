using CSharpFunctionalExtensions;
using IdentityServer4.Models;
using IdentityServer4.Validation;
using Mega.Has.Modules.UAS.Models;
using Microsoft.AspNetCore.Authentication;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Mega.Has.Modules.UAS.Hopex
{
	// Token: 0x02000096 RID: 150
	public class HopexResourceOwnerPasswordValidator : IResourceOwnerPasswordValidator
	{
		// Token: 0x0600065D RID: 1629 RVA: 0x00015F0F File Offset: 0x0001410F
		public HopexResourceOwnerPasswordValidator(HopexUserManagement users, ISystemClock clock)
		{
			this._users = users;
			this._clock = clock;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00015F28 File Offset: 0x00014128
		public async Task ValidateAsync(ResourceOwnerPasswordValidationContext context)
		{
			if (context.UserName != null && context.Password != null)
			{
				string text = null;
				string text2 = context.UserName;
				int num = text2.IndexOf('@');
				if (num > 0)
				{
					text = text2.Substring(num + 1);
					text2 = text2.Substring(0, num);
				}
				Result<AccessToken> result = await this._users.GetCredential(text2, context.Password, text);
				Result<AccessToken> result2 = result;
				if (result2.IsFailure)
				{
					return;
				}
				AccessToken value = result2.Value;
				if (value != null)
				{
					context.Result = new GrantValidationResult(value.Id.ToString(), "pwd", this._clock.UtcNow.UtcDateTime, value.Claims.Select((Claim c) => new Claim(c.Type, c.Value)), "local", null);
					return;
				}
			}
			context.Result = new GrantValidationResult(TokenRequestErrors.InvalidGrant, "invalid credential", null);
		}

		// Token: 0x040004B8 RID: 1208
		private readonly HopexUserManagement _users;

		// Token: 0x040004B9 RID: 1209
		private readonly ISystemClock _clock;
	}
}
