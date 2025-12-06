using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestionCitasMedicas.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            // Si hay sesión activa, redirigir según el rol
            if (Session["UsuarioId"] != null)
            {
                string rol = Session["Rol"].ToString();
                switch (rol)
                {
                    case "Administrador":
                        return RedirectToAction("Index", "Admin");
                    case "Doctor":
                        return RedirectToAction("Index", "Doctor");
                    case "Paciente":
                        return RedirectToAction("Index", "Paciente");
                }
            }

            return RedirectToAction("Login", "Account");
        }

        public ActionResult AccesoDenegado()
        {
            return View();
        }
    }
}