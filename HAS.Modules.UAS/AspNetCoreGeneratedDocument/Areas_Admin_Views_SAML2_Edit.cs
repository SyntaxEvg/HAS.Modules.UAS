using HAS.Server.SiteModule.Razor;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
    // Token: 0x0200003A RID: 58
    [RazorSourceChecksum("SHA256", "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd", "/Areas/Admin/Views/SAML2/Edit.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/SAML2/Edit.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_SAML2_Edit : BaseRazorPage<Saml2ConfigViewModel>
    {
        // Token: 0x17000126 RID: 294
        // (get) Token: 0x06000258 RID: 600 RVA: 0x0000B10B File Offset: 0x0000930B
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

        // Token: 0x06000259 RID: 601 RVA: 0x0000B140 File Offset: 0x00009340
        public override async Task ExecuteAsync()
        {
            this.WriteLiteral("\r\n<div class=\"x_panel\">\r\n");
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd7878", (Func<Task>)(async () =>
            {
                this.WriteLiteral("\r\n\r\n<div class=\"x_title\">\r\n    <h2><b>SAML2 Configuration</b></h2>\r\n\r\n    <!-- Modals -->\r\n    <div class=\"modal fade\" id=\"SAML2Modal\" tabindex=\"-1\" role=\"dialog\" aria-hidden=\"true\">\r\n        <div class=\"modal-dialog modal-dialog-centered\" role=\"document\">\r\n            <div class=\"modal-content\">\r\n                <div class=\"modal-body text-center h5\">\r\n                    ");
                this.Write(base.T["To <strong>save</strong> and <strong>apply</strong> the changes, the instance and all related nodes will be totally restarted."]);
                this.WriteLiteral("<br>\r\n                    ");
                this.Write(base.T["All users will be disconnected."]);
                this.WriteLiteral("\r\n                </div>\r\n                <div class=\"modal-footer justify-content-center\">\r\n                    <button type=\"submit\" class=\"btn btn-danger w-100\">");
                this.Write(base.T["I understand the consequences, restart\u200b"]);
                this.WriteLiteral("</button>\r\n                    <button type=\"button\" class=\"btn btn-success w-100 mb-3\" data-bs-dismiss=\"modal\">");
                this.Write(base.T["Cancel changes, don’t restart\u200b"]);
                this.WriteLiteral("</button>\r\n                </div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    <div class=\"modal fade\" id=\"exampleModal\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"exampleModalLabel\" aria-hidden=\"true\">\r\n        <div class=\"modal-dialog\" role=\"document\">\r\n            <div class=\"modal-content\">\r\n                <div class=\"modal-header\">\r\n                    <h5 class=\"modal-title\" id=\"exampleModalLabel\">Information</h5>\r\n                    <button type=\"button\" class=\"close\" data-bs-dismiss=\"modal\" aria-label=\"Close\">\r\n                        <span aria-hidden=\"true\">&times;</span>\r\n                    </button>\r\n                </div>\r\n                <div class=\"modal-body\">\r\n                    <label>\r\n                        <strong>Identifier (Entity ID)</strong> : <span>");
                this.Write(base.Model.PublicOrigin);
                this.WriteLiteral("/uas</span>\r\n                    </label>\r\n                    <label>\r\n                        <strong>Reply URL (Assertion Consumer Service URL)</strong> :<span id=\"AssertionConsumerServiceUrlInModal\"> ");
                this.Write(base.Model.PublicOrigin);
                this.WriteLiteral("/UAS/");
                this.Write(base.Model.ModulePath);
                this.WriteLiteral("/Acs</span>\r\n                    </label>\r\n                </div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n</div>\r\n<div class=\"border rounded p-2\">\r\n\r\n");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("div", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd12110", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = base.CreateTagHelper<ValidationSummaryTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = ValidationSummary.ModelOnly;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n<ul class=\"nav nav-tabs\" role=\"tablist\">\r\n    <li class=\"nav-item\">\r\n        <a class=\"nav-link active\" href=\"#general\" data-bs-toggle=\"tab\" role=\"tab\" aria-controls=\"general\" aria-selected=\"true\">General</a>\r\n    </li>\r\n    <li class=\"nav-item\">\r\n        <a class=\"nav-link\" href=\"#certificate\" data-bs-toggle=\"tab\" role=\"tab\" aria-controls=\"certificate\" aria-selected=\"false\">Certificate and signature</a>\r\n    </li>\r\n    <li class=\"nav-item\">\r\n        <a class=\"nav-link\" href=\"#organization\" data-bs-toggle=\"tab\" role=\"tab\" aria-controls=\"organization\" aria-selected=\"false\">Organization</a>\r\n    </li>\r\n    <li class=\"nav-item\">\r\n        <a class=\"nav-link\" href=\"#contact\" data-bs-toggle=\"tab\" role=\"tab\" aria-controls=\"contact\" aria-selected=\"false\">Contact</a>\r\n    </li>\r\n    <li class=\"nav-item\">\r\n        <!-- Button trigger modal -->\r\n        <button type=\"button\" class=\"btn btn-sm btn-primary pull-right\" data-bs-toggle=\"modal\"\r\n                data-bs-target=\"#exampleModal\">\r\n            ?\r\n        </butto");
                this.WriteLiteral("n>\r\n    </li>\r\n</ul>\r\n\r\n<div class=\"tab-content\">\r\n    <div class=\"tab-pane active\" id=\"general\" role=\"tabpanel\">\r\n        <div class=\"panel panel-default\">\r\n            <div class=\"panel-body\">\r\n                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html = this.Html;
                ParameterExpression parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html.DisplayNameFor<bool>(Expression.Lambda<Func<Saml2ConfigViewModel, bool>>(Expression.Property(parameterExpression, "Enabled"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd15531", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = modelExpressionProvider.CreateModelExpression<Saml2ConfigViewModel, bool>(viewData, Expression.Lambda<Func<Saml2ConfigViewModel, bool>>(Expression.Property(parameterExpression, "Enabled"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_1);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html2 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html2.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "DisplayName"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd17684", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider2 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData2 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2.For = modelExpressionProvider2.CreateModelExpression<Saml2ConfigViewModel, string>(viewData2, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "DisplayName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    <small>The display name which can be shown in the button text on the login page</small>\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd19438", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider3 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData3 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = modelExpressionProvider3.CreateModelExpression<Saml2ConfigViewModel, string>(viewData3, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "DisplayName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html3 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html3.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "EntityId"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd21539", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider4 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData4 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper3.For = modelExpressionProvider4.CreateModelExpression<Saml2ConfigViewModel, string>(viewData4, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "EntityId"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd23179", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider5 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData5 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper2.For = modelExpressionProvider5.CreateModelExpression<Saml2ConfigViewModel, string>(viewData5, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "EntityId"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    <small>The issuer url that the idp will be using when sending responses.</small>\r\n                    <div class=\"form-group\">\r\n                        ");
                IHtmlHelper<Saml2ConfigViewModel> html4 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html4.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "MetadataLocation"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd25375", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider6 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData6 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper4.For = modelExpressionProvider6.CreateModelExpression<Saml2ConfigViewModel, string>(viewData6, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "MetadataLocation"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd27027", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider7 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData7 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper3.For = modelExpressionProvider7.CreateModelExpression<Saml2ConfigViewModel, string>(viewData7, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "MetadataLocation"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        <small>The url where is located the xml federation medatafile</small>\r\n                    </div>\r\n                  \r\n\r\n                    <div class=\"form-group\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd28958", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((Saml2ConfigViewModel model) => model.GroupsAuthorized));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider8 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData8 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For = modelExpressionProvider8.CreateModelExpression<Saml2ConfigViewModel, string>(viewData8, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "GroupsAuthorized"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd30876", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper5 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider9 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData9 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper5.For = modelExpressionProvider9.CreateModelExpression<Saml2ConfigViewModel, string>(viewData9, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "GroupsAuthorized"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd32528", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider10 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData10 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper4.For = modelExpressionProvider10.CreateModelExpression<Saml2ConfigViewModel, string>(viewData10, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "GroupsAuthorized"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    </div>\r\n                   \r\n                    <div class=\"form-group\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd34360", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((Saml2ConfigViewModel model) => model.ClaimForRoles));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider11 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData11 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper2.For = modelExpressionProvider11.CreateModelExpression<Saml2ConfigViewModel, string>(viewData11, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForRoles"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd36275", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper6 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider12 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData12 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper6.For = modelExpressionProvider12.CreateModelExpression<Saml2ConfigViewModel, string>(viewData12, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForRoles"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd37925", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper5 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider13 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData13 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper5.For = modelExpressionProvider13.CreateModelExpression<Saml2ConfigViewModel, string>(viewData13, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForRoles"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    </div>\r\n\r\n                     <div class=\"form-group\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd39736", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((Saml2ConfigViewModel model) => model.ClaimForSub));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider14 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData14 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper3.For = modelExpressionProvider14.CreateModelExpression<Saml2ConfigViewModel, string>(viewData14, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForSub"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd41647", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper7 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider15 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData15 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper7.For = modelExpressionProvider15.CreateModelExpression<Saml2ConfigViewModel, string>(viewData15, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForSub"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd43295", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper6 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider16 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData16 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper6.For = modelExpressionProvider16.CreateModelExpression<Saml2ConfigViewModel, string>(viewData16, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForSub"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    </div>\r\n\r\n                    <div class=\"form-group\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd45103", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((Saml2ConfigViewModel model) => model.ModulePath));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider17 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData17 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper4.For = modelExpressionProvider17.CreateModelExpression<Saml2ConfigViewModel, string>(viewData17, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ModulePath"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd47012", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper8 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider18 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData18 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper8.For = modelExpressionProvider18.CreateModelExpression<Saml2ConfigViewModel, string>(viewData18, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ModulePath"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_4);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd48746", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper7 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider19 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData19 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper7.For = modelExpressionProvider19.CreateModelExpression<Saml2ConfigViewModel, string>(viewData19, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ModulePath"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        <small>Application root relative path for Saml2 endpoints. The default is \"AuthServices\".</small>\r\n                        <p><small id=\"AssertionConsumerServiceUrl\">Assertion Consumer EndPoint: ");
                this.Write(base.Model.PublicOrigin);
                this.WriteLiteral("/UAS/");
                this.Write(base.Model.ModulePath);
                this.WriteLiteral("/Acs</small></p>\r\n                    </div>\r\n                </div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    <div class=\"tab-pane\" id=\"certificate\" role=\"tabpanel\">\r\n        <div class=\"panel panel-default\">\r\n            <div class=\"panel-body\">\r\n                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html5 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html5.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "CertificateName"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd51854", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper9 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider20 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData20 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper9.For = modelExpressionProvider20.CreateModelExpression<Saml2ConfigViewModel, string>(viewData20, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "CertificateName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd53502", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper8 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider21 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData21 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper8.For = modelExpressionProvider21.CreateModelExpression<Saml2ConfigViewModel, string>(viewData21, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "CertificateName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n                \r\n");
                this.WriteLiteral("                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html6 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html6.DisplayNameFor<bool>(Expression.Lambda<Func<Saml2ConfigViewModel, bool>>(Expression.Property(parameterExpression, "WantAssertionSigned"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd55676", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper10 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider22 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData22 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper10.For = modelExpressionProvider22.CreateModelExpression<Saml2ConfigViewModel, bool>(viewData22, Expression.Lambda<Func<Saml2ConfigViewModel, bool>>(Expression.Property(parameterExpression, "WantAssertionSigned"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_1);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html7 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html7.DisplayNameFor<bool>(Expression.Lambda<Func<Saml2ConfigViewModel, bool>>(Expression.Property(parameterExpression, "WantAuthnRequestsSigned"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd57856", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper11 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider23 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData23 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper11.For = modelExpressionProvider23.CreateModelExpression<Saml2ConfigViewModel, bool>(viewData23, Expression.Lambda<Func<Saml2ConfigViewModel, bool>>(Expression.Property(parameterExpression, "WantAuthnRequestsSigned"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_1);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n                <div class=\"form-group\"> \r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html8 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html8.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "AuthenticateRequestSigningBehavior"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html9 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "m");
                this.Write(html9.DropDownListFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "AuthenticateRequestSigningBehavior"), new ParameterExpression[] { parameterExpression }), base.Model.SigningBehaviors, "- Please select your signing Behaviors -", new
                {
                    @class = "form-select  col-md-7 col-xs-12",
                    id = "SigningBehaviors"
                }));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd60639", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper9 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider24 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData24 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper9.For = modelExpressionProvider24.CreateModelExpression<Saml2ConfigViewModel, string>(viewData24, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "AuthenticateRequestSigningBehavior"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n\r\n");
                this.WriteLiteral("            <div class=\"form-group\"> \r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html10 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html10.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OutboundSigningAlgorithm"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html11 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "m");
                this.Write(html11.DropDownListFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OutboundSigningAlgorithm"), new ParameterExpression[] { parameterExpression }), base.Model.SigninAlgorithms, "- Please select your signing Algorithm -", new
                {
                    @class = "form-select  col-md-7 col-xs-12",
                    id = "SigninAlgorithms"
                }));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd63395", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper10 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider25 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData25 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper10.For = modelExpressionProvider25.CreateModelExpression<Saml2ConfigViewModel, string>(viewData25, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OutboundSigningAlgorithm"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n\r\n\r\n                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html12 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html12.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "CertificateUse"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html13 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "m");
                this.Write(html13.DropDownListFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "CertificateUse"), new ParameterExpression[] { parameterExpression }), base.Model.CertificateUses, "- Please select your certificate use -", new
                {
                    @class = "form-select  col-md-7 col-xs-12",
                    id = "CertificateUse"
                }));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd66088", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper11 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider26 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData26 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper11.For = modelExpressionProvider26.CreateModelExpression<Saml2ConfigViewModel, string>(viewData26, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "CertificateUse"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    <div class=\"tab-pane\" id=\"organization\" role=\"tabpanel\">\r\n        <div class=\"panel panel-default\">\r\n            <div class=\"panel-body\">\r\n                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html14 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html14.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OrganizationName"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd68399", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper12 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider27 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData27 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper12.For = modelExpressionProvider27.CreateModelExpression<Saml2ConfigViewModel, string>(viewData27, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OrganizationName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_5.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_5);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd70264", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper12 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider28 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData28 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper12.For = modelExpressionProvider28.CreateModelExpression<Saml2ConfigViewModel, string>(viewData28, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OrganizationName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html15 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html15.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OrganizationEmail"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd72382", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper13 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider29 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData29 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper13.For = modelExpressionProvider29.CreateModelExpression<Saml2ConfigViewModel, string>(viewData29, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OrganizationEmail"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_6.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_6);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd74248", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper13 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider30 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData30 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper13.For = modelExpressionProvider30.CreateModelExpression<Saml2ConfigViewModel, string>(viewData30, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OrganizationEmail"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html16 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html16.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OrganizationUrl"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd76365", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper14 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider31 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData31 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper14.For = modelExpressionProvider31.CreateModelExpression<Saml2ConfigViewModel, string>(viewData31, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OrganizationUrl"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_5.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_5);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd78229", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper14 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider32 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData32 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper14.For = modelExpressionProvider32.CreateModelExpression<Saml2ConfigViewModel, string>(viewData32, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "OrganizationUrl"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    <div class=\"tab-pane\" id=\"contact\" role=\"tabpanel\">\r\n        <div class=\"panel panel-default\">\r\n            <div class=\"panel-body\">\r\n");
                this.WriteLiteral("                <div class=\"form-group\">\r\n                    ");
                IHtmlHelper<Saml2ConfigViewModel> html17 = this.Html;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "model");
                this.Write(html17.DisplayNameFor<string>(Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ContactEmail"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd80584", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper15 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider33 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData33 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper15.For = modelExpressionProvider33.CreateModelExpression<Saml2ConfigViewModel, string>(viewData33, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ContactEmail"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_2);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_7.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_7);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd82445", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper15 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider34 = this.ModelExpressionProvider;
                ViewDataDictionary<Saml2ConfigViewModel> viewData34 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(Saml2ConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper15.For = modelExpressionProvider34.CreateModelExpression<Saml2ConfigViewModel, string>(viewData34, Expression.Lambda<Func<Saml2ConfigViewModel, string>>(Expression.Property(parameterExpression, "ContactEmail"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n\r\n</div>\r\n\r\n\r\n<div class=\"form-group pull-right\">\r\n    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("a", TagMode.StartTagAndEndTag, "5e149c68a3c6b4da68267db9b3b9f9c624491ec91097d2418a1bebcb983b83cd84293", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("Cancel");
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper = base.CreateTagHelper<AnchorTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper.Route = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_8.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_8);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_9);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n    <button type=\"button\" class=\"btn btn-success\" data-bs-toggle=\"modal\" data-bs-target=\"#SAML2Modal\">Save</button>\r\n</div>\r\n</div>\r\n");
            }));
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Route = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_8.Value;
            this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_8);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Method = (string)Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_10.Value;
            this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_SAML2_Edit.__tagHelperAttribute_10);
            await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
            if (!this.__tagHelperExecutionContext.Output.IsContentModified)
            {
                await this.__tagHelperExecutionContext.SetOutputContentAsync();
            }
            this.Write(this.__tagHelperExecutionContext.Output);
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
            this.WriteLiteral("\r\n</div>\r\n\r\n");
            this.DefineSection("Scripts", (RenderAsyncDelegate)(async () =>
            {
                this.WriteLiteral("\r\n    <script>\r\n        function ModulePathChanged(value) {\r\n            var publicOrigin = \"");
                this.Write(base.Model.PublicOrigin);
                this.WriteLiteral("\";\r\n            var url = publicOrigin + \"/UAS/\" + value + \"/Acs\";\r\n            $(\"#AssertionConsumerServiceUrl\").text(\"Assertion Consumer EndPoint: \" + url);\r\n            $(\"#AssertionConsumerServiceUrlInModal\").text(url);\r\n        }\r\n    </script>\r\n");
            }));
        }

        // Token: 0x17000127 RID: 295
        // (get) Token: 0x0600025A RID: 602 RVA: 0x0000B183 File Offset: 0x00009383
        // (set) Token: 0x0600025B RID: 603 RVA: 0x0000B18B File Offset: 0x0000938B
        [RazorInject]
        public IModelExpressionProvider ModelExpressionProvider { get; private set; }

        // Token: 0x17000128 RID: 296
        // (get) Token: 0x0600025C RID: 604 RVA: 0x0000B194 File Offset: 0x00009394
        // (set) Token: 0x0600025D RID: 605 RVA: 0x0000B19C File Offset: 0x0000939C
        [RazorInject]
        public IUrlHelper Url { get; private set; }

        // Token: 0x17000129 RID: 297
        // (get) Token: 0x0600025E RID: 606 RVA: 0x0000B1A5 File Offset: 0x000093A5
        // (set) Token: 0x0600025F RID: 607 RVA: 0x0000B1AD File Offset: 0x000093AD
        [RazorInject]
        public IViewComponentHelper Component { get; private set; }

        // Token: 0x1700012A RID: 298
        // (get) Token: 0x06000260 RID: 608 RVA: 0x0000B1B6 File Offset: 0x000093B6
        // (set) Token: 0x06000261 RID: 609 RVA: 0x0000B1BE File Offset: 0x000093BE
        [RazorInject]
        public IJsonHelper Json { get; private set; }

        // Token: 0x1700012B RID: 299
        // (get) Token: 0x06000262 RID: 610 RVA: 0x0000B1C7 File Offset: 0x000093C7
        // (set) Token: 0x06000263 RID: 611 RVA: 0x0000B1CF File Offset: 0x000093CF
        [RazorInject]
        public IHtmlHelper<Saml2ConfigViewModel> Html { get; private set; }

        // Token: 0x0400021B RID: 539
        private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("class", new HtmlString("text-danger"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x0400021C RID: 540
        private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("type", "checkbox", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x0400021D RID: 541
        private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("class", new HtmlString("form-control"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x0400021E RID: 542
        private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("class", new HtmlString("control-label"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x0400021F RID: 543
        private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("onchange", new HtmlString("ModulePathChanged(value);"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000220 RID: 544
        private static readonly TagHelperAttribute __tagHelperAttribute_5 = new TagHelperAttribute("type", "text", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000221 RID: 545
        private static readonly TagHelperAttribute __tagHelperAttribute_6 = new TagHelperAttribute("type", "mail", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000222 RID: 546
        private static readonly TagHelperAttribute __tagHelperAttribute_7 = new TagHelperAttribute("type", "email", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000223 RID: 547
        private static readonly TagHelperAttribute __tagHelperAttribute_8 = new TagHelperAttribute("asp-route", "Admin/Saml2", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000224 RID: 548
        private static readonly TagHelperAttribute __tagHelperAttribute_9 = new TagHelperAttribute("class", new HtmlString("btn btn-primary"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000225 RID: 549
        private static readonly TagHelperAttribute __tagHelperAttribute_10 = new TagHelperAttribute("method", "post", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000226 RID: 550
        private TagHelperExecutionContext __tagHelperExecutionContext;

        // Token: 0x04000227 RID: 551
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

        // Token: 0x04000228 RID: 552
        private string __tagHelperStringValueBuffer;

        // Token: 0x04000229 RID: 553
        private TagHelperScopeManager __backed__tagHelperScopeManager;

        // Token: 0x0400022A RID: 554
        private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

        // Token: 0x0400022B RID: 555
        private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

        // Token: 0x0400022C RID: 556
        private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

        // Token: 0x0400022D RID: 557
        private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

        // Token: 0x0400022E RID: 558
        private ValidationMessageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;

        // Token: 0x0400022F RID: 559
        private LabelTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;

        // Token: 0x04000230 RID: 560
        private AnchorTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper;
    }
}