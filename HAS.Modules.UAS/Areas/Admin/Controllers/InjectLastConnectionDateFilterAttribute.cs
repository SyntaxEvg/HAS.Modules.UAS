using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CSharpFunctionalExtensions;
using Mega.Has.Commons;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
    public class InjectLastConnectionDateFilterAttribute : TypeFilterAttribute, IActionFilter, IFilterMetadata
    {
        public InjectLastConnectionDateFilterAttribute()
            : base(typeof(InternalSampleActionFilter))
        {
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            throw new NotImplementedException();
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            throw new NotImplementedException();
        }

        private class InternalSampleActionFilter : IAsyncActionFilter, IFilterMetadata
        {
            private readonly IHasConnectedUserInformationProvider _connectedUserInformationProvider;

            public InternalSampleActionFilter(IHasConnectedUserInformationProvider connectedUserInformationProvider)
            {
                _connectedUserInformationProvider = connectedUserInformationProvider;
            }

            private async Task OnActionExecuting(ActionExecutingContext context)
            {
                if (context.Controller is BaseController controller)
                {
                    controller.ViewBag.LastConnectionDate = null;

                    var subClaim = controller.User.Claims.FirstOrDefault(a => a.Type == "sub");
                    var subjectId = subClaim?.Value;

                    if (subjectId != null)
                    {
                        var result = await _connectedUserInformationProvider.ConnectionDates(subjectId);

                        if (!result.IsFailure && result.Value.Length > 1)
                        {
                            var lastConnectionDate = result.Value
                                .OrderByDescending(a => a)
                                .Skip(1)
                                .First();

                            controller.ViewBag.LastConnectionDate = lastConnectionDate;
                        }
                    }
                }
            }

            public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
            {
                await OnActionExecuting(context);
                await next();
            }
        }
    }
}