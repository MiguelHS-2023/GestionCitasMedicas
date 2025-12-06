using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GestionCitasMedicas.DAL;
using GestionCitasMedicas.Models.ViewModels;

namespace GestionCitasMedicas.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        private CitasMedicasDAL dal = new CitasMedicasDAL();

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var usuario = dal.ValidarUsuario(model.Username, model.Password);

                if (usuario != null)
                {
                    Session["UsuarioId"] = usuario.UsuarioId;
                    Session["Username"] = usuario.Username;
                    Session["Rol"] = usuario.Rol;
                    Session["Email"] = usuario.Email;

                    // Redirigir según el rol
                    switch (usuario.Rol)
                    {
                        case "Administrador":
                            return RedirectToAction("Index", "Admin");
                        case "Doctor":
                            return RedirectToAction("Index", "Doctor");
                        case "Paciente":
                            return RedirectToAction("Index", "Paciente");
                        default:
                            return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Usuario o contraseña incorrectos");
                }
            }

            return View(model);
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}