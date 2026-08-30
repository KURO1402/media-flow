using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MediaFlow.WEB.Filters
{
    public class SoloAdministradorAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var rol = context.HttpContext.Session.GetString("Rol");

            if (rol != "Administrador")
            {
                context.Result = new ForbidResult();
            }

            base.OnActionExecuting(context);
        }
    }
}