using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using MediaFlow.WINDOWS.Models;
using MediaFlow.WINDOWS.Services;

namespace MediaFlow.WINDOWS.Views
{
    public partial class IncidenciasView : UserControl
    {
        private readonly ObservableCollection<IncidenciaResponseDto> _incidencias = new();
        private bool _cargado;

        public IncidenciasView()
        {
            InitializeComponent();
            GridIncidencias.ItemsSource = _incidencias;
        }

        public async Task CargarAsync()
        {
            if (_cargado) return;
            await RefrescarAsync();
        }

        private async Task RefrescarAsync()
        {
            try
            {
                var lista = await ApiClient.GetIncidenciasPendientesAsync();
                _incidencias.Clear();
                foreach (var i in lista) _incidencias.Add(i);
                _cargado = true;
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar incidencias", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnRefrescar_Click(object sender, RoutedEventArgs e) => await RefrescarAsync();

        private async void BtnResolver_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button boton || boton.Tag is not int incidenciaId) return;

            try
            {
                await ApiClient.ResolverIncidenciaAsync(incidenciaId);
                await RefrescarAsync(); // desaparece de la lista de pendientes
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
