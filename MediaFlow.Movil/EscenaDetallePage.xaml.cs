using MediaFlow.Movil.Models;
using MediaFlow.Movil.Services;

namespace MediaFlow.Movil
{
    [QueryProperty(nameof(Escena), "Escena")]
    public partial class EscenaDetallePage : ContentPage
    {
        private readonly GrabacionService _grabacionService;
        private readonly IncidenciaService _incidenciaService;
        private readonly MaterialService _materialService;
        private int? _grabacionId;

        public EscenaDto Escena { get; set; } = new();

        public EscenaDetallePage(GrabacionService grabacionService, IncidenciaService incidenciaService, MaterialService materialService)
        {
            InitializeComponent();
            _grabacionService = grabacionService;
            _incidenciaService = incidenciaService;
            _materialService = materialService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            NumeroLabel.Text = Escena.NumeroEscena;
            ProyectoLabel.Text = Escena.ProyectoNombre;
            LocacionLabel.Text = Escena.LocacionNombre;
            EstadoLabel.Text = Escena.Estado;

            // Revisa si ya existe una grabación para esta escena (evita perder el estado al volver a entrar)
            var grabaciones = await _grabacionService.GetPorEscenaAsync(Escena.Id);
            var actual = grabaciones.OrderByDescending(g => g.Id).FirstOrDefault();

            if (actual != null)
            {
                _grabacionId = actual.Id;

                if (actual.Estado == "EnCurso")
                {
                    IniciarButton.IsVisible = false;
                    FinalizarGrupo.IsVisible = true;
                }

                IncidenciaGrupo.IsVisible = true;
                MaterialGrupo.IsVisible = true;

                await CargarHistorialAsync();
            }
        }

        private async Task CargarHistorialAsync()
        {
            if (_grabacionId == null) return;

            ListaIncidencias.ItemsSource = await _incidenciaService.GetPorGrabacionAsync(_grabacionId.Value);
            ListaMaterial.ItemsSource = await _materialService.GetPorGrabacionAsync(_grabacionId.Value);
        }

        private async void OnIniciarClicked(object sender, EventArgs e)
        {
            MensajeLabel.Text = "";
            IniciarButton.IsEnabled = false;

            var (resultado, error) = await _grabacionService.IniciarAsync(Escena.Id);

            if (resultado == null)
            {
                MensajeLabel.TextColor = Colors.Red;
                MensajeLabel.Text = error ?? "No se pudo iniciar la grabación";
                IniciarButton.IsEnabled = true;
                return;
            }

            _grabacionId = resultado.Id;
            EstadoLabel.Text = "EnGrabacion";
            IniciarButton.IsVisible = false;
            FinalizarGrupo.IsVisible = true;
            IncidenciaGrupo.IsVisible = true;
            MaterialGrupo.IsVisible = true;
        }

        private async void OnFinalizarClicked(object sender, EventArgs e)
        {
            if (_grabacionId == null) return;

            FinalizarButton.IsEnabled = false;
            var ok = await _grabacionService.FinalizarAsync(_grabacionId.Value, ObservacionesEntry.Text);

            if (!ok)
            {
                MensajeLabel.TextColor = Colors.Red;
                MensajeLabel.Text = "No se pudo finalizar la grabación";
                FinalizarButton.IsEnabled = true;
                return;
            }

            EstadoLabel.Text = "Grabada";
            FinalizarGrupo.IsVisible = false;
        }

        private async void OnReportarIncidenciaClicked(object sender, EventArgs e)
        {
            if (_grabacionId == null || TipoPicker.SelectedIndex < 0 || GravedadPicker.SelectedIndex < 0)
            {
                MensajeLabel.TextColor = Colors.Red;
                MensajeLabel.Text = "Completa tipo, gravedad y descripción";
                return;
            }

            var (ok, error) = await _incidenciaService.ReportarAsync(
                _grabacionId.Value,
                TipoPicker.SelectedIndex,
                GravedadPicker.SelectedIndex,
                DescripcionEditor.Text ?? "");

            MensajeLabel.TextColor = ok ? Colors.Green : Colors.Red;
            MensajeLabel.Text = ok ? "Incidencia reportada" : (error ?? "Error al reportar");

            if (ok)
            {
                DescripcionEditor.Text = "";
                await CargarHistorialAsync();
            }
        }

        private async void OnRegistrarMaterialClicked(object sender, EventArgs e)
        {
            if (_grabacionId == null || TipoArchivoPicker.SelectedIndex < 0 || string.IsNullOrWhiteSpace(NombreArchivoEntry.Text) || string.IsNullOrWhiteSpace(RutaArchivoEntry.Text))
            {
                MensajeLabel.TextColor = Colors.Red;
                MensajeLabel.Text = "Completa tipo, nombre y ruta del archivo";
                return;
            }

            decimal? tamanio = decimal.TryParse(TamanioEntry.Text, out var t) ? t : null;

            var (ok, error) = await _materialService.RegistrarAsync(
                _grabacionId.Value,
                TipoArchivoPicker.SelectedIndex,
                NombreArchivoEntry.Text,
                RutaArchivoEntry.Text,
                tamanio);

            MensajeLabel.TextColor = ok ? Colors.Green : Colors.Red;
            MensajeLabel.Text = ok ? "Material registrado" : (error ?? "Error al registrar");

            if (ok)
            {
                NombreArchivoEntry.Text = "";
                RutaArchivoEntry.Text = "";
                TamanioEntry.Text = "";
                await CargarHistorialAsync();
            }
        }
    }
}