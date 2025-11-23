using System;
using System.Collections.Generic;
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
    // Token: 0x02000035 RID: 53
    [RazorSourceChecksum("SHA256", "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa8745", "/Areas/Admin/Views/Client/Edit.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/Client/Edit.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views_Client_Edit : BaseRazorPage<ClientInputViewModel>
    {
        // Token: 0x17000108 RID: 264
        // (get) Token: 0x060001FD RID: 509 RVA: 0x0000A36F File Offset: 0x0000856F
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

        // Token: 0x060001FE RID: 510 RVA: 0x0000A3A4 File Offset: 0x000085A4
        public override async Task ExecuteAsync()
        {
            this.WriteLiteral("<div class=\"row\">\r\n    <div class=\"col-md-12\">\r\n");
            using (HtmlHelperFormExtensions.BeginForm(this.Html, FormMethod.Post))
            {
                this.WriteLiteral("            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("div", TagMode.StartTagAndEndTag, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa87459993", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = base.CreateTagHelper<ValidationSummaryTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = ValidationSummary.ModelOnly;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874511657", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_1.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_1);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData = base.ViewData;
                ParameterExpression parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = modelExpressionProvider.CreateModelExpression<ClientInputViewModel, int>(viewData, Expression.Lambda<Func<ClientInputViewModel, int>>(Expression.Property(parameterExpression, "Id"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_2.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_2);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            <div class=\"form-group\">\r\n                ");
                IHtmlHelper<ClientInputViewModel> html = this.Html;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "model");
                this.Write(html.DisplayNameFor<IEnumerable<SelectListItem>>(Expression.Lambda<Func<ClientInputViewModel, IEnumerable<SelectListItem>>>(Expression.Property(parameterExpression, "ClientTypes"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                ");
                IHtmlHelper<ClientInputViewModel> html2 = this.Html;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "m");
                this.Write(HtmlHelperSelectExtensions.DropDownListFor<ClientInputViewModel, string>(html2, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientTypeId"), new ParameterExpression[] { parameterExpression }), base.Model.ClientTypes, new
                {
                    @class = "form-select"
                }));
                this.WriteLiteral("\r\n            </div>\r\n            <div class=\"form-group\">\r\n                ");
                IHtmlHelper<ClientInputViewModel> html3 = this.Html;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "model");
                this.Write(html3.DisplayNameFor<bool>(Expression.Lambda<Func<ClientInputViewModel, bool>>(Expression.Property(parameterExpression, "Enabled"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874514696", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider2 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData2 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper2.For = modelExpressionProvider2.CreateModelExpression<ClientInputViewModel, bool>(viewData2, Expression.Lambda<Func<ClientInputViewModel, bool>>(Expression.Property(parameterExpression, "Enabled"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_3.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_3);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            </div>\r\n            <div class=\"form-group\">\r\n                ");
                IHtmlHelper<ClientInputViewModel> html4 = this.Html;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "model");
                this.Write(html4.DisplayNameFor<string>(Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientId"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874516764", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider3 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData3 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper3.For = modelExpressionProvider3.CreateModelExpression<ClientInputViewModel, string>(viewData3, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientId"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_4.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_4);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_5);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_6);
                base.BeginWriteTagHelperAttribute();
                this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
                this.__tagHelperExecutionContext.AddHtmlAttribute("disabled", this.Html.Raw(this.__tagHelperStringValueBuffer), HtmlAttributeValueStyle.Minimized);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874518934", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider4 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData4 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = modelExpressionProvider4.CreateModelExpression<ClientInputViewModel, string>(viewData4, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientId"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            </div>\r\n            <div class=\"form-group\">\r\n                <label for=\"ClientName\">Title<span class=\"required\"> *</span></label>\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874520744", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider5 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData5 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper4.For = modelExpressionProvider5.CreateModelExpression<ClientInputViewModel, string>(viewData5, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_7.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_7);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_8);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_6);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874522605", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper2 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider6 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData6 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper2.For = modelExpressionProvider6.CreateModelExpression<ClientInputViewModel, string>(viewData6, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientName"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            </div>\r\n            <div class=\"form-group\">\r\n                ");
                IHtmlHelper<ClientInputViewModel> html5 = this.Html;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "model");
                this.Write(html5.DisplayNameFor<string>(Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientSecret"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                <div class=\"input-group\" id=\"show_hide_password\">\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874524708", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper5 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider7 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData7 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper5.For = modelExpressionProvider7.CreateModelExpression<ClientInputViewModel, string>(viewData7, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientSecret"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_9.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_9);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_10);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_6);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_11);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_12.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_12);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                    <button class=\"input-group-text eye rounded-right\" type=\"button\">\r\n                        <i id=\"show_hide_password_icon\" class=\"fa fa-eye-slash\" aria-hidden=\"true\" tabindex=\"-1\"></i>\r\n                    </button>\r\n                    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874527118", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper3 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider8 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData8 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper3.For = modelExpressionProvider8.CreateModelExpression<ClientInputViewModel, string>(viewData8, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientSecret"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                </div>\r\n            </div>\r\n            <div class=\"form-group\">\r\n                ");
                IHtmlHelper<ClientInputViewModel> html6 = this.Html;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "model");
                this.Write(html6.DisplayNameFor<string>(Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "Description"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("textarea", TagMode.StartTagAndEndTag, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874529171", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("\r\n            ");
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper = base.CreateTagHelper<TextAreaTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper);
                TextAreaTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper = this.__Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper;
                IModelExpressionProvider modelExpressionProvider9 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData9 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper.For = modelExpressionProvider9.CreateModelExpression<ClientInputViewModel, string>(viewData9, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "Description"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper.Name = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_13.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_13);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_14);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_6);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874531114", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper4 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider10 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData10 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper4.For = modelExpressionProvider10.CreateModelExpression<ClientInputViewModel, string>(viewData10, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "Description"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            </div>\r\n            <div class=\"form-group\">\r\n                ");
                IHtmlHelper<ClientInputViewModel> html7 = this.Html;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "model");
                this.Write(html7.DisplayNameFor<string>(Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientUri"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874533138", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper6 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider11 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData11 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper6.For = modelExpressionProvider11.CreateModelExpression<ClientInputViewModel, string>(viewData11, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientUri"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_15.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_15);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_6);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874534917", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper5 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider12 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData12 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper5.For = modelExpressionProvider12.CreateModelExpression<ClientInputViewModel, string>(viewData12, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "ClientUri"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            </div>\r\n            <div class=\"form-group\">\r\n                ");
                IHtmlHelper<ClientInputViewModel> html8 = this.Html;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "model");
                this.Write(html8.DisplayNameFor<string>(Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "Scopes"), new ParameterExpression[] { parameterExpression })));
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874536936", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper7 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider13 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData13 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper7.For = modelExpressionProvider13.CreateModelExpression<ClientInputViewModel, string>(viewData13, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "Scopes"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Areas_Admin_Views_Client_Edit.__tagHelperAttribute_16.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_16);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_17);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_6);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874538796", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper6 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider14 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData14 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper6.For = modelExpressionProvider14.CreateModelExpression<ClientInputViewModel, string>(viewData14, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "Scopes"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            </div>\r\n\t\t\t<div class=\"form-group\">\r\n                <label for=\"Cors\" class=\"control-label\">Allowed Cors origins</label>\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874540597", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
                InputTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper8 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;
                IModelExpressionProvider modelExpressionProvider15 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData15 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper8.For = modelExpressionProvider15.CreateModelExpression<ClientInputViewModel, string>(viewData15, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "Cors"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_6);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n                ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", TagMode.StartTagAndEndTag, "becc10c10a04b4d108a9834618717022470a1c0b398315172d5f96154afa874542170", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
                ValidationMessageTagHelper _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper7 = this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;
                IModelExpressionProvider modelExpressionProvider16 = this.ModelExpressionProvider;
                ViewDataDictionary<ClientInputViewModel> viewData16 = base.ViewData;
                parameterExpression = Expression.Parameter(typeof(ClientInputViewModel), "__model");
                _Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper7.For = modelExpressionProvider16.CreateModelExpression<ClientInputViewModel, string>(viewData16, Expression.Lambda<Func<ClientInputViewModel, string>>(Expression.Property(parameterExpression, "Cors"), new ParameterExpression[] { parameterExpression }));
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, HtmlAttributeValueStyle.DoubleQuotes);
                this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_Client_Edit.__tagHelperAttribute_0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n            </div>\r\n            <div class=\"form-group\">\r\n                <input type=\"submit\" value=\"Save\" class=\"btn btn-primary\" />\r\n            </div>\r\n");
            }
            MvcForm mvcForm = null;
            this.WriteLiteral("    </div>\r\n</div>\r\n");
        }

        // Token: 0x17000109 RID: 265
        // (get) Token: 0x060001FF RID: 511 RVA: 0x0000A3E7 File Offset: 0x000085E7
        // (set) Token: 0x06000200 RID: 512 RVA: 0x0000A3EF File Offset: 0x000085EF
        [RazorInject]
        public IModelExpressionProvider ModelExpressionProvider { get; private set; }

        // Token: 0x1700010A RID: 266
        // (get) Token: 0x06000201 RID: 513 RVA: 0x0000A3F8 File Offset: 0x000085F8
        // (set) Token: 0x06000202 RID: 514 RVA: 0x0000A400 File Offset: 0x00008600
        [RazorInject]
        public IUrlHelper Url { get; private set; }

        // Token: 0x1700010B RID: 267
        // (get) Token: 0x06000203 RID: 515 RVA: 0x0000A409 File Offset: 0x00008609
        // (set) Token: 0x06000204 RID: 516 RVA: 0x0000A411 File Offset: 0x00008611
        [RazorInject]
        public IViewComponentHelper Component { get; private set; }

        // Token: 0x1700010C RID: 268
        // (get) Token: 0x06000205 RID: 517 RVA: 0x0000A41A File Offset: 0x0000861A
        // (set) Token: 0x06000206 RID: 518 RVA: 0x0000A422 File Offset: 0x00008622
        [RazorInject]
        public IJsonHelper Json { get; private set; }

        // Token: 0x1700010D RID: 269
        // (get) Token: 0x06000207 RID: 519 RVA: 0x0000A42B File Offset: 0x0000862B
        // (set) Token: 0x06000208 RID: 520 RVA: 0x0000A433 File Offset: 0x00008633
        [RazorInject]
        public IHtmlHelper<ClientInputViewModel> Html { get; private set; }

        // Token: 0x040001B8 RID: 440
        private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("class", new HtmlString("text-danger"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001B9 RID: 441
        private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("type", "hidden", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001BA RID: 442
        private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("name", "Id", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001BB RID: 443
        private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("type", "checkbox", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001BC RID: 444
        private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("name", "ClientId", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001BD RID: 445
        private static readonly TagHelperAttribute __tagHelperAttribute_5 = new TagHelperAttribute("id", new HtmlString("ClientId"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001BE RID: 446
        private static readonly TagHelperAttribute __tagHelperAttribute_6 = new TagHelperAttribute("class", new HtmlString("form-control"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001BF RID: 447
        private static readonly TagHelperAttribute __tagHelperAttribute_7 = new TagHelperAttribute("name", "ClientName", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C0 RID: 448
        private static readonly TagHelperAttribute __tagHelperAttribute_8 = new TagHelperAttribute("id", new HtmlString("ClientName"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C1 RID: 449
        private static readonly TagHelperAttribute __tagHelperAttribute_9 = new TagHelperAttribute("name", "ClientSecret", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C2 RID: 450
        private static readonly TagHelperAttribute __tagHelperAttribute_10 = new TagHelperAttribute("id", new HtmlString("ClientSecret"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C3 RID: 451
        private static readonly TagHelperAttribute __tagHelperAttribute_11 = new TagHelperAttribute("autocomplete", new HtmlString("off"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C4 RID: 452
        private static readonly TagHelperAttribute __tagHelperAttribute_12 = new TagHelperAttribute("type", "password", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C5 RID: 453
        private static readonly TagHelperAttribute __tagHelperAttribute_13 = new TagHelperAttribute("name", "Description", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C6 RID: 454
        private static readonly TagHelperAttribute __tagHelperAttribute_14 = new TagHelperAttribute("id", new HtmlString("Description"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C7 RID: 455
        private static readonly TagHelperAttribute __tagHelperAttribute_15 = new TagHelperAttribute("name", "ClientUri", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C8 RID: 456
        private static readonly TagHelperAttribute __tagHelperAttribute_16 = new TagHelperAttribute("name", "Scopes", HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001C9 RID: 457
        private static readonly TagHelperAttribute __tagHelperAttribute_17 = new TagHelperAttribute("id", new HtmlString("Scopes"), HtmlAttributeValueStyle.DoubleQuotes);

        // Token: 0x040001CA RID: 458
        private TagHelperExecutionContext __tagHelperExecutionContext;

        // Token: 0x040001CB RID: 459
        private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

        // Token: 0x040001CC RID: 460
        private string __tagHelperStringValueBuffer;

        // Token: 0x040001CD RID: 461
        private TagHelperScopeManager __backed__tagHelperScopeManager;

        // Token: 0x040001CE RID: 462
        private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

        // Token: 0x040001CF RID: 463
        private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

        // Token: 0x040001D0 RID: 464
        private ValidationMessageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;

        // Token: 0x040001D1 RID: 465
        private TextAreaTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_TextAreaTagHelper;
    }
}