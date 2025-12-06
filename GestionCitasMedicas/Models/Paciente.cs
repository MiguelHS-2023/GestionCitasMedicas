using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GestionCitasMedicas.Models
{
    public class Paciente
    {
        public int PacienteId { get; set; }
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La edad es requerida")]
        [Range(0, 120, ErrorMessage = "Edad debe estar entre 0 y 120")]
        public int Edad { get; set; }

        [StringLength(200)]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "Correo no válido")]
        public string Correo { get; set; }

        [Phone(ErrorMessage = "Teléfono no válido")]
        public string Telefono { get; set; }
    }
}