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
    [RazorSourceChecksum("SHA256", "7afa080131e4066af381311638e5724ff707e887b6ad95e641cde14881a9db63", "/Areas/Admin/Views/AccessToken/Index.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/AccessToken/Index.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_AccessToken_Index : BaseRazorPage<IEnumerable<AccessTokenViewModel>>
    {
        private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("class", new HtmlString("text-danger"), HtmlAttributeValueStyle.DoubleQuotes);

        private TagHelperExecutionContext __tagHelperExecutionContext;
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();
        private string __tagHelperStringValueBuffer;
        private TagHelperScopeManager __backed__tagHelperScopeManager;
        private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;
        private NonceTagHelper __HAS_Server_TagHelpers_NonceTagHelper;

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
            WriteLiteral("\r\n<div class=\"x_panel\">\r\n    <div class=\"x_title\">\r\n        <h2><b>User accounts</b></h2>\r\n        <ul class=\"nav navbar-right panel_toolbox\">\r\n        </ul>\r\n        <a href='/uas/admin/accesstoken/create' class=\"btn btn-primary pull-right\">\r\n            Create\r\n        </a>\r\n        <div class=\"clearfix\"></div>\r\n    </div>\r\n    <div class=\"x_content\">\r\n        ");

            __tagHelperExecutionContext = __tagHelperScopeManager.Begin("div", TagMode.StartTagAndEndTag, "7afa080131e4066af381311638e5724ff707e887b6ad95e641cde14881a9db634348", async () =>
            {
            });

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
                WriteLiteral("            <table class=\"table table-striped table-hover\">\r\n                <thead>\r\n                    <tr>\r\n                        <th>\r\n                            ");
                Write(Html.DisplayNameFor(model => model.TokenName));
                WriteLiteral("\r\n                        </th>\r\n                        <th>\r\n                            ");
                Write(Html.DisplayNameFor(model => model.Description));
                WriteLiteral("\r\n                        </th>\r\n                        <th>\r\n                            ");
                Write(Html.DisplayNameFor(model => model.ExpirationDate));
                WriteLiteral("\r\n                        </th>\r\n                        <th></th>\r\n                        <th></th>\r\n                    </tr>\r\n                </thead>\r\n                <tbody>\r\n");

                foreach (var item in Model)
                {
                    WriteLiteral("                        <tr");
                    BeginWriteAttribute("class", " class=\"", 1331, "\"", 1376, 1);
                    WriteAttributeValue("", 1339, item.IsExpired ? "bg-warning" : "", 1339, 37, false);
                    EndWriteAttribute();
                    WriteLiteral(">\r\n                            <td>\r\n                                ");
                    Write(Html.DisplayFor(modelItem => item.TokenName));
                    WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n                                ");
                    Write(Html.DisplayFor(modelItem => item.Description));
                    WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n                                ");
                    Write(Html.DisplayFor(modelItem => item.ExpirationDate));
                    WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n                                <p data-bs-placement=\"top\" data-bs-toggle=\"tooltip\" title=\"Edit\">\r\n                                    <a");
                    BeginWriteAttribute("href", " href=\"", 2002, "\"", 2045, 2);
                    WriteAttributeValue("", 2009, "/uas/admin/accesstoken/Edit/", 2009, 28, true);
                    WriteAttributeValue("", 2037, item.Id, 2037, 8, false);
                    EndWriteAttribute();
                    WriteLiteral(">\r\n                                        <span class=\"fa fa-edit mx-2\"></span>\r\n                                    </a>\r\n                                </p>\r\n                            </td>\r\n                            <td>\r\n");

                    if (item.TokenName != "admin")
                    {
                        WriteLiteral("                                    <p data-bs-placement=\"top\" data-bs-toggle=\"tooltip\" title=\"Revoke\">\r\n                                        <button class=\"btn btn-danger btn-sm\" data-bs-title=\"Revoke\"\r\n                                                data-href=\"/uas/admin/accesstoken/delete/");
                        Write(item.Id);
                        WriteLiteral("\"\r\n                                                data-bs-toggle=\"modal\" data-bs-target=\"#confirmationDialog\">\r\n                                            <span class=\"fa fa-trash\"></span>\r\n                                        </button>\r\n                                    </p>\r\n");
                    }

                    WriteLiteral("                            </td>\r\n                        </tr>\r\n");
                }

                WriteLiteral("                </tbody>\r\n            </table>\r\n            <!-- Modal -->\r\n            <div class=\"modal fade\" id=\"confirmationDialog\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"exampleModalCenterTitle\" aria-hidden=\"true\">\r\n                <div class=\"modal-dialog modal-dialog-centered\" role=\"document\">\r\n                    <div class=\"modal-content\">\r\n                        <div class=\"modal-header\">\r\n                            <h5 class=\"modal-title\" id=\"exampleModalLongTitle\">Confirmation</h5>\r\n                            <button type=\"button\" class=\"close\" data-bs-dismiss=\"modal\" aria-label=\"Close\">\r\n                                <span aria-hidden=\"true\">&times;</span>\r\n                            </button>\r\n                        </div>\r\n                        <div class=\"modal-body\">\r\n                            Are you sure ?\r\n                        </div>\r\n                        <div class=\"modal-footer\">\r\n                            <button type=\"button\" class=\"btn btn-default\" data-bs-dis");
                WriteLiteral("miss=\"modal\">Cancel</button>\r\n                            <a class=\"btn btn-danger btn-ok\">Revoke</a>\r\n                        </div>\r\n                    </div>\r\n                </div>\r\n            </div>\r\n");
            }
            else
            {
                WriteLiteral("            <div class=\"text-center text-info\">There is no user accounts </div>\r\n");
            }

            WriteLiteral("    </div>\r\n</div>\r\n");

            DefineSection("scripts", async () =>
            {
                WriteLiteral("\r\n    ");
                __tagHelperExecutionContext = __tagHelperScopeManager.Begin("script", TagMode.StartTagAndEndTag, "7afa080131e4066af381311638e5724ff707e887b6ad95e641cde14881a9db6314341", async () =>
                {
                    WriteLiteral("\r\n        $('#confirmationDialog').on('show.bs.modal', function (e) {\r\n            $(this).find('.btn-ok').attr('href', $(e.relatedTarget).data('href'));\r\n        });\r\n    ");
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
        public IHtmlHelper<IEnumerable<AccessTokenViewModel>> Html { get; private set; }
    }
}