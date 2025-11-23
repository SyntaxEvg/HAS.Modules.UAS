using HAS.Server.SiteModule.Razor;
using HAS.Server.TagHelpers;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Rendering;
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
    // Token: 0x02000036 RID: 54
    [RazorSourceChecksum("SHA256", "9a6d32536404f181e0aac02d4d48f8c55a4c076928484aba7f125113a0c8fa1e", "/Areas/Admin/Views/Client/Index.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/Client/Index.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_Client_Index : BaseRazorPage<IEnumerable<ClientViewModel>>
    {
        // Token: 0x1700010E RID: 270
        // (get) Token: 0x0600020C RID: 524 RVA: 0x0000A643 File Offset: 0x00008843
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

        // Token: 0x0600020D RID: 525 RVA: 0x0000A678 File Offset: 0x00008878
        public override async Task ExecuteAsync()
        {
            this.WriteLiteral("\r\n\r\n<div class=\"x_panel\">\r\n    <div class=\"x_title\">\r\n        <h2><b>Clients</b></h2>\r\n        <ul class=\"nav navbar-right panel_toolbox\">\r\n        </ul>\r\n        <a href='/uas/admin/client/create' class=\"btn btn-primary pull-right\">\r\n            Create\r\n        </a>\r\n        <div class=\"clearfix\"></div>\r\n    </div>\r\n    <div class=\"x_content\">\r\n");
            if (base.Model != null)
            {
                this.WriteLiteral("            <table class=\"table table-striped table-hover\">\r\n                <thead>\r\n                    <tr>\r\n\r\n                        <th>\r\n                            ");
                this.Write(HtmlHelperDisplayNameExtensions.DisplayNameFor<ClientViewModel, string>(this.Html, (ClientViewModel model) => model.ClientId));
                this.WriteLiteral("\r\n                        </th>\r\n                        <th>\r\n                            ");
                this.Write(HtmlHelperDisplayNameExtensions.DisplayNameFor<ClientViewModel, string>(this.Html, (ClientViewModel model) => model.Description));
                this.WriteLiteral("\r\n                        </th>\r\n                        <th>\r\n                            ");
                this.Write(HtmlHelperDisplayNameExtensions.DisplayNameFor<ClientViewModel, string>(this.Html, (ClientViewModel model) => model.ClientUri));
                this.WriteLiteral("\r\n                        </th>\r\n                        <th>\r\n                            ");
                this.Write(HtmlHelperDisplayNameExtensions.DisplayNameFor<ClientViewModel, bool>(this.Html, (ClientViewModel model) => model.Enabled));
                this.WriteLiteral("\r\n                        </th>\r\n                        <th></th>\r\n                        <th></th>\r\n                    </tr>\r\n                </thead>\r\n                <tbody>\r\n");
                using (IEnumerator<ClientViewModel> enumerator = base.Model.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        ClientViewModel item = enumerator.Current;
                        this.WriteLiteral("                        <tr>\r\n                            <td>\r\n                                ");
                        this.Write(HtmlHelperDisplayExtensions.DisplayFor<IEnumerable<ClientViewModel>, string>(this.Html, (IEnumerable<ClientViewModel> modelItem) => item.ClientId));
                        this.WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n                                ");
                        this.Write(HtmlHelperDisplayExtensions.DisplayFor<IEnumerable<ClientViewModel>, string>(this.Html, (IEnumerable<ClientViewModel> modelItem) => item.Description));
                        this.WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n                                ");
                        this.Write(HtmlHelperDisplayExtensions.DisplayFor<IEnumerable<ClientViewModel>, string>(this.Html, (IEnumerable<ClientViewModel> modelItem) => item.ClientUri));
                        this.WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n                                ");
                        this.Write(HtmlHelperDisplayExtensions.DisplayFor<IEnumerable<ClientViewModel>, bool>(this.Html, (IEnumerable<ClientViewModel> modelItem) => item.Enabled));
                        this.WriteLiteral("\r\n                            </td>\r\n                            <td>\r\n");
                        if (!item.NonEditable)
                        {
                            this.WriteLiteral("                                    <p data-bs-placement=\"top\" data-bs-toggle=\"tooltip\" title=\"Edit\">\r\n                                        <a");
                            this.BeginWriteAttribute("href", " href=\"", 2243, "\"", 2296, 2);
                            base.WriteAttributeValue("", 2250, "/uas/admin/client/Edit?clientId=", 2250, 32, true);
                            base.WriteAttributeValue("", 2282, item.ClientId, 2282, 14, false);
                            this.EndWriteAttribute();
                            this.WriteLiteral(">\r\n                                            <span class=\"fa fa-edit mx-2\"></span>\r\n                                        </a>\r\n                                    </p>\r\n");
                        }
                        this.WriteLiteral("                            </td>\r\n                            <td>\r\n");
                        if (!item.NonEditable)
                        {
                            this.WriteLiteral("                                    <p data-bs-placement=\"top\" data-bs-toggle=\"tooltip\" title=\"Delete\">\r\n                                        <button class=\"btn btn-danger btn-sm\" data-bs-title=\"Delete\"\r\n                                                data-href=\"/uas/admin/client/delete/");
                            this.Write(item.ClientId);
                            this.WriteLiteral("\"\r\n                                                data-bs-toggle=\"modal\" data-bs-target=\"#confirmationDialog\">\r\n                                            <span class=\"fa fa-trash\"></span>\r\n                                        </button>\r\n                                    </p>\r\n");
                        }
                        this.WriteLiteral("                            </td>\r\n                        </tr>\r\n");
                    }
                }
                this.WriteLiteral("                </tbody>\r\n            </table>\r\n");
            }
            else
            {
                this.WriteLiteral("            <div class=\"text-center text-info\">There is no client </div>\r\n");
            }
            this.WriteLiteral("    </div>\r\n</div>\r\n<!-- Modal -->\r\n<div class=\"modal fade\" id=\"confirmationDialog\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"exampleModalCenterTitle\" aria-hidden=\"true\">\r\n    <div class=\"modal-dialog modal-dialog-centered\" role=\"document\">\r\n        <div class=\"modal-content\">\r\n            <div class=\"modal-header\">\r\n                <h5 class=\"modal-title\" id=\"exampleModalLongTitle\">Confirmation</h5>\r\n                <button type=\"button\" class=\"close\" data-bs-dismiss=\"modal\" aria-label=\"Close\">\r\n                    <span aria-hidden=\"true\">&times;</span>\r\n                </button>\r\n            </div>\r\n            <div class=\"modal-body\">\r\n                Are you sure ?\r\n            </div>\r\n            <div class=\"modal-footer\">\r\n                <button type=\"button\" class=\"btn btn-default\" data-bs-dismiss=\"modal\">Cancel</button>\r\n                <a class=\"btn btn-danger btn-ok\">Revoke</a>\r\n            </div>\r\n        </div>\r\n    </div>\r\n</div>\r\n");
            this.DefineSection("scripts", (RenderAsyncDelegate)(async () =>
            {
                this.WriteLiteral("\r\n    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("script", TagMode.StartTagAndEndTag, "9a6d32536404f181e0aac02d4d48f8c55a4c076928484aba7f125113a0c8fa1e12678", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("\r\n        $('#confirmationDialog').on('show.bs.modal', function (e) {\r\n            $(this).find('.btn-ok').attr('href', $(e.relatedTarget).data('href'));\r\n        });\r\n    ");
                }));
                this.__HAS_Server_TagHelpers_NonceTagHelper = base.CreateTagHelper<NonceTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__HAS_Server_TagHelpers_NonceTagHelper);
                this.__HAS_Server_TagHelpers_NonceTagHelper.AddNonce = true;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-add-nonce", this.__HAS_Server_TagHelpers_NonceTagHelper.AddNonce, HtmlAttributeValueStyle.DoubleQuotes);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n");
            }));
        }

        // Token: 0x1700010F RID: 271
        // (get) Token: 0x0600020E RID: 526 RVA: 0x0000A6BB File Offset: 0x000088BB
        // (set) Token: 0x0600020F RID: 527 RVA: 0x0000A6C3 File Offset: 0x000088C3
        [RazorInject]
        public IModelExpressionProvider ModelExpressionProvider { get; private set; }

        // Token: 0x17000110 RID: 272
        // (get) Token: 0x06000210 RID: 528 RVA: 0x0000A6CC File Offset: 0x000088CC
        // (set) Token: 0x06000211 RID: 529 RVA: 0x0000A6D4 File Offset: 0x000088D4
        [RazorInject]
        public IUrlHelper Url { get; private set; }

        // Token: 0x17000111 RID: 273
        // (get) Token: 0x06000212 RID: 530 RVA: 0x0000A6DD File Offset: 0x000088DD
        // (set) Token: 0x06000213 RID: 531 RVA: 0x0000A6E5 File Offset: 0x000088E5
        [RazorInject]
        public IViewComponentHelper Component { get; private set; }

        // Token: 0x17000112 RID: 274
        // (get) Token: 0x06000214 RID: 532 RVA: 0x0000A6EE File Offset: 0x000088EE
        // (set) Token: 0x06000215 RID: 533 RVA: 0x0000A6F6 File Offset: 0x000088F6
        [RazorInject]
        public IJsonHelper Json { get; private set; }

        // Token: 0x17000113 RID: 275
        // (get) Token: 0x06000216 RID: 534 RVA: 0x0000A6FF File Offset: 0x000088FF
        // (set) Token: 0x06000217 RID: 535 RVA: 0x0000A707 File Offset: 0x00008907
        [RazorInject]
        public IHtmlHelper<IEnumerable<ClientViewModel>> Html { get; private set; }

        // Token: 0x040001D7 RID: 471
        private TagHelperExecutionContext __tagHelperExecutionContext;

        // Token: 0x040001D8 RID: 472
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

        // Token: 0x040001D9 RID: 473
        private string __tagHelperStringValueBuffer;

        // Token: 0x040001DA RID: 474
        private TagHelperScopeManager __backed__tagHelperScopeManager;

        // Token: 0x040001DB RID: 475
        private NonceTagHelper __HAS_Server_TagHelpers_NonceTagHelper;
    }
}