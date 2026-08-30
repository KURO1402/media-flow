using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MediaFlow.WEB.Filters;
using MediaFlow.WEB.Models;
using MediaFlow.WEB.Services;

namespace MediaFlow.WEB.Controllers
{
    [SesionActiva]
    public class EscenasController : Controller
    {
        private readonly IApiClient _apiClient;

        public EscenasController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            var escenas = await _apiClient.GetEscenasAsync();
            return View(escenas);
        }

        public async Task<IActionResult> Details(int id)
        {
            var escena = await _apiClient.GetEscenaAsync(id);
            if (escena is null) return NotFound();

            ViewBag.Asignaciones = await _apiClient.GetAsignacionesPorEscenaAsync(id);
            return View(escena);
        }

        public async Task<IActionResult> Create()
        {
            await CargarListas();
            return View(new EscenaCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EscenaCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                await CargarListas(dto.ProyectoId, dto.LocacionId);
                return View(dto);
            }

            try
            {
                await _apiClient.CreateEscenaAsync(dto);
                TempData["Mensaje"] = "Escena creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await CargarListas(dto.ProyectoId, dto.LocacionId);
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var escena = await _apiClient.GetEscenaAsync(id);
            if (escena is null) return NotFound();

            // Necesitamos el ProyectoId/LocacionId reales; como el DTO de respuesta trae solo
            // los nombres, pedimos las listas completas y buscamos el Id correspondiente.
            var proyectos = await _apiClient.GetProyectosAsync();
            var locaciones = await _apiClient.GetLocacionesAsync();

            var proyectoId = proyectos.FirstOrDefault(p => p.Nombre == escena.ProyectoNombre)?.Id ?? 0;
            var locacionId = locaciones.FirstOrDefault(l => l.Nombre == escena.LocacionNombre)?.Id ?? 0;

            var dto = new EscenaUpdateDto
            {
                NumeroEscena = escena.NumeroEscena,
                Descripcion = escena.Descripcion,
                FechaProgramada = escena.FechaProgramada,
                ProyectoId = proyectoId,
                LocacionId = locacionId,
                Estado = escena.Estado
            };

            ViewBag.Id = id;
            ViewBag.Proyectos = new SelectList(proyectos, "Id", "Nombre", proyectoId);
            ViewBag.Locaciones = new SelectList(locaciones, "Id", "Nombre", locacionId);
            ViewBag.Estados = new SelectList(
                new[] { "Programada", "EnGrabacion", "Grabada", "Cancelada" }, dto.Estado);

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EscenaUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                await CargarListas(dto.ProyectoId, dto.LocacionId, dto.Estado);
                return View(dto);
            }

            try
            {
                await _apiClient.UpdateEscenaAsync(id, dto);
                TempData["Mensaje"] = "Escena actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Id = id;
                await CargarListas(dto.ProyectoId, dto.LocacionId, dto.Estado);
                return View(dto);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var escena = await _apiClient.GetEscenaAsync(id);
            if (escena is null) return NotFound();
            return View(escena);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _apiClient.DeleteEscenaAsync(id);
                TempData["Mensaje"] = "Escena eliminada correctamente.";
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarListas(int? proyectoSeleccionado = null, int? locacionSeleccionado = null, string? estadoSeleccionado = null)
        {
            var proyectos = await _apiClient.GetProyectosAsync();
            var locaciones = await _apiClient.GetLocacionesAsync();

            ViewBag.Proyectos = new SelectList(proyectos, "Id", "Nombre", proyectoSeleccionado);
            ViewBag.Locaciones = new SelectList(locaciones, "Id", "Nombre", locacionSeleccionado);
            ViewBag.Estados = new SelectList(
                new[] { "Programada", "EnGrabacion", "Grabada", "Cancelada" }, estadoSeleccionado);
        }
    }
}
