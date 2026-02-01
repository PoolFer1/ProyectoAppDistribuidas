using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CobradoresController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CobradoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cobrador>>> GetCobradores()
        {
            return await _context.Cobradores
                .Where(c => c.Estado == "ACTIVO")
                .OrderBy(c => c.NombreCompleto)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cobrador>> GetCobrador(int id)
        {
            var cobrador = await _context.Cobradores.FindAsync(id);

            if (cobrador == null)
            {
                return NotFound();
            }

            return cobrador;
        }

        [HttpPost]
        public async Task<ActionResult<Cobrador>> PostCobrador(Cobrador cobrador)
        {
            cobrador.Id = 0;
            cobrador.FechaRegistro = DateTime.Now;
            _context.Cobradores.Add(cobrador);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCobrador), new { id = cobrador.Id }, cobrador);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCobrador(int id, Cobrador cobrador)
        {
            if (id != cobrador.Id)
            {
                return BadRequest();
            }

            _context.Entry(cobrador).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Cobradores.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCobrador(int id)
        {
            var cobrador = await _context.Cobradores.FindAsync(id);
            if (cobrador == null)
            {
                return NotFound();
            }

            cobrador.Estado = "INACTIVO";
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
