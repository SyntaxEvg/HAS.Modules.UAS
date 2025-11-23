using HAS.Server.SiteModule.Razor;
using Mega.Has.Modules.UAS.ViewModels;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
	// Token: 0x02000045 RID: 69
	[RazorSourceChecksum("SHA256", "b45dae28e1e1424999910ea5c60066feec960575993268b4d4ec8e3cdc068f6d", "/Views/Account/LoggedOut.cshtml")]
	[RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
	[RazorCompiledItemMetadata("Identifier", "/Views/Account/LoggedOut.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views_Account_LoggedOut : BaseRazorPage<LoggedOutViewModel>
	{
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000C486 File Offset: 0x0000A686
		private TagHelperScopeManager __tagHelperScopeManager
		{
			get
			{
				if (this.__backed__tagHelperScopeManager == null)
				{
					this.__backed__tagHelperScopeManager = new TagHelperScopeManager(new Action<HtmlEncoder>(base.StartTagHelperWritingScope), new Func<TagHelperContent>(base.EndTagHelperWritingScope));
				}
				return this.__backed__tagHelperScopeManager;
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000C4BC File Offset: 0x0000A6BC
		public override async Task ExecuteAsync()
		{
			this.WriteLiteral("\r\n");
			base.ViewData["signed-out"] = true;
			this.WriteLiteral("\r\n<div class=\"login\">\r\n    <div class=\"account-login border shadow rounded pt-3\">\r\n        <div class=\"text-center py-3 \">\r\n            ");
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "b45dae28e1e1424999910ea5c60066feec960575993268b4d4ec8e3cdc068f6d5234", async delegate
			{
			});
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = base.CreateTagHelper<ImageTagHelper>();
			this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = (string)Views_Account_LoggedOut.__tagHelperAttribute_0.Value;
			this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_LoggedOut.__tagHelperAttribute_0);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_LoggedOut.__tagHelperAttribute_1);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_LoggedOut.__tagHelperAttribute_2);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion = true;
			this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion, 0);
			await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
			if (!this.__tagHelperExecutionContext.Output.IsContentModified)
			{
				await this.__tagHelperExecutionContext.SetOutputContentAsync();
			}
			this.Write(this.__tagHelperExecutionContext.Output);
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
			this.WriteLiteral("\r\n        </div>\r\n        <h5 class=\"m-2\">");
			this.Write(base.T["Logout"]);
			this.WriteLiteral("</h5>\r\n        <div class=\"m-2 alert alert-success text-center\">");
			this.Write(base.T["You are now logged out"]);
			this.WriteLiteral("</div>\r\n        <div class=\"text-center\">\r\n");
			if (base.Model.PostLogoutRedirectUri != null)
			{
				this.WriteLiteral("                <div>\r\n                    Click <a class=\"PostLogoutRedirectUri\"");
				this.BeginWriteAttribute("href", " href=\"", 714, "\"", 749, 1);
				base.WriteAttributeValue("", 721, base.Model.PostLogoutRedirectUri, 721, 28, false);
				this.EndWriteAttribute();
				this.WriteLiteral(">here</a> to return to the\r\n                    <span>");
				this.Write(base.Model.ClientName);
				this.WriteLiteral("</span> application.\r\n                </div>\r\n");
			}
			this.WriteLiteral("\r\n");
			if (base.Model.SignOutIframeUrl != null)
			{
				this.WriteLiteral("                <iframe width=\"0\" height=\"0\"");
				this.BeginWriteAttribute("src", " src=\"", 993, "\"", 1022, 1);
				base.WriteAttributeValue("", 999, base.Model.SignOutIframeUrl, 999, 23, false);
				this.EndWriteAttribute();
				this.WriteLiteral("></iframe>\r\n");
			}
			this.WriteLiteral("        </div>\r\n    </div>\r\n</div>\r\n\r\n");
			
            this.DefineSection("scripts", (RenderAsyncDelegate)(async () =>
            {
                this.WriteLiteral("\r\n\r\n");
                if (base.Model.AutomaticRedirectAfterSignOut)
                {
                    this.WriteLiteral("        <script src=\"/uas/js/signout-redirect.js\"></script>\r\n");
                }
            }));
        }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000C4FF File Offset: 0x0000A6FF
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0000C507 File Offset: 0x0000A707
		[RazorInject]
		public IModelExpressionProvider ModelExpressionProvider { get; private set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000C510 File Offset: 0x0000A710
		// (set) Token: 0x06000307 RID: 775 RVA: 0x0000C518 File Offset: 0x0000A718
		[RazorInject]
		public IUrlHelper Url { get; private set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000C521 File Offset: 0x0000A721
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000C529 File Offset: 0x0000A729
		[RazorInject]
		public IViewComponentHelper Component { get; private set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000C532 File Offset: 0x0000A732
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0000C53A File Offset: 0x0000A73A
		[RazorInject]
		public IJsonHelper Json { get; private set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0000C543 File Offset: 0x0000A743
		// (set) Token: 0x0600030D RID: 781 RVA: 0x0000C54B File Offset: 0x0000A74B
		[RazorInject]
		public IHtmlHelper<LoggedOutViewModel> Html { get; private set; }

		// Token: 0x040002C7 RID: 711
		private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("src", "/_customs/has.uas/images/logo-H.png", 0);

		// Token: 0x040002C8 RID: 712
		private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("class", new HtmlString("titleimg"), 0);

		// Token: 0x040002C9 RID: 713
		private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("alt", new HtmlString("HOPEX"), 0);

		// Token: 0x040002CA RID: 714
		private TagHelperExecutionContext __tagHelperExecutionContext;

		// Token: 0x040002CB RID: 715
		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		// Token: 0x040002CC RID: 716
		private string __tagHelperStringValueBuffer;

		// Token: 0x040002CD RID: 717
		private TagHelperScopeManager __backed__tagHelperScopeManager;

		// Token: 0x040002CE RID: 718
		private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;
	}
}
