using System.Web;
using System.Configuration;
using System.Web.Mvc;

namespace TiendaVirtual.Filters
{
    public class ValidarAdminAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            // 1. Validar que el usuario esté autenticado (Login hecho)
            if (!httpContext.User.Identity.IsAuthenticated)
            {
                return false;
            }

            // 2. Extraer el correo del jefe desde el Web.config
            string correoAdmin = ConfigurationManager.AppSettings["AdminEmail"];

            // 3. Validar si el usuario actual es el administrador
            return httpContext.User.Identity.Name == correoAdmin;
        }
    }
}