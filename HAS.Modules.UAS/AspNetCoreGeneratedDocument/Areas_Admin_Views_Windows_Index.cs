using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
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

namespace AspNetCoreGeneratedDocument
{
    // Token: 0x0200003F RID: 63
    [RazorSourceChecksum("SHA256", "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd", "/Areas/Admin/Views/Windows/Index.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/Windows/Index.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_Windows_Index : BaseRazorPage<WindowsConfigViewModel>
    {
        // Token: 0x17000144 RID: 324
        // (get) Token: 0x060002AA RID: 682 RVA: 0x0000BAF7 File Offset: 0x00009CF7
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

        // Token: 0x060002AB RID: 683 RVA: 0x0000BB2C File Offset: 0x00009D2C
        public override async Task ExecuteAsync()
        {
            this.WriteLiteral("\r\n<div class=\"x_panel\">\r\n    <div class=\"x_title\">\r\n        <h2><b>Windows Configuration</b></h2>\r\n        <ul class=\"nav navbar-right panel_toolbox\">\r\n        </ul>\r\n\r\n        <div class=\"clearfix\"></div>\r\n    </div>\r\n    <div class=\"x_content\">\r\n        <div class=\"row\">\r\n            <div class=\"col-md-12\">\r\n                ");
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd8650", (Func<Task>)(async () =>
            {
                this.WriteLiteral("\r\n                    <!-- Modal -->\r\n                    <div class=\"modal fade\" id=\"WindowsModal\" tabindex=\"-1\" role=\"dialog\" aria-hidden=\"true\">\r\n                        <div class=\"modal-dialog modal-dialog-centered\" role=\"document\">\r\n                            <div class=\"modal-content\">\r\n                                <div class=\"modal-body text-center h5\">\r\n                                    ");
                this.Write(base.T["To <strong>save</strong> and <strong>apply</strong> the changes, the instance and all related nodes will be totally restarted."]);
                this.WriteLiteral("<br>\r\n                                    \u200b ");
                this.Write(base.T["All users will be disconnected."]);
                this.WriteLiteral("\r\n                                </div>\r\n                                <div class=\"modal-footer justify-content-center\">\r\n                                    <button type=\"submit\" class=\"btn btn-danger w-100\">");
                this.Write(base.T["I understand the consequences, restart\u200b"]);
                this.WriteLiteral("</button>\r\n                                    <button type=\"button\" class=\"btn btn-success w-100 mb-3\" data-bs-dismiss=\"modal\">");
                this.Write(base.T["Cancel changes, don’t restart\u200b"]);
                this.WriteLiteral("</button>\r\n                                </div>\r\n                            </div>\r\n                        </div>\r\n                    </div>\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("div", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd11165", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = base.CreateTagHelper<ValidationSummaryTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = ValidationSummary.ModelOnly;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n\r\n                    <div class=\"form-group\">\r\n                        <div class=\"checkbox\">\r\n                            <label>\r\n                                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd13058", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData = base.ViewData;
                ParameterExpression parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = modelExpressionProvider.CreateModelExpression<WindowsConfigViewModel, bool>(viewData, Expression.Lambda<Func<WindowsConfigViewModel, bool>>(Expression.Property(parameterExpression, "Enabled"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_1);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_2.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral(" Active\r\n                            </label>\r\n                        </div>\r\n                    </div>\r\n                    <div class=\"form-group\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd15201", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("Display name");
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider2 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData2 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For = modelExpressionProvider2.CreateModelExpression<WindowsConfigViewModel, string>(viewData2, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "DisplayName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd16908", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider3 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData3 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2.For = modelExpressionProvider3.CreateModelExpression<WindowsConfigViewModel, string>(viewData3, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "DisplayName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_4);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_5.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_5);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd18765", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider4 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData4 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = modelExpressionProvider4.CreateModelExpression<WindowsConfigViewModel, string>(viewData4, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "DisplayName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        <small>This field is used to set the text button in the login page</small>\r\n                    </div>\r\n                    <div class=\"form-group\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd20673", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("Windows Roles ( separated by \";\" ) ");
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider5 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData5 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper2.For = modelExpressionProvider5.CreateModelExpression<WindowsConfigViewModel, string>(viewData5, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "WindowsRole"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd22405", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider6 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData6 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper3.For = modelExpressionProvider6.CreateModelExpression<WindowsConfigViewModel, string>(viewData6, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "WindowsRole"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_4);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_6.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_6);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd24262", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider7 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData7 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper2.For = modelExpressionProvider7.CreateModelExpression<WindowsConfigViewModel, string>(viewData7, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "WindowsRole"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        <small>This feature is used to filter the windows roles if your organization has a lot of groups.</small>\r\n                    </div>\r\n\r\n                    <div class=\"form-group\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd26205", (Func<Task>)(async () =>
                {
                    this.Write(this.Html.DisplayNameFor<string>((WindowsConfigViewModel model) => model.ClaimForRoles));
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider8 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData8 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper3.For = modelExpressionProvider8.CreateModelExpression<WindowsConfigViewModel, string>(viewData8, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForRoles"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd28123", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider9 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData9 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper4.For = modelExpressionProvider9.CreateModelExpression<WindowsConfigViewModel, string>(viewData9, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForRoles"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_4);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd29775", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider10 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData10 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper3.For = modelExpressionProvider10.CreateModelExpression<WindowsConfigViewModel, string>(viewData10, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "ClaimForRoles"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    </div>\r\n\r\n                    <div class=\"form-group\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd31587", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("Windows Source Identifier");
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider11 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData11 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper4.For = modelExpressionProvider11.CreateModelExpression<WindowsConfigViewModel, string>(viewData11, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "WindowsSourceIdentifier"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        <div class=\"form-group\">\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("select", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd33377", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper = base.CreateTagHelper<SelectTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper);
                SelectTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper;
                IModelExpressionProvider modelExpressionProvider12 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData12 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For = modelExpressionProvider12.CreateModelExpression<WindowsConfigViewModel, string>(viewData12, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "WindowsSourceIdentifier"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Name = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_7.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_7);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items = base.Model.WindowsSourceIdentifiers;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-items", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items, HtmlAttributeValueStyle.DoubleQuotes);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd35682", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider13 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData13 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper4.For = modelExpressionProvider13.CreateModelExpression<WindowsConfigViewModel, string>(viewData13, Expression.Lambda<Func<WindowsConfigViewModel, string>>(Expression.Property(parameterExpression, "WindowsSourceIdentifier"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_8);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            <small>Enables to choose the property used to identify connection.</small>\r\n                        </div>\r\n                    </div>\r\n                    <div class=\"form-group\">\r\n                        <label class=\"control-label\">Authentication schemes</label>\r\n                        <div class=\"form-group\">\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd37861", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper5 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider14 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData14 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper5.For = modelExpressionProvider14.CreateModelExpression<WindowsConfigViewModel, bool>(viewData14, Expression.Lambda<Func<WindowsConfigViewModel, bool>>(Expression.Property(parameterExpression, "Negociate"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd39519", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_1);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper5 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider15 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData15 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper5.For = modelExpressionProvider15.CreateModelExpression<WindowsConfigViewModel, bool>(viewData15, Expression.Lambda<Func<WindowsConfigViewModel, bool>>(Expression.Property(parameterExpression, "Negociate"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        </div>\r\n                        <div class=\"form-group\">\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd41388", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
                LabelTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper6 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;
                IModelExpressionProvider modelExpressionProvider16 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData16 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper6.For = modelExpressionProvider16.CreateModelExpression<WindowsConfigViewModel, bool>(viewData16, Expression.Lambda<Func<WindowsConfigViewModel, bool>>(Expression.Property(parameterExpression, "Basic"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd43042", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_1);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper6 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider17 = this.ModelExpressionProvider;
                ViewDataDictionary<WindowsConfigViewModel> viewData17 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(WindowsConfigViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper6.For = modelExpressionProvider17.CreateModelExpression<WindowsConfigViewModel, bool>(viewData17, Expression.Lambda<Func<WindowsConfigViewModel, bool>>(Expression.Property(parameterExpression, "Basic"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        </div>\r\n                    </div>\r\n                    <div class=\"form-group pull-right\">\r\n                        ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("a", TagMode.StartTagAndEndTag, "54c9aa8e01d92a9f785d79cb3539d61d1c8843b2b31d7058c360885aedc0f4fd44940", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("Cancel");
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper = base.CreateTagHelper<AnchorTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper.Route = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_9.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_9);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_10);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                        <button type=\"button\" class=\"btn btn-success\" data-bs-toggle=\"modal\" data-bs-target=\"#WindowsModal\">Save</button>\r\n                    </div>\r\n                ");
            }));
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
            this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Route = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_9.Value;
            this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_9);
            this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Method = (string)Areas_Admin_Views_Windows_Index.__tagHelperAttribute_11.Value;
            this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Windows_Index.__tagHelperAttribute_11);
            await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
            if (!this.__tagHelperExecutionContext.Output.IsContentModified)
            {
                await this.__tagHelperExecutionContext.SetOutputContentAsync();
            }
            this.Write(this.__tagHelperExecutionContext.Output);
            this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
            this.WriteLiteral("\r\n            </div>\r\n        </div>\r\n    </div>\r\n</div>\r\n");
        }

        // Token: 0x17000145 RID: 325
        // (get) Token: 0x060002AC RID: 684 RVA: 0x0000BB6F File Offset: 0x00009D6F
        // (set) Token: 0x060002AD RID: 685 RVA: 0x0000BB77 File Offset: 0x00009D77
        [RazorInject]
        public IModelExpressionProvider ModelExpressionProvider { get; private set; }

        // Token: 0x17000146 RID: 326
        // (get) Token: 0x060002AE RID: 686 RVA: 0x0000BB80 File Offset: 0x00009D80
        // (set) Token: 0x060002AF RID: 687 RVA: 0x0000BB88 File Offset: 0x00009D88
        [RazorInject]
        public IUrlHelper Url { get; private set; }

        // Token: 0x17000147 RID: 327
        // (get) Token: 0x060002B0 RID: 688 RVA: 0x0000BB91 File Offset: 0x00009D91
        // (set) Token: 0x060002B1 RID: 689 RVA: 0x0000BB99 File Offset: 0x00009D99
        [RazorInject]
        public IViewComponentHelper Component { get; private set; }

        // Token: 0x17000148 RID: 328
        // (get) Token: 0x060002B2 RID: 690 RVA: 0x0000BBA2 File Offset: 0x00009DA2
        // (set) Token: 0x060002B3 RID: 691 RVA: 0x0000BBAA File Offset: 0x00009DAA
        [RazorInject]
        public IJsonHelper Json { get; private set; }

        // Token: 0x17000149 RID: 329
        // (get) Token: 0x060002B4 RID: 692 RVA: 0x0000BBB3 File Offset: 0x00009DB3
        // (set) Token: 0x060002B5 RID: 693 RVA: 0x0000BBBB File Offset: 0x00009DBB
        [RazorInject]
        public IHtmlHelper<WindowsConfigViewModel> Html { get; private set; }

        // Token: 0x0400026F RID: 623
        private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("class", new HtmlString("text-danger"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000270 RID: 624
        private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("type", "checkbox", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000271 RID: 625
        private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("name", "Enabled", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000272 RID: 626
        private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("class", new HtmlString("control-label"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000273 RID: 627
        private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("class", new HtmlString("form-control"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000274 RID: 628
        private static readonly TagHelperAttribute __tagHelperAttribute_5 = new TagHelperAttribute("name", "DisplayName", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000275 RID: 629
        private static readonly TagHelperAttribute __tagHelperAttribute_6 = new TagHelperAttribute("name", "WindowsRole", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000276 RID: 630
        private static readonly TagHelperAttribute __tagHelperAttribute_7 = new TagHelperAttribute("name", "WindowsSourceIdentifier", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000277 RID: 631
        private static readonly TagHelperAttribute __tagHelperAttribute_8 = new TagHelperAttribute("type", new HtmlString("hidden"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000278 RID: 632
        private static readonly TagHelperAttribute __tagHelperAttribute_9 = new TagHelperAttribute("asp-route", "Admin/Windows", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x04000279 RID: 633
        private static readonly TagHelperAttribute __tagHelperAttribute_10 = new TagHelperAttribute("class", new HtmlString("btn btn-primary"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x0400027A RID: 634
        private static readonly TagHelperAttribute __tagHelperAttribute_11 = new TagHelperAttribute("method", "post", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x0400027B RID: 635
        private TagHelperExecutionContext __tagHelperExecutionContext;

        // Token: 0x0400027C RID: 636
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

        // Token: 0x0400027D RID: 637
        private string __tagHelperStringValueBuffer;

        // Token: 0x0400027E RID: 638
        private TagHelperScopeManager __backed__tagHelperScopeManager;

        // Token: 0x0400027F RID: 639
        private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

        // Token: 0x04000280 RID: 640
        private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

        // Token: 0x04000281 RID: 641
        private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

        // Token: 0x04000282 RID: 642
        private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

        // Token: 0x04000283 RID: 643
        private LabelTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;

        // Token: 0x04000284 RID: 644
        private ValidationMessageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;

        // Token: 0x04000285 RID: 645
        private SelectTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper;

        // Token: 0x04000286 RID: 646
        private AnchorTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_AnchorTagHelper;
    }
}