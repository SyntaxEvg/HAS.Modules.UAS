using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using HAS.Server.SiteModule.Razor;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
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
	// Token: 0x02000037 RID: 55
	[RazorSourceChecksum("SHA256", "3acf720c3d0a424c710ff3664a1140e88b78a6a88a2f23bb915ad107f070ea47", "/Areas/Admin/Views/Hopex/Index.cshtml")]
	[RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
	[RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/Hopex/Index.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Areas_Admin_Views_Hopex_Index : BaseRazorPage<HopexConfigViewModel>
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000A7AB File Offset: 0x000089AB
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

        // Token: 0x0600021C RID: 540 RVA: 0x0000A7E0 File Offset: 0x000089E0
        public override async Task ExecuteAsync()
        {
            this.WriteLiteral("\r\n<div class=\"x_panel\">\r\n    <div class=\"x_title\">\r\n        <h2><b>Hopex Configuration</b></h2>\r\n        <ul class=\"nav navbar-right panel_toolbox\">\r\n        </ul>\r\n\r\n        <div class=\"clearfix\"></div>\r\n    </div>\r\n    <div class=\"x_content\">\r\n        <div class=\"row\">\r\n            <div class=\"col-md-12\">\r\n                ");
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", TagMode.StartTagAndEndTag, "3acf720c3d0a424c710ff3664a1140e88b78a6a88a2f23bb915ad107f070ea475956", (Func<Task>)(async () =>
            {
                this.WriteLiteral("\r\n                    <div class=\"modal fade\" id=\"HopexModal\" tabindex=\"-1\" role=\"dialog\" aria-hidden=\"true\">\r\n                        <div class=\"modal-dialog modal-dialog-centered\" role=\"document\">\r\n                            <div class=\"modal-content\">\r\n                                <div class=\"modal-body text-center h5\">\r\n                                    ");
                this.Write(base.T["To <strong>save</strong> and <strong>apply</strong> the changes, the instance and all related nodes will be totally restarted."]);
                this.WriteLiteral("<br>\r\n                                    ​ ");
                this.Write(base.T["All users will be disconnected."]);
                this.WriteLiteral("\r\n                                </div>\r\n                                <div class=\"modal-footer justify-content-center\">\r\n                                    <button type=\"submit\" class=\"btn btn-danger w-100\">");
                this.Write(base.T["I understand the consequences, restart​"]);
                this.WriteLiteral("</button>\r\n                                    <button type=\"button\" class=\"btn btn-success w-100 mb-3\" data-bs-dismiss=\"modal\">");
                this.Write(base.T["Cancel changes, don't restart​"]);
                this.WriteLiteral("</button>\r\n                                </div>\r\n                            </div>\r\n                        </div>\r\n                    </div>\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("div", TagMode.StartTagAndEndTag, "3acf720c3d0a424c710ff3664a1140e88b78a6a88a2f23bb915ad107f070ea478425", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = base.CreateTagHelper<ValidationSummaryTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = ValidationSummary.ModelOnly;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    <div class=\"form-group\">\r\n                        <div class=\"checkbox\">\r\n                            <label>\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "3acf720c3d0a424c710ff3664a1140e88b78a6a88a2f23bb915ad107f070ea4710311", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider = this.ModelExpressionProvider;
                ViewDataDictionary<HopexConfigViewModel> viewData = base.ViewData;
                ParameterExpression parameterExpression = Expression.Parameter(typeof(HopexConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = modelExpressionProvider.CreateModelExpression<HopexConfigViewModel, bool>(viewData, Expression.Lambda<Func<HopexConfigViewModel, bool>>(Expression.Property(parameterExpression, "Enabled"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_1);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral(" Active\r\n                            </label>\r\n                        </div>\r\n                    </div>\r\n                    <div class=\"form-group\">\r\n                        <div class=\"checkbox\">\r\n                            <label>\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "3acf720c3d0a424c710ff3664a1140e88b78a6a88a2f23bb915ad107f070ea4712331", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider2 = this.ModelExpressionProvider;
                ViewDataDictionary<HopexConfigViewModel> viewData2 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(HopexConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2.For = modelExpressionProvider2.CreateModelExpression<HopexConfigViewModel, bool>(viewData2, Expression.Lambda<Func<HopexConfigViewModel, bool>>(Expression.Property(parameterExpression, "Hidden"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_1);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral(" Hidden\r\n                            </label>\r\n                        </div>\r\n                    </div>\r\n                    <hr />\r\n                    <div class=\"form-group pull-right\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("a", TagMode.StartTagAndEndTag, "3acf720c3d0a424c710ff3664a1140e88b78a6a88a2f23bb915ad107f070ea4714305", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("Cancel");
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper = base.CreateTagHelper<AnchorTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper.Route = (string)Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_2.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_2);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        <button type=\"button\" class=\"btn btn-success\" data-bs-toggle=\"modal\" data-bs-target=\"#HopexModal\">Save</button>\r\n                    </div>\r\n                ");
            }));
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Route = (string)Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_2.Value;
            this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_2);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Method = (string)Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_4.Value;
            this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Hopex_Index.__tagHelperAttribute_4);
            await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
            if (!this.__tagHelperExecutionContext.Output.IsContentModified)
            {
                await this.__tagHelperExecutionContext.SetOutputContentAsync();
            }
            this.Write(this.__tagHelperExecutionContext.Output);
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
            this.WriteLiteral("\r\n            </div>\r\n        </div>\r\n    </div>\r\n</div>");
        }

        // Token: 0x17000115 RID: 277
        // (get) Token: 0x0600021D RID: 541 RVA: 0x0000A823 File Offset: 0x00008A23
        // (set) Token: 0x0600021E RID: 542 RVA: 0x0000A82B File Offset: 0x00008A2B
        [RazorInject]
		public IModelExpressionProvider ModelExpressionProvider { get; private set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000A834 File Offset: 0x00008A34
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000A83C File Offset: 0x00008A3C
		[RazorInject]
		public IUrlHelper Url { get; private set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000A845 File Offset: 0x00008A45
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000A84D File Offset: 0x00008A4D
		[RazorInject]
		public IViewComponentHelper Component { get; private set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000A856 File Offset: 0x00008A56
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000A85E File Offset: 0x00008A5E
		[RazorInject]
		public IJsonHelper Json { get; private set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000A867 File Offset: 0x00008A67
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0000A86F File Offset: 0x00008A6F
		[RazorInject]
		public IHtmlHelper<HopexConfigViewModel> Html { get; private set; }

		// Token: 0x040001E1 RID: 481
		private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("class", new HtmlString("text-danger"), 0);

		// Token: 0x040001E2 RID: 482
		private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("type", "checkbox", 0);

		// Token: 0x040001E3 RID: 483
		private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("asp-route", "Admin/Hopex", 0);

		// Token: 0x040001E4 RID: 484
		private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("class", new HtmlString("btn btn-primary"), 0);

		// Token: 0x040001E5 RID: 485
		private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("method", "post", 0);

		// Token: 0x040001E6 RID: 486
		private TagHelperExecutionContext __tagHelperExecutionContext;

		// Token: 0x040001E7 RID: 487
		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		// Token: 0x040001E8 RID: 488
		private string __tagHelperStringValueBuffer;

		// Token: 0x040001E9 RID: 489
		private TagHelperScopeManager __backed__tagHelperScopeManager;

		// Token: 0x040001EA RID: 490
		private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

		// Token: 0x040001EB RID: 491
		private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

		// Token: 0x040001EC RID: 492
		private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

		// Token: 0x040001ED RID: 493
		private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

		// Token: 0x040001EE RID: 494
		private AnchorTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper;
	}
}
