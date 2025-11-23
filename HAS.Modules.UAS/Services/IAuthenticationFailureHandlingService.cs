using System;
using System.Runtime.CompilerServices;

namespace HAS.Modules.UAS.Services
{
	// Token: 0x020000BE RID: 190
	public interface IAuthenticationFailureHandlingService
	{
	    (bool shouldRejectCall, int nextDurationToWaitFor) ShouldRejectAuthentication(string login);
        // Token: 0x06000821 RID: 2081
       

		// Token: 0x06000822 RID: 2082
		void HandleAuthenticationFailure(string login);
	}
}
