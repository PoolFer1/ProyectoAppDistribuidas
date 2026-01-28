using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;

namespace ProyectoP2.Web.Controllers
{
    public class ReporteSaldosController : Controller
    {
        private readonly HttpClient _client;

        public ReporteSaldosController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        public async Task<IActionResult> Index()
        {
            var cuentas = new List<CuentaBancaria>();
            var movimientos = new List<MovimientoBancario>();

            try
            {
                // Obtener cuentas bancarias
                var responseCuentas = await _client.GetAsync("CuentasBancarias");
                if (responseCuentas.IsSuccessStatusCode)
                {
                    var jsonCuentas = await responseCuentas.Content.ReadAsStringAsync();
                    cuentas = JsonConvert.DeserializeObject<List<CuentaBancaria>>(jsonCuentas)!;
                }

                // Obtener movimientos bancarios
                var responseMovimientos = await _client.GetAsync("MovimientosBancarios");
                if (responseMovimientos.IsSuccessStatusCode)
                {
                    var jsonMovimientos = await responseMovimientos.Content.ReadAsStringAsync();
                    movimientos = JsonConvert.DeserializeObject<List<MovimientoBancario>>(jsonMovimientos)!;
                }

                // Calcular estadísticas por cuenta
                foreach (var cuenta in cuentas)
                {
                    var movimientosCuenta = movimientos.Where(m => m.CuentaBancariaId == cuenta.Id).ToList();
                    
                    ViewData[$"TotalIngresos_{cuenta.Id}"] = movimientosCuenta
                        .Where(m => m.TipoMovimiento == "INGRESO")
                        .Sum(m => m.Monto);
                    
                    ViewData[$"TotalEgresos_{cuenta.Id}"] = movimientosCuenta
                        .Where(m => m.TipoMovimiento == "EGRESO")
                        .Sum(m => m.Monto);
                    
                    ViewData[$"CantidadMovimientos_{cuenta.Id}"] = movimientosCuenta.Count;
                }

                // Totales generales
                ViewData["TotalDisponible"] = cuentas.Where(c => c.Activo).Sum(c => c.SaldoActual);
                ViewData["CuentasActivas"] = cuentas.Count(c => c.Activo);
                ViewData["CuentasInactivas"] = cuentas.Count(c => !c.Activo);
                ViewData["TotalMovimientos"] = movimientos.Count;

                ViewData["MovimientosRecientes"] = movimientos
                    .OrderByDescending(m => m.FechaMovimiento)
                    .Take(10)
                    .ToList();
            }
            catch (Exception ex)
            {
                ViewData["Error"] = $"Error al obtener datos: {ex.Message}";
            }

            return View(cuentas);
        }
    }
}
