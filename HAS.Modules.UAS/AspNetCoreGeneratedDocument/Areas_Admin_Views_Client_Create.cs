using HAS.Server.SiteModule.Razor;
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
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
    [RazorSourceChecksum("SHA256", "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f86", "/Areas/Admin/Views/Client/Create.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/Client/Create.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_Client_Create : BaseRazorPage<ClientInputViewModel>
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
            this.WriteLiteral("<div class=\"clearfix\"></div>\r\n<div class=\"row\">\r\n    <div class=\"col-md-12 col-sm-12 col-xs-12\">\r\n        <div class=\"x_panel\">\r\n            <div class=\"x_title\">\r\n                <h2>UAS Client <small>Create a new client</small></h2>\r\n                <ul class=\"nav navbar-right panel_toolbox\">\r\n                </ul>\r\n                <div class=\"clearfix\"></div>\r\n            </div>\r\n            <div class=\"x_content\">\r\n                ");
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", 0, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f868250", async delegate
            {
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("div", 0, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f868552", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = base.CreateTagHelper<ValidationSummaryTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = ValidationSummary.ModelOnly;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8610287", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Client_Create.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_1);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, int>(base.ViewData, (__model) => __model.Id);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Client_Create.__tagHelperAttribute_2.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    <div class=\"form-group\">\r\n                        <label for=\"ClientTypes\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Types<span class=\"required\"> *</span></label>\r\n                        <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                            ");
                this.Write(this.Html.DropDownListFor<string>((m) => m.ClientTypeId, base.Model.ClientTypes, "- Please select your client type -", new
                {
                    @class = "form-select  col-md-7 col-xs-12",
                    id = "ClientTypes"
                }));
                this.WriteLiteral("\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", 0, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8613171", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, string>(base.ViewData, (__model) => __model.ClientTypeId);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        </div>\r\n                    </div>\r\n                    <div class=\"form-group\">\r\n                        <label for=\"Enabled\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Enabled</label>\r\n                        <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8615194", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, bool>(base.ViewData, (__model) => __model.Enabled);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Client_Create.__tagHelperAttribute_3.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        </div>\r\n                    </div>\r\n                    <div class=\"form-group\">\r\n                        <label for=\"ClientId\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Client Id<span class=\"required\"> *</span></label>\r\n                        <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input",TagMode.SelfClosing, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8617302", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, string>(base.ViewData, (__model) => __model.ClientId);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_4);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", 0, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8618953", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, string>(base.ViewData, (__model) => __model.ClientId);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        </div>\r\n                    </div>\r\n                    <div class=\"form-group\">\r\n                        <label for=\"ClientName\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Title<span class=\"required\"> *</span></label>\r\n                        <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8621007", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, string>(base.ViewData, (__model) => __model.ClientName);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_4);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", 0, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8622660", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, string>(base.ViewData, (__model) => __model.ClientName);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        </div>\r\n                    </div>\r\n");
                this.WriteLiteral("                    <div class=\"form-group\">\r\n                        <label for=\"ClientSecret\" class=\"control-label  col-md-3 col-sm-3 col-xs-12\">Client secret<span class=\"required\"> *</span></label>\r\n                        <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                            <div class=\"input-group col-md-7 col-xs-12 p-0\" id=\"show_hide_password\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8624878", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, string>(base.ViewData, (__model) => __model.ClientSecret);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_5);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_6);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Client_Create.__tagHelperAttribute_7.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_7);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                <button class=\"input-group-text eye rounded-right\" type=\"button\">\r\n                                    <i id=\"show_hide_password_icon\" class=\"fa fa-eye-slash\" aria-hidden=\"true\" tabindex=\"-1\"></i>\r\n                                </button>\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", 0, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8627124", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, string>(base.ViewData, (__model) => __model.ClientSecret);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n                        </div>\r\n                    </div>\r\n                    <div class=\"form-group\">\r\n                        <label for=\"ClientDescription\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Description</label>\r\n                        <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("textarea", 0, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8629144", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper = base.CreateTagHelper<TextAreaTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, string>(base.ViewData, (__model) => __model.Description);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper.For, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_4);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_8);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", 0, "6ae7716398d91855f089e05ac30a9dcb1d832c25398c5cf005807165b99d4f8630653", async delegate
                {
                });
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ClientInputViewModel, string>(base.ViewData, (__model) => __model.Description);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, 0);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        </div>\r\n                    </div>\r\n\r\n                    <div class=\"ln_solid\"></div>\r\n                    <div class=\"form-group\">\r\n                        <div class=\"col-md-6 col-sm-6 col-xs-12 col-md-offset-3\">\r\n                            <button class=\"btn btn-primary pull-right\" type=\"submit\" id=\"login\">\r\n                                Submit\r\n                            </button>\r\n                        </div>\r\n                    </div>\r\n                ");
            });
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
            base.BeginWriteTagHelperAttribute();
            this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
            this.__tagHelperExecutionContext.AddHtmlAttribute("data-parsley-validate", this.Html.Raw(this.__tagHelperStringValueBuffer),HtmlAttributeValueStyle.Minimized);
            this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_9);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Method = (string)Areas_Admin_Views_Client_Create.__tagHelperAttribute_10.Value;
            this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Create.__tagHelperAttribute_10);
            await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
            if (!this.__tagHelperExecutionContext.Output.IsContentModified)
            {
                await this.__tagHelperExecutionContext.SetOutputContentAsync();
            }
            this.Write(this.__tagHelperExecutionContext.Output);
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
            this.WriteLiteral("\r\n            </div>\r\n        </div>\r\n    </div>\r\n</div>\r\n");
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
        public IHtmlHelper<ClientInputViewModel> Html { get; private set; }

        private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("class", new HtmlString("text-danger"), 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("type", "hidden", 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("name", "Id", 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("type", "checkbox", 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("class", new HtmlString("form-control  col-md-7 col-xs-12"), 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_5 = new TagHelperAttribute("class", new HtmlString("form-control"), 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_6 = new TagHelperAttribute("autocomplete", new HtmlString("off"), 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_7 = new TagHelperAttribute("type", "password", 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_8 = new TagHelperAttribute("rows", new HtmlString("5"), 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_9 = new TagHelperAttribute("class", new HtmlString("form-horizontal form-label-left"), 0);

        private static readonly TagHelperAttribute __tagHelperAttribute_10 = new TagHelperAttribute("method", "post", 0);

        private TagHelperExecutionContext __tagHelperExecutionContext;

        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

        private string __tagHelperStringValueBuffer;

        private TagHelperScopeManager __backed__tagHelperScopeManager;

        private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

        private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

        private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

        private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

        private ValidationMessageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;

        private TextAreaTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper;
    }
}