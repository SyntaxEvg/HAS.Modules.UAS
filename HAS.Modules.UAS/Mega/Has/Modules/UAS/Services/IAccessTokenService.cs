using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mega.Has.Modules.UAS.Models;

namespace Mega.Has.Modules.UAS.Services
{
	// Token: 0x0200006A RID: 106
	public interface IAccessTokenService
	{
		// Token: 0x060004A7 RID: 1191
		Task<IEnumerable<AccessToken>> GetAllTokens(TokenKind kind);

		// Token: 0x060004A8 RID: 1192
		Task<IEnumerable<AccessToken>> GetActiveTokens(TokenKind kind);

		// Token: 0x060004A9 RID: 1193
		Task<int> SaveToken(AccessToken token);

		// Token: 0x060004AA RID: 1194
		Task DeleteToken(int tokenId);

		// Token: 0x060004AB RID: 1195
		Task<AccessToken> GetTokenAsync(string token);

		// Token: 0x060004AC RID: 1196
		Task UpdateToken(AccessToken token, string oldPassword);

		// Token: 0x060004AD RID: 1197
		Task<AccessToken> GetTokenByIdAsync(int id);

		// Token: 0x060004AE RID: 1198
		void InsertCurrentPasswordInOldPasswordsList(int tokenId, string oldPassword);
	}
}
