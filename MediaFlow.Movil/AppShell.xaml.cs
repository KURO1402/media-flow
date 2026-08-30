namespace MediaFlow.Movil
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("EscenasPage", typeof(EscenasPage));
            Routing.RegisterRoute("EscenaDetallePage", typeof(EscenaDetallePage));
        }
    }
}