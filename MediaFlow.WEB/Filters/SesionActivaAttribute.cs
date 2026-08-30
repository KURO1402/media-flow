using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MediaFlow.WEB.Filters
{
    // Verifica que exista un token de sesión antes de entrar a cualquier acción
    // del controller donde se aplique. Si no hay sesión, redirige a Login.
    public class SesionActivaAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var token = context.HttpContext.Session.GetString("Token");

            if (string.IsNullOrEmpty(token))
            {
                var urlRetorno = context.HttpContext.Request.Path;
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = urlRetorno });
            }

            base.OnActionExecuting(context);
        }
    }
}
