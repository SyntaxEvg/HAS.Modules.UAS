using System;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using HAS.Server.SiteModule.Razor;
using Mega.Has.Modules.UAS.ViewModels;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace AspNetCoreGeneratedDocument
{
	// Token: 0x02000044 RID: 68
	[RazorSourceChecksum("SHA256", "e5d36ed7c102ab535c6d118909c21294d613f1fdb1ebf16e30656bf892405f1d", "/Views/Account/Error.cshtml")]
	[RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
	[RazorCompiledItemMetadata("Identifier", "/Views/Account/Error.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views_Account_Error : BaseRazorPage<ErrorViewModel>
	{
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000C34F File Offset: 0x0000A54F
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

		// Token: 0x060002F5 RID: 757 RVA: 0x0000C384 File Offset: 0x0000A584
		public override async Task ExecuteAsync()
		{
			this.WriteLiteral("\r\n\r\n<div class=\"login\">\r\n    <div class=\"account-login border shadow rounded pt-3\">\r\n        <div class=\"text-center py-3 \">\r\n            ");
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("img",TagMode.SelfClosing, "e5d36ed7c102ab535c6d118909c21294d613f1fdb1ebf16e30656bf892405f1d4895", async delegate
			{
			});
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = base.CreateTagHelper<ImageTagHelper>();
			this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = (string)Views_Account_Error.__tagHelperAttribute_0.Value;
			this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Error.__tagHelperAttribute_0);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Error.__tagHelperAttribute_1);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Error.__tagHelperAttribute_2);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion = true;
			this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion, 0);
			await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
			if (!this.__tagHelperExecutionContext.Output.IsContentModified)
			{
				await this.__tagHelperExecutionContext.SetOutputContentAsync();
			}
			this.Write(this.__tagHelperExecutionContext.Output);
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
			this.WriteLiteral("\r\n        </div>\r\n        <div class=\"lead\">\r\n            <h2>");
			this.Write(base.T["Login Error"]);
			this.WriteLiteral("</h2>\r\n        </div>\r\n        <div class=\"alert alert-danger\">\r\n            ");
			this.Write(base.T["Sorry, there was an error"]);
			this.WriteLiteral("\r\n\r\n");
			if (base.Model.Error != null)
			{
				this.WriteLiteral("                <strong>\r\n                    <em>\r\n                        ");
				this.Write(base.Model.Error);
				this.WriteLiteral("\r\n                    </em>\r\n                </strong>\r\n");
				if (base.Model.ErrorDescription != null)
				{
					this.WriteLiteral("                    <div>");
					this.Write(base.Model.ErrorDescription);
					this.WriteLiteral(" </div>\r\n");
				}
			}
			this.WriteLiteral("        </div>\r\n    </div>\r\n</div>");
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000C3C7 File Offset: 0x0000A5C7
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000C3CF File Offset: 0x0000A5CF
		[RazorInject]
		public IModelExpressionProvider ModelExpressionProvider { get; private set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000C3D8 File Offset: 0x0000A5D8
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
		[RazorInject]
		public IUrlHelper Url { get; private set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000C3E9 File Offset: 0x0000A5E9
		// (set) Token: 0x060002FB RID: 763 RVA: 0x0000C3F1 File Offset: 0x0000A5F1
		[RazorInject]
		public IViewComponentHelper Component { get; private set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0000C3FA File Offset: 0x0000A5FA
		// (set) Token: 0x060002FD RID: 765 RVA: 0x0000C402 File Offset: 0x0000A602
		[RazorInject]
		public IJsonHelper Json { get; private set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000C40B File Offset: 0x0000A60B
		// (set) Token: 0x060002FF RID: 767 RVA: 0x0000C413 File Offset: 0x0000A613
		[RazorInject]
		public IHtmlHelper<ErrorViewModel> Html { get; private set; }

		// Token: 0x040002BA RID: 698
		private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("src", "/_customs/has.uas/images/logo-H.png", 0);

		// Token: 0x040002BB RID: 699
		private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("class", new HtmlString("titleimg"), 0);

		// Token: 0x040002BC RID: 700
		private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("alt", new HtmlString("HOPEX"), 0);

		// Token: 0x040002BD RID: 701
		private TagHelperExecutionContext __tagHelperExecutionContext;

		// Token: 0x040002BE RID: 702
		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		// Token: 0x040002BF RID: 703
		private string __tagHelperStringValueBuffer;

		// Token: 0x040002C0 RID: 704
		private TagHelperScopeManager __backed__tagHelperScopeManager;

		// Token: 0x040002C1 RID: 705
		private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;
	}
}
