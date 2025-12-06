using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GestionCitasMedicas.DAL;
using GestionCitasMedicas.Filters;

namespace GestionCitasMedicas.Controllers
{
    [AuthorizeRole("Doctor")]
    public class DoctorController : Controller
    {
        private CitasMedicasDAL dal = new CitasMedicasDAL();

        // GET: Doctor
        public ActionResult Index()
        {
            ViewBag.Username = Session["Username"];
            int usuarioId = (int)Session["UsuarioId"];
            var doctor = dal.ObtenerDoctorPorUsuarioId(usuarioId);

            if (doctor != null)
            {
                var citas = dal.ObtenerCitasPorDoctor(doctor.DoctorId);
                return View(citas);
            }

            return View();
        }

        // GET: Doctor/VerCita/5
        public ActionResult VerCita(int id)
        {
            var cita = dal.ObtenerCitaPorId(id);
            if (cita == null)
            {
                return HttpNotFound();
            }
            return View(cita);
        }

        // POST: Doctor/FinalizarCita/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FinalizarCita(int id)
        {
            if (dal.ActualizarEstadoCita(id, "Finalizada"))
            {
                TempData["Mensaje"] = "Cita finalizada exitosamente";
            }
            else
            {
                TempData["Error"] = "Error al finalizar la cita";
            }

            return RedirectToAction("Index");
        }
    }
}