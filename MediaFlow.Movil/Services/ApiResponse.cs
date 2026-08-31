namespace MediaFlow.Movil.Services
{
    // Resultado uniforme de cualquier llamada a la API: evita repetir en cada
    // servicio la lógica de "revisar status code / leer error / atrapar excepción".
    public class ApiResponse<T>
    {
        public bool Ok { get; set; }
        public T? Data { get; set; }
        public string? Error { get; set; }

        public static ApiResponse<T> Exitoso(T data) => new() { Ok = true, Data = data };
        public static ApiResponse<T> Fallido(string error) => new() { Ok = false, Error = error };
    }
}
