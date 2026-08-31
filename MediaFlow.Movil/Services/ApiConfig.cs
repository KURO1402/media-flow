namespace MediaFlow.Movil.Services
{
    public static class ApiConfig
    {
        // BUG: "localhost" solo funciona en Windows/iOS Simulator. El emulador de Android
        // corre en su propia máquina virtual, así que "localhost" ahí apunta al propio
        // emulador y nunca a la API en la PC. Hay que usar 10.0.2.2 (alias especial del
        // emulador de Android hacia el host). En un dispositivo físico, ninguno de los dos
        // funciona: hay que usar la IP de red local de la PC donde corre la API.
        public static string BaseUrl =>
            DeviceInfo.Platform == DevicePlatform.Android
                ? "https://10.0.2.2:7056/api/"
                : "https://localhost:7056/api/";

        // Evita que la app quede "colgada" esperando indefinidamente si el servidor
        // no responde (antes se usaba el timeout por defecto de HttpClient: 100 segundos).
        public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);
    }
}