using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;
using System.Text;

namespace ProyectoP2.Web.Controllers
{
    public class FacturasController : Controller
    {
        private readonly HttpClient _client;

        public FacturasController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        public async Task<IActionResult> Index()
        {
            List<Factura> lista = new List<Factura>();
            var response = await _client.GetAsync("Facturas");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<Factura>>(json)!;
            }

            return View(lista);
        }

        public async Task<IActionResult> Vender()
        {
            await CargarClientes();
            await CargarProductos();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Vender([FromBody] Factura factura)
        {
            try
            {
                factura.UsuarioCreador = "Admin";
                factura.FechaEmision = DateTime.Now;

                var json = JsonConvert.SerializeObject(factura);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("Facturas", content);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Factura creada exitosamente" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = error });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> Detalle(int id)
        {
            Factura? factura = null;
            var response = await _client.GetAsync($"Facturas/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                factura = JsonConvert.DeserializeObject<Factura>(json);
            }

            return View(factura);
        }

        private async Task CargarClientes()
        {
            var clientes = new List<Cliente>();
            try
            {
                var response = await _client.GetAsync("Clientes");
                if (response.IsSuccessStatusCode)
                    clientes = JsonConvert.DeserializeObject<List<Cliente>>(await response.Content.ReadAsStringAsync())!;
            }
            catch { }

            ViewBag.Clientes = clientes;
        }

        private async Task CargarProductos()
        {
            var productos = new List<Producto>();
            try
            {
                var response = await _client.GetAsync("Productos");
                if (response.IsSuccessStatusCode)
                    productos = JsonConvert.DeserializeObject<List<Producto>>(await response.Content.ReadAsStringAsync())!;
            }
            catch { }

            ViewBag.Productos = productos;
        }
    }
}
