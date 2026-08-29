# MediaFlow API — Documentación de Endpoints

Sistema de gestión de producción audiovisual. La API centraliza la información y la comparten 3 aplicaciones cliente: **Web** (Productor), **Windows** (Área técnica) y **Móvil** (Equipo de producción), cada una autenticada con el mismo JWT y restringida por rol.

## Flujo general de integración

```
Productor (Web)        →  crea Producción → Proyecto → Escena → asigna recursos
Área técnica (Windows) →  administra Equipos, Mantenimientos, confirma devoluciones
Equipo prod. (Móvil)   →  Inicia grabación → Finaliza → reporta Incidencias
```

El estado de una **Escena** y de un **Equipo** cambia automáticamente según lo que hace cada app (no se edita a mano), lo cual demuestra la sincronización de datos entre módulos.

## Roles del sistema

| Rol | Aplicación principal | Descripción |
|---|---|---|
| `Administrador` | Todas | Control total, gestión de usuarios y seguridad |
| `Productor` | Web | Crea producciones, proyectos, planifica escenas y recursos |
| `TecnicoAV` | Windows | Administra equipos, mantenimientos, confirma devoluciones |
| `EquipoProduccion` | Móvil | Inicia/finaliza grabaciones, reporta incidencias en campo |

## Autenticación

Todas las rutas (excepto `Auth`) requieren un JWT válido en el header:

```
Authorization: Bearer {token}
```

El token se obtiene con `POST /api/auth/login` y expira según `Jwt:ExpiraMinutos` en `appsettings.json` (por defecto 120 min). El `UsuarioId` de quien hace la petición se extrae del claim del token (`sub`), no del body — así ningún usuario puede actuar a nombre de otro.

---

## 🔐 Auth

| Método | Ruta | Roles | Descripción |
|---|---|---|---|
| POST | `/api/auth/registro` | Público | Crea un nuevo usuario. Valida que el email no esté repetido y que el `RolId` exista. Devuelve el token de una vez. |
| POST | `/api/auth/login` | Público | Verifica email/password con BCrypt. Devuelve `TokenResponseDto` con el JWT, expiración, nombre y rol. |

**Validaciones:** email único, contraseña se hashea con BCrypt (nunca en texto plano), rol debe existir.

---

## 🌐 Web — Productor

### Producciones
`Authorize: Administrador, Productor`

| Método | Ruta | Roles extra | Descripción |
|---|---|---|---|
| GET | `/api/producciones` | — | Lista todas las producciones con su responsable y cantidad de proyectos. |
| GET | `/api/producciones/{id}` | — | Detalle de una producción. |
| POST | `/api/producciones` | — | Crea una producción. |
| PUT | `/api/producciones/{id}` | — | Actualiza una producción. |
| DELETE | `/api/producciones/{id}` | Solo `Administrador` | Elimina la producción (cascada a sus proyectos/escenas). |

**Validaciones y reglas de negocio:**
- El `UsuarioResponsableId` **se ignora del body** si quien llama es `Productor` — se fuerza al usuario del token. Solo `Administrador` puede asignarla a otro usuario.
- Un `Productor` solo puede editar **sus propias** producciones (se compara contra el token).
- El usuario responsable debe existir.

### Proyectos
`Authorize: Administrador, Productor`

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/proyectos` | Lista todos los proyectos con su producción y cantidad de escenas. |
| GET | `/api/proyectos/por-produccion/{produccionId}` | Filtra proyectos de una producción. |
| GET | `/api/proyectos/{id}` | Detalle de un proyecto. |
| POST | `/api/proyectos` | Crea un proyecto (queda en estado `Planificacion`). |
| PUT | `/api/proyectos/{id}` | Actualiza datos y estado del proyecto. |
| DELETE | `/api/proyectos/{id}` | Solo `Administrador`. |

**Validaciones:** la `ProduccionId` debe existir.

### Locaciones
`Authorize: Administrador, Productor`

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/locaciones` | Lista todas las locaciones. |
| GET | `/api/locaciones/{id}` | Detalle de una locación. |
| POST | `/api/locaciones` | Crea una locación. |
| PUT | `/api/locaciones/{id}` | Actualiza una locación. |
| DELETE | `/api/locaciones/{id}` | Solo `Administrador`. |

**Validaciones:** no se puede eliminar una locación que tiene escenas asociadas (devuelve `409 Conflict`).

### Escenas
`Authorize: cualquier usuario autenticado` (lectura abierta a los 4 roles; escritura restringida)

| Método | Ruta | Roles | Descripción |
|---|---|---|---|
| GET | `/api/escenas` | Todos | Lista todas las escenas (la usan Web, Windows y Móvil por igual). |
| GET | `/api/escenas/por-proyecto/{proyectoId}` | Todos | Filtra escenas de un proyecto. |
| GET | `/api/escenas/{id}` | Todos | Detalle de una escena. |
| POST | `/api/escenas` | `Administrador`, `Productor` | Crea una escena (estado inicial `Programada`). |
| PUT | `/api/escenas/{id}` | `Administrador`, `Productor` | Actualiza datos/estado de la escena. |
| DELETE | `/api/escenas/{id}` | `Administrador` | Elimina la escena. |

**Validaciones:** `ProyectoId` y `LocacionId` deben existir. El estado de la escena **no se debe editar manualmente en producción** desde aquí durante la grabación — eso lo hace el módulo Móvil automáticamente.

---

## 🖥️ Windows — Área técnica (TecnicoAV)

### Equipos
`Authorize: Administrador, TecnicoAV` (lectura también abierta a `Productor`)

| Método | Ruta | Roles | Descripción |
|---|---|---|---|
| GET | `/api/equipos` | + `Productor` | Lista todos los equipos. |
| GET | `/api/equipos/disponibles` | + `Productor` | Solo equipos en estado `Disponible` — lo usa el Productor para asignar recursos desde Web. |
| GET | `/api/equipos/{id}` | + `Productor` | Detalle de un equipo. |
| POST | `/api/equipos` | `Administrador`, `TecnicoAV` | Crea un equipo (estado inicial `Disponible`). |
| PUT | `/api/equipos/{id}` | `Administrador`, `TecnicoAV` | Actualiza datos/estado del equipo. |
| DELETE | `/api/equipos/{id}` | `Administrador` | Elimina el equipo. |

**Validaciones:** `NumeroSerie` único (si se envía). No se puede eliminar un equipo con historial de asignaciones o mantenimientos (`409 Conflict`).

### Mantenimientos
`Authorize: Administrador, TecnicoAV`

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/mantenimientos` | Lista todos los mantenimientos. |
| GET | `/api/mantenimientos/por-equipo/{equipoId}` | Historial de mantenimientos de un equipo. |
| POST | `/api/mantenimientos` | Registra un mantenimiento. |
| PATCH | `/api/mantenimientos/{id}/finalizar` | Marca el mantenimiento como terminado. |

**Validaciones y sincronización:**
- No se puede mandar a mantenimiento un equipo que está `Asignado` a una escena.
- Al crear el mantenimiento, `Equipo.Estado` pasa automáticamente a `EnMantenimiento`.
- Al finalizar, `Equipo.Estado` vuelve a `Disponible`.

### AsignacionEquipos
`Authorize: Administrador, Productor, TecnicoAV` (compartido Web/Windows)

| Método | Ruta | Roles | Descripción |
|---|---|---|---|
| GET | `/api/asignacionequipos` | Todos los del grupo | Lista todas las asignaciones. |
| GET | `/api/asignacionequipos/por-escena/{escenaId}` | Todos los del grupo | Equipos asignados a una escena. |
| POST | `/api/asignacionequipos` | Todos los del grupo | El Productor asigna un equipo a una escena desde Web. |
| PATCH | `/api/asignacionequipos/{id}/devolver` | `Administrador`, `TecnicoAV` | Confirma la devolución del equipo. |

**Validaciones y sincronización:**
- El equipo debe estar `Disponible` para poder asignarse (si no, `400 Bad Request` con el estado actual).
- Al asignar, `Equipo.Estado` pasa a `Asignado`.
- Al devolver, `Equipo.Estado` vuelve a `Disponible`. Solo `TecnicoAV`/`Administrador` puede confirmar la devolución — el Productor no.

---

## 📱 Móvil — Equipo de producción (EquipoProduccion)

### Grabaciones
`Authorize: Administrador, EquipoProduccion, Productor` (Productor solo lectura, para ver avance desde Web)

| Método | Ruta | Roles | Descripción |
|---|---|---|---|
| GET | `/api/grabaciones` | Todos los del grupo | Lista todas las grabaciones. |
| GET | `/api/grabaciones/por-escena/{escenaId}` | Todos los del grupo | Grabaciones de una escena. |
| GET | `/api/grabaciones/{id}` | Todos los del grupo | Detalle de una grabación. |
| POST | `/api/grabaciones/iniciar/{escenaId}` | `Administrador`, `EquipoProduccion` | Inicia la grabación de una escena desde el móvil. |
| PATCH | `/api/grabaciones/{id}/finalizar` | `Administrador`, `EquipoProduccion` | Finaliza la grabación. |

**Validaciones y sincronización:**
- No se puede iniciar una grabación si ya hay una `EnCurso` para esa escena.
- El `UsuarioId` que graba se toma del token, no del body.
- Al iniciar: `FechaHoraInicio = ahora`, `Grabacion.Estado = EnCurso`, y **`Escena.Estado = EnGrabacion`**.
- Al finalizar: `FechaHoraFin = ahora`, `Grabacion.Estado = Finalizada`, y **`Escena.Estado = Grabada`**.

### Incidencias
`Authorize: Administrador, EquipoProduccion, TecnicoAV`

| Método | Ruta | Roles | Descripción |
|---|---|---|---|
| GET | `/api/incidencias` | Todos los del grupo | Lista todas las incidencias. |
| GET | `/api/incidencias/por-grabacion/{grabacionId}` | Todos los del grupo | Incidencias de una grabación. |
| GET | `/api/incidencias/pendientes` | `Administrador`, `TecnicoAV` | Incidencias sin resolver — las consulta el técnico desde Windows. |
| POST | `/api/incidencias` | `Administrador`, `EquipoProduccion` | Reporta una incidencia desde el móvil. |
| PATCH | `/api/incidencias/{id}/resolver` | `Administrador`, `TecnicoAV` | El técnico marca la incidencia como resuelta desde Windows. |

**Validaciones:** la `GrabacionId` debe existir. `UsuarioReportaId` se toma del token, no del body. Este endpoint es el puente **Móvil → Windows**: lo que se reporta en campo lo resuelve el área técnica.

### MaterialAudiovisual
`Authorize: Administrador, EquipoProduccion, Productor`

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/materialaudiovisual/por-grabacion/{grabacionId}` | Archivos subidos de una grabación. |
| POST | `/api/materialaudiovisual` | Registra metadata de un archivo (video/audio/imagen). |

**Validaciones:** la `GrabacionId` debe existir. `RutaArchivo` es la URL del storage externo (Azure Blob/S3) — la API **no recibe el binario**, solo la metadata y la ruta.

---

## Resumen de respuestas HTTP usadas

| Código | Cuándo se usa |
|---|---|
| `200 OK` | Consulta u operación exitosa que devuelve datos |
| `201 Created` | Recurso creado (incluye header `Location`) |
| `204 No Content` | Actualización/eliminación exitosa sin cuerpo de respuesta |
| `400 Bad Request` | Regla de negocio violada (ej: equipo no disponible, FK inexistente) |
| `401 Unauthorized` | Token ausente, inválido o expirado |
| `403 Forbidden` | Token válido pero el rol no tiene permiso para esa ruta |
| `404 Not Found` | El recurso solicitado no existe |
| `409 Conflict` | No se puede eliminar por dependencias existentes |

---

## Matriz rápida: qué app usa cada controller

| Controller | Web | Windows | Móvil |
|---|:---:|:---:|:---:|
| Auth | ✅ | ✅ | ✅ |
| Producciones | ✅ | | |
| Proyectos | ✅ | | |
| Locaciones | ✅ | | |
| Escenas | ✅ (escribe) | 👁️ (lee) | 👁️ (lee) |
| Equipos | 👁️ (lee) | ✅ | |
| Mantenimientos | | ✅ | |
| AsignacionEquipos | ✅ (asigna) | ✅ (devuelve) | |
| Grabaciones | 👁️ (lee) | | ✅ |
| Incidencias | | ✅ (resuelve) | ✅ (reporta) |
| MaterialAudiovisual | ✅ | | ✅ |

✅ = crea/edita &nbsp;&nbsp; 👁️ = solo lectura
