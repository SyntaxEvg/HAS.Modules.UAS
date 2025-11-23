using HAS.Server.SiteModule.Razor;
using HAS.Server.TagHelpers;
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
    [RazorSourceChecksum("SHA256", "7f33fc37c8eab86555d977856f6ede71d3d5725d7fce879482c2bbfac1adda19", "/Views/Account/ChangePassword.cshtml")]
    [RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Views/Account/ChangePassword.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Views_Account_ChangePassword : BaseRazorPage<ChangePasswordViewModel>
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
        private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;
        private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;
        private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;
        private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
        private LabelTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
        private ValidationMessageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
        private NonceTagHelper __HAS_Server_TagHelpers_NonceTagHelper;

        static Views_Account_ChangePassword()
        {
            __tagHelperAttribute_0 = new TagHelperAttribute("src", new HtmlString("~/images/logo.png"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_1 = new TagHelperAttribute("class", new HtmlString("img-fluid"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_2 = new TagHelperAttribute("alt", new HtmlString("Logo"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_3 = new TagHelperAttribute("type", "password", HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_4 = new TagHelperAttribute("class", new HtmlString("form-control"), HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperAttribute_5 = new TagHelperAttribute("method", "post", HtmlAttributeValueStyle.DoubleQuotes);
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
            WriteLiteral("<div class=\"login\">\r\n    <div class=\"account-login border shadow rounded\">\r\n        <div class=\"text-center py-3 \">\r\n            ");

            __tagHelperExecutionContext = __tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "image", async () => { });
            __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = CreateTagHelper<ImageTagHelper>();
            __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
            __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = "~/images/logo.png";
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

            WriteLiteral("\r\n        </div>\r\n\r\n");

            if (Model.Success)
            {
                WriteLiteral("            <div class=\"alert alert-success mx-2\">\r\n                <div class=\"alert-success\">\r\n                    ");
                Write(T["Password has been changed successfully"]);
                WriteLiteral("\r\n                </div>\r\n            </div>\r\n            <br />\r\n            <div class=\"text-center mb-4 mt-1\">\r\n                <a");
                BeginWriteAttribute("href", " href=\"", 615, "\"", 638, 1);
                WriteAttributeValue("", 622, Model.ReturnUrl, 622, 16, false);
                EndWriteAttribute();
                WriteLiteral(" class=\"btn btn-hopex btn-success\">\r\n                    ");
                Write(T["Sign in with new password"]);
                WriteLiteral("\r\n                </a>\r\n            </div>\r\n");
            }
            else
            {
                var content = "The password must:<br/>\r\n        <ul>\r\n        <li>include at least " +
                    Model.Settings.RequiredLength.ToString() + " characters" +
                    (Model.Settings.RequireUppercase ? ", one uppercase" : "") +
                    (Model.Settings.RequireLowercase ? ", one lowercase" : "") +
                    (Model.Settings.RequireDigit ? ", one digit" : "") +
                    (Model.Settings.RequireNonAlphanumeric ? ", one special character" : "") +
                    "</li>\r\n        <li>not use any sequence of characters (e.g; 12345, qwert) nor contextual words (e.g.: hopex, mega)</li>\r\n        <li>be complex enough to meet your enterprise security requirements</li>\r\n        </ul>\r\n        ";

                WriteLiteral("            <p class=\"text-center\">");
                Write(T["Use the form below to change password for"]);
                WriteLiteral(" ");
                Write(Model.UserName);
                WriteLiteral(".</p>\r\n");

                if (Model.ErrorMessage != null)
                {
                    WriteLiteral("                <div class=\"row alert alert-danger mx-auto error-login-page\">\r\n                    <div class=\"col-1 show-v6\" style=\"display:none;\"><i class=\"fa fa-exclamation-circle\" aria-hidden=\"true\"></i></div>\r\n                    <div class=\"col\">\r\n                        ");
                    Write(Model.ErrorMessage);
                    WriteLiteral("\r\n                    </div>\r\n                </div>\r\n");
                }

                WriteLiteral("            ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("form", TagMode.StartTagAndEndTag, "form", async () =>
                {
                    WriteLiteral("\r\n                ");
                    __tagHelperExecutionContext = __tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "input-hidden", async () => { });
                    __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = CreateTagHelper<InputTagHelper>();
                    __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                    __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = ModelExpressionProvider.CreateModelExpression(ViewData, __model => __model.ReturnUrl);
                    __tagHelperExecutionContext.AddTagHelperAttribute("asp-for", __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                    __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = "hidden";
                    __tagHelperExecutionContext.AddTagHelperAttribute("type", __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName, HtmlAttributeValueStyle.DoubleQuotes);
                    await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);

                    if (!__tagHelperExecutionContext.Output.IsContentModified)
                    {
                        await __tagHelperExecutionContext.SetOutputContentAsync();
                    }

                    Write(__tagHelperExecutionContext.Output);
                    __tagHelperExecutionContext = __tagHelperScopeManager.End();

                    // Остальные поля формы...
                    WriteLiteral("\r\n                <div class=\"form-group\">\r\n                    <button type=\"submit\" class=\"btn btn-primary btn-block\">Change Password</button>\r\n                </div>\r\n            ");
                });

                __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = CreateTagHelper<FormTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
                __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = CreateTagHelper<RenderAtEndOfFormTagHelper>();
                __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
                __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Method = "post";
                __tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_5);
                await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);

                if (!__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await __tagHelperExecutionContext.SetOutputContentAsync();
                }

                Write(__tagHelperExecutionContext.Output);
                __tagHelperExecutionContext = __tagHelperScopeManager.End();

                WriteLiteral("\r\n        ");
            }

            WriteLiteral("\r\n    </div>\r\n</div>\r\n");

            DefineSection("scripts", async () =>
            {
                WriteLiteral("\r\n    ");
                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("script", TagMode.StartTagAndEndTag, "script", async () =>
                {
                    WriteLiteral("\r\n        // Password validation script\r\n    ");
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
        public IHtmlHelper<ChangePasswordViewModel> Html { get; private set; }
    }
}