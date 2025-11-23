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
    // Token: 0x02000038 RID: 56
    [RazorSourceChecksum("SHA256", "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c9", "/Areas/Admin/Views/OpenId/Edit.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/OpenId/Edit.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_OpenId_Edit : BaseRazorPage<OpenIdConfigViewModel>
    {
        // Token: 0x1700011A RID: 282
        // (get) Token: 0x0600022B RID: 555 RVA: 0x0000A993 File Offset: 0x00008B93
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

        // Token: 0x0600022C RID: 556 RVA: 0x0000A9C8 File Offset: 0x00008BC8
        public override async Task ExecuteAsync()
        {
            this.WriteLiteral("\r\n<div class=\"x_panel\">\r\n    <div class=\"x_title\">\r\n        <h2><b>OpenId Configuration</b></h2>\r\n        <ul class=\"nav navbar-right panel_toolbox\">\r\n        </ul>\r\n\r\n        <div class=\"clearfix\"></div>\r\n    </div>\r\n    <div class=\"x_content\">\r\n        ");
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c98287", (Func<Task>)(async () =>
            {
                this.WriteLiteral("\r\n            <!-- Modal -->\r\n            <div class=\"modal fade\" id=\"OpenIDModal\" tabindex=\"-1\" role=\"dialog\" aria-hidden=\"true\">\r\n                <div class=\"modal-dialog modal-dialog-centered\" role=\"document\">\r\n                    <div class=\"modal-content\">\r\n                        <div class=\"modal-body text-center h5\">\r\n                            ");
                this.Write(base.T["To <strong>save</strong> and <strong>apply</strong> the changes, the instance and all related nodes will be totally restarted."]);
                this.WriteLiteral("<br>\r\n                            ");
                this.Write(base.T["All users will be disconnected."]);
                this.WriteLiteral("\r\n                        </div>\r\n                        <div class=\"modal-footer justify-content-center\">\r\n                            <button type=\"submit\" class=\"btn btn-danger w-100\">");
                this.Write(base.T["I understand the consequences, restart\u200b"]);
                this.WriteLiteral("</button>\r\n                            <button type=\"button\" class=\"btn btn-success w-100 mb-3\" data-bs-dismiss=\"modal\">");
                this.Write(base.T["Cancel changes, don’t restart\u200b"]);
                this.WriteLiteral("</button>\r\n                        </div>\r\n                    </div>\r\n                </div>\r\n            </div>\r\n            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("div", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c910663", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = base.CreateTagHelper<ValidationSummaryTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = ValidationSummary.ModelOnly;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            <div class=\"row\">\r\n                <div class=\"col-md-12\">\r\n                    <div class=\"panel panel-default\">\r\n                        <div class=\"panel-heading\">General</div>\r\n                        <div class=\"panel-body\">\r\n                            <div class=\"form-group\">\r\n                                <div class=\"checkbox\">\r\n                                    <label>\r\n                                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c912828", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData = base.ViewData;
                ParameterExpression parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = modelExpressionProvider.CreateModelExpression<OpenIdConfigViewModel, bool>(viewData, Expression.Lambda<Func<OpenIdConfigViewModel, bool>>(Expression.Property(parameterExpression, "Enabled"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_1);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("   ");
                IHtmlHelper<OpenIdConfigViewModel> html = this.Html;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "model");
                this.Write(html.DisplayNameFor<bool>(Expression.Lambda<Func<OpenIdConfigViewModel, bool>>(Expression.Property(parameterExpression, "Enabled"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                                    </label>\r\n                                </div>\r\n                            </div>\r\n                            <div class=\"form-group\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c915085", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("  ");
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.DisplayName));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider2 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData2 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For = modelExpressionProvider2.CreateModelExpression<OpenIdConfigViewModel, string>(viewData2, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "DisplayName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c917044", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider3 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData3 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2.For = modelExpressionProvider3.CreateModelExpression<OpenIdConfigViewModel, string>(viewData3, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "DisplayName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_4);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c918787", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider4 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData4 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = modelExpressionProvider4.CreateModelExpression<OpenIdConfigViewModel, string>(viewData4, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "DisplayName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n                            <div class=\"form-group\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c920615", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.Authority));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider5 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData5 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper2.For = modelExpressionProvider5.CreateModelExpression<OpenIdConfigViewModel, string>(viewData5, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Authority"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c922529", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider6 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData6 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper3.For = modelExpressionProvider6.CreateModelExpression<OpenIdConfigViewModel, string>(viewData6, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Authority"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c924183", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider7 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData7 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper2.For = modelExpressionProvider7.CreateModelExpression<OpenIdConfigViewModel, string>(viewData7, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Authority"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n                            <div class=\"form-group\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c926009", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.Proxy));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider8 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData8 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper3.For = modelExpressionProvider8.CreateModelExpression<OpenIdConfigViewModel, string>(viewData8, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Proxy"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c927915", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider9 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData9 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper4.For = modelExpressionProvider9.CreateModelExpression<OpenIdConfigViewModel, string>(viewData9, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Proxy"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c929565", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider10 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData10 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper3.For = modelExpressionProvider10.CreateModelExpression<OpenIdConfigViewModel, string>(viewData10, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Proxy"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n                            <div class=\"form-group\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c931387", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.ClientId));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider11 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData11 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper4.For = modelExpressionProvider11.CreateModelExpression<OpenIdConfigViewModel, string>(viewData11, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClientId"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c933299", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper5 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider12 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData12 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper5.For = modelExpressionProvider12.CreateModelExpression<OpenIdConfigViewModel, string>(viewData12, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClientId"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c934952", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider13 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData13 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper4.For = modelExpressionProvider13.CreateModelExpression<OpenIdConfigViewModel, string>(viewData13, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClientId"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n\r\n                            <nav class=\"nav nav-tabs\">\r\n                                <a class=\"nav-item nav-link active\" href=\"#tabCertificate\" data-bs-toggle=\"tab\">Certificate</a>\r\n                                <a class=\"nav-item nav-link\" href=\"#tabSecret\" data-bs-toggle=\"tab\">Secret</a>\r\n                            </nav>\r\n                            <div class=\"card bg-light mb-3\">\r\n                                <div class=\"card-body\">\r\n                                    <div class=\"tab-content\">\r\n                                        <div class=\"tab-pane active\" id=\"tabCertificate\">\r\n                                            <div class=\"form-group\">\r\n                                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c937436", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.Thumbprint));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper5 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider14 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData14 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper5.For = modelExpressionProvider14.CreateModelExpression<OpenIdConfigViewModel, string>(viewData14, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Thumbprint"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c939369", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper6 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider15 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData15 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper6.For = modelExpressionProvider15.CreateModelExpression<OpenIdConfigViewModel, string>(viewData15, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Thumbprint"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c941040", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper5 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider16 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData16 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper5.For = modelExpressionProvider16.CreateModelExpression<OpenIdConfigViewModel, string>(viewData16, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Thumbprint"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                            </div>\r\n                                            <div class=\"form-group\">\r\n                                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c942915", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.Audience));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper6 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider17 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData17 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper6.For = modelExpressionProvider17.CreateModelExpression<OpenIdConfigViewModel, string>(viewData17, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Audience"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c944843", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper7 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider18 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData18 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper7.For = modelExpressionProvider18.CreateModelExpression<OpenIdConfigViewModel, string>(viewData18, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Audience"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c946512", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper6 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider19 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData19 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper6.For = modelExpressionProvider19.CreateModelExpression<OpenIdConfigViewModel, string>(viewData19, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Audience"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                            </div>\r\n                                        </div>\r\n                                        <div class=\"tab-pane\" id=\"tabSecret\">\r\n                                            <div class=\"form-group\">\r\n                                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c948511", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.ClientSecret));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper7 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider20 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData20 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper7.For = modelExpressionProvider20.CreateModelExpression<OpenIdConfigViewModel, string>(viewData20, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClientSecret"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                                <div class=\"input-group\" id=\"show_hide_password\">\r\n                                                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c950557", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper8 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider21 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData21 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper8.For = modelExpressionProvider21.CreateModelExpression<OpenIdConfigViewModel, string>(viewData21, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClientSecret"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_5);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_6.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_6);
                base.BeginWriteTagHelperAttribute();
                this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
                this.__tagHelperExecutionContext.AddHtmlAttribute("readonly", this.Html.Raw(this.__tagHelperStringValueBuffer), HtmlAttributeValueStyle.Minimized);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_7);
                base.BeginWriteTagHelperAttribute();
                this.WriteLiteral(base.Model.ClientSecret);
                this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = this.__tagHelperStringValueBuffer;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("value", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value, HtmlAttributeValueStyle.DoubleQuotes);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                                    <button class=\"input-group-text eye rounded-right\" type=\"button\">\r\n                                                        <i id=\"show_hide_password_icon\" class=\"fa fa-eye-slash\" aria-hidden=\"true\" tabindex=\"-1\"></i>\r\n                                                    </button>\r\n                                                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c953983", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper7 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider22 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData22 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper7.For = modelExpressionProvider22.CreateModelExpression<OpenIdConfigViewModel, string>(viewData22, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClientSecret"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                                </div>\r\n                                            </div>\r\n                                        </div>\r\n                                    </div>\r\n                                </div>\r\n                            </div>\r\n\r\n                            <div class=\"form-group\">\r\n                                <p id=\"SignInUrl\">RedirectURI: ");
                this.Write(base.Model.PublicOrigin);
                this.WriteLiteral("/uas/signin-");
                this.Write(base.Model.DisplayName.ToLower());
                this.WriteLiteral("</p>\r\n                            </div>\r\n\r\n                            <div class=\"form-group\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c956766", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.Scope));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper8 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider23 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData23 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper8.For = modelExpressionProvider23.CreateModelExpression<OpenIdConfigViewModel, string>(viewData23, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Scope"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c958675", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper9 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider24 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData24 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper9.For = modelExpressionProvider24.CreateModelExpression<OpenIdConfigViewModel, string>(viewData24, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Scope"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c960326", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper8 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider25 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData25 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper8.For = modelExpressionProvider25.CreateModelExpression<OpenIdConfigViewModel, string>(viewData25, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "Scope"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n\r\n                            <div class=\"form-group\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c962153", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.ClaimForRoles));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper9 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider26 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData26 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper9.For = modelExpressionProvider26.CreateModelExpression<OpenIdConfigViewModel, string>(viewData26, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForRoles"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c964078", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper10 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider27 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData27 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper10.For = modelExpressionProvider27.CreateModelExpression<OpenIdConfigViewModel, string>(viewData27, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForRoles"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c965737", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper9 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider28 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData28 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper9.For = modelExpressionProvider28.CreateModelExpression<OpenIdConfigViewModel, string>(viewData28, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForRoles"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n                            \r\n                             <div class=\"form-group\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c967601", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.ClaimForSub));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper10 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider29 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData29 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper10.For = modelExpressionProvider29.CreateModelExpression<OpenIdConfigViewModel, string>(viewData29, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForSub"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c969522", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper11 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider30 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData30 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper11.For = modelExpressionProvider30.CreateModelExpression<OpenIdConfigViewModel, string>(viewData30, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForSub"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c971179", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper10 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider31 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData31 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper10.For = modelExpressionProvider31.CreateModelExpression<OpenIdConfigViewModel, string>(viewData31, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForSub"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n\r\n                            <div class=\"form-group\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c973012", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.MetadataAddress));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper11 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider32 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData32 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper11.For = modelExpressionProvider32.CreateModelExpression<OpenIdConfigViewModel, string>(viewData32, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "MetadataAddress"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c974941", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper12 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider33 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData33 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper12.For = modelExpressionProvider33.CreateModelExpression<OpenIdConfigViewModel, string>(viewData33, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "MetadataAddress"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c976602", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper11 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider34 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData34 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper11.For = modelExpressionProvider34.CreateModelExpression<OpenIdConfigViewModel, string>(viewData34, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "MetadataAddress"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n                            \r\n                            <div class=\"form-group\">\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c978467", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((OpenIdConfigViewModel model) => model.GroupsAuthorized));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper12 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider35 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData35 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper12.For = modelExpressionProvider35.CreateModelExpression<OpenIdConfigViewModel, string>(viewData35, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "GroupsAuthorized"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c980398", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper13 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider36 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData36 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper13.For = modelExpressionProvider36.CreateModelExpression<OpenIdConfigViewModel, string>(viewData36, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "GroupsAuthorized"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c982060", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper12 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider37 = this.ModelExpressionProvider;
                ViewDataDictionary<OpenIdConfigViewModel> viewData37 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(OpenIdConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper12.For = modelExpressionProvider37.CreateModelExpression<OpenIdConfigViewModel, string>(viewData37, Expression.Lambda<Func<OpenIdConfigViewModel, string>>(Expression.Property(parameterExpression, "GroupsAuthorized"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            </div>\r\n                        </div>\r\n                    </div>\r\n                </div>\r\n            </div>\r\n            <div class=\"form-group pull-right\">\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("a", TagMode.StartTagAndEndTag, "4ce2281505407231f16350b7227f9cce9b1675c8a6d9ddd64f8d7941afc172c983985", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("Cancel");
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper = base.CreateTagHelper<AnchorTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper.Route = (string)Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_8.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_8);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_9);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                <button type=\"button\" class=\"btn btn-success\" data-bs-toggle=\"modal\" data-bs-target=\"#OpenIDModal\">Save</button>\r\n            </div>\r\n        ");
            }));
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Method = (string)Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_10.Value;
            this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_OpenId_Edit.__tagHelperAttribute_10);
            await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
            if (!this.__tagHelperExecutionContext.Output.IsContentModified)
            {
                await this.__tagHelperExecutionContext.SetOutputContentAsync();
            }
            this.Write(this.__tagHelperExecutionContext.Output);
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
            this.WriteLiteral("\r\n    </div>\r\n</div>\r\n\r\n");
            this.DefineSection("Scripts", (RenderAsyncDelegate)(async () =>
            {
                this.WriteLiteral("\r\n    <script>\r\n        function DisplayNameChanged(value) {\r\n            var publicOrigin = \"");
                this.Write(base.Model.PublicOrigin);
                this.WriteLiteral("\";\r\n            $(\"#SignInUrl\").text(\"RedirectURI: \" + publicOrigin + \"/uas/signin-\" + value.toLowerCase());\r\n        }\r\n    </script>\r\n");
            }));
        }

        // Token: 0x1700011B RID: 283
        // (get) Token: 0x0600022D RID: 557 RVA: 0x0000AA0B File Offset: 0x00008C0B
        // (set) Token: 0x0600022E RID: 558 RVA: 0x0000AA13 File Offset: 0x00008C13
        [RazorInject]
        public IModelExpressionProvider ModelExpressionProvider { get; private set; }

        // Token: 0x1700011C RID: 284
        // (get) Token: 0x0600022F RID: 559 RVA: 0x0000AA1C File Offset: 0x00008C1C
        // (set) Token: 0x06000230 RID: 560 RVA: 0x0000AA24 File Offset: 0x00008C24
        [RazorInject]
        public IUrlHelper Url { get; private set; }

        // Token: 0x1700011D RID: 285
        // (get) Token: 0x06000231 RID: 561 RVA: 0x0000AA2D File Offset: 0x00008C2D
        // (set) Token: 0x06000232 RID: 562 RVA: 0x0000AA35 File Offset: 0x00008C35
        [RazorInject]
        public IViewComponentHelper Component { get; private set; }

        // Token: 0x1700011E RID: 286
        // (get) Token: 0x06000233 RID: 563 RVA: 0x0000AA3E File Offset: 0x00008C3E
        // (set) Token: 0x06000234 RID: 564 RVA: 0x0000AA46 File Offset: 0x00008C46
        [RazorInject]
        public IJsonHelper Json { get; private set; }

        // Token: 0x1700011F RID: 287
        // (get) Token: 0x06000235 RID: 565 RVA: 0x0000AA4F File Offset: 0x00008C4F
        // (set) Token: 0x06000236 RID: 566 RVA: 0x0000AA57 File Offset: 0x00008C57
        [RazorInject]
        public IHtmlHelper<OpenIdConfigViewModel> Html { get; private set; }

        // Token: 0x040001F4 RID: 500
        private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("class", new HtmlString("text-danger"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001F5 RID: 501
        private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("type", "checkbox", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001F6 RID: 502
        private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("class", new HtmlString("control-label"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001F7 RID: 503
        private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("class", new HtmlString("form-control"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001F8 RID: 504
        private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("onchange", new HtmlString("DisplayNameChanged(value);"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001F9 RID: 505
        private static readonly TagHelperAttribute __tagHelperAttribute_5 = new TagHelperAttribute("autocomplete", new HtmlString("false"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001FA RID: 506
        private static readonly TagHelperAttribute __tagHelperAttribute_6 = new TagHelperAttribute("type", "password", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001FB RID: 507
        private static readonly TagHelperAttribute __tagHelperAttribute_7 = new TagHelperAttribute("onfocus", new HtmlString("this.removeAttribute('readonly');"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001FC RID: 508
        private static readonly TagHelperAttribute __tagHelperAttribute_8 = new TagHelperAttribute("asp-route", "Admin/OpenId", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001FD RID: 509
        private static readonly TagHelperAttribute __tagHelperAttribute_9 = new TagHelperAttribute("class", new HtmlString("btn btn-primary"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001FE RID: 510
        private static readonly TagHelperAttribute __tagHelperAttribute_10 = new TagHelperAttribute("method", "post", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001FF RID: 511
        private TagHelperExecutionContext __tagHelperExecutionContext;

        // Token: 0x04000200 RID: 512
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

        // Token: 0x04000201 RID: 513
        private string __tagHelperStringValueBuffer;

        // Token: 0x04000202 RID: 514
        private TagHelperScopeManager __backed__tagHelperScopeManager;

        // Token: 0x04000203 RID: 515
        private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

        // Token: 0x04000204 RID: 516
        private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

        // Token: 0x04000205 RID: 517
        private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

        // Token: 0x04000206 RID: 518
        private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

        // Token: 0x04000207 RID: 519
        private LabelTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;

        // Token: 0x04000208 RID: 520
        private ValidationMessageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;

        // Token: 0x04000209 RID: 521
        private AnchorTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper;
    }
}