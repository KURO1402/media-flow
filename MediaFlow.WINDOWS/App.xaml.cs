using System.Windows;
using MediaFlow.WINDOWS.Services;
using MediaFlow.WINDOWS.Views;

namespace MediaFlow.WINDOWS
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                ApiClient.Inicializar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo leer appsettings.json:\n{ex.Message}",
                    "Error de configuración", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }

            var login = new LoginWindow();
            login.Show();
        }
    }
}
