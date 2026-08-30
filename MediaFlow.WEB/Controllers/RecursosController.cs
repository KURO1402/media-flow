using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MediaFlow.WEB.Filters;
using MediaFlow.WEB.Models;
using MediaFlow.WEB.Services;

namespace MediaFlow.WEB.Controllers
{
    // Pantalla de "Recursos" del flujo Web: Proyecto -> Planificación -> Escenas -> Recursos.
    // Aquí el Productor asigna un equipo (que administra el TecnicoAV en Windows) a una escena.
    // Es el punto de integración Web -> Windows.
    [SesionActiva]
    public class RecursosController : Controller
    {
        private readonly IApiClient _apiClient;

        public RecursosController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index(int escenaId)
        {
            var escena = await _apiClient.GetEscenaAsync(escenaId);
            if (escena is null) return NotFound();

            ViewBag.Escena = escena;
            ViewBag.Asignaciones = await _apiClient.GetAsignacionesPorEscenaAsync(escenaId);

            var equiposDisponibles = await _apiClient.GetEquiposDisponiblesAsync();
            ViewBag.Equipos = new SelectList(equiposDisponibles, "Id", "Nombre");

            return View(new AsignacionEquipoCreateDto { EscenaId = escenaId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Asignar(AsignacionEquipoCreateDto dto)
        {
            try
            {
                await _apiClient.AsignarEquipoAsync(dto);
                TempData["Mensaje"] = "Equipo asignado correctamente a la escena.";
            }
            catch (ApiException ex)
            {
                // Ej: "El equipo no está disponible (estado actual: Asignado)"
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index), new { escenaId = dto.EscenaId });
        }
    }
}
