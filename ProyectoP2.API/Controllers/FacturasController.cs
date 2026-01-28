using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FacturasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Factura>>> GetFacturas()
        {
            return await _context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.DetallesFactura)
                    .ThenInclude(d => d.Producto)
                .OrderByDescending(f => f.FechaEmision)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Factura>> GetFactura(int id)
        {
            var factura = await _context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.DetallesFactura)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura == null) return NotFound();
            return factura;
        }

        [HttpPost]
        public async Task<ActionResult<Factura>> PostFactura(Factura factura)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Validar que el cliente exista
                var cliente = await _context.Clientes.FindAsync(factura.ClienteId);
                if (cliente == null)
                    return NotFound("Cliente no encontrado");

                // 2. Generar número de factura si no viene
                if (string.IsNullOrEmpty(factura.NumeroFactura))
                {
                    var ultimaFactura = await _context.Facturas
                        .OrderByDescending(f => f.Id)
                        .FirstOrDefaultAsync();
                    
                    var numeroSecuencial = (ultimaFactura?.Id ?? 0) + 1;
                    factura.NumeroFactura = $"FAC-{numeroSecuencial:D6}";
                }

                // 3. Procesar cada detalle de la factura
                if (factura.DetallesFactura == null || !factura.DetallesFactura.Any())
                    return BadRequest("La factura debe tener al menos un producto");

                decimal subtotalCalculado = 0;

                foreach (var detalle in factura.DetallesFactura)
                {
                    // Validar producto y stock
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto == null)
                        return NotFound($"Producto con ID {detalle.ProductoId} no encontrado");

                    if (producto.StockActual < detalle.Cantidad)
                        return BadRequest($"Stock insuficiente para {producto.Nombre}. Disponible: {producto.StockActual}");

                    // Calcular subtotal del detalle
                    detalle.PrecioUnitario = producto.PrecioVenta;
                    detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                    subtotalCalculado += detalle.Subtotal;

                    // Reducir stock del producto
                    producto.StockActual -= detalle.Cantidad;

                    // Crear movimiento de inventario (SALIDA)
                    var movimiento = new MovimientoInventario
                    {
                        ProductoId = producto.Id,
                        TipoMovimiento = "SALIDA",
                        Cantidad = detalle.Cantidad,
                        Motivo = $"Venta - Factura {factura.NumeroFactura}",
                        FechaMovimiento = DateTime.Now,
                        UsuarioResponsable = factura.UsuarioCreador ?? "Sistema"
                    };
                    _context.MovimientosInventario.Add(movimiento);
                }

                // 4. Calcular totales de la factura
                factura.Subtotal = subtotalCalculado;
                factura.Total = factura.Subtotal + factura.Impuesto;
                factura.FechaEmision = DateTime.Now;
                factura.Estado = "PENDIENTE";

                // 5. Guardar la factura
                _context.Facturas.Add(factura);
                await _context.SaveChangesAsync();

                // 6. Crear cuenta por cobrar automáticamente
                var cuentaPorCobrar = new CuentaPorCobrar
                {
                    FacturaId = factura.Id,
                    ClienteId = factura.ClienteId,
                    FechaEmision = factura.FechaEmision,
                    FechaVencimiento = factura.FechaEmision.AddDays(30), // 30 días de plazo
                    MontoTotal = factura.Total,
                    MontoPagado = 0,
                    SaldoPendiente = factura.Total,
                    Estado = "PENDIENTE"
                };
                _context.CuentasPorCobrar.Add(cuentaPorCobrar);
                await _context.SaveChangesAsync();

                // 7. Confirmar transacción
                await transaction.CommitAsync();

                return CreatedAtAction("GetFactura", new { id = factura.Id }, factura);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Error al crear la factura: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFactura(int id, Factura factura)
        {
            if (id != factura.Id) return BadRequest();

            // Solo permitir actualizar el estado y observaciones
            var facturaExistente = await _context.Facturas.FindAsync(id);
            if (facturaExistente == null) return NotFound();

            facturaExistente.Estado = factura.Estado;
            facturaExistente.Observaciones = factura.Observaciones;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFactura(int id)
        {
            var factura = await _context.Facturas
                .Include(f => f.DetallesFactura)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura == null) return NotFound();

            if (factura.Estado == "PAGADA")
                return BadRequest("No se puede eliminar una factura pagada");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Eliminar cuenta por cobrar asociada
                var cuentaPorCobrar = await _context.CuentasPorCobrar
                    .FirstOrDefaultAsync(c => c.FacturaId == id);
                if (cuentaPorCobrar != null)
                    _context.CuentasPorCobrar.Remove(cuentaPorCobrar);

                // Restaurar stock de productos
                foreach (var detalle in factura.DetallesFactura!)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null)
                    {
                        producto.StockActual += detalle.Cantidad;

                        // Crear movimiento de inventario de devolución
                        var movimiento = new MovimientoInventario
                        {
                            ProductoId = producto.Id,
                            TipoMovimiento = "ENTRADA",
                            Cantidad = detalle.Cantidad,
                            Motivo = $"Anulación de factura {factura.NumeroFactura}",
                            FechaMovimiento = DateTime.Now,
                            UsuarioResponsable = "Sistema"
                        };
                        _context.MovimientosInventario.Add(movimiento);
                    }
                }

                _context.Facturas.Remove(factura);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return NoContent();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
