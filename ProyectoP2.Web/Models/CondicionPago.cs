using System.ComponentModel.DataAnnotations;

namespace ProyectoP2.Web.Models
{
    public class CondicionPago
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Los días son requeridos")]
        [Display(Name = "Días")]
        public int Dias { get; set; }

        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; }
    }
}
