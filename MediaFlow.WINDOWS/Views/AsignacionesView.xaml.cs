using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MediaFlow.WINDOWS.Models;
using MediaFlow.WINDOWS.Services;

namespace MediaFlow.WINDOWS.Views
{
    public partial class AsignacionesView : UserControl
    {
        private List<AsignacionEquipoResponseDto> _todas = new();
        private readonly ObservableCollection<AsignacionEquipoResponseDto> _mostradas = new();
        private int? _idSeleccionado;
        private bool _cargado;

        public AsignacionesView()
        {
            InitializeComponent();
            GridAsignaciones.ItemsSource = _mostradas;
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
                _todas = await ApiClient.GetAsignacionesAsync();
                AplicarFiltro();
                _cargado = true;
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar asignaciones", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AplicarFiltro()
        {
            var filtradas = ChkSoloPendientes.IsChecked == true
                ? _todas.Where(a => a.FechaDevolucion is null)
                : _todas;

            _mostradas.Clear();
            foreach (var a in filtradas) _mostradas.Add(a);
        }

        private async void BtnRefrescar_Click(object sender, RoutedEventArgs e) => await RefrescarAsync();

        private void ChkSoloPendientes_Changed(object sender, RoutedEventArgs e) => AplicarFiltro();

        private void GridAsignaciones_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GridAsignaciones.SelectedItem is AsignacionEquipoResponseDto seleccionada && seleccionada.FechaDevolucion is null)
            {
                _idSeleccionado = seleccionada.Id;
                BtnDevolver.IsEnabled = true;
            }
            else
            {
                _idSeleccionado = null;
                BtnDevolver.IsEnabled = false;
            }
        }

        private async void BtnDevolver_Click(object sender, RoutedEventArgs e)
        {
            if (_idSeleccionado is null) return;

            TxtError.Visibility = Visibility.Collapsed;

            var dto = new AsignacionEquipoDevolucionDto
            {
                FechaDevolucion = DateTime.Now,
                Observaciones = string.IsNullOrWhiteSpace(TxtObservaciones.Text) ? null : TxtObservaciones.Text.Trim()
            };

            try
            {
                await ApiClient.DevolverAsignacionAsync(_idSeleccionado.Value, dto);
                TxtObservaciones.Clear();
                await RefrescarAsync();
                MessageBox.Show("Equipo devuelto correctamente. Ya está disponible para asignarse de nuevo.",
                    "Listo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (ApiException ex)
            {
                TxtError.Text = ex.Message;
                TxtError.Visibility = Visibility.Visible;
            }
        }
    }
}
