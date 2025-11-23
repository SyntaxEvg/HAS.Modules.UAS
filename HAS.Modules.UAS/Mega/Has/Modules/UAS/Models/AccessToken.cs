using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Claims;

namespace Mega.Has.Modules.UAS.Models
{
	// Token: 0x02000082 RID: 130
	public class AccessToken
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00012475 File Offset: 0x00010675
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x0001247D File Offset: 0x0001067D
		public int Id { get; set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00012486 File Offset: 0x00010686
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001248E File Offset: 0x0001068E
		public string Description { get; set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00012497 File Offset: 0x00010697
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x0001249F File Offset: 0x0001069F
		public string TokenName { get; set; } = "";

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x000124A8 File Offset: 0x000106A8
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x000124B0 File Offset: 0x000106B0
		public string Password { get; set; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x000124B9 File Offset: 0x000106B9
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x000124C1 File Offset: 0x000106C1
		public DateTime? PasswordExpirationDate { get; set; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x000124CA File Offset: 0x000106CA
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x000124D2 File Offset: 0x000106D2
		public string ProviderName { get; set; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x000124DB File Offset: 0x000106DB
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x000124E3 File Offset: 0x000106E3
		public DateTime? ExpirationDate { get; set; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x000124EC File Offset: 0x000106EC
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x000124F4 File Offset: 0x000106F4
		public TokenKind Kind { get; set; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x000124FD File Offset: 0x000106FD
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x00012505 File Offset: 0x00010705
		public virtual ICollection<AccessTokenClaim> UserClaims { get; set; } = new List<AccessTokenClaim>();

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0001250E File Offset: 0x0001070E
		[NotMapped]
		public IEnumerable<Claim> Claims
		{
			get
			{
				return this.UserClaims.Select((AccessTokenClaim c) => new Claim(c.Type, c.Value));
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0001253C File Offset: 0x0001073C
		[NotMapped]
		public bool IsActive
		{
			get
			{
				return this.ExpirationDate == null || this.ExpirationDate > DateTime.UtcNow;
			}
		}
	}
}
