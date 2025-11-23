using System;
using Mega.Has.Commons;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
    [InjectLastConnectionDateFilter]
    public class BaseController : Controller
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
            ViewBag.Version = Conventions.ServerVersion;
        }
    }
}