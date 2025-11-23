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
using System;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
    [RazorSourceChecksum("SHA256", "9cea83f49b42bd9ea27ccbabe01c07b8b2a5e96baa855c5cd35532341c8a841c", "/Views/Account/TimedOut.cshtml")]
    [RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Views/Account/TimedOut.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Views_Account_TimedOut : BaseRazorPage<LoggedOutViewModel>
    {
        private static readonly TagHelperAttribute __tagHelperAttribute_0;
        private static readonly TagHelperAttribute __tagHelperAttribute_1;
        private static readonly TagHelperAttribute __tagHelperAttribute_2;

        private TagHelperExecutionContext __tagHelperExecutionContext;
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();
        private string __tagHelperStringValueBuffer;
        private TagHelperScopeManager __backed__tagHelperScopeManager;
        private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;

        static Views_Account_TimedOut()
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
            WriteLiteral("\r\n");
            ViewData["signed-out"] = true;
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
        <div class=""m-2 alert alert-danger text-center"">");
            Write(T["Authentication failed, please try again."]);
            WriteLiteral("</div>\r\n\r\n        <a class=\"btn btn-hopex btn-success mx-50 my-20\"");
            BeginWriteAttribute("href", " href=\"", 560, "\"", 585, 1);
            WriteAttributeValue("", 567, ViewBag.ReturnUrl, 567, 18, false);
            EndWriteAttribute();
            WriteLiteral(">");
            Write(T["Back to login page"]);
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
        public IHtmlHelper<LoggedOutViewModel> Html { get; private set; }
    }
}