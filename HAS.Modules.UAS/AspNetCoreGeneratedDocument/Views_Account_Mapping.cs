using HAS.Server.SiteModule.Razor;
using Mega.Has.Modules.UAS.ViewModels;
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
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
	// Token: 0x02000048 RID: 72
	[RazorSourceChecksum("SHA256", "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da955", "/Views/Account/Mapping.cshtml")]
	[RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
	[RazorCompiledItemMetadata("Identifier", "/Views/Account/Mapping.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views_Account_Mapping : BaseRazorPage<MappingViewModel>
	{
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000CAF3 File Offset: 0x0000ACF3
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

		// Token: 0x06000333 RID: 819 RVA: 0x0000CB28 File Offset: 0x0000AD28
		public override async Task ExecuteAsync()
		{
			this.WriteLiteral("\r\n<div class=\"login\">\r\n    <div class=\"account-login border shadow rounded\">\r\n        <div class=\"text-center py-3 \">\r\n            ");
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95513638", async delegate
			{
			});
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = base.CreateTagHelper<ImageTagHelper>();
			this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = (string)Views_Account_Mapping.__tagHelperAttribute_0.Value;
			this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_0);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_1);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_2);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion = true;
			this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion, 0);
			await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
			if (!this.__tagHelperExecutionContext.Output.IsContentModified)
			{
				await this.__tagHelperExecutionContext.SetOutputContentAsync();
			}
			this.Write(this.__tagHelperExecutionContext.Output);
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
			this.WriteLiteral("\r\n        </div>\r\n\r\n        <div class=\"mx-auto py-1 module-name show-v6\" style=\"display:none;\">\r\n");
			if (!string.IsNullOrEmpty(base.Model.ModuleFriendlyName))
			{
				this.Write(base.Model.ModuleFriendlyName);
			}
			this.WriteLiteral("        </div>\r\n\r\n");
			if (!this.ViewContext.ModelState.IsValid)
			{
				this.WriteLiteral("            <div class=\"row alert alert-danger mx-2\">\r\n                <div class=\"col-1 show-v6\" style=\"display:none;\"><i class=\"fa fa-exclamation-circle\" aria-hidden=\"true\"></i></div>\r\n                ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("div", 0, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95516791", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = base.CreateTagHelper<ValidationSummaryTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary =ValidationSummary.All;
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, 0);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_3);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n            </div>\r\n");
			}
			this.WriteLiteral("\r\n");
			if (base.Model.ErrorMessage != null)
			{
				this.WriteLiteral("            <div class=\"alert alert-danger mx-2\">\r\n                <div class=\"alert-danger\">");
				this.Write(base.Model.ErrorMessage);
				this.WriteLiteral("</div>\r\n            </div>\r\n");
			}
			this.WriteLiteral("\r\n        <div class=\"alert alert-danger mx-2\" id=\"forbid\" style=\"display: none\">\r\n            <div class=\"alert-danger\">");
			this.Write(base.T["You are already connected on another device "]);
			this.WriteLiteral("</div>\r\n        </div>\r\n\r\n        <div class=\"alert alert-danger mx-2\" style=\"display:none;\" id=\"no-repository\">\r\n");
			this.WriteLiteral("            <div class=\"alert-danger\">");
			this.Write(base.T["Login is not possible.<br/>Please contact your HOPEX administrator to check logs."]);
			this.WriteLiteral("</div>\r\n        </div>\r\n\r\n        <div class=\"alert alert-danger mx-2\" style=\"display:none;\" id=\"no-groups\">\r\n            <div class=\"alert-danger\">");
			this.Write(base.T["User does not belong to any groups"]);
			this.WriteLiteral("</div>\r\n        </div>\r\n\r\n        <div class=\"text-center my-2\" id=\"loading\">\r\n            <div class=\"spinner-border spinner-border-sm text-success\" role=\"status\">\r\n                <span class=\"sr-only\">");
			this.Write(base.T["Loading"]);
			this.WriteLiteral("...</span>\r\n            </div>\r\n        </div>\r\n\r\n        ");
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", 0, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95521427", async delegate
			{
				this.WriteLiteral("\r\n\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95521726", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_4.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_4);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, string>(base.ViewData, (MappingViewModel __model) => __model.ReturnUrl);
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Views_Account_Mapping.__tagHelperAttribute_5.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_5);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95523688", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_4.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_4);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, string>(base.ViewData, (MappingViewModel __model) => __model.ClaimForRoles);
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Views_Account_Mapping.__tagHelperAttribute_6.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_6);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95525654", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_4.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_4);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, string>(base.ViewData, (MappingViewModel __model) => __model.Provider);
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Views_Account_Mapping.__tagHelperAttribute_7.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_7);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95527615", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, string>(base.ViewData, (MappingViewModel __model) => __model.UserName);
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_4.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_4);
				base.BeginWriteTagHelperAttribute();
				this.WriteLiteral(base.Model.UserName);
				this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = this.__tagHelperStringValueBuffer;
				this.__tagHelperExecutionContext.AddTagHelperAttribute("value", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value, 0);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95530047", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, string>(base.ViewData, (MappingViewModel __model) => __model.RepositoryId);
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_4.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_4);
				base.BeginWriteTagHelperAttribute();
				this.WriteLiteral(base.Model.RepositoryId);
				this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = this.__tagHelperStringValueBuffer;
				this.__tagHelperExecutionContext.AddTagHelperAttribute("value", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value, 0);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n            <input name=\"AssignableElementId\" id=\"AssignableElementId\" type=\"hidden\" />\r\n            <input name=\"Login\" id=\"Login\" type=\"hidden\" />\r\n            <input name=\"UserId\" id=\"UserId\" type=\"hidden\" />\r\n            <input name=\"GuiLanguageId\" id=\"GuiLanguageId\" type=\"hidden\" />\r\n            <input name=\"DataLanguageId\" id=\"DataLanguageId\" type=\"hidden\" />\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95532885", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, string>(base.ViewData, (MappingViewModel __model) => __model.ProfileId);
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Name = (string)Views_Account_Mapping.__tagHelperAttribute_8.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_8);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_9);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_4.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_4);
				base.BeginWriteTagHelperAttribute();
				this.WriteLiteral(base.Model.ProfileId);
				this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = this.__tagHelperStringValueBuffer;
				this.__tagHelperExecutionContext.AddTagHelperAttribute("value", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value, 0);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95535614", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, bool>(base.ViewData, (MappingViewModel __model) => __model.WasAcceptedPolicy);
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_4.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_4);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95537377", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, bool>(base.ViewData, (MappingViewModel __model) => __model.RequireValidation);
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_4.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_4);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n\r\n            <!-- Environment -->\r\n");
				if (base.Model.Environments == null)
				{
					this.WriteLiteral("                <div>");
					this.Write(base.T["No environments found"]);
					this.WriteLiteral("</div>\r\n");
				}
				else if (base.Model.Environments.Count<SelectListItem>() == 1 || base.Model.EnvironmentId != null)
				{
					this.WriteLiteral("                    ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95540113", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, string>(base.ViewData, (MappingViewModel __model) => __model.EnvironmentId);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_4.Value;
					this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_4);
					base.BeginWriteTagHelperAttribute();
					this.WriteLiteral(base.Model.EnvironmentId ?? base.Model.Environments.First<SelectListItem>().Value);
					this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value = this.__tagHelperStringValueBuffer;
					this.__tagHelperExecutionContext.AddTagHelperAttribute("value", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.Value, 0);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n");
				}
				else
				{
					this.WriteLiteral("                    <div class=\"form-group my-4 mx-5\" style=\"display: none\">\r\n                        ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("select", 0, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95542958", async delegate
					{
						this.WriteLiteral("\r\n                            ");
						this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("option", 0, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95543279", async delegate
						{
							this.Write(base.T["Select your environment"]);
							this.WriteLiteral("...");
						});
						this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper = base.CreateTagHelper<OptionTagHelper>();
						this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper);
						base.BeginWriteTagHelperAttribute();
						this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
						this.__tagHelperExecutionContext.AddHtmlAttribute("disabled", this.Html.Raw(this.__tagHelperStringValueBuffer),HtmlAttributeValueStyle.Minimized);
						this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper.Value = (string)Views_Account_Mapping.__tagHelperAttribute_10.Value;
						this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_10);
						await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
						if (!this.__tagHelperExecutionContext.Output.IsContentModified)
						{
							await this.__tagHelperExecutionContext.SetOutputContentAsync();
						}
						this.Write(this.__tagHelperExecutionContext.Output);
						this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
						this.WriteLiteral("\r\n                        ");
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper = base.CreateTagHelper<SelectTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, string>(base.ViewData, (MappingViewModel __model) => __model.EnvironmentId);
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For, 0);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items = base.Model.Environments;
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-items", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_11);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n                    </div>\r\n");
				}
				this.WriteLiteral("\r\n            <div class=\"form-group my-4 mx-5\" id=\"PersonGroups-group\" style=\"display: none\">\r\n                <label for=\"PersonGroups\">");
				this.Write(base.T["Person group"]);
				this.WriteLiteral("</label>\r\n                <select id=\"PersonGroups\" class=\"form-select\"></select>\r\n            </div>\r\n\r\n            <div class=\"form-group my-4 mx-5\" id=\"Repositories-group\" style=\"display: none\">\r\n                <label for=\"Repositories\">");
				this.Write(base.T["Repository"]);
				this.WriteLiteral("</label>\r\n                <select id=\"Repositories\" name=\"Repositories\" class=\"form-select\"></select>\r\n            </div>\r\n\r\n            <div class=\"alert alert-warning mx-2\" style=\"display:none;\" id=\"private-session-exists-current\">\r\n                ");
				this.Write(base.T["You have an existing private session"]);
				this.WriteLiteral(".<br />\r\n                ");
				this.Write(base.T["You can reconnect to this session or choose a public profile"]);
				this.WriteLiteral(".\r\n            </div>\r\n            <div class=\"alert alert-warning mx-2\" style=\"display:none;\" id=\"private-session-exists-other\">\r\n                ");
				this.Write(base.T["You have an existing private session on "]);
				this.WriteLiteral("'<span id=\"privateSessionRepositoryName\"></span>'.<br />\r\n                ");
				this.Write(base.T["You can reconnect to this session or choose a public profile"]);
				this.WriteLiteral(".\r\n            </div>\r\n\r\n            <div class=\"form-group my-4 mx-5\" id=\"Profiles-group\" style=\"display: none\">\r\n                <label for=\"Profiles\">");
				this.Write(base.T["Profile"]);
				this.WriteLiteral("</label>\r\n                <select id=\"Profiles\" name=\"Profiles\" class=\"form-select\"></select>\r\n            </div>\r\n\r\n            <div id=\"policyArea\" style=\"display: none\">\r\n                <div class=\"text-center\">\r\n                    ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95550613", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Mapping.__tagHelperAttribute_12.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_12);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<MappingViewModel, bool>(base.ViewData, (MappingViewModel __model) => __model.PolicyAccepted);
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n                    &nbsp;<a>");
				this.Write(base.T["I have read and accept the privacy policy"]);
				this.WriteLiteral("</a>\r\n                </div>\r\n            </div>\r\n            <hr class=\"hide-v6\"/>\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("button", 0, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95552783", async delegate
				{
					this.WriteLiteral("\r\n                ");
					this.Write(base.T["ENTER"]);
					this.WriteLiteral("\r\n            ");
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormActionTagHelper = base.CreateTagHelper<FormActionTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormActionTagHelper);
				base.BeginWriteTagHelperAttribute();
				this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
				this.__tagHelperExecutionContext.AddHtmlAttribute("disabled", this.Html.Raw(this.__tagHelperStringValueBuffer),HtmlAttributeValueStyle.Minimized);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_13);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormActionTagHelper.Action = (string)Views_Account_Mapping.__tagHelperAttribute_14.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_14);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_15);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_16);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_17);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_18);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("button", 0, "d700504b6bf55ffa28d7ca0152911490550e1859fdf3916f6363c6c61e3da95555106", async delegate
				{
					this.WriteLiteral("\r\n                ");
					this.Write(base.T["Back to login page"]);
					this.WriteLiteral("\r\n            ");
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormActionTagHelper = base.CreateTagHelper<FormActionTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormActionTagHelper);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_19);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormActionTagHelper.Action = (string)Views_Account_Mapping.__tagHelperAttribute_20.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_20);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_21);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_22);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_23);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n\r\n        ");
			});
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
			this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
			this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Action = (string)Views_Account_Mapping.__tagHelperAttribute_24.Value;
			this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Mapping.__tagHelperAttribute_24);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Mapping.__tagHelperAttribute_25);
			await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
			if (!this.__tagHelperExecutionContext.Output.IsContentModified)
			{
				await this.__tagHelperExecutionContext.SetOutputContentAsync();
			}
			this.Write(this.__tagHelperExecutionContext.Output);
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
			this.WriteLiteral("\r\n\r\n");
			this.WriteLiteral("        <div class=\"mt-5 mb-3 footer w-100 show-v6 text-dark\" style=\"display:none;\">\r\n            <label>\r\n                ");
			MappingViewModel model = base.Model;
			this.Write((model != null) ? model.MegaInfo : null);
			this.WriteLiteral(" <br>\r\n                <a class=\"text-white privacy-link\" href=\"#\" data-bs-toggle=\"modal\" data-bs-target=\"#privacyModal\">");
			this.Write(base.T["Privacy and Cookie Policy"]);
			this.WriteLiteral("</a>\r\n            </label>\r\n        </div>\r\n    </div>\r\n</div>\r\n\r\n");
            this.DefineSection("Scripts", (RenderAsyncDelegate)(async () =>
            {
                this.WriteLiteral("\r\n    <script>\r\n        var noRepository = ");
                this.Write(base.Model.NoRepository.ToString().ToLowerInvariant());
                this.WriteLiteral(";\r\n        var model = ");
                this.Write(this.Html.Raw(JsonSerializer.Serialize<MappingViewModel>(base.Model, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                })));
                this.WriteLiteral(";\r\n    </script>\r\n    <script src=\"/uas/js/mapping.js\"></script>\r\n");
            }));
        }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0000CB6B File Offset: 0x0000AD6B
		// (set) Token: 0x06000335 RID: 821 RVA: 0x0000CB73 File Offset: 0x0000AD73
		[RazorInject]
		public IModelExpressionProvider ModelExpressionProvider { get; private set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000336 RID: 822 RVA: 0x0000CB7C File Offset: 0x0000AD7C
		// (set) Token: 0x06000337 RID: 823 RVA: 0x0000CB84 File Offset: 0x0000AD84
		[RazorInject]
		public IUrlHelper Url { get; private set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000CB8D File Offset: 0x0000AD8D
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0000CB95 File Offset: 0x0000AD95
		[RazorInject]
		public IViewComponentHelper Component { get; private set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000CB9E File Offset: 0x0000AD9E
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0000CBA6 File Offset: 0x0000ADA6
		[RazorInject]
		public IJsonHelper Json { get; private set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000CBAF File Offset: 0x0000ADAF
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0000CBB7 File Offset: 0x0000ADB7
		[RazorInject]
		public IHtmlHelper<MappingViewModel> Html { get; private set; }

		// Token: 0x04000304 RID: 772
		private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("src", "/_customs/has.uas/images/logo-H.png", 0);

		// Token: 0x04000305 RID: 773
		private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("class", new HtmlString("titleimg"), 0);

		// Token: 0x04000306 RID: 774
		private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("alt", new HtmlString("HOPEX"), 0);

		// Token: 0x04000307 RID: 775
		private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("class", new HtmlString("col"), 0);

		// Token: 0x04000308 RID: 776
		private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("type", "hidden", 0);

		// Token: 0x04000309 RID: 777
		private static readonly TagHelperAttribute __tagHelperAttribute_5 = new TagHelperAttribute("name", "ReturnUrl", 0);

		// Token: 0x0400030A RID: 778
		private static readonly TagHelperAttribute __tagHelperAttribute_6 = new TagHelperAttribute("name", "ClaimForRoles", 0);

		// Token: 0x0400030B RID: 779
		private static readonly TagHelperAttribute __tagHelperAttribute_7 = new TagHelperAttribute("name", "Provider", 0);

		// Token: 0x0400030C RID: 780
		private static readonly TagHelperAttribute __tagHelperAttribute_8 = new TagHelperAttribute("name", "ProfileId", 0);

		// Token: 0x0400030D RID: 781
		private static readonly TagHelperAttribute __tagHelperAttribute_9 = new TagHelperAttribute("id", new HtmlString("ProfileId"), 0);

		// Token: 0x0400030E RID: 782
		private static readonly TagHelperAttribute __tagHelperAttribute_10 = new TagHelperAttribute("value", "", 0);

		// Token: 0x0400030F RID: 783
		private static readonly TagHelperAttribute __tagHelperAttribute_11 = new TagHelperAttribute("class", new HtmlString("form-select bg-light"), 0);

		// Token: 0x04000310 RID: 784
		private static readonly TagHelperAttribute __tagHelperAttribute_12 = new TagHelperAttribute("type", "checkbox", 0);

		// Token: 0x04000311 RID: 785
		private static readonly TagHelperAttribute __tagHelperAttribute_13 = new TagHelperAttribute("id", new HtmlString("btnSubmit"), 0);

		// Token: 0x04000312 RID: 786
		private static readonly TagHelperAttribute __tagHelperAttribute_14 = new TagHelperAttribute("asp-action", "MappingSubmit", 0);

		// Token: 0x04000313 RID: 787
		private static readonly TagHelperAttribute __tagHelperAttribute_15 = new TagHelperAttribute("class", new HtmlString("btn btn-hopex btn-success"), 0);

		// Token: 0x04000314 RID: 788
		private static readonly TagHelperAttribute __tagHelperAttribute_16 = new TagHelperAttribute("name", new HtmlString("btnSubmit"), 0);

		// Token: 0x04000315 RID: 789
		private static readonly TagHelperAttribute __tagHelperAttribute_17 = new TagHelperAttribute("value", new HtmlString("login"), 0);

		// Token: 0x04000316 RID: 790
		private static readonly TagHelperAttribute __tagHelperAttribute_18 = new TagHelperAttribute("type", new HtmlString("submit"), 0);

		// Token: 0x04000317 RID: 791
		private static readonly TagHelperAttribute __tagHelperAttribute_19 = new TagHelperAttribute("id", new HtmlString("back"), 0);

		// Token: 0x04000318 RID: 792
		private static readonly TagHelperAttribute __tagHelperAttribute_20 = new TagHelperAttribute("asp-action", "MappingCancel", 0);

		// Token: 0x04000319 RID: 793
		private static readonly TagHelperAttribute __tagHelperAttribute_21 = new TagHelperAttribute("class", new HtmlString("btn btn-lg btn-light btn-block btn-signin my-2"), 0);

		// Token: 0x0400031A RID: 794
		private static readonly TagHelperAttribute __tagHelperAttribute_22 = new TagHelperAttribute("name", new HtmlString("back"), 0);

		// Token: 0x0400031B RID: 795
		private static readonly TagHelperAttribute __tagHelperAttribute_23 = new TagHelperAttribute("value", new HtmlString("back"), 0);

		// Token: 0x0400031C RID: 796
		private static readonly TagHelperAttribute __tagHelperAttribute_24 = new TagHelperAttribute("asp-action", "Mapping", 0);

		// Token: 0x0400031D RID: 797
		private static readonly TagHelperAttribute __tagHelperAttribute_25 = new TagHelperAttribute("id", new HtmlString("loginForm"), 0);

		// Token: 0x0400031E RID: 798
		private TagHelperExecutionContext __tagHelperExecutionContext;

		// Token: 0x0400031F RID: 799
		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		// Token: 0x04000320 RID: 800
		private string __tagHelperStringValueBuffer;

		// Token: 0x04000321 RID: 801
		private TagHelperScopeManager __backed__tagHelperScopeManager;

		// Token: 0x04000322 RID: 802
		private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;

		// Token: 0x04000323 RID: 803
		private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

		// Token: 0x04000324 RID: 804
		private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

		// Token: 0x04000325 RID: 805
		private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

		// Token: 0x04000326 RID: 806
		private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

		// Token: 0x04000327 RID: 807
		private SelectTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper;

		// Token: 0x04000328 RID: 808
		private OptionTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper;

		// Token: 0x04000329 RID: 809
		private FormActionTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormActionTagHelper;
	}
}
