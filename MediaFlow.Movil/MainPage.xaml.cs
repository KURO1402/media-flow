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

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            MensajeLabel.Text = "";
            LoginButton.IsEnabled = false;

            var resultado = await _authService.LoginAsync(EmailEntry.Text, PasswordEntry.Text);

            LoginButton.IsEnabled = true;

            if (resultado == null)
            {
                MensajeLabel.Text = "Email o contraseña incorrectos";
                return;
            }

            await Shell.Current.GoToAsync("EscenasPage");
        }
    }
}