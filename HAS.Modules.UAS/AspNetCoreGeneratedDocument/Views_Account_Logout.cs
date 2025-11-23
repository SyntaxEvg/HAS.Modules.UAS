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
	// Token: 0x02000047 RID: 71
	[RazorSourceChecksum("SHA256", "f925a10d1317eafe805a2db5dc4a918f89321a7445c42551b703aa5017889be1", "/Views/Account/Logout.cshtml")]
	[RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
	[RazorCompiledItemMetadata("Identifier", "/Views/Account/Logout.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views_Account_Logout : BaseRazorPage<LogoutViewModel>
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000C963 File Offset: 0x0000AB63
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

		// Token: 0x06000324 RID: 804 RVA: 0x0000C998 File Offset: 0x0000AB98
		public override async Task ExecuteAsync()
		{
			this.WriteLiteral("\r\n    <div class=\"login\">\r\n        <div class=\"account-login border shadow rounded\">\r\n            <div class=\"text-center py-3 \">\r\n            ");
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "f925a10d1317eafe805a2db5dc4a918f89321a7445c42551b703aa5017889be15488", async delegate
			{
			});
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = base.CreateTagHelper<ImageTagHelper>();
			this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = (string)Views_Account_Logout.__tagHelperAttribute_0.Value;
			this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Logout.__tagHelperAttribute_0);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Logout.__tagHelperAttribute_1);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Logout.__tagHelperAttribute_2);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion = true;
			this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion, 0);
			await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
			if (!this.__tagHelperExecutionContext.Output.IsContentModified)
			{
				await this.__tagHelperExecutionContext.SetOutputContentAsync();
			}
			this.Write(this.__tagHelperExecutionContext.Output);
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
			this.WriteLiteral("\r\n            </div>\r\n            <h5 class=\"mx-2\">");
			this.Write(base.T["Would you like to logout ?"]);
			this.WriteLiteral("</h5>\r\n\r\n            ");
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", 0, "f925a10d1317eafe805a2db5dc4a918f89321a7445c42551b703aa5017889be17605", async delegate
			{
				this.WriteLiteral("\r\n                <input type=\"hidden\" name=\"logoutId\"");
				this.BeginWriteAttribute("value", " value=\"", 453, "\"", 476, 1);
				base.WriteAttributeValue("", 461, base.Model.LogoutId, 461, 15, false);
				this.EndWriteAttribute();
				this.WriteLiteral(" />\r\n            <button class=\"btn btn-hopex btn-success\" type=\"submit\" id=\"btnSubmit\">");
				this.Write(base.T["Yes"]);
				this.WriteLiteral("</button>\r\n            ");
			});
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
			this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
			this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Action = (string)Views_Account_Logout.__tagHelperAttribute_3.Value;
			this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Logout.__tagHelperAttribute_3);
			await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
			if (!this.__tagHelperExecutionContext.Output.IsContentModified)
			{
				await this.__tagHelperExecutionContext.SetOutputContentAsync();
			}
			this.Write(this.__tagHelperExecutionContext.Output);
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
			this.WriteLiteral("\r\n        </div>\r\n    </div>\r\n");
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000C9DB File Offset: 0x0000ABDB
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000C9E3 File Offset: 0x0000ABE3
		[RazorInject]
		public IModelExpressionProvider ModelExpressionProvider { get; private set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000C9EC File Offset: 0x0000ABEC
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		[RazorInject]
		public IUrlHelper Url { get; private set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0000C9FD File Offset: 0x0000ABFD
		// (set) Token: 0x0600032A RID: 810 RVA: 0x0000CA05 File Offset: 0x0000AC05
		[RazorInject]
		public IViewComponentHelper Component { get; private set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000CA0E File Offset: 0x0000AC0E
		// (set) Token: 0x0600032C RID: 812 RVA: 0x0000CA16 File Offset: 0x0000AC16
		[RazorInject]
		public IJsonHelper Json { get; private set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000CA1F File Offset: 0x0000AC1F
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000CA27 File Offset: 0x0000AC27
		[RazorInject]
		public IHtmlHelper<LogoutViewModel> Html { get; private set; }

		// Token: 0x040002F4 RID: 756
		private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("src", "/_customs/has.uas/images/logo-H.png", 0);

		// Token: 0x040002F5 RID: 757
		private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("class", new HtmlString("titleimg"), 0);

		// Token: 0x040002F6 RID: 758
		private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("alt", new HtmlString("HOPEX"), 0);

		// Token: 0x040002F7 RID: 759
		private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("asp-action", "Logout", 0);

		// Token: 0x040002F8 RID: 760
		private TagHelperExecutionContext __tagHelperExecutionContext;

		// Token: 0x040002F9 RID: 761
		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		// Token: 0x040002FA RID: 762
		private string __tagHelperStringValueBuffer;

		// Token: 0x040002FB RID: 763
		private TagHelperScopeManager __backed__tagHelperScopeManager;

		// Token: 0x040002FC RID: 764
		private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;

		// Token: 0x040002FD RID: 765
		private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

		// Token: 0x040002FE RID: 766
		private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;
	}
}
