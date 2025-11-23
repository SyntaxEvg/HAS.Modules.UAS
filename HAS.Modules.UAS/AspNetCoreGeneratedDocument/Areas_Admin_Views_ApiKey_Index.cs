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
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
    [RazorSourceChecksum("SHA256", "877ac5d78041a80a124f80ca3c56846503b955fe4f2c862d2c9a246fd573ed0e", "/Areas/Admin/Views/ApiKey/Index.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/ApiKey/Index.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_ApiKey_Index : BaseRazorPage<IEnumerable<ApiKeyViewModel>>
    {
        private static readonly TagHelperAttribute __tagHelperAttribute_0;

        private TagHelperExecutionContext __tagHelperExecutionContext;
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();
        private string __tagHelperStringValueBuffer;
        private TagHelperScopeManager __backed__tagHelperScopeManager;
        private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;
        private NonceTagHelper __HAS_Server_TagHelpers_NonceTagHelper;

        static Areas_Admin_Views_ApiKey_Index()
        {
            __tagHelperAttribute_0 = new TagHelperAttribute("class", new HtmlString("text-danger"), HtmlAttributeValueStyle.DoubleQuotes);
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
<div class=""x_panel"">
    <div class=""x_title"">
        <h2><b>API keys</b></h2>
        <ul class=""nav navbar-right panel_toolbox"">
        </ul>
        <a href='/uas/admin/apikey/create' class=""btn btn-primary pull-right"">
            Create
        </a>
        <div class=""clearfix""></div>
    </div>
    <div class=""x_content"">
        ");

            __tagHelperExecutionContext = __tagHelperScopeManager.Begin("div", TagMode.StartTagAndEndTag, "validation", async () => { });
            __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = CreateTagHelper<ValidationSummaryTagHelper>();
            __tagHelperExecutionContext.Add(__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
            __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = ValidationSummary.ModelOnly;
            __tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, HtmlAttributeValueStyle.DoubleQuotes);
            __tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
            await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);

            if (!__tagHelperExecutionContext.Output.IsContentModified)
            {
                await __tagHelperExecutionContext.SetOutputContentAsync();
            }

            Write(__tagHelperExecutionContext.Output);
            __tagHelperExecutionContext = __tagHelperScopeManager.End();

            WriteLiteral("\r\n");

            if (Model != null)
            {
                WriteLiteral(@"
            <table class=""table table-striped table-hover"">
                <thead>
                    <tr>
                        <th>
                            ");
                Write(Html.DisplayNameFor((ApiKeyViewModel model) => model.TokenName));
                WriteLiteral(@"
                        </th>
                        <th>
                            ");
                Write(Html.DisplayNameFor((ApiKeyViewModel model) => model.Description));
                WriteLiteral(@"
                        </th>
                        <th>
                            ");
                Write(Html.DisplayNameFor((ApiKeyViewModel model) => model.ExpirationDate));
                WriteLiteral(@"
                        </th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
");

                foreach (var item in Model)
                {
                    WriteLiteral("                        <tr");
                    BeginWriteAttribute("class", " class=\"", 1281, "\"", 1326, 1);
                    WriteAttributeValue("", 1289, item.IsExpired ? "bg-warning" : "", 1289, 37, false);
                    EndWriteAttribute();
                    WriteLiteral(">\r\n                            <td>\r\n                                ");
                    Write(Html.DisplayFor(modelItem => item.TokenName));
                    WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n                                ");
                    Write(Html.DisplayFor(modelItem => item.Description));
                    WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n                                ");
                    Write(Html.DisplayFor(modelItem => item.ExpirationDate));
                    WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n");

                    if (item.TokenName != "admin")
                    {
                        WriteLiteral(@"
                                    <p data-bs-placement=""top"" data-bs-toggle=""tooltip"" title=""Revoke"">
                                        <button class=""btn btn-danger btn-sm"" data-bs-title=""Revoke""
                                                data-href=""/uas/admin/apikey/delete/");
                        Write(item.Id);
                        WriteLiteral(@"""
                                                data-bs-toggle=""modal"" data-bs-target=""#confirmationDialog"">
                                            <span class=""fa fa-trash""></span>
                                        </button>
                                    </p>
");
                    }

                    WriteLiteral("                            </td>\r\n                        </tr>\r\n");
                }

                WriteLiteral(@"
                </tbody>
            </table>
            <!-- Modal -->
            <div class=""modal fade"" id=""confirmationDialog"" tabindex=""-1"" role=""dialog"" aria-labelledby=""exampleModalCenterTitle"" aria-hidden=""true"">
                <div class=""modal-dialog modal-dialog-centered"" role=""document"">
                    <div class=""modal-content"">
                        <div class=""modal-header"">
                            <h5 class=""modal-title"" id=""exampleModalLongTitle"">Confirmation</h5>
                            <button type=""button"" class=""close"" data-bs-dismiss=""modal"" aria-label=""Close"">
                                <span aria-hidden=""true"">&times;</span>
                            </button>
                        </div>
                        <div class=""modal-body"">
                            Are you sure ?
                        </div>
                        <div class=""modal-footer"">
                            <button type=""button"" class=""btn btn-default"" data-bs-dismiss=""modal"">Cancel</button>
                            <a class=""btn btn-danger btn-ok"">Revoke</a>
                        </div>
                    </div>
                </div>
            </div>
");
            }
            else
            {
                WriteLiteral("            <div class=\"text-center text-info\">There is no api keys </div>\r\n");
            }

            WriteLiteral("    </div>\r\n</div>\r\n");

            DefineSection("scripts", async () =>
            {
                WriteLiteral("\r\n    ");

                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("script", TagMode.StartTagAndEndTag, "script", async () =>
                {
                    WriteLiteral(@"
        $('#confirmationDialog').on('show.bs.modal', function (e) {
            $(this).find('.btn-ok').attr('href', $(e.relatedTarget).data('href'));
        });
    ");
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
        public IHtmlHelper<IEnumerable<ApiKeyViewModel>> Html { get; private set; }
    }
}