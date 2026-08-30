using Microsoft.AspNetCore.Mvc;
using MediaFlow.WEB.Models;
using MediaFlow.WEB.Services;

namespace MediaFlow.WEB.Controllers
{
    public class AccountController : Controller
    {
        private readonly IApiClient _apiClient;

        public AccountController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // Si ya hay sesión activa, no tiene sentido volver a mostrar el login
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View(modelo);
            }

            try
            {
                var resultado = await _apiClient.LoginAsync(modelo.Email, modelo.Password);

                // Solo se permite el acceso desde esta app a roles de "área Web" (Productor / Administrador).
                // Un TecnicoAV o EquipoProduccion también podría loguearse aquí, pero los controllers
                // de la API igual rechazarían sus acciones por rol; aquí lo cortamos antes, en la UX.
                if (resultado.Rol != "Productor" && resultado.Rol != "Administrador")
                {
                    ModelState.AddModelError(string.Empty,
                        "Esta aplicación es para el rol Productor/Administrador. Usa la app correspondiente a tu rol.");
                    ViewBag.ReturnUrl = returnUrl;
                    return View(modelo);
                }

                HttpContext.Session.SetString("Token", resultado.Token);
                HttpContext.Session.SetString("NombreCompleto", resultado.NombreCompleto);
                HttpContext.Session.SetString("Rol", resultado.Rol);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.ReturnUrl = returnUrl;
                return View(modelo);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
