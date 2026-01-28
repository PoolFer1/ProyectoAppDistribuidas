using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;

namespace ProyectoP2.Web.Controllers
{
    public class CuentasPorCobrarController : Controller
    {
        private readonly HttpClient _client;

        public CuentasPorCobrarController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        public async Task<IActionResult> Index(string estado = "", string busqueda = "", DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            List<CuentaPorCobrar> lista = new List<CuentaPorCobrar>();
            var response = await _client.GetAsync("CuentasPorCobrar");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<CuentaPorCobrar>>(json)!;
            }

            // Filtrar por estado si se especifica
            if (!string.IsNullOrEmpty(estado) && estado != "TODAS")
            {
                lista = lista.Where(c => c.Estado == estado).ToList();
            }

            // Filtrar por búsqueda (cliente o número de factura)
            if (!string.IsNullOrEmpty(busqueda))
            {
                lista = lista.Where(c => 
                    (c.Cliente?.NombreCompleto?.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Factura?.NumeroFactura?.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ?? false)
                ).ToList();
            }

            // Filtrar por rango de fechas
            if (fechaDesde.HasValue)
            {
                lista = lista.Where(c => c.FechaEmision.Date >= fechaDesde.Value.Date).ToList();
            }

            if (fechaHasta.HasValue)
            {
                lista = lista.Where(c => c.FechaEmision.Date <= fechaHasta.Value.Date).ToList();
            }

            // Calcular totales
            ViewData["TotalPendiente"] = lista.Where(c => c.Estado == "PENDIENTE").Sum(c => c.SaldoPendiente);
            ViewData["TotalPagado"] = lista.Sum(c => c.MontoPagado);
            ViewData["TotalGeneral"] = lista.Sum(c => c.MontoTotal);
            ViewData["CuentasPendientes"] = lista.Count(c => c.Estado == "PENDIENTE");
            ViewData["CuentasPagadas"] = lista.Count(c => c.Estado == "PAGADA");
            ViewData["EstadoFiltro"] = estado;
            ViewData["Busqueda"] = busqueda;
            ViewData["FechaDesde"] = fechaDesde?.ToString("yyyy-MM-dd");
            ViewData["FechaHasta"] = fechaHasta?.ToString("yyyy-MM-dd");

            return View(lista);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            CuentaPorCobrar? cuenta = null;
            var response = await _client.GetAsync($"CuentasPorCobrar/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                cuenta = JsonConvert.DeserializeObject<CuentaPorCobrar>(json);
            }

            if (cuenta == null)
            {
                return NotFound();
            }

            return View(cuenta);
        }

        public async Task<IActionResult> Vencidas()
        {
            List<CuentaPorCobrar> lista = new List<CuentaPorCobrar>();
            var response = await _client.GetAsync("CuentasPorCobrar");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<CuentaPorCobrar>>(json)!;
            }

            // Filtrar solo cuentas pendientes y vencidas
            var hoy = DateTime.Now;
            var vencidas = lista.Where(c => c.Estado == "PENDIENTE" && c.FechaVencimiento.HasValue && c.FechaVencimiento.Value < hoy)
                               .OrderBy(c => c.FechaVencimiento)
                               .ToList();

            // Clasificar por antigüedad
            ViewData["Vencidas0_30"] = vencidas.Where(c => (hoy - c.FechaVencimiento!.Value).Days <= 30).Sum(c => c.SaldoPendiente);
            ViewData["Vencidas31_60"] = vencidas.Where(c => (hoy - c.FechaVencimiento!.Value).Days > 30 && (hoy - c.FechaVencimiento.Value).Days <= 60).Sum(c => c.SaldoPendiente);
            ViewData["Vencidas61_90"] = vencidas.Where(c => (hoy - c.FechaVencimiento!.Value).Days > 60 && (hoy - c.FechaVencimiento.Value).Days <= 90).Sum(c => c.SaldoPendiente);
            ViewData["Vencidas90_Mas"] = vencidas.Where(c => (hoy - c.FechaVencimiento!.Value).Days > 90).Sum(c => c.SaldoPendiente);
            ViewData["TotalVencido"] = vencidas.Sum(c => c.SaldoPendiente);
            ViewData["CantidadVencidas"] = vencidas.Count;

            return View(vencidas);
        }
    }
}
