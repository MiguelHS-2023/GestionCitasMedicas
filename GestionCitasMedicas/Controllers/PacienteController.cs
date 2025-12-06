using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GestionCitasMedicas.DAL;
using GestionCitasMedicas.Filters;
using GestionCitasMedicas.Models;

namespace GestionCitasMedicas.Controllers
{
    [AuthorizeRole("Paciente")]
    public class PacienteController : Controller
    {
        private CitasMedicasDAL dal = new CitasMedicasDAL();

        // GET: Paciente
        public ActionResult Index()
        {
            ViewBag.Username = Session["Username"];
            int usuarioId = (int)Session["UsuarioId"];
            var paciente = dal.ObtenerPacientePorUsuarioId(usuarioId);

            if (paciente != null)
            {
                var citas = dal.ObtenerCitasPorPaciente(paciente.PacienteId);
                return View(citas);
            }

            return View();
        }

        // GET: Paciente/ProgramarCita
        public ActionResult ProgramarCita()
        {
            ViewBag.Doctores = new SelectList(dal.ObtenerDoctores(), "DoctorId", "Nombre");
            return View();
        }

        // POST: Paciente/ProgramarCita
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProgramarCita(Cita cita)
        {
            if (ModelState.IsValid)
            {
                int usuarioId = (int)Session["UsuarioId"];
                var paciente = dal.ObtenerPacientePorUsuarioId(usuarioId);

                if (paciente != null)
                {
                    cita.PacienteId = paciente.PacienteId;
                    cita.Estado = "Programada";
                    cita.Pagada = false;
                    cita.MontoPagar = 50000; // Valor por defecto

                    if (dal.CrearCita(cita))
                    {
                        TempData["Mensaje"] = "Cita programada exitosamente";
                        return RedirectToAction("Index");
                    }
                }

                ModelState.AddModelError("", "Error al programar la cita");
            }

            ViewBag.Doctores = new SelectList(dal.ObtenerDoctores(), "DoctorId", "Nombre");
            return View(cita);
        }

        // GET: Paciente/ReprogramarCita/5
        public ActionResult ReprogramarCita(int id)
        {
            var cita = dal.ObtenerCitaPorId(id);
            if (cita == null || cita.Estado != "Programada")
            {
                TempData["Error"] = "No se puede reprogramar esta cita";
                return RedirectToAction("Index");
            }

            ViewBag.Doctores = new SelectList(dal.ObtenerDoctores(), "DoctorId", "Nombre", cita.DoctorId);
            return View(cita);
        }

        // POST: Paciente/ReprogramarCita/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReprogramarCita(Cita cita)
        {
            if (ModelState.IsValid)
            {
                if (dal.ActualizarCita(cita))
                {
                    TempData["Mensaje"] = "Cita reprogramada exitosamente";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Error al reprogramar la cita");
            }

            ViewBag.Doctores = new SelectList(dal.ObtenerDoctores(), "DoctorId", "Nombre", cita.DoctorId);
            return View(cita);
        }

        // POST: Paciente/CancelarCita/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelarCita(int id)
        {
            if (dal.ActualizarEstadoCita(id, "Cancelada"))
            {
                TempData["Mensaje"] = "Cita cancelada exitosamente";
            }
            else
            {
                TempData["Error"] = "Error al cancelar la cita";
            }

            return RedirectToAction("Index");
        }

        // POST: Paciente/PagarCita/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PagarCita(int id)
        {
            if (dal.MarcarCitaComoPagada(id))
            {
                TempData["Mensaje"] = "Cita pagada exitosamente";
            }
            else
            {
                TempData["Error"] = "Error al procesar el pago";
            }

            return RedirectToAction("Index");
        }
    }
}