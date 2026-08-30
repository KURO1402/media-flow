using Microsoft.AspNetCore.Mvc;
using MediaFlow.WEB.Filters;
using MediaFlow.WEB.Models;
using MediaFlow.WEB.Services;

namespace MediaFlow.WEB.Controllers
{
    [SesionActiva]
    public class LocacionesController : Controller
    {
        private readonly IApiClient _apiClient;

        public LocacionesController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            var locaciones = await _apiClient.GetLocacionesAsync();
            return View(locaciones);
        }

        public IActionResult Create() => View(new LocacionCreateDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LocacionCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _apiClient.CreateLocacionAsync(dto);
                TempData["Mensaje"] = "Locación creada correctamente.";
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
            var locacion = await _apiClient.GetLocacionAsync(id);
            if (locacion is null) return NotFound();

            var dto = new LocacionCreateDto
            {
                Nombre = locacion.Nombre,
                Direccion = locacion.Direccion,
                Ciudad = locacion.Ciudad,
                Contacto = locacion.Contacto,
                TelefonoContacto = locacion.TelefonoContacto
            };

            ViewBag.Id = id;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LocacionCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                return View(dto);
            }

            try
            {
                await _apiClient.UpdateLocacionAsync(id, dto);
                TempData["Mensaje"] = "Locación actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Id = id;
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _apiClient.DeleteLocacionAsync(id);
                TempData["Mensaje"] = "Locación eliminada correctamente.";
            }
            catch (ApiException ex)
            {
                // La API devuelve 409 si la locación tiene escenas asociadas
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
