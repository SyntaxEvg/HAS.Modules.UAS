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
    [RazorSourceChecksum("SHA256", "328d2e24b4019ca1ed5dc21c8e2986d30ce2c8845478f3a1b4840b75fe46db70", "/Areas/Admin/Views/_ViewStart.cshtml")]
    [RazorSourceChecksum("SHA256", "db49990b83873bd0a8dae29a49b6e41d4630ea6887575f6d3f94faa3480b8c7e", "/Areas/Admin/Views/_ViewImports.cshtml")]
    [RazorCompiledItemMetadata("Identifier", "/Areas/Admin/Views/_ViewStart.cshtml")]
    [CreateNewOnMetadataUpdate]
    internal sealed class Areas_Admin_Views__ViewStart : BaseRazorPage<dynamic>
    {
        public override Task ExecuteAsync()
        {
            Layout = "_AdminLayout";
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