using MediaFlow.Movil.Services;

namespace MediaFlow.Movil
{
    public partial class EscenasPage : ContentPage
    {
        private readonly EscenaService _escenaService;
        private readonly AuthService _authService;

        public EscenasPage(EscenaService escenaService, AuthService authService)
        {
            InitializeComponent();
            _escenaService = escenaService;
            _authService = authService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarEscenasAsync();
        }

        private async Task CargarEscenasAsync()
        {
            Cargando.IsRunning = true;
            MensajeLabel.IsVisible = false;
            ReintentarButton.IsVisible = false;

            var resultado = await _escenaService.GetEscenasAsync();

            Cargando.IsRunning = false;

            if (!resultado.Ok)
            {
                // BUG corregido: antes, si la llamada fallaba (sin internet, token
                // vencido, servidor caído), la excepción no se atrapaba en ningún lado
                // y la app se cerraba sola. Ahora se muestra el error y se ofrece
                // reintentar en vez de crashear.
                MensajeLabel.Text = resultado.Error;
                MensajeLabel.IsVisible = true;
                ReintentarButton.IsVisible = true;

                if (resultado.Error == "Tu sesión expiró. Vuelve a iniciar sesión.")
                    await Shell.Current.GoToAsync("//MainPage");

                return;
            }

            ListaEscenas.ItemsSource = resultado.Data;
        }

        private async void OnReintentarClicked(object sender, EventArgs e) => await CargarEscenasAsync();

        private async void OnEscenaSeleccionada(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Models.EscenaDto escena)
                return;

            ListaEscenas.SelectedItem = null;

            var parametros = new Dictionary<string, object> { { "Escena", escena } };
            await Shell.Current.GoToAsync("EscenaDetallePage", parametros);
        }

        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            _authService.Logout();
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}
