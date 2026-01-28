using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.API.Models
{
    [Table("cuentas_bancarias")]
    public class CuentaBancaria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NombreBanco { get; set; }

        [Required]
        public string NumeroCuenta { get; set; }

        [Required]
        public string TipoCuenta { get; set; } // Ahorro, Corriente

        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoActual { get; set; } = 0;

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public string? Observaciones { get; set; }
    }
}
