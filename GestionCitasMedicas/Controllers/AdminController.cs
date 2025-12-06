using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GestionCitasMedicas.DAL;
using GestionCitasMedicas.Filters;
using GestionCitasMedicas.Models;
using GestionCitasMedicas.Models.ViewModels;

namespace GestionCitasMedicas.Controllers
{
    [AuthorizeRole("Administrador")]
    public class AdminController : Controller
    {
        private CitasMedicasDAL dal = new CitasMedicasDAL();

        // GET: Admin
        public ActionResult Index()
        {
            ViewBag.Username = Session["Username"];
            var citas = dal.ObtenerTodasLasCitas();
            return View(citas);
        }

        // GET: Admin/CrearDoctor
        public ActionResult CrearDoctor()
        {
            return View();
        }

        // POST: Admin/CrearDoctor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CrearDoctor(CrearDoctorViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Crear usuario
                var usuario = new Usuario
                {
                    Username = model.Username,
                    Password = model.Password,
                    Rol = "Doctor",
                    Email = model.Correo
                };

                if (dal.CrearUsuario(usuario))
                {
                    int usuarioId = dal.ObtenerUltimoUsuarioId();

                    // Crear doctor
                    var doctor = new Doctor
                    {
                        UsuarioId = usuarioId,
                        Nombre = model.Nombre,
                        Especialidad = model.Especialidad,
                        Edad = model.Edad,
                        Correo = model.Correo,
                        Telefono = model.Telefono,
                        Estado = "Activo"
                    };

                    if (dal.CrearDoctor(doctor))
                    {
                        TempData["Mensaje"] = "Doctor creado exitosamente";
                        return RedirectToAction("ListarDoctores");
                    }
                }

                ModelState.AddModelError("", "Error al crear el doctor");
            }

            return View(model);
        }

        // GET: Admin/ListarDoctores
        public ActionResult ListarDoctores()
        {
            var doctores = dal.ObtenerDoctores();
            return View(doctores);
        }

        // GET: Admin/CrearPaciente
        public ActionResult CrearPaciente()
        {
            return View();
        }

        // POST: Admin/CrearPaciente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CrearPaciente(CrearPacienteViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Crear usuario
                var usuario = new Usuario
                {
                    Username = model.Username,
                    Password = model.Password,
                    Rol = "Paciente",
                    Email = model.Correo
                };

                if (dal.CrearUsuario(usuario))
                {
                    int usuarioId = dal.ObtenerUltimoUsuarioId();

                    // Crear paciente
                    var paciente = new Paciente
                    {
                        UsuarioId = usuarioId,
                        Nombre = model.Nombre,
                        Edad = model.Edad,
                        Direccion = model.Direccion,
                        Correo = model.Correo,
                        Telefono = model.Telefono
                    };

                    if (dal.CrearPaciente(paciente))
                    {
                        TempData["Mensaje"] = "Paciente creado exitosamente";
                        return RedirectToAction("ListarPacientes");
                    }
                }

                ModelState.AddModelError("", "Error al crear el paciente");
            }

            return View(model);
        }

        // GET: Admin/ListarPacientes
        public ActionResult ListarPacientes()
        {
            var pacientes = dal.ObtenerPacientes();
            return View(pacientes);
        }
    }
}