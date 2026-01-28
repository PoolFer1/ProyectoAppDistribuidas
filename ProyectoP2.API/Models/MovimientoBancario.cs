using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.API.Models
{
    [Table("movimientos_bancarios")]
    public class MovimientoBancario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CuentaBancariaId { get; set; }

        [Required]
        public string TipoMovimiento { get; set; } // INGRESO, EGRESO

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        [Required]
        public string Concepto { get; set; }

        public string? ReferenciaFactura { get; set; }

        public DateTime FechaMovimiento { get; set; } = DateTime.Now;

        public string? UsuarioResponsable { get; set; }

        // Navegación
        [ForeignKey("CuentaBancariaId")]
        public virtual CuentaBancaria? CuentaBancaria { get; set; }
    }
}
