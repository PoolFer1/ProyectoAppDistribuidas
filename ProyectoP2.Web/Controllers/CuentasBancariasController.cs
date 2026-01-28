using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;
using System.Text;

namespace ProyectoP2.Web.Controllers
{
    public class CuentasBancariasController : Controller
    {
        private readonly HttpClient _client;

        public CuentasBancariasController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        public async Task<IActionResult> Index(string busqueda)
        {
            List<CuentaBancaria> lista = new List<CuentaBancaria>();
            var response = await _client.GetAsync("CuentasBancarias");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<CuentaBancaria>>(json)!;
            }

            if (!string.IsNullOrEmpty(busqueda))
            {
                busqueda = busqueda.ToLower();
                lista = lista.Where(c =>
                    (c.NombreBanco != null && c.NombreBanco.ToLower().Contains(busqueda)) ||
                    (c.NumeroCuenta != null && c.NumeroCuenta.ToLower().Contains(busqueda))
                ).ToList();
            }

            ViewData["BusquedaActual"] = busqueda;
            
            // Calcular total de saldos
            ViewData["TotalSaldos"] = lista.Sum(c => c.SaldoActual);
            
            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CuentaBancaria cuenta)
        {
            if (cuenta.FechaCreacion == default)
                cuenta.FechaCreacion = DateTime.Now;

            if (ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(cuenta);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await _client.PostAsync("CuentasBancarias", content);
                return RedirectToAction(nameof(Index));
            }
            return View(cuenta);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var response = await _client.GetAsync($"CuentasBancarias/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var cuenta = JsonConvert.DeserializeObject<CuentaBancaria>(json);
                return View(cuenta);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CuentaBancaria cuenta)
        {
            if (id != cuenta.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(cuenta);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PutAsync($"CuentasBancarias/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(cuenta);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"CuentasBancarias/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
