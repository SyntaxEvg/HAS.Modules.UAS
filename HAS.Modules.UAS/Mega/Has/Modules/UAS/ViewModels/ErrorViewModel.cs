using System;
using System.Collections.Generic;

namespace Mega.Has.Modules.UAS.ViewModels
{
	// Token: 0x02000056 RID: 86
	public class ErrorViewModel : GlobalViewModel
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x0000F7A5 File Offset: 0x0000D9A5
		public ErrorViewModel()
		{
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000F7AD File Offset: 0x0000D9AD
		public ErrorViewModel(string error)
		{
			this.Error = error;
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000F7BC File Offset: 0x0000D9BC
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x0000F7C4 File Offset: 0x0000D9C4
		public string Error { get; set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000F7CD File Offset: 0x0000D9CD
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0000F7D5 File Offset: 0x0000D9D5
		public string ErrorDescription { get; set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0000F7DE File Offset: 0x0000D9DE
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0000F7E6 File Offset: 0x0000D9E6
		public string ReturnUrl { get; set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0000F7EF File Offset: 0x0000D9EF
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0000F7F7 File Offset: 0x0000D9F7
		public List<string> Informations { get; set; }
	}
}
