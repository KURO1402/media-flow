# MediaFlow.WINDOWS

Aplicación de escritorio **WPF (.NET 8)** — el cliente del **Área Técnica (TecnicoAV)** del sistema MediaFlow. Consume la MediaFlow API vía HTTP con JWT, igual que MediaFlow.WEB.

## Requisitos

- Windows con **.NET 8 SDK** (con soporte de escritorio / `Microsoft.NET.Sdk` + `UseWPF`)
- Visual Studio 2022 (recomendado) o `dotnet build` desde CLI en Windows — **WPF no compila en Linux/Mac**, solo en Windows.
- La MediaFlow API corriendo, con al menos un usuario de rol `TecnicoAV` o `Administrador` ya creado.

## Configuración

Antes de correr, edita `appsettings.json` (queda junto al `.exe` al compilar) y ajusta:

```json
{
  "ApiBaseUrl": "https://localhost:7000/"
}
```

## Cómo correrlo

Desde Visual Studio: abre la carpeta, abre `MediaFlow.WINDOWS.csproj`, F5.

Desde CLI (en Windows):
```
cd MediaFlow.WINDOWS
dotnet restore
dotnet run
```

## Flujo de la app

1. **Login** — valida contra `POST /api/auth/login`. Solo deja pasar roles `TecnicoAV`/`Administrador`.
2. **Equipos** — CRUD completo (crear, editar, eliminar, cambiar estado).
3. **Mantenimientos** — registra mantenimientos; el equipo pasa automáticamente a `EnMantenimiento`. Botón para finalizar y devolver el equipo a `Disponible`.
4. **Devoluciones de Equipos** — lista las asignaciones hechas desde la Web (Productor) y permite confirmar la devolución, liberando el equipo.
5. **Incidencias pendientes** — muestra las incidencias reportadas desde el Móvil sin resolver, con botón para marcarlas como resueltas. Este es el puente Móvil → Windows.

## Estructura

```
Models/Dtos.cs      -> DTOs que espejan los contratos de la API
Services/ApiClient.cs   -> todas las llamadas HTTP (estático, un solo HttpClient)
Services/SesionActual.cs -> token/usuario en memoria (decodifica el JWT para obtener el UsuarioId)
Views/LoginWindow.*     -> ventana de login
Views/MainWindow.*      -> ventana principal con las 4 pestañas
Views/EquiposView.*         -> UserControl de la pestaña Equipos
Views/MantenimientosView.*  -> UserControl de la pestaña Mantenimientos
Views/AsignacionesView.*    -> UserControl de la pestaña Devoluciones
Views/IncidenciasView.*     -> UserControl de la pestaña Incidencias pendientes
```
