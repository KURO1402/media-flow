using MediaFlow.Movil.Services;

namespace MediaFlow.Movil
{
    public partial class EscenasPage : ContentPage
    {
        private readonly EscenaService _escenaService;

        public EscenasPage(EscenaService escenaService)
        {
            InitializeComponent();
            _escenaService = escenaService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            Cargando.IsRunning = true;

            var escenas = await _escenaService.GetEscenasAsync();
            ListaEscenas.ItemsSource = escenas;

            Cargando.IsRunning = false;
        }

        private async void OnEscenaSeleccionada(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Models.EscenaDto escena)
                return;

            ListaEscenas.SelectedItem = null;

            var parametros = new Dictionary<string, object> { { "Escena", escena } };
            await Shell.Current.GoToAsync("EscenaDetallePage", parametros);
        }
    }
}