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
            builder.Services.AddSingleton<Services.AuthService>();
            builder.Services.AddSingleton<GrabacionService>();
            builder.Services.AddTransient<EscenaDetallePage>();
            builder.Services.AddSingleton<EscenaService>();
            builder.Services.AddTransient<EscenasPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddSingleton<IncidenciaService>();
            builder.Services.AddSingleton<MaterialService>();
            return builder.Build();
        }
    }
}
