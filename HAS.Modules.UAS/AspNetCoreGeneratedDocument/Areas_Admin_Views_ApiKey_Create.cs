using HAS.Server.SiteModule.Razor;
using HAS.Server.TagHelpers;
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
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
	// Token: 0x02000032 RID: 50
	[RazorSourceChecksum("SHA256", "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab9960", "/Areas/Admin/Views/ApiKey/Create.cshtml")]
	[RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
	[RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/ApiKey/Create.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Areas_Admin_Views_ApiKey_Create : BaseRazorPage<ApiKeyViewModel>
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00009A0F File Offset: 0x00007C0F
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

		// Token: 0x060001CA RID: 458 RVA: 0x00009A44 File Offset: 0x00007C44
		public override async Task ExecuteAsync()
		{
			this.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-12 col-sm-12 col-xs-12\">\r\n        <div class=\"x_panel\">\r\n            <div class=\"x_title\">\r\n                <h2>Api key <small>Create a new api key</small></h2>\r\n            </div>\r\n            <div class=\"x_content\">\r\n");
			if (base.Model.Password != null)
			{
				this.WriteLiteral("                    <div class=\"border m-5 p-2 rounded col-4 bg-white\">\r\n                        <h5 class=\"alert-success p-1 text-center\">Api key created</h5>\r\n                        <div class=\"form-group\">\r\n                            <div>\r\n                                Copy and save the api key to use with <b>x-api-key</b>. This api key will not\r\n                                be visible anymore.\r\n                            </div>\r\n                            <div class=\"form-group mt-2 p-2\">\r\n                                <small>Copy the api key by clicking on the following icon.</small>\r\n                                <div class=\"input-group\">\r\n                                    <input type=\"text\" class=\"form-control\" readonly");
				this.BeginWriteAttribute("value", " value=\"", 1148, "\"", 1171, 1);
				base.WriteAttributeValue("", 1156, base.Model.Password, 1156, 15, false);
				this.EndWriteAttribute();
				this.WriteLiteral(">\r\n                                    <button class=\"btn btn-outline-secondary\" type=\"button\" onclick=\"copyToClipboard()\">\r\n                                        <i class=\"fa fa-clipboard\" aria-hidden=\"true\"></i>\r\n                                    </button>\r\n                                </div>\r\n                            </div>\r\n                        </div>\r\n\r\n                        <div class=\"form-group\">\r\n                            <div class=\"text-center\">\r\n                                <a class=\"btn btn-danger btn-ok\" href=\"/uas/admin/apikey\">Close</a>\r\n                            </div>\r\n                        </div>\r\n                    </div>\r\n");
			}
			else
			{
				this.WriteLiteral("                    ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996017574", async delegate
				{
					this.WriteLiteral("\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996017881", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.AssignableElementId);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996019668", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.Login);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996021441", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.UserId);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996023215", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.RepositoryId);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996024995", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.GuiLanguageId);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996026776", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.DataLanguageId);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996028558", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.ProfileId);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996030335", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.Password);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("div", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996032115", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = base.CreateTagHelper<ValidationSummaryTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = global::Microsoft.AspNetCore.Mvc.Rendering.ValidationSummary.ModelOnly; ;
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_1);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                        <div class=\"form-group\">\r\n                            <label for=\"TokenName\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Name<span class=\"required\"> *</span></label>\r\n                            <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996034140", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.TokenName);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_2);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996035796", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.TokenName);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_1);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_3);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_4);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                            </div>\r\n                        </div>\r\n                        <div class=\"form-group\">\r\n                            ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("label", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996037824", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper = base.CreateTagHelper<LabelTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.ExpirationDate);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper.For, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_5);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                            <div class=\"col-md-2 col-sm-2 col-xs-4\">\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996039565", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.ExpirationDate);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_6.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_6);
					base.BeginWriteTagHelperAttribute();
					this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
					this.__tagHelperExecutionContext.AddHtmlAttribute("checked", this.Html.Raw(this.__tagHelperStringValueBuffer), global::Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeValueStyle.Minimized);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_2);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_7);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996041851", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.ExpirationDate);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_1);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                            </div>\r\n                        </div>\r\n                        <div class=\"form-group\">\r\n                            <label for=\"Description\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Description</label>\r\n                            <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996043908", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.Description);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					base.BeginWriteTagHelperAttribute();
					this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
					this.__tagHelperExecutionContext.AddHtmlAttribute("checked", this.Html.Raw(this.__tagHelperStringValueBuffer), global::Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeValueStyle.Minimized);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_2);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996045888", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.Description);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_1);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                            </div>\r\n                        </div>\r\n\r\n                        <!--Roles -->\r\n                    <div class=\"form-group mt-3\">\r\n                            <label>Roles</label>\r\n                            Model.Roles\r\n                            <div class=\"form-check ms-3\">\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.StartTagOnly, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996047935", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.Roles.IsAdministrator);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_8.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_8);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_9);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_10.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_10);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_11);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_12);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_13);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                <label for=\"isAdministratorYes\" class=\"form-check-label\">Administrator</label>\r\n                            </div>\r\n                            <div class=\"form-check ms-3\">\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.StartTagOnly, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996050513", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.Roles.IsAdministrator);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_8.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_8);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_9);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_14.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_14);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_15);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_12);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_16);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                <label for=\"isAdministratorNo\" class=\"form-check-label\">Custom</label>\r\n                            </div>\r\n                            <div class=\"panel-group ms-5 mt-2\" id=\"accordion\">\r\n                                <div class=\"panel panel-default\">\r\n                                    <div id=\"collapseRoles\"");
					this.BeginWriteAttribute("class", " class=\"", 5644, "\"", 5735, 3);
					base.WriteAttributeValue("", 5652, "panel-collapse", 5652, 14, true);
					base.WriteAttributeValue(" ", 5666, "collapse", 5667, 9, true);
					base.WriteAttributeValue(" ", 5675, (base.Model.Roles.IsAdministrator == "N") ? "show" : string.Empty, 5676, 59, false);
					this.EndWriteAttribute();
					this.WriteLiteral(">\r\n                                        <div class=\"form-group mt-1 col-6\">\r\n");
					int ix = -1;
					foreach (IGrouping<string, RoleViewModel> grouping in from r in base.Model.Roles.Items
						group r by r.ModuleId)
					{
						this.WriteLiteral("                                                    <fieldset class=\"border mb-2 p-2\">\r\n                                                        <legend class=\"w-auto px-2 text-secondary h6\">");
						this.Write(grouping.Key);
						this.WriteLiteral("</legend>\r\n                                                        <div class=\"row\">\r\n");
						foreach (RoleViewModel roleViewModel in grouping)
						{
							ix++;
							this.WriteLiteral("                                                                <div class=\"col-4\">\r\n                                                                    ");
							this.Write(roleViewModel.Title);
							this.WriteLiteral("\r\n                                                                    <label class=\"switch mt-1 me-1\">\r\n                                                                        ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.StartTagOnly, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996056009", async delegate
							{
							});
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
							this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_17.Value;
							this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_17);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, bool>(base.ViewData, (ApiKeyViewModel __model) => this.Model.Roles.Items[ix].IsSelected);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
							this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_18);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_19.Value;
							this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_19);
							await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
							if (!this.__tagHelperExecutionContext.Output.IsContentModified)
							{
								await this.__tagHelperExecutionContext.SetOutputContentAsync();
							}
							this.Write(this.__tagHelperExecutionContext.Output);
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
							this.WriteLiteral("\r\n                                                                        ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.StartTagOnly, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996058152", async delegate
							{
							});
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
							this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
							this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => this.Model.Roles.Items[ix].Name);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
							await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
							if (!this.__tagHelperExecutionContext.Output.IsContentModified)
							{
								await this.__tagHelperExecutionContext.SetOutputContentAsync();
							}
							this.Write(this.__tagHelperExecutionContext.Output);
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
							this.WriteLiteral("\r\n                                                                        ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.StartTagOnly, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996059989", async delegate
							{
							});
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
							this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0.Value;
							this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_0);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => this.Model.Roles.Items[ix].ModuleId);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
							await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
							if (!this.__tagHelperExecutionContext.Output.IsContentModified)
							{
								await this.__tagHelperExecutionContext.SetOutputContentAsync();
							}
							this.Write(this.__tagHelperExecutionContext.Output);
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
							this.WriteLiteral("\r\n                                                                        <span class=\"slider round\"></span>\r\n                                                                    </label>\r\n                                                                </div>\r\n");
						}
						IEnumerator<RoleViewModel> enumerator2 = null;
						this.WriteLiteral("                                                        </div>\r\n                                                    </fieldset>\r\n");
					}
					IEnumerator<IGrouping<string, RoleViewModel>> enumerator = null;
					this.WriteLiteral("                                        </div>\r\n                                    </div>\r\n                                </div>\r\n                            </div>\r\n                        </div>\r\n                        <!--End roles -->\r\n                        <!--Open Session -->\r\n                        <div class=\"form-group mt-3\">\r\n                            <label>Hopex session</label>\r\n                            <div class=\"form-check ms-3\">\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.StartTagOnly, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996063250", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.CanOpenSession);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_8.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_8);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_9);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_14.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_14);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_20);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_12);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_21);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                <label for=\"canOpenSessionYes\" class=\"form-check-label\">No session</label>\r\n                            </div>\r\n                            <div class=\"form-check ms-3\">\r\n                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.StartTagOnly, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996065818", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.CanOpenSession);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_8.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_8);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_9);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_10.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_10);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_22);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_12);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_23);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                <label for=\"canOpenSessionNo\" class=\"form-check-label\">Open session</label>\r\n                            </div>\r\n                            <div class=\"panel-group ms-5 mt-2\" id=\"accordion\">\r\n                                <div class=\"panel panel-default\">\r\n                                    <div id=\"collapseSession\"");
					this.BeginWriteAttribute("class", " class=\"", 9391, "\"", 9475, 3);
					base.WriteAttributeValue("", 9399, "panel-collapse", 9399, 14, true);
					base.WriteAttributeValue(" ", 9413, "collapse", 9414, 9, true);
					base.WriteAttributeValue(" ", 9422, (base.Model.CanOpenSession == "Y") ? "show" : string.Empty, 9423, 52, false);
					this.EndWriteAttribute();
					this.WriteLiteral(">\r\n                                        <div class=\"form-group\">\r\n                                            <label for=\"UserName\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">HOPEX login<span class=\"required\"> *</span></label>\r\n                                            <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", global::Microsoft.AspNetCore.Razor.TagHelpers.TagMode.SelfClosing, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996069504", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.UserName);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					base.BeginWriteTagHelperAttribute();
					this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
					this.__tagHelperExecutionContext.AddHtmlAttribute("checked", this.Html.Raw(this.__tagHelperStringValueBuffer), global::Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeValueStyle.Minimized);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_2);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_24);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("span", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996071586", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper = base.CreateTagHelper<ValidationMessageTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.UserName);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper.For, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_1);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                            </div>\r\n                                        </div>\r\n                                        <div class=\"form-group\">\r\n                                            <label for=\"EnvironmentId\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">EnvironmentId<span class=\"required\"> *</span></label>\r\n                                            <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                                                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("select", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996073772", async delegate
					{
						this.WriteLiteral("\r\n                                                    ");
						this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("option", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996074117", async delegate
						{
							this.WriteLiteral("Select an environment...");
						});
						this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper = base.CreateTagHelper<OptionTagHelper>();
						this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper);
						this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper.Value = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_25.Value;
						this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_25);
						await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
						if (!this.__tagHelperExecutionContext.Output.IsContentModified)
						{
							await this.__tagHelperExecutionContext.SetOutputContentAsync();
						}
						this.Write(this.__tagHelperExecutionContext.Output);
						this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
						this.WriteLiteral("\r\n                                                ");
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper = base.CreateTagHelper<SelectTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<ApiKeyViewModel, string>(base.ViewData, (ApiKeyViewModel __model) => __model.EnvironmentId);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items = base.Model.Environments;
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-items", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_26);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                                            </div>\r\n                                        </div>\r\n                                        <div class=\"form-group\" id=\"PersonGroups-group\">\r\n                                            <label for=\"PersonGroups\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Person<span class=\"required\"> *</span></label>\r\n                                            <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                                                <select id=\"PersonGroups\" class=\"select2_single form-select\">\r\n                                                </select>\r\n                                            </div>\r\n                                        </div>\r\n                                        <div class=\"form-group\" id=\"Repositories-group\">\r\n                                            <label for=\"Repositories\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Repositories<span class=\"required\"> *</span></label>\r\n                                           ");
					this.WriteLiteral(" <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                                                <select id=\"Repositories\" name=\"Repositories\" class=\"select2_single form-select\">\r\n                                                </select>\r\n                                            </div>\r\n                                        </div>\r\n                                        <div class=\"form-group\" id=\"Profiles-group\">\r\n                                            <label for=\"Profiles\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Profiles<span class=\"required\"> *</span></label>\r\n                                            <div class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                                                <select id=\"Profiles\" name=\"Profiles\" class=\"select2_single form-select\">\r\n                                                </select>\r\n                                            </div>\r\n                                        </div>\r\n                                        <div class=\"form-group\">\r\n   ");
					this.WriteLiteral("                                         <label for=\"SessionMode\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Session Mode</label>\r\n                                            <p class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                                                <label class=\"control-label\">Multi</label>\r\n                                                <input type=\"radio\" name=\"SessionMode\" id=\"SessionMode\" value=\"MS\" class=\"flat\" checked />\r\n                                                <label class=\"control-label\">Single</label>\r\n                                                <input type=\"radio\" name=\"SessionMode\" id=\"SessionMode\" value=\"SS\" class=\"flat\" />\r\n                                            </p>\r\n                                        </div>\r\n                                        <div class=\"form-group\">\r\n                                            <label for=\"ConnectionMode\" class=\"control-label col-md-3 col-sm-3 col-xs-12\">Connection Mode</label>\r\n                                 ");
					this.WriteLiteral("           <p class=\"col-md-6 col-sm-6 col-xs-12\">\r\n                                                <label class=\"control-label\">Read/Write</label>\r\n                                                <input type=\"radio\" name=\"ConnectionMode\" id=\"ConnectionMode\" value=\"RW\" class=\"flat\" checked />\r\n                                                <label class=\"control-label\">Read only</label>\r\n                                                <input type=\"radio\" name=\"ConnectionMode\" id=\"ConnectionMode\" value=\"RO\" class=\"flat\" />\r\n                                            </p>\r\n                                        </div>\r\n                                    </div>\r\n                                </div>\r\n                            </div>\r\n                        </div>\r\n                        <div class=\"ln_solid\"></div>\r\n                        <div class=\"form-group\">\r\n                            <div class=\"col-md-6 col-sm-6 col-xs-12 col-md-offset-3\">\r\n                                <button class=\"btn btn");
					this.WriteLiteral("-primary pull-right\" type=\"submit\" id=\"btnSubmit\" disabled>\r\n                                    <span id=\"loading\" class=\"spinner-border spinner-border-sm\" role=\"status\" aria-hidden=\"true\"></span>\r\n                                    Submit\r\n                                </button>\r\n                            </div>\r\n                        </div>\r\n                    ");
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
				base.BeginWriteTagHelperAttribute();
				this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
				this.__tagHelperExecutionContext.AddHtmlAttribute("data-parsley-validate", this.Html.Raw(this.__tagHelperStringValueBuffer), global::Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeValueStyle.Minimized);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_27);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Method = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_28.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_28);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n");
			}
			this.WriteLiteral("            </div>\r\n        </div>\r\n    </div>\r\n</div>\r\n");
            this.DefineSection("styleSheets", (RenderAsyncDelegate)(async () =>
            {
                this.WriteLiteral("\r\n<link rel=\"stylesheet\" type=\"text/css\" href=\"/uas/lib/jqueryui/themes/base/jquery-ui.min.css\" />\r\n<style>\r\n    .icon {\r\n        width: 16px;\r\n        height: 16px;\r\n        padding: 0;\r\n        margin: 0;\r\n        vertical-align: middle;\r\n    }\r\n</style>\r\n");
            }));
            this.DefineSection("styleSheets", (RenderAsyncDelegate)(async () =>
            {
                this.WriteLiteral("\r\n<link rel=\"stylesheet\" type=\"text/css\" href=\"/uas/lib/jqueryui/themes/base/jquery-ui.min.css\" />\r\n<style>\r\n    .icon {\r\n        width: 16px;\r\n        height: 16px;\r\n        padding: 0;\r\n        margin: 0;\r\n        vertical-align: middle;\r\n    }\r\n</style>\r\n");
            }));

            this.DefineSection("Scripts", (RenderAsyncDelegate)(async () =>
            {
                this.WriteLiteral("\r\n");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("script", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996084494", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("\r\n    var editMode = false;\r\n");
                }));
                this.__HAS_Server_TagHelpers_NonceTagHelper = base.CreateTagHelper<NonceTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__HAS_Server_TagHelpers_NonceTagHelper);
                this.__HAS_Server_TagHelpers_NonceTagHelper.AddNonce = true;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-add-nonce", this.__HAS_Server_TagHelpers_NonceTagHelper.AddNonce, 0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n<script src=\"/uas/lib/jqueryui/jquery-ui.min.js\"></script>\r\n");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("script", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996086040", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper = base.CreateTagHelper<ScriptTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.Src = (string)Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_29.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Areas_Admin_Views_ApiKey_Create.__tagHelperAttribute_29);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion = new bool?(true);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion, 0);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("script", 0, "f8babcf20db07b2c2260732237840ddcb48745929b89ca817a51aec4a7ab996087749", (Func<Task>)(async () =>
                {
                    this.WriteLiteral("\r\n    function copyToClipboard() {\r\n        var str = \"");
                    this.Write(base.Model.Password);
                    this.WriteLiteral("\";\r\n        const el = document.createElement('textarea');  // Create a <textarea> element\r\n        el.value = str;                                 // Set its value to the string that you want copied\r\n        el.setAttribute('readonly', '');                // Make it readonly to be tamper-proof\r\n        el.style.position = 'absolute';\r\n        el.style.left = '-9999px';                      // Move outside the screen to make it invisible\r\n        document.body.appendChild(el);                  // Append the <textarea> element to the HTML document\r\n        const selected =\r\n            document.getSelection().rangeCount > 0        // Check if there is any content selected previously\r\n                ? document.getSelection().getRangeAt(0)     // Store selection if found\r\n                : false;                                    // Mark as false to know no selection existed before\r\n        el.select();                                    // Select the <textarea> content\r\n        document.execCommand('copy');  ");
                    this.WriteLiteral("                 // Copy - only works as a result of a user action (e.g. click events)\r\n        document.body.removeChild(el);                  // Remove the <textarea> element\r\n        if (selected) {                                 // If a selection existed before copying\r\n            document.getSelection().removeAllRanges();    // Unselect everything on the HTML document\r\n            document.getSelection().addRange(selected);   // Restore the original selection\r\n        }\r\n    }\r\n");
                }));
                this.__HAS_Server_TagHelpers_NonceTagHelper = base.CreateTagHelper<NonceTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__HAS_Server_TagHelpers_NonceTagHelper);
                this.__HAS_Server_TagHelpers_NonceTagHelper.AddNonce = true;
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-add-nonce", this.__HAS_Server_TagHelpers_NonceTagHelper.AddNonce, 0);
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

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00009A87 File Offset: 0x00007C87
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00009A8F File Offset: 0x00007C8F
		[RazorInject]
		public IModelExpressionProvider ModelExpressionProvider { get; private set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00009A98 File Offset: 0x00007C98
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00009AA0 File Offset: 0x00007CA0
		[RazorInject]
		public IUrlHelper Url { get; private set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00009AA9 File Offset: 0x00007CA9
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00009AB1 File Offset: 0x00007CB1
		[RazorInject]
		public IViewComponentHelper Component { get; private set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00009ABA File Offset: 0x00007CBA
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00009AC2 File Offset: 0x00007CC2
		[RazorInject]
		public IJsonHelper Json { get; private set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00009ACB File Offset: 0x00007CCB
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00009AD3 File Offset: 0x00007CD3
		[RazorInject]
		public IHtmlHelper<ApiKeyViewModel> Html { get; private set; }

		// Token: 0x04000161 RID: 353
		private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("type", "hidden", 0);

		// Token: 0x04000162 RID: 354
		private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("class", new HtmlString("text-danger"), 0);

		// Token: 0x04000163 RID: 355
		private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("class", new HtmlString("form-control  col-md-7 col-xs-12"), 0);

		// Token: 0x04000164 RID: 356
		private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("id", new HtmlString("tokenName_warning"), 0);

		// Token: 0x04000165 RID: 357
		private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("name", new HtmlString("tokenName_warning"), 0);

		// Token: 0x04000166 RID: 358
		private static readonly TagHelperAttribute __tagHelperAttribute_5 = new TagHelperAttribute("class", new HtmlString("control-label col-md-3 col-sm-3 col-xs-12"), 0);

		// Token: 0x04000167 RID: 359
		private static readonly TagHelperAttribute __tagHelperAttribute_6 = new TagHelperAttribute("type", "datetime", 0);

		// Token: 0x04000168 RID: 360
		private static readonly TagHelperAttribute __tagHelperAttribute_7 = new TagHelperAttribute("autocomplete", new HtmlString("off"), 0);

		// Token: 0x04000169 RID: 361
		private static readonly TagHelperAttribute __tagHelperAttribute_8 = new TagHelperAttribute("type", "radio", 0);

		// Token: 0x0400016A RID: 362
		private static readonly TagHelperAttribute __tagHelperAttribute_9 = new TagHelperAttribute("class", new HtmlString("form-check-input"), 0);

		// Token: 0x0400016B RID: 363
		private static readonly TagHelperAttribute __tagHelperAttribute_10 = new TagHelperAttribute("value", "Y", 0);

		// Token: 0x0400016C RID: 364
		private static readonly TagHelperAttribute __tagHelperAttribute_11 = new TagHelperAttribute("id", new HtmlString("isAdministratorYes"), 0);

		// Token: 0x0400016D RID: 365
		private static readonly TagHelperAttribute __tagHelperAttribute_12 = new TagHelperAttribute("data-bs-toggle", new HtmlString("collapse"), 0);

		// Token: 0x0400016E RID: 366
		private static readonly TagHelperAttribute __tagHelperAttribute_13 = new TagHelperAttribute("data-bs-target", new HtmlString("#collapseRoles.show"), 0);

		// Token: 0x0400016F RID: 367
		private static readonly TagHelperAttribute __tagHelperAttribute_14 = new TagHelperAttribute("value", "N", 0);

		// Token: 0x04000170 RID: 368
		private static readonly TagHelperAttribute __tagHelperAttribute_15 = new TagHelperAttribute("id", new HtmlString("isAdministratorNo"), 0);

		// Token: 0x04000171 RID: 369
		private static readonly TagHelperAttribute __tagHelperAttribute_16 = new TagHelperAttribute("data-bs-target", new HtmlString("#collapseRoles:not(.show)"), 0);

		// Token: 0x04000172 RID: 370
		private static readonly TagHelperAttribute __tagHelperAttribute_17 = new TagHelperAttribute("type", "checkbox", 0);

		// Token: 0x04000173 RID: 371
		private static readonly TagHelperAttribute __tagHelperAttribute_18 = new TagHelperAttribute("class", new HtmlString("default"), 0);

		// Token: 0x04000174 RID: 372
		private static readonly TagHelperAttribute __tagHelperAttribute_19 = new TagHelperAttribute("value", "true", 0);

		// Token: 0x04000175 RID: 373
		private static readonly TagHelperAttribute __tagHelperAttribute_20 = new TagHelperAttribute("id", new HtmlString("canOpenSessionYes"), 0);

		// Token: 0x04000176 RID: 374
		private static readonly TagHelperAttribute __tagHelperAttribute_21 = new TagHelperAttribute("data-bs-target", new HtmlString("#collapseSession.show"), 0);

		// Token: 0x04000177 RID: 375
		private static readonly TagHelperAttribute __tagHelperAttribute_22 = new TagHelperAttribute("id", new HtmlString("canOpenSessionNo"), 0);

		// Token: 0x04000178 RID: 376
		private static readonly TagHelperAttribute __tagHelperAttribute_23 = new TagHelperAttribute("data-bs-target", new HtmlString("#collapseSession:not(.show)"), 0);

		// Token: 0x04000179 RID: 377
		private static readonly TagHelperAttribute __tagHelperAttribute_24 = new TagHelperAttribute("autocomplete", new HtmlString("on"), 0);

		// Token: 0x0400017A RID: 378
		private static readonly TagHelperAttribute __tagHelperAttribute_25 = new TagHelperAttribute("value", "", 0);

		// Token: 0x0400017B RID: 379
		private static readonly TagHelperAttribute __tagHelperAttribute_26 = new TagHelperAttribute("class", new HtmlString("select2_single form-select"), 0);

		// Token: 0x0400017C RID: 380
		private static readonly TagHelperAttribute __tagHelperAttribute_27 = new TagHelperAttribute("class", new HtmlString("form-horizontal form-label-left"), 0);

		// Token: 0x0400017D RID: 381
		private static readonly TagHelperAttribute __tagHelperAttribute_28 = new TagHelperAttribute("method", "post", 0);

		// Token: 0x0400017E RID: 382
		private static readonly TagHelperAttribute __tagHelperAttribute_29 = new TagHelperAttribute("src", "/uas/js/apiKey.js", 0);

		// Token: 0x0400017F RID: 383
		private TagHelperExecutionContext __tagHelperExecutionContext;

		// Token: 0x04000180 RID: 384
		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		// Token: 0x04000181 RID: 385
		private string __tagHelperStringValueBuffer;

		// Token: 0x04000182 RID: 386
		private TagHelperScopeManager __backed__tagHelperScopeManager;

		// Token: 0x04000183 RID: 387
		private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

		// Token: 0x04000184 RID: 388
		private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

		// Token: 0x04000185 RID: 389
		private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

		// Token: 0x04000186 RID: 390
		private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

		// Token: 0x04000187 RID: 391
		private ValidationMessageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationMessageTagHelper;

		// Token: 0x04000188 RID: 392
		private LabelTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_LabelTagHelper;

		// Token: 0x04000189 RID: 393
		private SelectTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper;

		// Token: 0x0400018A RID: 394
		private OptionTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper;

		// Token: 0x0400018B RID: 395
		private NonceTagHelper __HAS_Server_TagHelpers_NonceTagHelper;

		// Token: 0x0400018C RID: 396
		private ScriptTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper;
	}
}
