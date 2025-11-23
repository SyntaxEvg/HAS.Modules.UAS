using HAS.Server.SiteModule.Razor;
using Mega.Has.Modules.UAS.Models;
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
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
	// Token: 0x02000046 RID: 70
	[RazorSourceChecksum("SHA256", "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c", "/Views/Account/Login.cshtml")]
	[RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
	[RazorCompiledItemMetadata("Identifier", "/Views/Account/Login.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views_Account_Login : BaseRazorPage<LoginViewModel>
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000C603 File Offset: 0x0000A803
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

		// Token: 0x06000312 RID: 786 RVA: 0x0000C638 File Offset: 0x0000A838
		public override async Task ExecuteAsync()
		{
			this.WriteLiteral("\r\n");
			if (base.Model.IsLoginDisabled)
			{
				this.WriteLiteral("    <div class=\"p-0 py-3 account-login border shadow rounded d-flex align-items-start flex-column justify-content-center\">\r\n        <div class=\"py-3 mx-auto\">\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c10026", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = base.CreateTagHelper<ImageTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = (string)Views_Account_Login.__tagHelperAttribute_0.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Login.__tagHelperAttribute_0);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_1);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_2);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion = true;
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion, 0);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n        </div>\r\n        <div class=\"mx-auto py-1 module-name\">\r\n");
				if (!base.Model.HideFriendlyName)
				{
					this.Write(base.Model.ModuleFriendlyName);
				}
				this.WriteLiteral("        </div>\r\n\r\n");
				if (base.Model.Message != null)
				{
					this.WriteLiteral("            <div class=\"row alert alert-danger mx-auto error-login-page\">\r\n                <div class=\"col-1 show-v6\" style=\"display:none;\"><i class=\"fa fa-exclamation-circle\" aria-hidden=\"true\"></i></div>\r\n                <div class=\"col\">");
					this.Write(base.Model.Message);
					this.WriteLiteral("</div>\r\n            </div>\r\n");
				}
				this.WriteLiteral("    </div>\r\n");
			}
			else
			{
				this.WriteLiteral("    <div class=\"p-0 py-3 account-login border shadow rounded d-flex align-items-start flex-column justify-content-center\">\r\n        <div class=\"py-3 mx-auto\">\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c14038", async delegate
				{
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = base.CreateTagHelper<ImageTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = (string)Views_Account_Login.__tagHelperAttribute_0.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Login.__tagHelperAttribute_0);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_1);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_2);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion = true;
				this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion, 0);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n        </div>\r\n        <div class=\"mx-auto py-1 module-name\">\r\n");
				if (!base.Model.HideFriendlyName)
				{
					this.Write(base.Model.ModuleFriendlyName);
				}
				this.WriteLiteral("        </div>\r\n\r\n");
				if (base.Model.Message != null)
				{
					this.WriteLiteral("            <div class=\"row alert alert-danger mx-auto error-login-page\">\r\n                <div class=\"col-1 show-v6\" style=\"display:none;\"><i class=\"fa fa-exclamation-circle\" aria-hidden=\"true\"></i></div>\r\n                <div class=\"col\">");
					this.Write(base.Model.Message);
					this.WriteLiteral("</div>\r\n            </div>\r\n");
				}
				this.WriteLiteral("        <!-- warning-->\r\n");
				if (!base.Model.ShowBasicSignin && !base.Model.VisibleExternalProviders.Any<ExternalProvider>())
				{
					this.WriteLiteral("            <div class=\"alert alert-warning mx-auto error-login-page\">\r\n                <strong>");
					this.Write(base.T["Invalid login request"]);
					this.WriteLiteral("</strong>\r\n                <br />\r\n                ");
					this.Write(base.T["There are no login schemes configured for this client."]);
					this.WriteLiteral("\r\n            </div>\r\n");
				}
				if (!this.ViewContext.ModelState.IsValid)
				{
					this.WriteLiteral("            <div class=\"row alert alert-danger mx-auto error-login-page\">\r\n                <div class=\"col-1 show-v6\" style=\"display:none;\"><i class=\"fa fa-exclamation-circle\" aria-hidden=\"true\"></i></div>\r\n                ");
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("div", TagMode.StartTagAndEndTag, "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c19369", async delegate
					{
					});
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper = base.CreateTagHelper<ValidationSummaryTagHelper>();
					this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper);
					this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary = ValidationSummary.All;
					this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-validation-summary", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper.ValidationSummary, 0);
					this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_3);
					await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
					if (!this.__tagHelperExecutionContext.Output.IsContentModified)
					{
						await this.__tagHelperExecutionContext.SetOutputContentAsync();
					}
					this.Write(this.__tagHelperExecutionContext.Output);
					this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
					this.WriteLiteral("\r\n            </div>\r\n");
				}
				this.WriteLiteral("        <!-- form-->\r\n        ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", 0, "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c21276", async delegate
				{
					this.WriteLiteral("\r\n            <!-- Environment -->\r\n");
					if (base.Model.Environments != null)
					{
						if (base.Model.Environments.Count<SelectListItem>() == 1)
						{
							this.WriteLiteral("                    ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c21957", async delegate
							{
							});
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
							this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<LoginViewModel, string>(base.ViewData, (LoginViewModel __model) => __model.EnvironmentId);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Login.__tagHelperAttribute_4.Value;
							this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Login.__tagHelperAttribute_4);
							base.BeginWriteTagHelperAttribute();
							this.WriteLiteral(base.Model.Environments.First<SelectListItem>().Value);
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
							this.WriteLiteral("                    <div class=\"form-group my-4 mx-5\">\r\n                        ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("select", 0, "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c24749", async delegate
							{
								this.WriteLiteral("\r\n                            ");
								this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("option", 0, "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c25070", async delegate
								{
									this.Write(base.T["Select your environment"]);
									this.WriteLiteral("...");
								});
								this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper = base.CreateTagHelper<OptionTagHelper>();
								this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper);
								base.BeginWriteTagHelperAttribute();
								this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
								this.__tagHelperExecutionContext.AddHtmlAttribute("disabled", this.Html.Raw(this.__tagHelperStringValueBuffer),HtmlAttributeValueStyle.Minimized);
								this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper.Value = (string)Views_Account_Login.__tagHelperAttribute_5.Value;
								this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Login.__tagHelperAttribute_5);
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
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<LoginViewModel, string>(base.ViewData, (LoginViewModel __model) => __model.EnvironmentId);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For, 0);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items = base.Model.Environments;
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-items", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items, 0);
							this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_6);
							await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
							if (!this.__tagHelperExecutionContext.Output.IsContentModified)
							{
								await this.__tagHelperExecutionContext.SetOutputContentAsync();
							}
							this.Write(this.__tagHelperExecutionContext.Output);
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
							this.WriteLiteral("\r\n                    </div>\r\n");
						}
					}
					this.WriteLiteral("\r\n");
					if (base.Model.VisibleExternalProviders.Any<ExternalProvider>())
					{
						this.WriteLiteral("                <h6>");
						this.Write(base.T["Login with"]);
						this.WriteLiteral(" </h6>\r\n                <div class=\"row mx-1 my-3\">\r\n");
						foreach (ExternalProvider externalProvider in base.Model.VisibleExternalProviders)
						{
							this.WriteLiteral("                        <div class=\"col mb-3\">\r\n                            <a class=\"btn btn-secondary text-white btn-sso-login\"");
							this.BeginWriteAttribute("onclick", " onclick=\"", 3671, "\"", 3739, 6);
							base.WriteAttributeValue("", 3681, "ExternalLogin('", 3681, 15, true);
							base.WriteAttributeValue("", 3696, externalProvider.DisplayName, 3696, 21, false);
							base.WriteAttributeValue("", 3717, "',", 3717, 2, true);
							base.WriteAttributeValue(" ", 3719, "'", 3720, 2, true);
							base.WriteAttributeValue("", 3721, base.Model.ReturnUrl, 3721, 16, false);
							base.WriteAttributeValue("", 3737, "')", 3737, 2, true);
							this.EndWriteAttribute();
							this.WriteLiteral(">\r\n                                <span class=\"fa fa-share-alt\"></span>\r\n                                ");
							this.Write(externalProvider.DisplayName);
							this.WriteLiteral("\r\n                            </a>\r\n                        </div>\r\n");
						}
						this.WriteLiteral("                </div>\r\n");
						if (base.Model.ShowBasicSignin)
						{
							this.WriteLiteral("                    <!-- OR -->\r\n                    <div class=\"login-or\">\r\n                        <hr class=\"hr-or\">\r\n                        <span class=\"span-or\">");
							this.Write(base.T["or"]);
							this.WriteLiteral("</span>\r\n                    </div>\r\n");
						}
					}
					this.WriteLiteral("\r\n");
					if (base.Model.ShowBasicSignin)
					{
						this.WriteLiteral("                <!-- Basic -->\r\n                <div class=\"form-group my-4 mx-5\">\r\n                    <div class=\"show-v6\" style=\"display:none;\"><div class=\"text-start\"><label class=\"mx-2 my-1\">");
						this.Write(base.T["login"]);
						this.WriteLiteral("</label></div></div>\r\n                    <input class=\"form-control bg-light\" autofocus autocomplete=\"off\"");
						this.BeginWriteAttribute("placeholder", " placeholder=\"", 4664, "\"", 4689, 1);
						base.WriteAttributeValue("", 4678, base.T["login"], 4678, 11, false);
						this.EndWriteAttribute();
						this.BeginWriteAttribute("value", " value=\"", 4690, "\"", 4713, 1);
						base.WriteAttributeValue("", 4698, base.Model.UserName, 4698, 15, false);
						this.EndWriteAttribute();
						this.WriteLiteral(" name=\"UserName\" id=\"UserName\" />\r\n                </div>\r\n");
						this.WriteLiteral("                <div class=\"form-group my-4 mx-5\">\r\n                    <div class=\"show-v6\" style=\"display:none;\"><div class=\"text-start\"><label class=\"mx-2 my-1\">");
						this.Write(base.T["password"]);
						this.WriteLiteral("</label></div></div>\r\n                    <div class=\"input-group\" id=\"show_hide_password\">\r\n                        ");
						this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c35275", async delegate
						{
						});
						this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
						this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
						this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Account_Login.__tagHelperAttribute_7.Value;
						this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Login.__tagHelperAttribute_7);
						this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_8);
						this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_9);
						this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<LoginViewModel, string>(base.ViewData, (LoginViewModel __model) => __model.Password);
						this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
						base.BeginAddHtmlAttributeValues(this.__tagHelperExecutionContext, "placeholder", 1, 0);
						base.AddHtmlAttributeValue("", 5174, base.T["password"], 5174, 14, false);
						base.EndAddHtmlAttributeValues(this.__tagHelperExecutionContext);
						await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
						if (!this.__tagHelperExecutionContext.Output.IsContentModified)
						{
							await this.__tagHelperExecutionContext.SetOutputContentAsync();
						}
						this.Write(this.__tagHelperExecutionContext.Output);
						this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
						this.WriteLiteral("\r\n                        <a class=\"input-group-text eye\"");
						this.BeginWriteAttribute("href", " href=\"", 5249, "\"", 5256, 0);
						this.EndWriteAttribute();
						this.WriteLiteral(" >\r\n                            <i id=\"show_hide_password_icon\" class=\"fa fa-eye-slash\" aria-hidden=\"true\"></i>\r\n                        </a>\r\n                    </div>\r\n                </div>\r\n");
					}
					this.WriteLiteral("            <div class=\"mt-auto swapcontainer\">\r\n\r\n                <!-- Button -->\r\n");
					if (base.Model.ShowBasicSignin)
					{
						this.WriteLiteral("                    <button class=\"btn btn-hopex btn-success mx-50 my-20 first_div\" type=\"submit\" id=\"btnSubmit\">");
						this.Write(base.T["Sign in"]);
						this.WriteLiteral("</button>\r\n");
					}
					this.WriteLiteral("\r\n");
					if (base.Model.ShowBasicSignin && !base.Model.IsSetupMode)
					{
						this.WriteLiteral("                        <div class=\"mx-5 text-center mb-2 second_div forgot-password\">\r\n                            <i class=\"mx-2 fa fa-key show-v6\" style=\"display:none\"></i>\r\n\r\n                            <a href=\"/uas/password/lostpassword\" class=\"text-dark\">\r\n                                <h6 class=\"d-inline\">");
						this.Write(base.T["Forgot password"]);
						this.WriteLiteral("</h6>\r\n                            </a>\r\n                        </div>\r\n");
					}
					this.WriteLiteral("\r\n");
					if (!base.Model.IsInitialized)
					{
						this.WriteLiteral("                    <div class=\"text-center mb-2\">\r\n                        <h6>");
						this.Write(base.T["SETUP MODE - Use default login"]);
						this.WriteLiteral("</h6>\r\n                    </div>\r\n");
					}
					this.WriteLiteral("\r\n\r\n            </div>\r\n        ");
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Route = (string)Views_Account_Login.__tagHelperAttribute_10.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Login.__tagHelperAttribute_10);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_11);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Method = (string)Views_Account_Login.__tagHelperAttribute_12.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Login.__tagHelperAttribute_12);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Account_Login.__tagHelperAttribute_13);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n        <!-- Timeout message -->\r\n        <div id=\"timeout\" style=\"display: none;\" class=\"mx-auto\">\r\n            <p class=\"alert alert-dark text-center p-3 m-3\">");
				this.Write(base.T["You took too long to login, please try again now."]);
				this.WriteLiteral("</p>\r\n            <button class=\"btn btn-hopex btn-success mx-50 my-20\"");
				this.BeginWriteAttribute("onclick", " onclick=\"", 7039, "\"", 7085, 3);
				base.WriteAttributeValue("", 7049, "GoToRedirectUri('", 7049, 17, true);
				base.WriteAttributeValue("", 7066, base.Model.ReturnUrl, 7066, 16, false);
				base.WriteAttributeValue("", 7082, "');", 7082, 3, true);
				this.EndWriteAttribute();
				this.WriteLiteral(">");
				this.Write(base.T["OK"]);
				this.WriteLiteral("</button>\r\n        </div>\r\n\r\n");
				this.WriteLiteral("        <div class=\"mt-5 mb-3 footer w-100 show-v6 text-dark\" style=\"display:none;\">\r\n            <label>\r\n                ");
				LoginViewModel model = base.Model;
				this.Write((model != null) ? model.MegaInfo : null);
				this.WriteLiteral(" <br>\r\n                <a class=\"text-white privacy-link\" href=\"#\" data-bs-toggle=\"modal\" data-bs-target=\"#privacyModal\">");
				this.Write(base.T["Privacy and Cookie Policy"]);
				this.WriteLiteral("</a>\r\n            </label>\r\n        </div>\r\n\r\n    </div>\r\n");
			}
			this.WriteLiteral("\r\n");
            this.DefineSection("Scripts", (RenderAsyncDelegate)(async () =>
            {
                this.WriteLiteral("\r\n    ");
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("script", TagMode.StartTagAndEndTag, "50a3f9c75b93355adf19d44d3e2adb6e43a8996cfc62047338baed40053a600c45613", (Func<Task>)(async () =>
                {
                }));
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper = base.CreateTagHelper<ScriptTagHelper>();
                this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.Src = (string)Views_Account_Login.__tagHelperAttribute_14.Value;
                this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Account_Login.__tagHelperAttribute_14);
                this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion = new bool?(true);
                this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper.AppendVersion, HtmlAttributeValueStyle.DoubleQuotes);
                await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
                if (!this.__tagHelperExecutionContext.Output.IsContentModified)
                {
                    await this.__tagHelperExecutionContext.SetOutputContentAsync();
                }
                this.Write(this.__tagHelperExecutionContext.Output);
                this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
                this.WriteLiteral("\r\n    <script>\r\n        function GoToRedirectUri(returnUrl) {\r\n            var urlParams = new URLSearchParams(returnUrl);\r\n            var redirectUri = urlParams.get('redirect_uri');\r\n            redirectUri = redirectUri.replace('/signin-oidc', '');\r\n            window.location.href = redirectUri;\r\n        }\r\n    </script>\r\n");
            }));
        }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000C67B File Offset: 0x0000A87B
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0000C683 File Offset: 0x0000A883
		[RazorInject]
		public IModelExpressionProvider ModelExpressionProvider { get; private set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000C68C File Offset: 0x0000A88C
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0000C694 File Offset: 0x0000A894
		[RazorInject]
		public IUrlHelper Url { get; private set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000C69D File Offset: 0x0000A89D
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000C6A5 File Offset: 0x0000A8A5
		[RazorInject]
		public IViewComponentHelper Component { get; private set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0000C6AE File Offset: 0x0000A8AE
		// (set) Token: 0x0600031A RID: 794 RVA: 0x0000C6B6 File Offset: 0x0000A8B6
		[RazorInject]
		public IJsonHelper Json { get; private set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0000C6BF File Offset: 0x0000A8BF
		// (set) Token: 0x0600031C RID: 796 RVA: 0x0000C6C7 File Offset: 0x0000A8C7
		[RazorInject]
		public IHtmlHelper<LoginViewModel> Html { get; private set; }

		// Token: 0x040002D4 RID: 724
		private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("src", "/_customs/has.uas/images/logo-H.png", 0);

		// Token: 0x040002D5 RID: 725
		private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("class", new HtmlString("titleimg"), 0);

		// Token: 0x040002D6 RID: 726
		private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("alt", new HtmlString("HOPEX"), 0);

		// Token: 0x040002D7 RID: 727
		private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("class", new HtmlString("col"), 0);

		// Token: 0x040002D8 RID: 728
		private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("type", "hidden", 0);

		// Token: 0x040002D9 RID: 729
		private static readonly TagHelperAttribute __tagHelperAttribute_5 = new TagHelperAttribute("value", "", 0);

		// Token: 0x040002DA RID: 730
		private static readonly TagHelperAttribute __tagHelperAttribute_6 = new TagHelperAttribute("class", new HtmlString("form-select bg-light"), 0);

		// Token: 0x040002DB RID: 731
		private static readonly TagHelperAttribute __tagHelperAttribute_7 = new TagHelperAttribute("type", "password", 0);

		// Token: 0x040002DC RID: 732
		private static readonly TagHelperAttribute __tagHelperAttribute_8 = new TagHelperAttribute("class", new HtmlString("form-control bg-light"), 0);

		// Token: 0x040002DD RID: 733
		private static readonly TagHelperAttribute __tagHelperAttribute_9 = new TagHelperAttribute("autocomplete", new HtmlString("off"), 0);

		// Token: 0x040002DE RID: 734
		private static readonly TagHelperAttribute __tagHelperAttribute_10 = new TagHelperAttribute("asp-route", "Login", 0);

		// Token: 0x040002DF RID: 735
		private static readonly TagHelperAttribute __tagHelperAttribute_11 = new TagHelperAttribute("class", new HtmlString("form-signin mx-auto"), 0);

		// Token: 0x040002E0 RID: 736
		private static readonly TagHelperAttribute __tagHelperAttribute_12 = new TagHelperAttribute("method", "post", 0);

		// Token: 0x040002E1 RID: 737
		private static readonly TagHelperAttribute __tagHelperAttribute_13 = new TagHelperAttribute("id", new HtmlString("loginForm"), 0);

		// Token: 0x040002E2 RID: 738
		private static readonly TagHelperAttribute __tagHelperAttribute_14 = new TagHelperAttribute("src", "/uas/js/login.js", 0);

		// Token: 0x040002E3 RID: 739
		private TagHelperExecutionContext __tagHelperExecutionContext;

		// Token: 0x040002E4 RID: 740
		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		// Token: 0x040002E5 RID: 741
		private string __tagHelperStringValueBuffer;

		// Token: 0x040002E6 RID: 742
		private TagHelperScopeManager __backed__tagHelperScopeManager;

		// Token: 0x040002E7 RID: 743
		private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;

		// Token: 0x040002E8 RID: 744
		private ValidationSummaryTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ValidationSummaryTagHelper;

		// Token: 0x040002E9 RID: 745
		private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

		// Token: 0x040002EA RID: 746
		private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

		// Token: 0x040002EB RID: 747
		private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

		// Token: 0x040002EC RID: 748
		private SelectTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper;

		// Token: 0x040002ED RID: 749
		private OptionTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper;

		// Token: 0x040002EE RID: 750
		private ScriptTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ScriptTagHelper;
	}
}
