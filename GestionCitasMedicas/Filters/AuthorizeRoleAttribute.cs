using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestionCitasMedicas.Filters
{
    public class AuthorizeRoleAttribute : ActionFilterAttribute
    {
        public string[] Roles { get; set; }

        public AuthorizeRoleAttribute(params string[] roles)
        {
            this.Roles = roles;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = HttpContext.Current.Session;

            if (session["UsuarioId"] == null)
            {
                filterContext.Result = new RedirectResult("~/Account/Login");
                return;
            }

            string rolUsuario = session["Rol"]?.ToString();

            bool tienePermiso = false;
            foreach (var rol in Roles)
            {
                if (rolUsuario == rol)
                {
                    tienePermiso = true;
                    break;
                }
            }

            if (!tienePermiso)
            {
                filterContext.Result = new RedirectResult("~/Home/AccesoDenegado");
            }

            base.OnActionExecuting(filterContext);
        }
    }
}