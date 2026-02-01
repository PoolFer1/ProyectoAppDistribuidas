using Microsoft.AspNetCore.Mvc;
using ProyectoP2.Web.Models;
using System.Text;
using System.Text.Json;

namespace ProyectoP2.Web.Controllers
{
    public class CajasController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly IConfiguration _configuration;

        public CajasController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("MiApi");
            _configuration = configuration;
            _apiUrl = "Cajas";
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync(_apiUrl);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var cajas = JsonSerializer.Deserialize<List<CajaDiaria>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(cajas);
            }
            return View(new List<CajaDiaria>());
        }

        public async Task<IActionResult> Abrir()
        {
            // Cargar cuentas bancarias
            var response = await _httpClient.GetAsync("CuentasBancarias");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var cuentas = JsonSerializer.Deserialize<List<CuentaBancaria>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                ViewBag.Cuentas = cuentas;
            }

            return View(new CajaDiaria { UsuarioResponsable = User.Identity?.Name ?? "Admin" });
        }

        [HttpPost]
        public async Task<IActionResult> Abrir(CajaDiaria caja)
        {
            if (!ModelState.IsValid)
            {
                var cuentasResponse = await _httpClient.GetAsync("CuentasBancarias");
                if (cuentasResponse.IsSuccessStatusCode)
                {
                    var cuentasContent = await cuentasResponse.Content.ReadAsStringAsync();
                    var cuentas = JsonSerializer.Deserialize<List<CuentaBancaria>>(cuentasContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    ViewBag.Cuentas = cuentas;
                }
                return View(caja);
            }

            var json = JsonSerializer.Serialize(caja);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_apiUrl}/abrir", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Caja abierta exitosamente";
                return RedirectToAction(nameof(Index));
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", errorContent);
            
            var cuentasResponse2 = await _httpClient.GetAsync("CuentasBancarias");
            if (cuentasResponse2.IsSuccessStatusCode)
            {
                var cuentasContent2 = await cuentasResponse2.Content.ReadAsStringAsync();
                var cuentas = JsonSerializer.Deserialize<List<CuentaBancaria>>(cuentasContent2, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                ViewBag.Cuentas = cuentas;
            }
            
            return View(caja);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var caja = JsonSerializer.Deserialize<CajaDiaria>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(caja);
            }
            return NotFound();
        }

        public async Task<IActionResult> Cerrar(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var caja = JsonSerializer.Deserialize<CajaDiaria>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (caja.Estado == "CERRADA")
                {
                    TempData["Error"] = "La caja ya está cerrada";
                    return RedirectToAction(nameof(Index));
                }
                
                return View(caja);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Cerrar(int id, decimal montoDepositado)
        {
            var json = JsonSerializer.Serialize(montoDepositado);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_apiUrl}/{id}/cerrar", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Caja cerrada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Error al cerrar la caja";
            return RedirectToAction(nameof(Detalle), new { id });
        }
    }
}
