using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Models.ViewModels
{
    public class CrearDoctorViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es requerido")]
        public string Username { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La especialidad es requerida")]
        public string Especialidad { get; set; }

        [Required(ErrorMessage = "La edad es requerida")]
        [Range(25, 80)]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress]
        public string Correo { get; set; }

        [Phone]
        public string Telefono { get; set; }
    }
}