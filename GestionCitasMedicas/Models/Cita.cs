using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GestionCitasMedicas.Models
{
    public class Cita
    {
        public int CitaId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un paciente")]
        public int PacienteId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un doctor")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "La fecha y hora son requeridas")]
        public DateTime FechaHora { get; set; }

        [StringLength(500)]
        public string Motivo { get; set; }

        public string Estado { get; set; }

        [Range(0, 1000000, ErrorMessage = "Monto no válido")]
        public decimal? MontoPagar { get; set; }

        public bool Pagada { get; set; }

        // Propiedades de navegación para mostrar datos
        public string NombrePaciente { get; set; }
        public string NombreDoctor { get; set; }
        public string EspecialidadDoctor { get; set; }
    }
}