using MediaFlow.Movil.Services;
using Microsoft.Extensions.Logging;

namespace MediaFlow.Movil
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // BUG corregido: antes cada servicio (AuthService, EscenaService,
            // GrabacionService, IncidenciaService, MaterialService) creaba su propio
            // "new HttpClient()". Un HttpClient nuevo por instancia, nunca liberado,
            // agota los sockets del sistema operativo con el uso prolongado de la app
            // ("socket exhaustion"). Ahora se registra un único HttpClient compartido,
            // con BaseAddress y Timeout configurados una sola vez, y se inyecta en
            // todos los servicios vía DI.
            builder.Services.AddSingleton(_ => new HttpClient
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl),
                Timeout = ApiConfig.Timeout
            });

            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<EscenaService>();
            builder.Services.AddSingleton<GrabacionService>();
            builder.Services.AddSingleton<IncidenciaService>();
            builder.Services.AddSingleton<MaterialService>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<EscenasPage>();
            builder.Services.AddTransient<EscenaDetallePage>();

            return builder.Build();
        }
    }
}
