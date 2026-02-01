using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CajaEstadoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CajaEstadoController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("verificar")]
        public async Task<ActionResult<bool>> VerificarCajaAbierta()
        {
            var cajaAbierta = await _context.CajasDiarias
                .AnyAsync(c => c.Estado == "ABIERTA");

            return Ok(cajaAbierta);
        }

        [HttpGet("abierta")]
        public async Task<ActionResult<object>> GetCajaAbierta()
        {
            var caja = await _context.CajasDiarias
                .Include(c => c.CuentaBancaria)
                .FirstOrDefaultAsync(c => c.Estado == "ABIERTA");

            if (caja == null)
            {
                return Ok(new { hayAbierta = false });
            }

            return Ok(new
            {
                hayAbierta = true,
                cajaId = caja.Id,
                fecha = caja.Fecha,
                responsable = caja.UsuarioResponsable
            });
        }
    }
}
