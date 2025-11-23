using System;
using System.Runtime.CompilerServices;

namespace Mega.Has.Modules.UAS.ViewModels
{
	// Token: 0x02000057 RID: 87
	public class GlobalViewModel
	{
		// Token: 0x060003F6 RID: 1014 RVA: 0x0000F800 File Offset: 0x0000DA00
		public GlobalViewModel()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 1);
			defaultInterpolatedStringHandler.AppendLiteral("© ");
			defaultInterpolatedStringHandler.AppendFormatted<int>(DateTime.Now.Year);
			defaultInterpolatedStringHandler.AppendLiteral(" MEGA International. All Rights Reserved.");
			this.MegaInfo = defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0000F856 File Offset: 0x0000DA56
		public string MegaInfo { get; }
	}
}
