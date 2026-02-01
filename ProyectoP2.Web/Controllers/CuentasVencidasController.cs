using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;

namespace ProyectoP2.Web.Controllers
{
    public class CuentasVencidasController : Controller
    {
        private readonly HttpClient _client;

        public CuentasVencidasController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        public async Task<IActionResult> Index()
        {
            var cuentasVencidas = new List<CuentaVencidaDto>();

            try
            {
                var response = await _client.GetAsync("CuentasVencidas");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    cuentasVencidas = JsonConvert.DeserializeObject<List<CuentaVencidaDto>>(json) ?? new List<CuentaVencidaDto>();
                }
                else
                {
                    TempData["Error"] = "Error al cargar cuentas vencidas desde la API";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
            }

            return View(cuentasVencidas);
        }

        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                // Obtener la cuenta por cobrar
                var responseCuenta = await _client.GetAsync($"CuentasPorCobrar/{id}");
                if (!responseCuenta.IsSuccessStatusCode)
                {
                    TempData["Error"] = "No se encontró la cuenta";
                    return RedirectToAction("Index");
                }

                var jsonCuenta = await responseCuenta.Content.ReadAsStringAsync();
                var cuenta = JsonConvert.DeserializeObject<CuentaPorCobrar>(jsonCuenta);

                // Cargar cobradores
                var responseCobradores = await _client.GetAsync("Cobradores");
                var cobradores = new List<Cobrador>();
                if (responseCobradores.IsSuccessStatusCode)
                {
                    var jsonCobradores = await responseCobradores.Content.ReadAsStringAsync();
                    cobradores = JsonConvert.DeserializeObject<List<Cobrador>>(jsonCobradores) ?? new List<Cobrador>();
                }

                ViewBag.Cobradores = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                    cobradores.Where(c => c.Estado == "ACTIVO"), 
                    "Id", 
                    "NombreCompleto",
                    cuenta.CobradorId
                );

                return View(cuenta);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, int? CobradorId)
        {
            try
            {
                var data = new { CobradorId = CobradorId };
                var json = JsonConvert.SerializeObject(data);
                var content = new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _client.PutAsync($"CuentasPorCobrar/{id}/asignar-cobrador", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Mensaje"] = "Cobrador asignado exitosamente";
                }
                else
                {
                    TempData["Error"] = "Error al asignar el cobrador";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalle(int id)
        {
            try
            {
                var response = await _client.GetAsync($"CuentasVencidas/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var cuenta = JsonConvert.DeserializeObject<dynamic>(json);
                    return View(cuenta);
                }
                else
                {
                    TempData["Error"] = "No se encontró la cuenta vencida";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Estadisticas()
        {
            try
            {
                var response = await _client.GetAsync("CuentasVencidas/estadisticas");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var estadisticas = JsonConvert.DeserializeObject<dynamic>(json);
                    return View(estadisticas);
                }
                else
                {
                    TempData["Error"] = "Error al cargar estadísticas";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
