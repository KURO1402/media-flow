using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using MediaFlow.WINDOWS.Models;
using MediaFlow.WINDOWS.Services;

namespace MediaFlow.WINDOWS.Views
{
    public partial class EquiposView : UserControl
    {
        private readonly ObservableCollection<EquipoResponseDto> _equipos = new();
        private int? _idSeleccionado;
        private bool _cargado;

        public EquiposView()
        {
            InitializeComponent();
            GridEquipos.ItemsSource = _equipos;
        }

        public async Task CargarAsync()
        {
            if (_cargado) return; // ya se cargó al entrar a la pestaña por primera vez
            await RefrescarAsync();
        }

        private async Task RefrescarAsync()
        {
            try
            {
                var lista = await ApiClient.GetEquiposAsync();
                _equipos.Clear();
                foreach (var e in lista) _equipos.Add(e);
                _cargado = true;
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar equipos", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnRefrescar_Click(object sender, RoutedEventArgs e) => await RefrescarAsync();

        private void GridEquipos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GridEquipos.SelectedItem is not EquipoResponseDto equipo) return;

            _idSeleccionado = equipo.Id;
            TxtNombre.Text = equipo.Nombre;
            TxtMarca.Text = equipo.Marca;
            TxtModelo.Text = equipo.Modelo;
            TxtNumeroSerie.Text = equipo.NumeroSerie;
            DpFechaAdquisicion.SelectedDate = equipo.FechaAdquisicion;
            SeleccionarComboPorTexto(CmbTipo, equipo.Tipo);
            SeleccionarComboPorTexto(CmbEstado, equipo.Estado);

            BtnEliminar.IsEnabled = true;
        }

        private async void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            OcultarError();

            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            {
                MostrarError("El nombre es obligatorio.");
                return;
            }

            try
            {
                if (_idSeleccionado is null)
                {
                    var dto = new EquipoCreateDto
                    {
                        Nombre = TxtNombre.Text.Trim(),
                        Tipo = TextoSeleccionado(CmbTipo),
                        Marca = TxtMarca.Text,
                        Modelo = TxtModelo.Text,
                        NumeroSerie = TxtNumeroSerie.Text,
                        FechaAdquisicion = DpFechaAdquisicion.SelectedDate ?? DateTime.Today
                    };
                    await ApiClient.CreateEquipoAsync(dto);
                }
                else
                {
                    var dto = new EquipoUpdateDto
                    {
                        Nombre = TxtNombre.Text.Trim(),
                        Tipo = TextoSeleccionado(CmbTipo),
                        Marca = TxtMarca.Text,
                        Modelo = TxtModelo.Text,
                        NumeroSerie = TxtNumeroSerie.Text,
                        FechaAdquisicion = DpFechaAdquisicion.SelectedDate ?? DateTime.Today,
                        Estado = TextoSeleccionado(CmbEstado)
                    };
                    await ApiClient.UpdateEquipoAsync(_idSeleccionado.Value, dto);
                }

                LimpiarFormulario();
                await RefrescarAsync();
            }
            catch (ApiException ex)
            {
                MostrarError(ex.Message);
            }
        }

        private async void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (_idSeleccionado is null) return;

            var confirmar = MessageBox.Show("¿Eliminar este equipo?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirmar != MessageBoxResult.Yes) return;

            try
            {
                await ApiClient.DeleteEquipoAsync(_idSeleccionado.Value);
                LimpiarFormulario();
                await RefrescarAsync();
            }
            catch (ApiException ex)
            {
                // Ej: 409 si tiene historial de asignaciones/mantenimientos
                MessageBox.Show(ex.Message, "No se pudo eliminar", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e) => LimpiarFormulario();

        private void LimpiarFormulario()
        {
            _idSeleccionado = null;
            TxtNombre.Clear();
            TxtMarca.Clear();
            TxtModelo.Clear();
            TxtNumeroSerie.Clear();
            DpFechaAdquisicion.SelectedDate = DateTime.Today;
            CmbTipo.SelectedIndex = 0;
            CmbEstado.SelectedIndex = 0;
            BtnEliminar.IsEnabled = false;
            GridEquipos.SelectedItem = null;
            OcultarError();
        }

        private static string TextoSeleccionado(ComboBox combo) =>
            (combo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;

        private static void SeleccionarComboPorTexto(ComboBox combo, string texto)
        {
            foreach (ComboBoxItem item in combo.Items)
            {
                if (item.Content?.ToString() == texto)
                {
                    combo.SelectedItem = item;
                    return;
                }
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
