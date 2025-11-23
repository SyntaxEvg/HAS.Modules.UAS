using HAS.Server.SiteModule.Razor;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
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
    [RazorSourceChecksum("SHA256", "7f2d24d8a37e30fcc7830d3d7bd882ca385849e6d9ab40df93d4e3d5a7e05122", "/Areas/Admin/Views/Shared/_ValidationSummary.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/Shared/_ValidationSummary.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_Shared__ValidationSummary : BaseRazorPage<dynamic>
    {
        private static readonly TagHelperAttribute __tagHelperAttribute_0;

        private TagHelperExecutionContext __tagHelperExecutionContext;
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();
        private string __tagHelperStringValueBuffer;
        private TagHelperScopeManager __backed__tagHelperScopeManager;
        private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

        static Areas_Admin_Views_Shared__ValidationSummary()
        {
            __tagHelperAttribute_0 = new TagHelperAttribute("class", new HtmlString("danger"), HtmlAttributeValueStyle.DoubleQuotes);
        }

        private TagHelperScopeManager __tagHelperScopeManager
        {
            get
            {
                if (__backed__tagHelperScopeManager == null)
                {
                    __backed__tagHelperScopeManager = new TagHelperScopeManager(StartTagHelperWritingScope, EndTagHelperWritingScope);
                }
                return __backed__tagHelperScopeManager;
            }
        }

        public override async Task ExecuteAsync()
        {
            if (!ViewContext.ModelState.IsValid)
            {
                WriteLiteral(@"
    <div class=""alert alert-danger"">
        <strong>Error</strong>
        ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("div", TagMode.StartTagAndEndTag, "validation", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = CreateTagHelper<ValidationSummaryTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
                __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = ValidationSummary.All;
                __tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, HtmlAttributeValueStyle.DoubleQuotes);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);

                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }

                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();

                WriteLiteral("\r\n    </div>\r\n");
            }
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
        public IHtmlHelper<dynamic> Html { get; private set; }
    }
}