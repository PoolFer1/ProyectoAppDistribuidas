using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;
using System.Text;

namespace ProyectoP2.Web.Controllers
{
    public class MovimientosBancariosController : Controller
    {
        private readonly HttpClient _client;

        public MovimientosBancariosController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        public async Task<IActionResult> Index(string busqueda, int? cuentaId)
        {
            List<MovimientoBancario> lista = new List<MovimientoBancario>();
            var response = await _client.GetAsync("MovimientosBancarios");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<MovimientoBancario>>(json)!;
            }

            // Filtrar por cuenta si se seleccionó
            if (cuentaId.HasValue && cuentaId.Value > 0)
            {
                lista = lista.Where(m => m.CuentaBancariaId == cuentaId.Value).ToList();
            }

            // Filtrar por búsqueda
            if (!string.IsNullOrEmpty(busqueda))
            {
                busqueda = busqueda.ToLower();
                lista = lista.Where(m =>
                    (m.Concepto != null && m.Concepto.ToLower().Contains(busqueda)) ||
                    (m.TipoMovimiento != null && m.TipoMovimiento.ToLower().Contains(busqueda))
                ).ToList();
            }

            // Calcular totales
            ViewData["TotalIngresos"] = lista.Where(m => m.TipoMovimiento == "INGRESO").Sum(m => m.Monto);
            ViewData["TotalEgresos"] = lista.Where(m => m.TipoMovimiento == "EGRESO").Sum(m => m.Monto);
            ViewData["BusquedaActual"] = busqueda;
            ViewData["CuentaSeleccionada"] = cuentaId;

            // Cargar lista de cuentas para el filtro
            await CargarCuentas();

            return View(lista);
        }

        public async Task<IActionResult> Create()
        {
            await CargarCuentas();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(MovimientoBancario movimiento)
        {
            if (movimiento.FechaMovimiento == default)
                movimiento.FechaMovimiento = DateTime.Now;

            if (string.IsNullOrEmpty(movimiento.UsuarioResponsable))
                movimiento.UsuarioResponsable = "Admin";

            if (ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(movimiento);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("MovimientosBancarios", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Error: {error}");
                }
            }

            await CargarCuentas();
            return View(movimiento);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"MovimientosBancarios/{id}");
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCuentas()
        {
            var cuentas = new List<CuentaBancaria>();
            try
            {
                var response = await _client.GetAsync("CuentasBancarias");
                if (response.IsSuccessStatusCode)
                    cuentas = JsonConvert.DeserializeObject<List<CuentaBancaria>>(await response.Content.ReadAsStringAsync())!;
            }
            catch { }

            ViewBag.ListaCuentas = new SelectList(cuentas, "Id", "NombreBanco");
        }
    }
}
