using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MediaFlow.WEB.Filters;
using MediaFlow.WEB.Models;
using MediaFlow.WEB.Services;

namespace MediaFlow.WEB.Controllers
{
    [SesionActiva]
    public class ProyectosController : Controller
    {
        private readonly IApiClient _apiClient;

        public ProyectosController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            var proyectos = await _apiClient.GetProyectosAsync();
            return View(proyectos);
        }

        public async Task<IActionResult> Details(int id)
        {
            var proyecto = await _apiClient.GetProyectoAsync(id);
            if (proyecto is null) return NotFound();

            ViewBag.Escenas = await _apiClient.GetEscenasPorProyectoAsync(id);
            return View(proyecto);
        }

        public async Task<IActionResult> Create()
        {
            await CargarProducciones();
            return View(new ProyectoCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProyectoCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                await CargarProducciones(dto.ProduccionId);
                return View(dto);
            }

            try
            {
                await _apiClient.CreateProyectoAsync(dto);
                TempData["Mensaje"] = "Proyecto creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await CargarProducciones(dto.ProduccionId);
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var proyecto = await _apiClient.GetProyectoAsync(id);
            if (proyecto is null) return NotFound();

            var dto = new ProyectoUpdateDto
            {
                Nombre = proyecto.Nombre,
                Descripcion = proyecto.Descripcion,
                FechaInicio = proyecto.FechaInicio,
                FechaFin = proyecto.FechaFin,
                Estado = proyecto.Estado
            };

            ViewBag.Id = id;
            await CargarProducciones(dto.ProduccionId);
            await CargarEstados(dto.Estado);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProyectoUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                await CargarProducciones(dto.ProduccionId);
                await CargarEstados(dto.Estado);
                return View(dto);
            }

            try
            {
                await _apiClient.UpdateProyectoAsync(id, dto);
                TempData["Mensaje"] = "Proyecto actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Id = id;
                await CargarProducciones(dto.ProduccionId);
                await CargarEstados(dto.Estado);
                return View(dto);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var proyecto = await _apiClient.GetProyectoAsync(id);
            if (proyecto is null) return NotFound();
            return View(proyecto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _apiClient.DeleteProyectoAsync(id);
                TempData["Mensaje"] = "Proyecto eliminado correctamente.";
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // Llena el <select> de producciones para los formularios de Crear/Editar
        private async Task CargarProducciones(int? seleccionado = null)
        {
            var producciones = await _apiClient.GetProduccionesAsync();
            ViewBag.Producciones = new SelectList(producciones, "Id", "Nombre", seleccionado);
        }

        private Task CargarEstados(string seleccionado)
        {
            var estados = new[] { "Planificacion", "EnProduccion", "Finalizado", "Cancelado" };
            ViewBag.Estados = new SelectList(estados, seleccionado);
            return Task.CompletedTask;
        }
    }
}
