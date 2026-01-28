using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Producto> Productos { get; set; }

        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }

        public DbSet<Cliente> Clientes { get; set; }
        
        public DbSet<MetodoPago> MetodosPago { get; set; }
        
        public DbSet<CuentaBancaria> CuentasBancarias { get; set; }
        
        public DbSet<MovimientoBancario> MovimientosBancarios { get; set; }
        
        public DbSet<Factura> Facturas { get; set; }
        
        public DbSet<DetalleFactura> DetallesFactura { get; set; }
        
        public DbSet<CuentaPorCobrar> CuentasPorCobrar { get; set; }
        
        public DbSet<Pago> Pagos { get; set; }
    }
}