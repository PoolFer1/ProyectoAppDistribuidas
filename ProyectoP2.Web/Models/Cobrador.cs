using System.ComponentModel.DataAnnotations;

namespace ProyectoP2.Web.Models
{
    public class Cobrador
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; }

        [Display(Name = "Cédula")]
        public string? Cedula { get; set; }

        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string? Email { get; set; }

        [Display(Name = "Zona Asignada")]
        public string? ZonaAsignada { get; set; }

        [Display(Name = "Comisión %")]
        [Range(0, 100, ErrorMessage = "La comisión debe estar entre 0 y 100")]
        public decimal Comision { get; set; } = 0;

        public string Estado { get; set; } = "ACTIVO";

        public DateTime FechaRegistro { get; set; }
    }
}
