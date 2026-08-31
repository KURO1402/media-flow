using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using MediaFlow.WINDOWS.Models;
using MediaFlow.WINDOWS.Services;

namespace MediaFlow.WINDOWS.Views
{
    public partial class MantenimientosView : UserControl
    {
        private readonly ObservableCollection<MantenimientoResponseDto> _mantenimientos = new();
        private int? _idSeleccionado;
        private bool _cargado;

        public MantenimientosView()
        {
            InitializeComponent();
            GridMantenimientos.ItemsSource = _mantenimientos;
            DpFecha.SelectedDate = DateTime.Today;
        }

        public async Task CargarAsync()
        {
            if (_cargado) return;
            await CargarEquiposAsync();
            await RefrescarAsync();
        }

        // El combo de equipos se llena con todos los equipos (no solo disponibles),
        // porque un equipo "Danado" también puede necesitar mantenimiento.
        private async Task CargarEquiposAsync()
        {
            try
            {
                var equipos = await ApiClient.GetEquiposAsync();
                CmbEquipo.ItemsSource = equipos;
                if (equipos.Count > 0) CmbEquipo.SelectedIndex = 0;
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar equipos", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async Task RefrescarAsync()
        {
            try
            {
                var lista = await ApiClient.GetMantenimientosAsync();
                _mantenimientos.Clear();
                foreach (var m in lista) _mantenimientos.Add(m);
                _cargado = true;
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar mantenimientos", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnRefrescar_Click(object sender, RoutedEventArgs e)
        {
            await CargarEquiposAsync();
            await RefrescarAsync();
        }

        private void GridMantenimientos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GridMantenimientos.SelectedItem is MantenimientoResponseDto seleccionado)
            {
                _idSeleccionado = seleccionado.Id;
                BtnFinalizar.IsEnabled = true;
            }
            else
            {
                _idSeleccionado = null;
                BtnFinalizar.IsEnabled = false;
            }
        }

        private async void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            OcultarError();

            if (CmbEquipo.SelectedValue is not int equipoId)
            {
                MostrarError("Selecciona un equipo.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtDescripcion.Text))
            {
                MostrarError("La descripción es obligatoria.");
                return;
            }

            decimal? costo = null;
            if (!string.IsNullOrWhiteSpace(TxtCosto.Text))
            {
                if (!decimal.TryParse(TxtCosto.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var costoParseado))
                {
                    MostrarError("El costo debe ser un número válido.");
                    return;
                }
                costo = costoParseado;
            }

            var dto = new MantenimientoCreateDto
            {
                EquipoId = equipoId,
                FechaMantenimiento = DpFecha.SelectedDate ?? DateTime.Today,
                Descripcion = TxtDescripcion.Text.Trim(),
                Costo = costo,
                TecnicoResponsableId = SesionActual.UsuarioId, // el técnico logueado
                ProximoMantenimiento = DpProximo.SelectedDate
            };

            try
            {
                await ApiClient.CreateMantenimientoAsync(dto);
                TxtDescripcion.Clear();
                TxtCosto.Clear();
                DpProximo.SelectedDate = null;
                await CargarEquiposAsync(); // el equipo usado ahora está EnMantenimiento
                await RefrescarAsync();
            }
            catch (ApiException ex)
            {
                // Ej: "No se puede enviar a mantenimiento un equipo que está asignado a una escena."
                MostrarError(ex.Message);
            }
        }

        private async void BtnFinalizar_Click(object sender, RoutedEventArgs e)
        {
            if (_idSeleccionado is null) return;

            try
            {
                await ApiClient.FinalizarMantenimientoAsync(_idSeleccionado.Value);
                MessageBox.Show("Mantenimiento finalizado. El equipo vuelve a estar Disponible.", "Listo",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                await CargarEquiposAsync();
                await RefrescarAsync();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void MostrarError(string mensaje)
        {
            TxtError.Text = mensaje;
            TxtError.Visibility = Visibility.Visible;
        }

        private void OcultarError() => TxtError.Visibility = Visibility.Collapsed;
    }
}
