using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Spa.Infrastructure
{
    /// <summary>
    /// Protege acciones/controladores de administración. Corre como filtro de AUTORIZACIÓN,
    /// es decir ANTES de crear el controlador: sin sesión de administrador no se ejecuta nada
    /// (ni siquiera se abre la base de datos). Escribir la URL a mano tampoco funciona.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SoloAdminAttribute : Attribute, IAuthorizationFilter
    {
        public const string ClaveSesionId = "AdminId";
        public const string ClaveSesionUsuario = "AdminUsuario";

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Acciones marcadas con [PermitirAnonimo] (ej. el login) quedan libres
            if (context.ActionDescriptor.EndpointMetadata.OfType<PermitirAnonimoAttribute>().Any())
                return;

            var adminId = context.HttpContext.Session.GetInt32(ClaveSesionId);
            if (adminId.HasValue)
                return;

            var request = context.HttpContext.Request;
            var returnUrl = request.Path + request.QueryString;

            context.Result = new RedirectToActionResult(
                "Login", "Administrador", new { returnUrl = returnUrl.ToString() });
        }
    }

    /// <summary>Excepción a [SoloAdmin] (pantalla de login).</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class PermitirAnonimoAttribute : Attribute { }
}
