using System;
using System.Runtime.CompilerServices;

namespace HAS.Modules.UAS.Services
{
	// Token: 0x020000B9 RID: 185
	public class AuthenticationFailureHandlingService : IAuthenticationFailureHandlingService
	{
		// Token: 0x06000813 RID: 2067 RVA: 0x00018324 File Offset: 0x00016524
		public AuthenticationFailureHandlingService(IAuthenticationFailureRepository cache)
		{
			if (cache == null)
			{
				throw new NullReferenceException("cache");
			}
			this._failuresRepository = cache;
		}

        public (bool shouldRejectCall, int nextDurationToWaitFor) ShouldRejectAuthentication(string login)
        {
            return this._failuresRepository.Get(login);
        }

        // Token: 0x06000815 RID: 2069 RVA: 0x00018350 File Offset: 0x00016550
        public void HandleAuthenticationFailure(string login)
		{
			this._failuresRepository.Set(login);
		}

		// Token: 0x04000597 RID: 1431
		private readonly IAuthenticationFailureRepository _failuresRepository;
	}
}
