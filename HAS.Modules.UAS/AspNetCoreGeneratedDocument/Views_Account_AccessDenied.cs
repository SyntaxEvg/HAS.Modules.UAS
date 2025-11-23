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
    [RazorSourceChecksum("SHA256", "b6fdb7853326de6612d31bd2916214daa89041a66ca7f7ddc63cecfcd6086b3c", "/Views/Account/AccessDenied.cshtml")]
    [RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Views/Account/AccessDenied.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Views_Account_AccessDenied : BaseRazorPage<dynamic>
    {
        private static readonly TagHelperAttribute __tagHelperAttribute_0;
        private static readonly TagHelperAttribute __tagHelperAttribute_1;
        private static readonly TagHelperAttribute __tagHelperAttribute_2;

        private TagHelperExecutionContext __tagHelperExecutionContext;
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();
        private string __tagHelperStringValueBuffer;
        private TagHelperScopeManager __backed__tagHelperScopeManager;
        private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;

        static Views_Account_AccessDenied()
        {
            __tagHelperAttribute_0 = new TagHelperAttribute("src", "/_customs/has.uas/images/logo-H.png", HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_1 = new TagHelperAttribute("class", new HtmlString("titleimg"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_2 = new TagHelperAttribute("alt", new HtmlString("HOPEX"), HtmlAttributeValueStyle.DoubleQuotes);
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
            WriteLiteral(@"
<div class=""login"">
    <div class=""account-login border shadow rounded pt-3"">
        <div class=""text-center py-3 "">
            ");

            __tagHelperExecutionContext = __tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "image", async () => { });
            __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = CreateTagHelper<ImageTagHelper>();
            __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
            __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = "/_customs/has.uas/images/logo-H.png";
            __tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_0);
            __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
            __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_2);
            __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion = true;
            __tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion, HtmlAttributeValueStyle.DoubleQuotes);
            await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);

            if (!__tagHelperExecutionContext.Output.IsContentModified)
            {
                await __tagHelperExecutionContext.SetOutputContentAsync();
            }

            Write(__tagHelperExecutionContext.Output);
            __tagHelperExecutionContext = __tagHelperScopeManager.End();

            WriteLiteral(@"
        </div>
        <h5 class=""m-2 alert alert-danger text-center"">");
            Write(T["Access is denied"]);
            WriteLiteral("</h5>\r\n\r\n        <a class=\"mt-4 btn btn-block btn-primary\"");
            BeginWriteAttribute("href", " href=\"", 391, "\"", 416, 1);
            WriteAttributeValue("", 398, ViewBag.ReturnUrl, 398, 18, false);
            EndWriteAttribute();
            WriteLiteral(">");
            Write(T["LOGIN"]);
            WriteLiteral("</a>\r\n\r\n    </div>\r\n</div>");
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