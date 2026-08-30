using Microsoft.AspNetCore.Mvc;
using MediaFlow.WEB.Filters;
using MediaFlow.WEB.Services;

namespace MediaFlow.WEB.Controllers
{
    [SesionActiva]
    public class HomeController : Controller
    {
        private readonly IApiClient _apiClient;

        public HomeController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                ViewBag.CantidadProducciones = (await _apiClient.GetProduccionesAsync()).Count;
                ViewBag.CantidadProyectos = (await _apiClient.GetProyectosAsync()).Count;
                ViewBag.CantidadEscenas = (await _apiClient.GetEscenasAsync()).Count;
            }
            catch (ApiException)
            {
                // Si la API no responde, el dashboard igual se muestra, solo sin los contadores.
                ViewBag.CantidadProducciones = 0;
                ViewBag.CantidadProyectos = 0;
                ViewBag.CantidadEscenas = 0;
            }

            return View();
        }

        public IActionResult Error() => View();
    }
}
