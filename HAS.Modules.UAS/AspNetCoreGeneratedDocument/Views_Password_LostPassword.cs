using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using HAS.Modules.UAS.ViewModels;
using HAS.Server.SiteModule.Razor;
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
	// Token: 0x0200004A RID: 74
	[RazorSourceChecksum("SHA256", "dba5a6669167e16ed2b4bf024a7d94dc3ebd03091a34aef36ec69b8e3ad83459", "/Views/Password/LostPassword.cshtml")]
	[RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
	[RazorCompiledItemMetadata("Identifier", "/Views/Password/LostPassword.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views_Password_LostPassword : BaseRazorPage<LostPasswordViewModel>
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000D11E File Offset: 0x0000B31E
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

		// Token: 0x06000355 RID: 853 RVA: 0x0000D154 File Offset: 0x0000B354
		public override async Task ExecuteAsync()
		{
			base.Layout = "_Layout";
			this.WriteLiteral("\r\n<div class=\"login\">\r\n    <div class=\"account-login border shadow rounded py-3\">\r\n        <div class=\"text-center py-3 \">\r\n            ");
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("img", TagMode.SelfClosing, "dba5a6669167e16ed2b4bf024a7d94dc3ebd03091a34aef36ec69b8e3ad834598436", async delegate
			{
			});
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper = base.CreateTagHelper<ImageTagHelper>();
			this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.Src = (string)Views_Password_LostPassword.__tagHelperAttribute_0.Value;
			this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Password_LostPassword.__tagHelperAttribute_0);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Password_LostPassword.__tagHelperAttribute_1);
			this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Password_LostPassword.__tagHelperAttribute_2);
			this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion = true;
			this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-append-version", this.__Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper.AppendVersion, 0);
			await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
			if (!this.__tagHelperExecutionContext.Output.IsContentModified)
			{
				await this.__tagHelperExecutionContext.SetOutputContentAsync();
			}
			this.Write(this.__tagHelperExecutionContext.Output);
			this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
			this.WriteLiteral("\r\n        </div>\r\n");
			if (base.Model.ErrorMessage != null)
			{
				this.WriteLiteral("            <div class=\"border border-danger rounded m-2 p-1 text-center\">");
				this.Write(base.Model.ErrorMessage);
				this.WriteLiteral("</div>\r\n");
			}
			this.WriteLiteral("\r\n");
			if (base.Model.ConfirmationMessage != null)
			{
				this.WriteLiteral("            <div class=\"border border-success rounded m-2 p-1 text-center\">");
				this.Write(base.Model.ConfirmationMessage);
				this.WriteLiteral("</div>\r\n            <div class=\"text-center mt-0\">\r\n                <a href=\"/hopex\" class=\"btn btn-light btn-cancel\">\r\n                    ");
				this.Write(base.T["Back to login page"]);
				this.WriteLiteral("\r\n                </a>\r\n            </div>\r\n");
			}
			else
			{
				this.WriteLiteral("            <!-- form-->\r\n            ");
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("form", 0, "dba5a6669167e16ed2b4bf024a7d94dc3ebd03091a34aef36ec69b8e3ad8345912436", async delegate
				{
					this.WriteLiteral("\r\n                <h6 class=\"text-center\">");
					this.Write(base.T["Lost password"]);
					this.WriteLiteral("</h6>\r\n");
					if (base.Model.Environments == null)
					{
						this.WriteLiteral("                    <div>");
						this.Write(base.T["No environment found"]);
						this.WriteLiteral("..</div>\r\n");
					}
					else
					{
						if (base.Model.Environments.Count<SelectListItem>() == 1)
						{
							this.WriteLiteral("                        ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "dba5a6669167e16ed2b4bf024a7d94dc3ebd03091a34aef36ec69b8e3ad8345913998", async delegate
							{
							});
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
							this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<LostPasswordViewModel, string>(base.ViewData, (LostPasswordViewModel __model) => __model.EnvironmentId);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Password_LostPassword.__tagHelperAttribute_3.Value;
							this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Password_LostPassword.__tagHelperAttribute_3);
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
							this.WriteLiteral("                        <div class=\"form-group my-4 mx-5\">\r\n                            ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("select", 0, "dba5a6669167e16ed2b4bf024a7d94dc3ebd03091a34aef36ec69b8e3ad8345916834", async delegate
							{
								this.WriteLiteral("\r\n                                ");
								this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("option", 0, "dba5a6669167e16ed2b4bf024a7d94dc3ebd03091a34aef36ec69b8e3ad8345917159", async delegate
								{
									this.Write(base.T["Select your environment"]);
									this.WriteLiteral("...");
								});
								this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper = base.CreateTagHelper<OptionTagHelper>();
								this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper);
								base.BeginWriteTagHelperAttribute();
								this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
								this.__tagHelperExecutionContext.AddHtmlAttribute("disabled", this.Html.Raw(this.__tagHelperStringValueBuffer),HtmlAttributeValueStyle.Minimized);
								this.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper.Value = (string)Views_Password_LostPassword.__tagHelperAttribute_4.Value;
								this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Password_LostPassword.__tagHelperAttribute_4);
								await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
								if (!this.__tagHelperExecutionContext.Output.IsContentModified)
								{
									await this.__tagHelperExecutionContext.SetOutputContentAsync();
								}
								this.Write(this.__tagHelperExecutionContext.Output);
								this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
								this.WriteLiteral("\r\n                            ");
							});
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper = base.CreateTagHelper<SelectTagHelper>();
							this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<LostPasswordViewModel, string>(base.ViewData, (LostPasswordViewModel __model) => __model.EnvironmentId);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.For, 0);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items = base.Model.Environments;
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-items", this.__Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper.Items, 0);
							this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Password_LostPassword.__tagHelperAttribute_5);
							await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
							if (!this.__tagHelperExecutionContext.Output.IsContentModified)
							{
								await this.__tagHelperExecutionContext.SetOutputContentAsync();
							}
							this.Write(this.__tagHelperExecutionContext.Output);
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
							this.WriteLiteral("\r\n                        </div>\r\n");
						}
						if (base.Model.Question != null)
						{
							this.WriteLiteral("                        ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "dba5a6669167e16ed2b4bf024a7d94dc3ebd03091a34aef36ec69b8e3ad8345921356", async delegate
							{
							});
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
							this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<LostPasswordViewModel, string>(base.ViewData, (LostPasswordViewModel __model) => __model.UserName);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.InputTypeName = (string)Views_Password_LostPassword.__tagHelperAttribute_3.Value;
							this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Password_LostPassword.__tagHelperAttribute_3);
							await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
							if (!this.__tagHelperExecutionContext.Output.IsContentModified)
							{
								await this.__tagHelperExecutionContext.SetOutputContentAsync();
							}
							this.Write(this.__tagHelperExecutionContext.Output);
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
							this.WriteLiteral("\r\n                        <div class=\"border rounded m-2 p-1 text-center\">");
							this.Write(base.Model.Question);
							this.WriteLiteral("</div>\r\n                        <div class=\"form-group my-4 mx-5\">\r\n                            <div class=\"show-v6\" style=\"display:none;\"><div class=\"text-start\"><label class=\"mx-2 my-1\">");
							this.Write(base.T["Answer"]);
							this.WriteLiteral("</label></div></div>\r\n                            ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "dba5a6669167e16ed2b4bf024a7d94dc3ebd03091a34aef36ec69b8e3ad8345923941", async delegate
							{
							});
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
							this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<LostPasswordViewModel, string>(base.ViewData, (LostPasswordViewModel __model) => __model.Answer);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
							this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Password_LostPassword.__tagHelperAttribute_6);
							base.BeginWriteTagHelperAttribute();
							this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
							this.__tagHelperExecutionContext.AddHtmlAttribute("autofocus", this.Html.Raw(this.__tagHelperStringValueBuffer),HtmlAttributeValueStyle.Minimized);
							this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Password_LostPassword.__tagHelperAttribute_7);
							base.BeginAddHtmlAttributeValues(this.__tagHelperExecutionContext, "placeholder", 1, 0);
							base.AddHtmlAttributeValue("", 2510, base.T["Answer"], 2510, 12, false);
							base.EndAddHtmlAttributeValues(this.__tagHelperExecutionContext);
							await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
							if (!this.__tagHelperExecutionContext.Output.IsContentModified)
							{
								await this.__tagHelperExecutionContext.SetOutputContentAsync();
							}
							this.Write(this.__tagHelperExecutionContext.Output);
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
							this.WriteLiteral("\r\n                        </div>\r\n");
						}
						else
						{
							this.WriteLiteral("                        <div class=\"form-group my-4 mx-5\">\r\n                            <div class=\"show-v6\" style=\"display:none;\"><div class=\"text-start\"><label class=\"mx-2 my-1\">");
							this.Write(base.T["User"]);
							this.WriteLiteral("</label></div></div>\r\n                            ");
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.Begin("input", TagMode.SelfClosing, "dba5a6669167e16ed2b4bf024a7d94dc3ebd03091a34aef36ec69b8e3ad8345927339", async delegate
							{
							});
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper = base.CreateTagHelper<InputTagHelper>();
							this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper);
							this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For = this.ModelExpressionProvider.CreateModelExpression<LostPasswordViewModel, string>(base.ViewData, (LostPasswordViewModel __model) => __model.UserName);
							this.__tagHelperExecutionContext.AddTagHelperAttribute("asp-for", this.__Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper.For, 0);
							this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Password_LostPassword.__tagHelperAttribute_6);
							base.BeginWriteTagHelperAttribute();
							this.__tagHelperStringValueBuffer = base.EndWriteTagHelperAttribute();
							this.__tagHelperExecutionContext.AddHtmlAttribute("autofocus", this.Html.Raw(this.__tagHelperStringValueBuffer),HtmlAttributeValueStyle.Minimized);
							this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Password_LostPassword.__tagHelperAttribute_7);
							base.BeginAddHtmlAttributeValues(this.__tagHelperExecutionContext, "placeholder", 1, 0);
							base.AddHtmlAttributeValue("", 3009, base.T["User"], 3009, 10, false);
							base.EndAddHtmlAttributeValues(this.__tagHelperExecutionContext);
							await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
							if (!this.__tagHelperExecutionContext.Output.IsContentModified)
							{
								await this.__tagHelperExecutionContext.SetOutputContentAsync();
							}
							this.Write(this.__tagHelperExecutionContext.Output);
							this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
							this.WriteLiteral("\r\n                        </div>\r\n");
						}
						this.WriteLiteral("                    <!-- Button -->\r\n                    <button class=\"btn btn-hopex btn-success\" type=\"submit\" id=\"btnSubmit\">");
						this.Write(base.T["Continue"]);
						this.WriteLiteral("</button>\r\n                    <div class=\"text-center mt-0\">\r\n                        <a href=\"/hopex\" class=\"btn btn-light btn-cancel\">\r\n                            ");
						this.Write(base.T["Cancel"]);
						this.WriteLiteral("\r\n                        </a>\r\n                    </div>\r\n");
					}
					this.WriteLiteral("            ");
				});
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper = base.CreateTagHelper<FormTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper = base.CreateTagHelper<RenderAtEndOfFormTagHelper>();
				this.__tagHelperExecutionContext.Add(this.__Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Action = (string)Views_Password_LostPassword.__tagHelperAttribute_8.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Password_LostPassword.__tagHelperAttribute_8);
				this.__Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper.Method = (string)Views_Password_LostPassword.__tagHelperAttribute_9.Value;
				this.__tagHelperExecutionContext.AddTagHelperAttribute(Views_Password_LostPassword.__tagHelperAttribute_9);
				this.__tagHelperExecutionContext.AddHtmlAttribute(Views_Password_LostPassword.__tagHelperAttribute_10);
				await this.__tagHelperRunner.RunAsync(this.__tagHelperExecutionContext);
				if (!this.__tagHelperExecutionContext.Output.IsContentModified)
				{
					await this.__tagHelperExecutionContext.SetOutputContentAsync();
				}
				this.Write(this.__tagHelperExecutionContext.Output);
				this.__tagHelperExecutionContext = this.__tagHelperScopeManager.End();
				this.WriteLiteral("\r\n");
			}
			this.WriteLiteral("    </div>\r\n</div>\r\n\r\n");
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000D197 File Offset: 0x0000B397
		// (set) Token: 0x06000357 RID: 855 RVA: 0x0000D19F File Offset: 0x0000B39F
		[RazorInject]
		public IModelExpressionProvider ModelExpressionProvider { get; private set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000D1A8 File Offset: 0x0000B3A8
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0000D1B0 File Offset: 0x0000B3B0
		[RazorInject]
		public IUrlHelper Url { get; private set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000D1B9 File Offset: 0x0000B3B9
		// (set) Token: 0x0600035B RID: 859 RVA: 0x0000D1C1 File Offset: 0x0000B3C1
		[RazorInject]
		public IViewComponentHelper Component { get; private set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000D1CA File Offset: 0x0000B3CA
		// (set) Token: 0x0600035D RID: 861 RVA: 0x0000D1D2 File Offset: 0x0000B3D2
		[RazorInject]
		public IJsonHelper Json { get; private set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000D1DB File Offset: 0x0000B3DB
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000D1E3 File Offset: 0x0000B3E3
		[RazorInject]
		public IHtmlHelper<LostPasswordViewModel> Html { get; private set; }

		// Token: 0x0400033C RID: 828
		private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("src", "/_customs/has.uas/images/logo-H.png", 0);

		// Token: 0x0400033D RID: 829
		private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("class", new HtmlString("titleimg"), 0);

		// Token: 0x0400033E RID: 830
		private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("alt", new HtmlString("HOPEX"), 0);

		// Token: 0x0400033F RID: 831
		private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("type", "hidden", 0);

		// Token: 0x04000340 RID: 832
		private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("value", "", 0);

		// Token: 0x04000341 RID: 833
		private static readonly TagHelperAttribute __tagHelperAttribute_5 = new TagHelperAttribute("class", new HtmlString("form-select bg-light"), 0);

		// Token: 0x04000342 RID: 834
		private static readonly TagHelperAttribute __tagHelperAttribute_6 = new TagHelperAttribute("class", new HtmlString("form-control bg-light"), 0);

		// Token: 0x04000343 RID: 835
		private static readonly TagHelperAttribute __tagHelperAttribute_7 = new TagHelperAttribute("autocomplete", new HtmlString("off"), 0);

		// Token: 0x04000344 RID: 836
		private static readonly TagHelperAttribute __tagHelperAttribute_8 = new TagHelperAttribute("asp-action", "LostPassword", 0);

		// Token: 0x04000345 RID: 837
		private static readonly TagHelperAttribute __tagHelperAttribute_9 = new TagHelperAttribute("method", "post", 0);

		// Token: 0x04000346 RID: 838
		private static readonly TagHelperAttribute __tagHelperAttribute_10 = new TagHelperAttribute("id", new HtmlString("loginForm"), 0);

		// Token: 0x04000347 RID: 839
		private TagHelperExecutionContext __tagHelperExecutionContext;

		// Token: 0x04000348 RID: 840
		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		// Token: 0x04000349 RID: 841
		private string __tagHelperStringValueBuffer;

		// Token: 0x0400034A RID: 842
		private TagHelperScopeManager __backed__tagHelperScopeManager;

		// Token: 0x0400034B RID: 843
		private ImageTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ImageTagHelper;

		// Token: 0x0400034C RID: 844
		private FormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_FormTagHelper;

		// Token: 0x0400034D RID: 845
		private RenderAtEndOfFormTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_RenderAtEndOfFormTagHelper;

		// Token: 0x0400034E RID: 846
		private InputTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_InputTagHelper;

		// Token: 0x0400034F RID: 847
		private SelectTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_SelectTagHelper;

		// Token: 0x04000350 RID: 848
		private OptionTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper;
	}
}
