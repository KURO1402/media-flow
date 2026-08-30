# MediaFlow.WEB

Aplicación **ASP.NET Core MVC** — el cliente Web del **Productor** dentro del sistema MediaFlow. No tiene base de datos propia: todo lo hace consumiendo la **MediaFlow API** vía HTTP con JWT.

## Requisitos

- .NET 8 SDK
- La MediaFlow API corriendo (con roles `Productor`/`Administrador` ya creados en la BD)

## Configuración

Antes de correr el proyecto, edita `appsettings.json` y ajusta la URL de tu API:

```json
"ApiBaseUrl": "https://localhost:7000/"
```

(Debe coincidir con el puerto donde corre tu proyecto de la API — revísalo en `launchSettings.json` de ese proyecto).

## Cómo correrlo

```bash
cd MediaFlow.WEB
dotnet restore
dotnet run
```

Luego abre la URL que indique la consola (ej. `https://localhost:xxxx`) e inicia sesión con un usuario que tenga rol `Productor` o `Administrador` (creado previamente vía `POST /api/auth/registro` en la API).

## Cómo funciona la autenticación

1. El usuario inicia sesión en `/Account/Login`.
2. La app llama a `POST /api/auth/login` de la API.
3. El JWT devuelto se guarda en la **sesión de ASP.NET Core** (no en cookies ni localStorage).
4. `ApiClient` adjunta ese token como header `Authorization: Bearer {token}` en cada llamada a la API.
5. El filtro `SesionActivaAttribute` protege los controllers: si no hay token en sesión, redirige a Login.

## Estructura

```
Controllers/    -> Account, Home, Producciones, Proyectos, Locaciones, Escenas, Recursos
Models/Dtos.cs  -> DTOs que espejan los contratos de la API
Services/       -> ApiClient (todas las llamadas HTTP viven aquí)
Filters/        -> SesionActivaAttribute (protección de rutas basada en sesión)
Views/          -> Razor views organizadas por controller
```

## Módulos incluidos

- **Producciones**: CRUD completo.
- **Proyectos**: CRUD completo, ligado a una Producción.
- **Locaciones**: CRUD completo.
- **Escenas**: CRUD completo, ligadas a Proyecto + Locación.
- **Recursos**: pantalla para asignar equipos (administrados desde MediaFlow.Windows) a una escena — es el punto de integración Web → Windows.
