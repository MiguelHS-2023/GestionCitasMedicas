using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GestionCitasMedicas.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La especialidad es requerida")]
        [StringLength(100)]
        public string Especialidad { get; set; }

        [Required(ErrorMessage = "La edad es requerida")]
        [Range(25, 80, ErrorMessage = "Edad debe estar entre 25 y 80")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "Correo no válido")]
        public string Correo { get; set; }

        [Phone(ErrorMessage = "Teléfono no válido")]
        public string Telefono { get; set; }

        public string Estado { get; set; }
    }
}