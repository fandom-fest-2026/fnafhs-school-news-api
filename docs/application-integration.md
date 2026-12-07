# Integración de la aplicación web

La referencia se actualizó desde `fandom-fest-2026/fnafhs-school-news` en el commit `8e85db6`. Se extrajeron exclusivamente los catálogos públicos de casas/personajes, roles, departamentos y galería. No se copió `config.js`, el backup SQL ni filas de usuarios. La nueva aplicación es `fandom-fest-2026/fnafhs-school-news-application`.

## Contratos añadidos

| Contexto | Rutas principales | Reglas |
| --- | --- | --- |
| Community | `GET /api/v1/community/houses`, `GET/PUT /api/v1/community/me` | GET no crea perfil ni afiliación. El UUID procede del JWT. Hasta dos casas diferentes; favorito dentro de la primera casa. Versión obligatoria para evitar sobrescrituras. |
| Bands | `GET /api/v1/bands/catalog`, `GET/POST /api/v1/bands`, `GET/PUT/DELETE /api/v1/bands/{id}`, `GET /api/v1/bands/mine` | Una banda por miembro, 2–12 integrantes y roles del catálogo. Solo líder edita o disuelve. |
| Bands | `POST /api/v1/bands/{id}/requests`, `POST /api/v1/bands/{id}/requests/{request}/review`, `DELETE /api/v1/bands/{id}/membership?version=N` | Solicitud explícita, aceptación por líder, capacidad y membresía única comprobadas al guardar. Solicitudes privadas para líder y solicitante. |
| Departments | `GET /api/v1/departments`, `GET/POST/DELETE /api/v1/departments/{slug}/membership` | Solicitud pendiente para clubes abiertos. Equipos de designación no admiten autoingreso. |
| Departments | `GET /api/v1/departments/{slug}/requests`, `POST /api/v1/departments/{slug}/memberships/{user}/review` | Administración por metadata firmada. En equipos por designación, un administrador puede asignar un miembro sin solicitud previa. |
| Kiosk | `GET /api/v1/kiosk/shops`, `GET /api/v1/kiosk/shops/{slug}` | Tiendas provisionales y catálogo vacío. Una tienda inexistente devuelve 404. |
| SeasonalEvents | `GET /api/v1/specials/christmas/status`, `GET /api/v1/specials/christmas` | Estado sin URLs; mientras está bloqueado, la galería devuelve 423 y no expone medios. |
| Editorial | `GET /api/v1/articles?category=…&q=…&day=…&date=…&offset=…&limit=…`, `GET /api/v1/articles/pending` | Filtros en servidor y cola restringida a revisores. Envío y revisión conservan su contrato. |

Las páginas de bandas admiten hasta 100 resultados por solicitud. Los listados de solicitudes de departamentos se paginan de 100 en 100. Los errores de versión devuelven 409; el cliente debe recargar antes de reenviar un cambio.

## Persistencia nueva

Cada contexto conserva sus modelos, reglas, repositorios y registros. Los adaptadores serializan sus propios modelos y utilizan un almacén técnico versionado en Shared. Shared solo conoce ámbito, UUID, JSON, versión y reservas exclusivas de miembro; no conoce entidades de casas, bandas o clubes.

En PostgreSQL se usan `school_news_module_documents` y `school_news_module_claims`. El payload es JSONB separado por ámbito, con control de concurrencia y una restricción única por miembro/ámbito. Las reservas se sustituyen en la misma transacción que el documento, impidiendo aceptar a la misma persona en dos bandas mediante peticiones concurrentes. Este almacenamiento inicial permite desarrollar los módulos sin modificar las tablas heredadas; si crecen las búsquedas y relaciones se diseñarán tablas específicas mediante migraciones.

`database/local-community.sql` prepara esas tablas **solo en una base local o staging aislada**, tras revisar el script. RLS permanece activado sin políticas públicas. El rol privado de la API debe provisionarse con los permisos adecuados a esas tablas y sin exponerlo al navegador. No se ejecutan scripts ni migraciones al arrancar. No se ha importado ni probado una base remota. Las pruebas de mapeo generan SQL sin abrir una conexión PostgreSQL.

InMemory usa el mismo control de versión y exclusividad bajo bloqueo; es temporal y está prohibido fuera de Development/Testing. GET no crea datos. La tabla `articles` conserva el adaptador existente. La migración de perfiles, bandas y departamentos heredados necesita una transformación explícita; por ejemplo, los seis equipos clásicos se convierten en una casa con elección de personaje, y no se importan automáticamente sus claves anteriores.

## Identidad y frontend

`Actor` añade `canManageCommunity`. Ese permiso procede de `app_metadata.community_role` con `admin` o `moderator`, o del permiso editorial `admin`, siempre dentro de un JWT validado. Un editor editorial no recibe automáticamente gestión de clubes. No se acepta elevación por `user_metadata`, por un campo de perfil ni por ser owner de GitHub.

En local, CORS admite exactamente `http://127.0.0.1:5173` y `http://localhost:5173`, además de los orígenes anteriores, y los métodos GET/POST/PUT/DELETE/OPTIONS. En hosting se configura el origen HTTPS real mediante variables de entorno. No se habilita `*` ni cookies de credenciales.

La aplicación llama únicamente a esta API. Conserva tokens en memoria, coordina renovación y no escribe contraseñas o tokens en almacenamiento del navegador. Recargar requiere iniciar sesión de nuevo. Persistencia de sesión HttpOnly/BFF, registro y recuperación quedan fuera de esta entrega.

## Validación y alcance

Las pruebas cubren catálogos, visitas sin afiliación automática, perfil y propiedad, URLs, personajes, versiones, solicitudes privadas, capacidad, una banda por usuario, permisos administrativos, filtros editoriales y preflight CORS. Los flujos de navegador comprueban los formularios, la exportación PNG y catálogos contra la API local real. La autenticación remota y PostgreSQL real siguen pendientes de un entorno aislado.

No se migraron comentarios/reacciones, elecciones, contenido interno de departamentos, carga de archivos o administración completa del sitio heredado. El frontend dispone de enlaces para fotos/logos y publicaciones nuevas de texto. Se preserva la web original mientras se revisa esta primera aplicación modular en develop. No se cambian main, GitHub Pages ni Supabase.

## Estado de Navidad

SeasonalEvents:Christmas:Enabled es false por defecto y la ausencia de configuración también mantiene el bloqueo. Solo una habilitación explícita del servidor permite devolver la galería. La interfaz consulta el estado antes de montar sus medios y permanece cerrada ante errores. No hay desbloqueo desde una query, contraseña o reloj del navegador. No se modifica ninguna fecha del proyecto original.

Kiosko dispone de Domain, Application, Infrastructure e Interfaces en su propia carpeta, con un único Shared transversal. Los tres espacios provisionales se cargan de Kiosk/Infrastructure/Data/shops.json; no se importan comerciantes ni productos reales y no se conecta con Supabase.
