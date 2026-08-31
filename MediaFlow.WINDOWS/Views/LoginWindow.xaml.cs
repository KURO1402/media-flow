using System.Windows;
using System.Net.Http;
using MediaFlow.WINDOWS.Services;

namespace MediaFlow.WINDOWS.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(TxtEmail.Text) || string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MostrarError("Ingresa tu correo y contraseña.");
                return;
            }

            BtnLogin.IsEnabled = false;
            BtnLogin.Content = "Ingresando...";

            try
            {
                var resultado = await ApiClient.LoginAsync(TxtEmail.Text.Trim(), TxtPassword.Password);

                // Esta app es solo para el área técnica; un Productor o EquipoProduccion
                // no debería operar equipos/mantenimientos desde aquí.
                if (resultado.Rol != "TecnicoAV" && resultado.Rol != "Administrador")
                {
                    MostrarError("Esta aplicación es para el rol TecnicoAV/Administrador. Usa la app correspondiente a tu rol.");
                    return;
                }

                SesionActual.Iniciar(resultado.Token, resultado.NombreCompleto, resultado.Rol);

                var main = new MainWindow();
                main.Show();
                Close();
            }
            catch (ApiException ex)
            {
                MostrarError(ex.Message);
            }
            catch (HttpRequestException)
            {
                MostrarError("No se pudo conectar con la API. Verifica que esté corriendo y la URL en appsettings.json.");
            }
            finally
            {
                BtnLogin.IsEnabled = true;
                BtnLogin.Content = "Ingresar";
            }
        }

        private void MostrarError(string mensaje)
        {
            TxtError.Text = mensaje;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
