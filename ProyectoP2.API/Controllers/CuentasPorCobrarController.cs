using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuentasPorCobrarController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CuentasPorCobrarController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CuentaPorCobrar>>> GetCuentasPorCobrar()
        {
            return await _context.CuentasPorCobrar
                .Include(c => c.Cliente)
                .Include(c => c.Factura)
                .Include(c => c.Pagos)
                .OrderByDescending(c => c.FechaEmision)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CuentaPorCobrar>> GetCuentaPorCobrar(int id)
        {
            var cuenta = await _context.CuentasPorCobrar
                .Include(c => c.Cliente)
                .Include(c => c.Factura)
                .Include(c => c.Pagos)
                    .ThenInclude(p => p.MetodoPago)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cuenta == null) return NotFound();
            return cuenta;
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult<IEnumerable<CuentaPorCobrar>>> GetCuentasPorCliente(int clienteId)
        {
            return await _context.CuentasPorCobrar
                .Include(c => c.Factura)
                .Include(c => c.Pagos)
                .Where(c => c.ClienteId == clienteId)
                .OrderByDescending(c => c.FechaEmision)
                .ToListAsync();
        }
    }
}
