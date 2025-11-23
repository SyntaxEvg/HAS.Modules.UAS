using HAS.Server.Commons.Time;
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
    [RazorSourceChecksum("SHA256", "4a707c0e8411c6baecdd24a4cb3d4777adffdc2207fe7ba39385b40863cb66c4", "/Areas/Admin/Views/Shared/_AdminLayout.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/Shared/_AdminLayout.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_Shared__AdminLayout : BaseRazorPage<dynamic>
    {
        private static readonly TagHelperAttribute __tagHelperAttribute_0;
        private static readonly TagHelperAttribute __tagHelperAttribute_1;
        private static readonly TagHelperAttribute __tagHelperAttribute_2;
        private static readonly TagHelperAttribute __tagHelperAttribute_3;
        private static readonly TagHelperAttribute __tagHelperAttribute_4;
        private static readonly TagHelperAttribute __tagHelperAttribute_5;
        private static readonly TagHelperAttribute __tagHelperAttribute_6;
        private static readonly TagHelperAttribute __tagHelperAttribute_7;
        private static readonly TagHelperAttribute __tagHelperAttribute_8;
        private static readonly TagHelperAttribute __tagHelperAttribute_9;
        private static readonly TagHelperAttribute __tagHelperAttribute_10;
        private static readonly TagHelperAttribute __tagHelperAttribute_11;
        private static readonly TagHelperAttribute __tagHelperAttribute_12;

        private TagHelperExecutionContext __tagHelperExecutionContext;
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();
        private string __tagHelperStringValueBuffer;
        private TagHelperScopeManager __backed__tagHelperScopeManager;
        private HeadTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper;
        private BodyTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper;
        private LinkTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper;
        private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;
        private ScriptTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper;

        static Areas_Admin_Views_Shared__AdminLayout()
        {
            __tagHelperAttribute_0 = new TagHelperAttribute("rel", new HtmlString("stylesheet"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_1 = new TagHelperAttribute("type", new HtmlString("text/css"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_2 = new TagHelperAttribute("href", new HtmlString("~/_customs/has.uas/css/bootstrap.min.css"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_3 = new TagHelperAttribute("href", new HtmlString("~/_customs/has.uas/css/fontawesome-all.min.css"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_4 = new TagHelperAttribute("href", new HtmlString("~/_customs/has.uas/css/adminlayout.css"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_5 = new TagHelperAttribute("style", new HtmlString("width: 30px"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_6 = new TagHelperAttribute("class", new HtmlString("img-fluid"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_7 = new TagHelperAttribute("alt", new HtmlString("Logo"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_8 = new TagHelperAttribute("style", new HtmlString("width: 25px"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_9 = new TagHelperAttribute("alt", new HtmlString("Return"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_10 = new TagHelperAttribute("src", new HtmlString("~/_customs/has.uas/js/jquery.min.js"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_11 = new TagHelperAttribute("src", new HtmlString("~/_customs/has.uas/js/bootstrap.bundle.min.js"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_12 = new TagHelperAttribute("src", new HtmlString("~/_customs/has.uas/js/adminlayout.js"), HtmlAttributeValueStyle.DoubleQuotes);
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
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1, shrink-to-fit=no"">
    <title>UAS Administration</title>
    ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("link", TagMode.SelfClosing, "link-bootstrap", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper = CreateTagHelper<LinkTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.Href = "~/_customs/has.uas/css/bootstrap.min.css";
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

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("link", TagMode.SelfClosing, "link-fontawesome", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper = CreateTagHelper<LinkTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.Href = "~/_customs/has.uas/css/fontawesome-all.min.css";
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

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("link", TagMode.SelfClosing, "link-adminlayout", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper = CreateTagHelper<LinkTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
                __Microsoft_AspNetCore_Mvc_TagHelpers_LinkTagHelper.Href = "~/_customs/has.uas/css/adminlayout.css";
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

                WriteLiteral("\r\n    ");
                Write(RenderSection("styleSheets", required: false));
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
                WriteLiteral(@"
    <div class=""d-flex flex-column"" id=""v-wrapper"">
        <!-- top horizontal navbar -->
        <nav class=""navbar navbar-expand-sm bg-dark navbar-dark pt-1 pb-1"">
            <ul class=""navbar-nav ms-5 me-5"">
                <li class=""nav-item"">
                    <a class=""#navbar-brand"" href=""#"">
                        ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "img-logo", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = CreateTagHelper<ImageTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_5);
                BeginWriteTagHelperAttribute();
                WriteLiteral(Url.Content("/_customs/has.uas/images/logo-H-white.png"));
                __tagHelperStringValueBuffer = EndWriteTagHelperAttribute();
                __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = __tagHelperStringValueBuffer;
                __tagHelperExecutionContext.AddTagHelperAttribute("src", __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src, HtmlAttributeValueStyle.DoubleQuotes);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_6);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_7);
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
                    </a>
                </li>
            </ul>
            <h4 class=""navbar-text text-white ms-5 me-auto mb-0"">UAS Administration</h4>
            <span class=""navbar-text text-white me-1 mb-0"" style=""font-size: 0.7em"">Last connection : ");

                var lastConnectionDate = (DateTime?)ViewBag.LastConnectionDate;
                Write(TimeElapsedHelper.Transform(lastConnectionDate, DateTime.UtcNow));

                WriteLiteral(@"</span>
            <ul class=""navbar-nav"">
                <li class=""nav-item"">
                    <a href=""/console""
                       class=""nav-link text-white hover-green"" data-bs-toggle=""tooltip"" title=""Return to console"">
                        ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "img-logout", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = CreateTagHelper<ImageTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
                BeginWriteTagHelperAttribute();
                WriteLiteral(Url.Content("/_customs/has.uas/images/logout.png"));
                __tagHelperStringValueBuffer = EndWriteTagHelperAttribute();
                __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = __tagHelperStringValueBuffer;
                __tagHelperExecutionContext.AddTagHelperAttribute("src", __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src, HtmlAttributeValueStyle.DoubleQuotes);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_8);
                __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_9);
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
                    </a>
                </li>
            </ul>
        </nav>
        <!-- end of top horizontal navbar -->
        <div class=""d-flex flex-fill"" id=""wrapper"">
            <!-- sidebar -->
            <div class=""bg-light border-end"" id=""sidebar-wrapper"">
                <div class=""h-100 list-group list-group-flush"">
                    <ul class=""h-100 navbar-nav flex-column mt-4"">
                        <li class=""nav-item"">
                            <a href=""/uas/admin/accesstoken"" class=""nav-link p-3 mb-2"">
                                <i class=""fas fa-server text-dark fa-lg me-3""></i>User accounts
                            </a>
                        </li>
                        <li class=""nav-item"">
                            <a href=""/uas/admin/apikey"" class=""nav-link p-3 mb-2"">
                                <i class=""fas fa-server text-dark fa-lg me-3""></i>Api keys
                            </a>
                        </li>
                        <li class=""nav-item"">
                            <a href=""/uas/admin/client"" class=""nav-link p-3 mb-2"">
                                <i class=""fas fa-server text-dark fa-lg me-3""></i>Authorized clients
                            </a>
                        </li>
                        <li class=""nav-item collapsible-panel mb-auto"">
                            <a href=""#"" class=""nav-link p-3 mb-2 sidebar-link toggle""
                               data-bs-toggle=""collapse""
                               data-bs-target=""#menu1"" aria-expanded=""false"">
                                <i class=""fas fa-wrench text-dark fa-lg me-3""></i>Identity providers
                                <span class=""ms-auto""></span>
                            </a>
                            <ul class=""navbar-nav collapse"" id=""menu1"">
                                <li class=""ms-3 mb-2 ps-2 sidebar-link"">
                                    <a class=""text-dark"" href=""/uas/admin/hopex"">HOPEX</a>
                                </li>
                                <li class=""ms-3 mb-2 ps-2 sidebar-link"">
                                    <a class=""text-dark"" href=""/uas/admin/windows"">Windows</a>
                                </li>
                                <li class=""ms-3 mb-2 ps-2 sidebar-link"">
                                    <a class=""text-dark"" href=""/uas/admin/saml2"">SAML2</a>
                                </li>
                                <li class=""ms-3 mb-2 ps-2 sidebar-link"">
                                    <a class=""text-dark"" href=""/uas/admin/openid"">OpenID</a>
                                </li>
                            </ul>
                        </li>
                        <li class=""nav-item mb-3 text-info d-flex justify-content-center"">
                            <h5>v");

                Write(ViewBag.Version);

                WriteLiteral(@"</h5>
                        </li>
                    </ul>
                </div>
            </div>
            <!-- end of sidebar -->
            <!-- page content -->
            <div id=""page-content-wrapper"">
                <div class=""container-fluid overflow-auto h-100"">
                    <div class=""row"">
                        <div class=""col pt-5"">
                            ");

                Write(RenderBody());

                WriteLiteral(@"
                        </div>
                    </div>
                </div>
            </div>
            <!-- end of page content -->
        </div>
    </div>
    <!-- scripts -->
    ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("script", TagMode.StartTagAndEndTag, "script-jquery", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper = CreateTagHelper<ScriptTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper);
                __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.Src = "~/_customs/has.uas/js/jquery.min.js";
                __tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_10);
                __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion = true;
                __tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion, HtmlAttributeValueStyle.DoubleQuotes);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);

                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }

                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();

                WriteLiteral("\r\n    ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("script", TagMode.StartTagAndEndTag, "script-bootstrap", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper = CreateTagHelper<ScriptTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper);
                __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.Src = "~/_customs/has.uas/js/bootstrap.bundle.min.js";
                __tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_11);
                __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion = true;
                __tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion, HtmlAttributeValueStyle.DoubleQuotes);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);

                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }

                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();

                WriteLiteral("\r\n    ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("script", TagMode.StartTagAndEndTag, "script-adminlayout", async () => { });
                __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper = CreateTagHelper<ScriptTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper);
                __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.Src = "~/_customs/has.uas/js/adminlayout.js";
                __tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_12);
                __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion = true;
                __tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion, HtmlAttributeValueStyle.DoubleQuotes);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);

                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }

                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();

                WriteLiteral("\r\n    ");
                Write(RenderSection("scripts", required: false));
                WriteLiteral("\r\n");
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