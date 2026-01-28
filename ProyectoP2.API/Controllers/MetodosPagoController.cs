using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MetodosPagoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MetodosPagoController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MetodoPago>>> GetMetodosPago()
        {
            return await _context.MetodosPago.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MetodoPago>> GetMetodoPago(int id)
        {
            var metodo = await _context.MetodosPago.FindAsync(id);
            if (metodo == null) return NotFound();
            return metodo;
        }

        [HttpPost]
        public async Task<ActionResult<MetodoPago>> PostMetodoPago(MetodoPago metodo)
        {
            if (metodo.FechaCreacion == default) metodo.FechaCreacion = DateTime.Now;

            _context.MetodosPago.Add(metodo);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetMetodoPago", new { id = metodo.Id }, metodo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMetodoPago(int id, MetodoPago metodo)
        {
            if (id != metodo.Id) return BadRequest();
            _context.Entry(metodo).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!_context.MetodosPago.Any(e => e.Id == id)) return NotFound(); else throw; }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMetodoPago(int id)
        {
            var metodo = await _context.MetodosPago.FindAsync(id);
            if (metodo == null) return NotFound();
            _context.MetodosPago.Remove(metodo);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
