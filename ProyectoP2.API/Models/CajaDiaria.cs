using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.API.Models
{
    [Table("cajas_diarias")]
    public class CajaDiaria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public string UsuarioResponsable { get; set; }

        [Required]
        public int CuentaBancariaOrigenId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoApertura { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalEfectivo { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalTarjeta { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalTransferencia { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalGeneral { get; set; } = 0;

        public string Estado { get; set; } = "ABIERTA";

        public DateTime FechaApertura { get; set; } = DateTime.Now;

        public DateTime? FechaCierre { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoDepositado { get; set; } = 0;

        public string? Observaciones { get; set; }

        // Navegación
        [ForeignKey("CuentaBancariaOrigenId")]
        public virtual CuentaBancaria? CuentaBancaria { get; set; }

        public virtual ICollection<DetalleCaja>? DetallesCaja { get; set; }
    }
}
