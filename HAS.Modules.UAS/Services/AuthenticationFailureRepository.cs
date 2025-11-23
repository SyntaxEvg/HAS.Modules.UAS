using System;
using System.Runtime.CompilerServices;
using HAS.Server.Commons.Time;
using Microsoft.Extensions.Caching.Memory;

namespace HAS.Modules.UAS.Services
{
	// Token: 0x020000BA RID: 186
	public class AuthenticationFailureRepository : IAuthenticationFailureRepository
	{
		// Token: 0x06000816 RID: 2070 RVA: 0x0001835E File Offset: 0x0001655E
		public AuthenticationFailureRepository(IMemoryCache cache, ICurrentDateTimeProvider currentDateTimeProvider)
		{
			this._cache = cache;
			this._currentDateTimeProvider = currentDateTimeProvider;
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00018374 File Offset: 0x00016574
		public void Set(string login)
		{
			string text = login + "_NextPossibleTry";
			string text2 = login + "_FailuresCount";
			int num;
			if (CacheExtensions.TryGetValue<int>(this._cache, text2, out num))
			{
				int num2 = 1 << num;
				CacheExtensions.Set<DateTime>(this._cache, text, this._currentDateTimeProvider.UtcNow().AddSeconds((double)num2), DateTimeOffset.MaxValue);
				CacheExtensions.Set<int>(this._cache, text2, AuthenticationFailureRepository.IncrementFailureCount(num), DateTimeOffset.MaxValue);
				return;
			}
			CacheExtensions.Set<DateTime>(this._cache, text, this._currentDateTimeProvider.UtcNow().AddSeconds(2.0), DateTimeOffset.MaxValue);
			CacheExtensions.Set<int>(this._cache, text2, 1, DateTimeOffset.MaxValue);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00018433 File Offset: 0x00016633
		private static int IncrementFailureCount(int failuresCount)
		{
			return Math.Min(16, failuresCount + 1);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00018440 File Offset: 0x00016640
		//[return: TupleElementNames(new string[] { "shouldRejectCall", "nextDurationToWaitFor" })]
		public (bool shouldRejectCall, int nextDurationToWaitFor) Get(string login)
		{
			string text = login + "_NextPossibleTry";
			string text2 = login + "_FailuresCount";
			DateTime dateTime;
			int num;
			if (CacheExtensions.TryGetValue<DateTime>(this._cache, text, out dateTime) && CacheExtensions.TryGetValue<int>(this._cache, text2, out num))
			{
				if (dateTime > this._currentDateTimeProvider.UtcNow())
				{
					int num2 = 1 << num;
					CacheExtensions.Set<DateTime>(this._cache, text, this._currentDateTimeProvider.UtcNow().AddSeconds((double)num2), DateTimeOffset.MaxValue);
					CacheExtensions.Set<int>(this._cache, text2, AuthenticationFailureRepository.IncrementFailureCount(num), DateTimeOffset.MaxValue);
					return new ValueTuple<bool, int>(true, num2);
				}
				this._cache.Remove(text);
				this._cache.Remove(text2);
			}
			return new ValueTuple<bool, int>(false, 0);
		}

		// Token: 0x04000598 RID: 1432
		private const string _NEXT_POSSIBLE_LOGIN_TRY_KEY = "_NextPossibleTry";

		// Token: 0x04000599 RID: 1433
		private const string _LOGIN_FAILURES_COUNT_KEY = "_FailuresCount";

		// Token: 0x0400059A RID: 1434
		private readonly IMemoryCache _cache;

		// Token: 0x0400059B RID: 1435
		private readonly ICurrentDateTimeProvider _currentDateTimeProvider;
	}
}
