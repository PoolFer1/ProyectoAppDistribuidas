using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;

namespace ProyectoP2.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly HttpClient _client;

        public DashboardController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel();

            try
            {
                // Obtener cuentas por cobrar
                var responseCuentas = await _client.GetAsync("CuentasPorCobrar");
                if (responseCuentas.IsSuccessStatusCode)
                {
                    var jsonCuentas = await responseCuentas.Content.ReadAsStringAsync();
                    var cuentas = JsonConvert.DeserializeObject<List<CuentaPorCobrar>>(jsonCuentas)!;
                    
                    viewModel.TotalPendienteCobrar = cuentas.Where(c => c.Estado == "PENDIENTE").Sum(c => c.SaldoPendiente);
                    viewModel.CuentasPendientes = cuentas.Count(c => c.Estado == "PENDIENTE");
                    viewModel.CuentasVencidas = cuentas.Count(c => c.Estado == "PENDIENTE" && c.FechaVencimiento.HasValue && c.FechaVencimiento.Value < DateTime.Now);
                }

                // Obtener productos
                var responseProductos = await _client.GetAsync("Productos");
                if (responseProductos.IsSuccessStatusCode)
                {
                    var jsonProductos = await responseProductos.Content.ReadAsStringAsync();
                    var productos = JsonConvert.DeserializeObject<List<Producto>>(jsonProductos)!;
                    
                    viewModel.ProductosTotales = productos.Count;
                    viewModel.ProductosBajoStock = productos.Count(p => p.StockActual < 10);
                    viewModel.ValorTotalInventario = productos.Sum(p => p.StockActual * p.PrecioCosto);
                }

                // Obtener facturas del mes actual
                var responseFacturas = await _client.GetAsync("Facturas");
                if (responseFacturas.IsSuccessStatusCode)
                {
                    var jsonFacturas = await responseFacturas.Content.ReadAsStringAsync();
                    var facturas = JsonConvert.DeserializeObject<List<Factura>>(jsonFacturas)!;
                    
                    var primerDiaMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    var facturasDelMes = facturas.Where(f => f.FechaEmision >= primerDiaMes).ToList();
                    
                    viewModel.VentasDelMes = facturasDelMes.Sum(f => f.Total);
                    viewModel.FacturasDelMes = facturasDelMes.Count;
                    viewModel.PromedioVentaDiaria = viewModel.VentasDelMes / DateTime.Now.Day;

                    // Últimas 5 facturas
                    viewModel.UltimasFacturas = facturas.OrderByDescending(f => f.FechaEmision).Take(5).ToList();
                }

                // Obtener cuentas bancarias
                var responseBancos = await _client.GetAsync("CuentasBancarias");
                if (responseBancos.IsSuccessStatusCode)
                {
                    var jsonBancos = await responseBancos.Content.ReadAsStringAsync();
                    var bancos = JsonConvert.DeserializeObject<List<CuentaBancaria>>(jsonBancos)!;
                    
                    viewModel.SaldoTotalBancos = bancos.Where(b => b.Activo).Sum(b => b.SaldoActual);
                    viewModel.CuentasBancarias = bancos.Where(b => b.Activo).ToList();
                }

                // Obtener clientes
                var responseClientes = await _client.GetAsync("Clientes");
                if (responseClientes.IsSuccessStatusCode)
                {
                    var jsonClientes = await responseClientes.Content.ReadAsStringAsync();
                    var clientes = JsonConvert.DeserializeObject<List<Cliente>>(jsonClientes)!;
                    viewModel.TotalClientes = clientes.Count;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar el dashboard: {ex.Message}";
            }

            return View(viewModel);
        }
    }

    // ViewModel para el Dashboard
    public class DashboardViewModel
    {
        // Ventas
        public decimal VentasDelMes { get; set; }
        public int FacturasDelMes { get; set; }
        public decimal PromedioVentaDiaria { get; set; }

        // Cuentas por Cobrar
        public decimal TotalPendienteCobrar { get; set; }
        public int CuentasPendientes { get; set; }
        public int CuentasVencidas { get; set; }

        // Inventario
        public int ProductosTotales { get; set; }
        public int ProductosBajoStock { get; set; }
        public decimal ValorTotalInventario { get; set; }

        // Bancos
        public decimal SaldoTotalBancos { get; set; }
        public List<CuentaBancaria> CuentasBancarias { get; set; } = new();

        // Clientes
        public int TotalClientes { get; set; }

        // Datos para listas
        public List<Factura> UltimasFacturas { get; set; } = new();
    }
}
