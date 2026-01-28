using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;
using System.Text;

namespace ProyectoP2.Web.Controllers
{
    public class MetodosPagoController : Controller
    {
        private readonly HttpClient _client;

        public MetodosPagoController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        public async Task<IActionResult> Index(string busqueda)
        {
            List<MetodoPago> lista = new List<MetodoPago>();
            var response = await _client.GetAsync("MetodosPago");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<MetodoPago>>(json)!;
            }

            if (!string.IsNullOrEmpty(busqueda))
            {
                busqueda = busqueda.ToLower();
                lista = lista.Where(m =>
                    (m.Nombre != null && m.Nombre.ToLower().Contains(busqueda))
                ).ToList();
            }

            ViewData["BusquedaActual"] = busqueda;
            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(MetodoPago metodo)
        {
            if (metodo.FechaCreacion == default)
                metodo.FechaCreacion = DateTime.Now;

            if (ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(metodo);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await _client.PostAsync("MetodosPago", content);
                return RedirectToAction(nameof(Index));
            }
            return View(metodo);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var response = await _client.GetAsync($"MetodosPago/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var metodo = JsonConvert.DeserializeObject<MetodoPago>(json);
                return View(metodo);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, MetodoPago metodo)
        {
            if (id != metodo.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(metodo);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PutAsync($"MetodosPago/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(metodo);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"MetodosPago/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
