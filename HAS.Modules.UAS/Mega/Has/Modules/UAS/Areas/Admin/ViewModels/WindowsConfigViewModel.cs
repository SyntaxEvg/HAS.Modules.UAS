using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Server.HttpSys;

namespace Mega.Has.Modules.UAS.Areas.Admin.ViewModels
{
	// Token: 0x020000AB RID: 171
	public class WindowsConfigViewModel
	{
		// Token: 0x06000799 RID: 1945 RVA: 0x00017DD0 File Offset: 0x00015FD0
		public WindowsConfigViewModel()
		{
			this.WindowsSourceIdentifiers = new SelectListItem[]
			{
				new SelectListItem("Standard", "Standard", true),
				new SelectListItem("sAMAccountName", "sAMAccountName"),
				new SelectListItem("EmployeeId", "EmployeeId")
			};
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00017E3C File Offset: 0x0001603C
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x00017E44 File Offset: 0x00016044
		public int Id { get; set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00017E4D File Offset: 0x0001604D
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x00017E55 File Offset: 0x00016055
		[DisplayName("Is enabled")]
		public bool Enabled { get; set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x00017E5E File Offset: 0x0001605E
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x00017E66 File Offset: 0x00016066
		[DisplayName("ClaimForRoles")]
		public string ClaimForRoles { get; set; } = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00017E6F File Offset: 0x0001606F
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00017E77 File Offset: 0x00016077
		[DisplayName("Display name")]
		[Required]
		public string DisplayName { get; set; } = "Windows";

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00017E80 File Offset: 0x00016080
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00017E88 File Offset: 0x00016088
		[DisplayName("Windows Role")]
		public string WindowsRole { get; set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00017E91 File Offset: 0x00016091
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x00017E99 File Offset: 0x00016099
		[DisplayName("Windows Source Identifier")]
		public string WindowsSourceIdentifier { get; set; }

        // Token: 0x17000321 RID: 801
        // (get) Token: 0x060007A6 RID: 1958 RVA: 0x00017EA2 File Offset: 0x000160A2
        // (set) Token: 0x060007A7 RID: 1959 RVA: 0x00017EE0 File Offset: 0x000160E0
        public AuthenticationSchemes AuthenticationScheme
        {
            get
            {
                this._schemes = AuthenticationSchemes.None;
                if (this.Basic)
                {
                    this._schemes |= AuthenticationSchemes.Basic;
                }
                if (this.Negociate)
                {
                    this._schemes |= AuthenticationSchemes.Negotiate;
                }
                return this._schemes;
            }
            set
            {
                this._schemes = value;
                this.Basic = this._schemes.HasFlag(AuthenticationSchemes.Basic);
                this.Negociate = this._schemes.HasFlag(AuthenticationSchemes.Negotiate);
            }
        }
        // Token: 0x17000322 RID: 802
        // (get) Token: 0x060007A8 RID: 1960 RVA: 0x00017F38 File Offset: 0x00016138
        // (set) Token: 0x060007A9 RID: 1961 RVA: 0x00017F40 File Offset: 0x00016140
        [DisplayName("Basic")]
		public bool Basic { get; set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x00017F49 File Offset: 0x00016149
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x00017F51 File Offset: 0x00016151
		[DisplayName("Negociate")]
		public bool Negociate { get; set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00017F5A File Offset: 0x0001615A
		public IEnumerable<SelectListItem> WindowsSourceIdentifiers { get; }

		// Token: 0x0400055A RID: 1370
		private AuthenticationSchemes _schemes;
	}
}
