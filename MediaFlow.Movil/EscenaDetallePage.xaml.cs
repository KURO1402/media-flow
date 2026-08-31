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
            var resultado = await _grabacionService.GetPorEscenaAsync(Escena.Id);

            if (!resultado.Ok)
            {
                // BUG corregido: antes, si esta llamada fallaba (401, sin red, etc.),
                // la excepción no se atrapaba y la app se cerraba al entrar al detalle.
                MostrarMensaje(resultado.Error ?? "No se pudo cargar la información de la escena", esError: true);
                return;
            }

            var actual = resultado.Data?.OrderByDescending(g => g.Id).FirstOrDefault();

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

            // Optimización: antes estas dos llamadas se esperaban una después de la
            // otra (secuencial); al ser independientes, se piden en paralelo.
            var tareaIncidencias = _incidenciaService.GetPorGrabacionAsync(_grabacionId.Value);
            var tareaMaterial = _materialService.GetPorGrabacionAsync(_grabacionId.Value);
            await Task.WhenAll(tareaIncidencias, tareaMaterial);

            var incidencias = await tareaIncidencias;
            var material = await tareaMaterial;

            if (incidencias.Ok)
                ListaIncidencias.ItemsSource = incidencias.Data;

            if (material.Ok)
                ListaMaterial.ItemsSource = material.Data;

            if (!incidencias.Ok || !material.Ok)
                MostrarMensaje(incidencias.Error ?? material.Error ?? "No se pudo cargar el historial", esError: true);
        }

        private async void OnIniciarClicked(object sender, EventArgs e)
        {
            MensajeLabel.Text = "";
            IniciarButton.IsEnabled = false;

            var resultado = await _grabacionService.IniciarAsync(Escena.Id);

            IniciarButton.IsEnabled = true;

            if (!resultado.Ok || resultado.Data == null)
            {
                MostrarMensaje(resultado.Error ?? "No se pudo iniciar la grabación", esError: true);
                return;
            }

            _grabacionId = resultado.Data.Id;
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
            var resultado = await _grabacionService.FinalizarAsync(_grabacionId.Value, ObservacionesEntry.Text);
            FinalizarButton.IsEnabled = true;

            if (!resultado.Ok)
            {
                MostrarMensaje(resultado.Error ?? "No se pudo finalizar la grabación", esError: true);
                return;
            }

            EstadoLabel.Text = "Grabada";
            FinalizarGrupo.IsVisible = false;
        }

        private async void OnReportarIncidenciaClicked(object sender, EventArgs e)
        {
            if (_grabacionId == null || TipoPicker.SelectedIndex < 0 || GravedadPicker.SelectedIndex < 0
                || string.IsNullOrWhiteSpace(DescripcionEditor.Text))
            {
                MostrarMensaje("Completa tipo, gravedad y descripción", esError: true);
                return;
            }

            var resultado = await _incidenciaService.ReportarAsync(
                _grabacionId.Value,
                TipoPicker.SelectedIndex,
                GravedadPicker.SelectedIndex,
                DescripcionEditor.Text);

            if (!resultado.Ok)
            {
                MostrarMensaje(resultado.Error ?? "Error al reportar", esError: true);
                return;
            }

            MostrarMensaje("Incidencia reportada", esError: false);
            DescripcionEditor.Text = string.Empty;
            TipoPicker.SelectedIndex = -1;
            GravedadPicker.SelectedIndex = -1;
            await CargarHistorialAsync();
        }

        private async void OnRegistrarMaterialClicked(object sender, EventArgs e)
        {
            if (_grabacionId == null || TipoArchivoPicker.SelectedIndex < 0
                || string.IsNullOrWhiteSpace(NombreArchivoEntry.Text) || string.IsNullOrWhiteSpace(RutaArchivoEntry.Text))
            {
                MostrarMensaje("Completa tipo, nombre y ruta del archivo", esError: true);
                return;
            }

            // BUG corregido: decimal.TryParse usaba la configuración regional del
            // dispositivo. En dispositivos configurados en español, "12,5" es válido
            // pero "12.5" no lo era (y viceversa en inglés), causando que un tamaño
            // válido se guardara como null sin avisar al usuario. Se fuerza el
            // formato invariante (punto decimal) para que sea consistente.
            decimal? tamanio = null;
            if (!string.IsNullOrWhiteSpace(TamanioEntry.Text))
            {
                if (!decimal.TryParse(TamanioEntry.Text, System.Globalization.NumberStyles.Number,
                        System.Globalization.CultureInfo.InvariantCulture, out var t))
                {
                    MostrarMensaje("El tamaño debe ser un número (ej. 12.5)", esError: true);
                    return;
                }
                tamanio = t;
            }

            var resultado = await _materialService.RegistrarAsync(
                _grabacionId.Value,
                TipoArchivoPicker.SelectedIndex,
                NombreArchivoEntry.Text,
                RutaArchivoEntry.Text,
                tamanio);

            if (!resultado.Ok)
            {
                MostrarMensaje(resultado.Error ?? "Error al registrar", esError: true);
                return;
            }

            MostrarMensaje("Material registrado", esError: false);
            NombreArchivoEntry.Text = string.Empty;
            RutaArchivoEntry.Text = string.Empty;
            TamanioEntry.Text = string.Empty;
            TipoArchivoPicker.SelectedIndex = -1;
            await CargarHistorialAsync();
        }

        private void MostrarMensaje(string texto, bool esError)
        {
            MensajeLabel.TextColor = esError ? Colors.Red : Colors.Green;
            MensajeLabel.Text = texto;
        }
    }
}
