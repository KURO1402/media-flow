using Microsoft.AspNetCore.Mvc;
using MediaFlow.WEB.Filters;
using MediaFlow.WEB.Models;
using MediaFlow.WEB.Services;

namespace MediaFlow.WEB.Controllers
{
    [SesionActiva]
    public class ProduccionesController : Controller
    {
        private readonly IApiClient _apiClient;

        public ProduccionesController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            var producciones = await _apiClient.GetProduccionesAsync();
            return View(producciones);
        }

        public async Task<IActionResult> Details(int id)
        {
            var produccion = await _apiClient.GetProduccionAsync(id);
            if (produccion is null) return NotFound();
            return View(produccion);
        }

        public IActionResult Create() => View(new ProduccionCreateDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProduccionCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _apiClient.CreateProduccionAsync(dto);
                TempData["Mensaje"] = "Producción creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var produccion = await _apiClient.GetProduccionAsync(id);
            if (produccion is null) return NotFound();

            var dto = new ProduccionCreateDto
            {
                Nombre = produccion.Nombre,
                Descripcion = produccion.Descripcion,
                FechaInicio = produccion.FechaInicio,
                FechaFin = produccion.FechaFin
            };

            ViewBag.Id = id;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProduccionCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                return View(dto);
            }

            try
            {
                await _apiClient.UpdateProduccionAsync(id, dto);
                TempData["Mensaje"] = "Producción actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Id = id;
                return View(dto);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var produccion = await _apiClient.GetProduccionAsync(id);
            if (produccion is null) return NotFound();
            return View(produccion);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _apiClient.DeleteProduccionAsync(id);
                TempData["Mensaje"] = "Producción eliminada correctamente.";
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
