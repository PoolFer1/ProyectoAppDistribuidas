using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.API.Models
{
    [Table("cobradores")]
    public class Cobrador
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NombreCompleto { get; set; }

        public string? Cedula { get; set; }

        public string? Telefono { get; set; }

        public string? Email { get; set; }

        public string? ZonaAsignada { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal Comision { get; set; } = 0;

        public string Estado { get; set; } = "ACTIVO";

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
