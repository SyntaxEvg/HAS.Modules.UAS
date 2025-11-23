using HAS.Server.SiteModule.Razor;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace AspNetCoreGeneratedDocument
{
    [RazorSourceChecksum("SHA256", "47e02b4da20d198892b7b1b00b12944068797c438ef2e82d20ff70b4d56bad39", "/Views/_ViewStart.cshtml")]
    [RazorSourceChecksum("SHA256", "c68eee8ac38defce2d4a072bcc9cf01bbc2882ac7d678ff69084a79c4d2ae0a8", "/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Views/_ViewStart.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Views__ViewStart : BaseRazorPage<dynamic>
    {
        public override Task ExecuteAsync()
        {
            Layout = "_Layout";
            return Task.CompletedTask;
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
        public IHtmlHelper<dynamic> Html { get; private set; }
    }
}