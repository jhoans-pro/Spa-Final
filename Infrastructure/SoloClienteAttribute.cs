using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Spa.Infrastructure
{
    /// <summary>
    /// Exige que el cliente haya iniciado sesión (cuenta registrada).
    /// Si no, lo lleva al login y, al entrar, lo devuelve a la página que quería abrir.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SoloClienteAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (context.HttpContext.Session.GetInt32("ClienteId").HasValue)
                return;

            var request = context.HttpContext.Request;
            var returnUrl = request.Method == HttpMethods.Get
                ? (request.Path + request.QueryString).ToString()
                : request.Path.ToString();

            context.Result = new RedirectToActionResult("Login", "Cliente", new { returnUrl });
        }
    }
}
