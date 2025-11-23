using System;
using System.Runtime.CompilerServices;

namespace HAS.Modules.UAS.Services
{
	// Token: 0x020000BF RID: 191
	public interface IAuthenticationFailureRepository
	{
		// Token: 0x06000823 RID: 2083
		void Set(string login);

		// Token: 0x06000824 RID: 2084
		
        (bool shouldRejectCall, int nextDurationToWaitFor) Get(string login);

    }
}
