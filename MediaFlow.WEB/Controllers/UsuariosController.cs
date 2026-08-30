using Microsoft.AspNetCore.Mvc;
using MediaFlow.WEB.Filters;
using MediaFlow.WEB.Models;
using MediaFlow.WEB.Services;

namespace MediaFlow.WEB.Controllers
{
    [SesionActiva]
    [SoloAdministrador]
    public class UsuariosController : Controller
    {
        private readonly IApiClient _apiClient;

        private static readonly (int Id, string Nombre)[] Roles = new[]
        {
            (1, "Administrador"),
            (2, "Productor"),
            (3, "TecnicoAV"),
            (4, "EquipoProduccion")
        };

        public UsuariosController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _apiClient.GetUsuariosAsync();
            return View(usuarios);
        }

        public IActionResult Create()
        {
            CargarRoles();
            return View(new RegistroUsuarioDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegistroUsuarioDto dto)
        {
            if (!ModelState.IsValid)
            {
                CargarRoles(dto.RolId);
                return View(dto);
            }

            try
            {
                await _apiClient.RegistrarUsuarioAsync(dto);
                TempData["Mensaje"] = $"Usuario {dto.NombreCompleto} creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                CargarRoles(dto.RolId);
                return View(dto);
            }
        }

        private void CargarRoles(int? seleccionado = null)
        {
            var rolesLista = new[]
            {
        new { Id = 1, Nombre = "Administrador" },
        new { Id = 2, Nombre = "Productor" },
        new { Id = 3, Nombre = "TecnicoAV" },
        new { Id = 4, Nombre = "EquipoProduccion" }
    };

            ViewBag.Roles = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                rolesLista, "Id", "Nombre", seleccionado);
        }
    }
}