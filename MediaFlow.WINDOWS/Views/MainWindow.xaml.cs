using System.Windows;
using MediaFlow.WINDOWS.Services;

namespace MediaFlow.WINDOWS.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            TxtUsuario.Text = $"👤 {SesionActual.NombreCompleto} ({SesionActual.Rol})";
            _ = VistaEquipos.CargarAsync(); // se precarga la primera pestaña al abrir
        }

        // Cada pestaña carga sus datos solo la primera vez que se visita
        // (o refresca si ya tiene datos), para no golpear la API de más.
        private async void TabPrincipal_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (TabPrincipal.SelectedItem == TabEquipos)
                await VistaEquipos.CargarAsync();
            else if (TabPrincipal.SelectedItem == TabMantenimientos)
                await VistaMantenimientos.CargarAsync();
            else if (TabPrincipal.SelectedItem == TabAsignaciones)
                await VistaAsignaciones.CargarAsync();
            else if (TabPrincipal.SelectedItem == TabIncidencias)
                await VistaIncidencias.CargarAsync();
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            SesionActual.CerrarSesion();
            var login = new LoginWindow();
            login.Show();
            Close();
        }
    }
}
