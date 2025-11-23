using HAS.Server.SiteModule.Razor;
using HAS.Server.TagHelpers;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.AspNetCore.Razor.Language;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
    [RazorSourceChecksum("SHA256", "a543bfd4a0146f6f615459243b3c497100f1fb9100ae73e1b94c728a90cdbe7d", "/Areas/Admin/Views/AccessToken/Create.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/AccessToken/Create.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_AccessToken_Create : BaseRazorPage<AccessTokenViewModel>
    {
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

        public override async Task ExecuteAsync()
        {
            this.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-12 col-sm-12 col-xs-12\">\r\n        <div class=\"row\">\r\n            <div class=\"col-12\">\r\n                <div class=\"m-1\">\r\n                    <h2>User account</h2>\r\n                </div>\r\n                <div class=\"border bg-light py-2 px-3 rounded shadow\">\r\n                    ");
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", 0, "a543bfd4a0146f6f615459243b3c497100f1fb9100ae73e1b94c728a90cdbe7d16813", async delegate
            {
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input",Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "a543bfd4a0146f6f615459243b3c497100f1fb9100ae73e1b94c728a90cdbe7d17120", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<AccessTokenViewModel, string>(base.ViewData, (__model) => __model.AssignableElementId);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_AccessToken_Create.__tagHelperAttribute_0.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_AccessToken_Create.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "a543bfd4a0146f6f615459243b3c497100f1fb9100ae73e1b94c728a90cdbe7d18912", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<AccessTokenViewModel, string>(base.ViewData, (__model) => __model.Login);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_AccessToken_Create.__tagHelperAttribute_0.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_AccessToken_Create.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "a543bfd4a0146f6f615459243b3c497100f1fb9100ae73e1b94c728a90cdbe7d20690", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<AccessTokenViewModel, string>(base.ViewData, (__model) => __model.UserId);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_AccessToken_Create.__tagHelperAttribute_0.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_AccessToken_Create.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
            });
        }

        [RazorInject]
        public IModelExpressionProvider ModelExpressionProvider { get; private set; }

        [RazorInject]
        public IUrlHelper Url { get; private set; }

        [RazorInject]
        public IViewComponentHelper Component { get; private set; }

        [RazorInject]
        public IJsonHelper Json { get; private set; }

        [RazorInject]
        public IHtmlHelper<AccessTokenViewModel> Html { get; private set; }

        private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("type", "hidden", 0);

        private TagHelperExecutionContext __tagHelperExecutionContext;

        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

        private string __tagHelperStringValueBuffer;

        private TagHelperScopeManager __backed__tagHelperScopeManager;

        private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

        private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

        private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

        private ValidationMessageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
    }
}