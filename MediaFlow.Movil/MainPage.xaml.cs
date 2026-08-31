using MediaFlow.Movil.Services;

namespace MediaFlow.Movil
{
    public partial class MainPage : ContentPage
    {
        private readonly AuthService _authService;

        public MainPage(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        // Optimización: si ya hay una sesión válida guardada (el usuario no cerró
        // sesión y el token no expiró), no lo hacemos pasar por el login de nuevo
        // cada vez que abre la app.
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (await _authService.HaySesionActivaAsync())
            {
                await Shell.Current.GoToAsync("EscenasPage");
            }
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            MensajeLabel.Text = "";

            // Optimización: valida en el cliente antes de gastar una llamada de red.
            if (string.IsNullOrWhiteSpace(EmailEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                MensajeLabel.Text = "Ingresa tu email y contraseña";
                return;
            }

            LoginButton.IsEnabled = false;

            var resultado = await _authService.LoginAsync(EmailEntry.Text, PasswordEntry.Text);

            LoginButton.IsEnabled = true;

            switch (resultado.Status)
            {
                case LoginStatus.CredencialesInvalidas:
                    MensajeLabel.Text = "Email o contraseña incorrectos";
                    PasswordEntry.Text = string.Empty;
                    return;

                case LoginStatus.RolNoPermitido:
                    MensajeLabel.Text = "Esta app es solo para Administrador y Equipo de Producción";
                    PasswordEntry.Text = string.Empty;
                    return;

                case LoginStatus.ErrorDeConexion:
                    MensajeLabel.Text = resultado.Mensaje ?? "No se pudo conectar con el servidor";
                    return;

                case LoginStatus.Exitoso:
                    PasswordEntry.Text = string.Empty;
                    await Shell.Current.GoToAsync("EscenasPage");
                    return;
            }
        }
    }
}
