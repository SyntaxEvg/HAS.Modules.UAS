using HAS.Server.SiteModule.Razor;
using HAS.Server.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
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
    [RazorSourceChecksum("SHA256", "e4eff8a6ee4da08edef183fec8b222ac9f85036bbb5c5e79d7b62027429a841e", "/Views/Shared/_Layout_account.cshtml")]
    [RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Views/Shared/_Layout_account.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Views_Shared__Layout_account : BaseRazorPage<dynamic>
    {
        private static readonly TagHelperAttribute __tagHelperAttribute_0;
        private static readonly TagHelperAttribute __tagHelperAttribute_1;
        private static readonly TagHelperAttribute __tagHelperAttribute_2;
        private static readonly TagHelperAttribute __tagHelperAttribute_3;
        private static readonly TagHelperAttribute __tagHelperAttribute_4;
        private static readonly TagHelperAttribute __tagHelperAttribute_5;

        private TagHelperExecutionContext __tagHelperExecutionContext;
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();
        private string __tagHelperStringValueBuffer;
        private TagHelperScopeManager __backed__tagHelperScopeManager;
        private HeadTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper;
        private BodyTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper;
        private LinkTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper;
        private EnvironmentTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper;
        private NonceTagHelper __HAS_Server_TagHelpers_NonceTagHelper;

        static Views_Shared__Layout_account()
        {
            __tagHelperAttribute_0 = new TagHelperAttribute("rel", new HtmlString("stylesheet"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_1 = new TagHelperAttribute("type", new HtmlString("text/css"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_2 = new TagHelperAttribute("href", "/uas/lib/bootstrap/dist/css/bootstrap.min.css", HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_3 = new TagHelperAttribute("href", "/uas/lib/fontawesome/css/all.min.css", HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_4 = new TagHelperAttribute("href", "~/_customs/has.uas/css/login.css", HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_5 = new TagHelperAttribute("include", "Development", HtmlAttributeValueStyle.DoubleQuotes);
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
            WriteLiteral("<!DOCTYPE html>\r\n<html>\r\n");

            __tagHelperExecutionContext = __tagHelperScopeManager.Begin("head", TagMode.StartTagAndEndTag, "head", async () =>
            {
                WriteLiteral(@"
    <meta http-equiv=""Content-Type"" content=""text/html; charset=UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1, shrink-to-fit=no"">
    <title>MEGA HOPEX</title>
    <link rel=""apple-touch-icon"" href=""/_customs/has.uas/images/apple-touch-icon.png"" />
    <link rel=""icon"" type=""image/png"" sizes=""32x32"" href=""/_customs/has.uas/images/favicon-32x32.png"" />
    <link rel=""icon"" type=""image/png"" sizes=""16x16"" href=""/_customs/has.uas/images/favicon-16x16.png"" />
    <link rel=""shortcut icon"" type=""images/x-icon"" href=""/_customs/has.uas/images/favicon.ico"" />
    <link rel=""mask-icon"" href=""/uas/shared/images/safari-pinned-tab.svg"" color=""#5bbad5"" />
    <meta name=""msapplication-config"" content=""/_customs/has.uas/images/browserconfig.xml"" />
    <meta name=""msapplication-TileColor"" content=""#da532c"">
    <meta name=""theme-color"" content=""#ffffff"">

    ");

                // Bootstrap CSS
                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("link", TagMode.SelfClosing, "link-bootstrap", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper = CreateTagHelper<LinkTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.Href = "/uas/lib/bootstrap/dist/css/bootstrap.min.css";
                __tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_2);
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.AppendVersion = true;
                __tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.AppendVersion, HtmlAttributeValueStyle.DoubleQuotes);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }
                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();

                WriteLiteral("\r\n    ");

                // FontAwesome CSS
                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("link", TagMode.SelfClosing, "link-fontawesome", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper = CreateTagHelper<LinkTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.Href = "/uas/lib/fontawesome/css/all.min.css";
                __tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_3);
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.AppendVersion = true;
                __tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.AppendVersion, HtmlAttributeValueStyle.DoubleQuotes);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }
                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();

                WriteLiteral("\r\n    ");

                // Login CSS
                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("link", TagMode.SelfClosing, "link-login", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper = CreateTagHelper<LinkTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.Href = "~/_customs/has.uas/css/login.css";
                __tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_4);
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.AppendVersion = true;
                __tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.AppendVersion, HtmlAttributeValueStyle.DoubleQuotes);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }
                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();

                WriteLiteral("\r\n\r\n    ");
                Write(RenderSection("StyleSheets", required: false));
                WriteLiteral("\r\n");
            });

            __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper = CreateTagHelper<HeadTagHelper>();
            __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper);
            await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
            if (!__tagHelperExecutionContext.Output.IsContentModified)
            {
                await __tagHelperExecutionContext.SetOutputContentAsync();
            }
            Write(__tagHelperExecutionContext.Output);
            __tagHelperExecutionContext = __tagHelperScopeManager.End();

            WriteLiteral("\r\n");

            __tagHelperExecutionContext = __tagHelperScopeManager.Begin("body", TagMode.StartTagAndEndTag, "body", async () =>
            {
                WriteLiteral("\r\n    ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("environment", TagMode.StartTagAndEndTag, "environment", async () =>
                {
                    WriteLiteral(@"
        <h1 class=""text-white"" style=""text-shadow: 0 0 2px black;"">
            Development
        </h1>
    ");
                });

                __Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper = CreateTagHelper<EnvironmentTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper);
                __Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper.Include = "Development";
                __tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_5);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }
                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();

                WriteLiteral(@"
    <div class=""container fluid h-100"">
        <div class=""row h-100 align-items-center justify-content-center text-center"">
            <div class=""login"">
                ");

                Write(RenderBody());

                WriteLiteral(@"
                <div class=""mt-5 mb-3 footer w-100"">
                    <label class=""mega-info"">
                        ");

                Write(ViewBag.Version);

                WriteLiteral(@"
                    </label>
                    <label class=""mega-copyright"">
                        © MEGA International. All rights reserved.
                    </label>
                </div>
            </div>
        </div>
    </div>
");
            });

            __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper = CreateTagHelper<BodyTagHelper>();
            __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper);
            await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
            if (!__tagHelperExecutionContext.Output.IsContentModified)
            {
                await __tagHelperExecutionContext.SetOutputContentAsync();
            }
            Write(__tagHelperExecutionContext.Output);
            __tagHelperExecutionContext = __tagHelperScopeManager.End();

            WriteLiteral("\r\n</html>\r\n");

            DefineSection("scripts", async () =>
            {
                WriteLiteral("\r\n    ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("script", TagMode.StartTagAndEndTag, "script", async () =>
                {
                    WriteLiteral("\r\n        // Scripts here\r\n    ");
                });

                __HAS_Server_TagHelpers_NonceTagHelper = CreateTagHelper<NonceTagHelper>();
                __tagHelperExecutionContext.Add(__HAS_Server_TagHelpers_NonceTagHelper);
                __HAS_Server_TagHelpers_NonceTagHelper.AddNonce = true;
                __tagHelperExecutionContext.AddTagHelperAttribute("asp-add-nonce", __HAS_Server_TagHelpers_NonceTagHelper.AddNonce, HtmlAttributeValueStyle.DoubleQuotes);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }
                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();
                WriteLiteral("\r\n");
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
        public IHtmlHelper<dynamic> Html { get; private set; }
    }
}