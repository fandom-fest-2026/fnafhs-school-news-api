# FNAFHS School News API

Backend de la comunidad FNAFHS, construido como **monolito modular organizado por bounded contexts**, siguiendo la distribución de Vigía. Cada contexto agrupa sus capas y un único `Shared` reúne los elementos transversales. Las pruebas de arquitectura comprueban los límites de dependencias dentro de una sola aplicación ASP.NET Core.

Repositorio: [fandom-fest-2026/fnafhs-school-news-api](https://github.com/fandom-fest-2026/fnafhs-school-news-api).

## Qué funciona en esta primera versión

- Acceso mediante Supabase: inicio de sesión, renovación, cierre de la sesión actual e identidad del usuario.
- Validación de JWT firmados: firma, emisor, audiencia, caducidad y sujeto UUID.
- Editorial: enviar publicaciones pendientes, consultar las propias, revisar y publicar o rechazar.
- Feed público con filtros y paginación; las publicaciones pendientes y rechazadas solo las ven su autor o los revisores autorizados.
- Autorización tanto en los endpoints como en los casos de uso.
- Límite de intentos de acceso, CORS explícito, validación de entrada y respuestas de error sin detalles internos.
- Persistencia temporal para ejecutar sin dependencias externas y adaptador PostgreSQL compatible con la tabla `public.articles` del proyecto existente.
- Pruebas de dominio, casos de uso, validación real de JWT y peticiones HTTP.

**La web original continúa independiente.** El nuevo frontend `fnafhs-school-news-application` consume esta API. Ahora se incluyen perfil y afiliación explícita a casas, gestión de bandas, solicitudes de clubes, Kiosko con catálogos vacíos y especial de Navidad bloqueado por defecto. Los catálogos públicos funcionan sin Supabase; las operaciones privadas necesitan un proveedor de identidad de pruebas. Comentarios, votos, contenido interno de clubes y subida de archivos todavía no están migrados. Consulta [la integración de la aplicación](docs/application-integration.md).

## Stack tecnológico

| Parte | Tecnología |
| --- | --- |
| Lenguaje y runtime | C# y .NET 10 |
| API HTTP | ASP.NET Core, controladores REST y Problem Details |
| Datos | PostgreSQL con Entity Framework Core y Npgsql |
| Identidad | Supabase Auth y validación JWT RS256 / ES256 mediante JWKS |
| Documentación | OpenAPI y Scalar, disponibles en Development |
| Pruebas | xUnit, WebApplicationFactory, NetArchTest.Rules y claves RSA temporales |
| Organización | DDD por contextos, dentro de un monolito modular |
| Versionado | Gitflow con `main`, `develop` y ramas de trabajo |

## Ejecutar localmente en Windows

Necesitas el SDK de .NET 10. `global.json` selecciona ese SDK; si tienes varios, el comando de .NET del sistema puede apuntar a otra instalación.

En PowerShell, abre esta carpeta y ejecuta:

```powershell
cd "C:\Users\FABIAN\OneDrive\Documentos\ChatGPT\Fnafhs-school-news\fnafhs-school-news-api"
git switch develop
.\scripts\run-local.ps1
```

El script busca el SDK en `$HOME\.dotnet\dotnet.exe` y después en PATH. También puedes usar los comandos estándar si `dotnet --version` muestra 10.x:

```powershell
dotnet restore FnafhsSchoolNews.sln
dotnet run --project src/FnafhsSchoolNews.Api --launch-profile local
```

Direcciones:

- API: <http://127.0.0.1:5080/api/v1/articles>.
- Estado del proceso: <http://127.0.0.1:5080/health/live>.
- Documentación: <http://127.0.0.1:5080/scalar>.
- Documento OpenAPI: <http://127.0.0.1:5080/openapi/v1.json>.

Detén la API con `Ctrl+C`. La configuración inicial usa **InMemory**: empieza vacía y pierde sus datos al detenerse. No conecta con ninguna base remota. El endpoint de acceso devuelve `503` mientras no configures un proyecto de Supabase de pruebas; los endpoints privados responden `401` sin un token válido. No hay cuentas ni contraseñas de demostración ni un acceso alternativo de administrador.

Para otro puerto:

```powershell
.\scripts\run-local.ps1 -Port 5081
```

### Ejecutar pruebas

```powershell
.\scripts\test-local.ps1
```

Equivalente con .NET 10 en PATH:

```powershell
dotnet test FnafhsSchoolNews.sln
```

Las pruebas no llaman a Supabase ni acceden a PostgreSQL real. Los JWT de prueba se firman con claves RSA temporales dentro del proceso de pruebas; esa configuración no forma parte del servidor que se ejecuta normalmente.

## Configurar Supabase de pruebas

Crea un archivo ignorado por Git en `src/FnafhsSchoolNews.Api/appsettings.Local.json`, usando el ejemplo siguiente con los valores de un **proyecto separado de pruebas**:

```json
{
  "Supabase": {
    "Url": "https://TU-PROYECTO-DE-PRUEBAS.supabase.co",
    "PublishableKey": "TU-CLAVE-PUBLICABLE",
    "Audience": "authenticated"
  }
}
```

La URL se usa tanto para Auth como para el emisor y las claves públicas JWKS. Esta versión acepta proyectos con claves asimétricas RS256 o ES256; un proyecto antiguo que todavía use HS256 necesita una decisión de integración aparte. No pegues una clave secreta, una contraseña de base de datos o un token de usuario en los archivos versionados.

### Marcadores de configuración

Los archivos [.env.example](.env.example) y [config/appsettings.Local.example.json](config/appsettings.Local.example.json) usan **`UPC 123`** como marcador localizable con Ctrl+F. No es una contraseña funcional. Sustituye cada aparición por el dato correspondiente; la API rechaza el arranque si ese marcador aparece en la configuración activa.

Para configurar el acceso local, copia el ejemplo JSON a `src/FnafhsSchoolNews.Api/appsettings.Local.json` y edítalo antes de iniciar. Si todavía no tienes los datos de un proyecto de pruebas, no copies el ejemplo: la configuración inicial vacía permite revisar el modo temporal.

Los `.env` no se cargan automáticamente. En un hosting, introduce las variables en su panel de configuración. El `.env` real y el JSON local están ignorados por Git, excluidos del contexto Docker y fuera del paquete de publicación; solo se versionan los ejemplos con marcadores. No coloques credenciales reales en `appsettings.json`.

### Paquete e imagen de la API

El [Dockerfile](Dockerfile) compila y publica la API para .NET 10; la imagen final ejecuta el proceso como usuario sin privilegios y escucha en el puerto 8080. No incluye credenciales. Para construirlo en un equipo con Docker en funcionamiento:

```sh
docker build -t fnafhs-school-news-api .
```

Arrancar en Production requiere completar las variables del ejemplo y una base preparada. El contenedor no crea tablas ni aplica migraciones. Proporcionar un `.env` real mediante `docker run --env-file` carga las variables en el proceso; no copia el archivo a la imagen. No ejecutes el ejemplo sin reemplazar primero los marcadores.

El hosting debe proporcionar HTTPS. Si un proxy termina HTTPS y reenvía HTTP al contenedor, configura sus IPs de confianza en `ReverseProxy__KnownProxies__0`, etc. La API solo procesa cabeceras reenviadas de proxies de confianza; no acepta cualquier dirección. El endpoint `/health/live` admite la comprobación HTTP interna de disponibilidad. Configura `AllowedHosts` con el dominio de la API y `Cors__AllowedOrigins__0` con el origen exacto del frontend. El plan concreto de hosting y sus direcciones de proxy se revisan antes de desplegar.

La configuración en Development rechaza expresamente la dirección del proyecto de producción que usa actualmente el frontend. Fuera de Development y Testing, el servidor exige Supabase configurado y rechaza InMemory. No se ha cambiado la configuración de ningún proyecto remoto.

### Acceso y sesiones

1. El cliente envía correo y contraseña a `POST /api/v1/auth/login` por HTTPS en un entorno publicado.
2. La API solicita la sesión a Supabase Auth, sin almacenar las contraseñas.
3. El cliente adjunta `Authorization: Bearer <accessToken>` a las operaciones privadas.
4. La API valida el token antes de ejecutar las operaciones. Nunca toma el autor de una publicación de un campo enviado por el cliente.
5. `POST /api/v1/auth/refresh` renueva la sesión. `POST /api/v1/auth/logout` cierra la sesión actual en Supabase.

Un JWT ya emitido puede seguir siendo válido hasta su vencimiento aunque se cierre la sesión; el cierre de sesión no promete invalidar instantáneamente todos los access tokens. Define la duración de los tokens y las opciones de MFA en el proyecto de pruebas antes de preparar producción. La forma de guardar los tokens en el navegador se decidirá al integrar el frontend; no se ha añadido almacenamiento de tokens a la página actual.

El permiso editorial se obtiene exclusivamente de `app_metadata.editorial_role` firmado por Supabase, con valor `editor`, `moderator` o `admin`. Es metadata administrada desde un servicio de confianza. `user_metadata`, el correo, el rol genérico `authenticated` y los permisos de GitHub no conceden ese acceso. El campo `profiles.role` del sistema anterior no se sincroniza automáticamente con este permiso.

## Endpoints

| Método y ruta | Acceso | Función |
| --- | --- | --- |
| `GET /health/live` | Público | Comprueba que el proceso responde; no comprueba la base de datos. |
| `POST /api/v1/auth/login` | Público, limitado | Inicia sesión con Supabase. |
| `POST /api/v1/auth/refresh` | Público, limitado | Renueva los tokens de una sesión. |
| `POST /api/v1/auth/logout` | Usuario | Cierra la sesión actual. |
| `GET /api/v1/auth/me` | Usuario | Muestra la identidad validada y si puede revisar. |
| `GET /api/v1/articles` | Público | Feed publicado; `category`, `offset` y `limit` opcionales. |
| `GET /api/v1/articles/mine` | Usuario | Publicaciones del propio usuario. |
| `GET /api/v1/articles/{id}` | Según visibilidad | Publicación pública, propia o accesible a un revisor. |
| `POST /api/v1/articles` | Usuario | Crea una publicación pendiente. |
| `POST /api/v1/articles/{id}/review` | Revisor | Aprueba o rechaza una publicación pendiente. |

El envío usa `title`, `subtitle`, `content`, `category`, `dayOfWeek` y `editionDate`. No acepta campos adicionales como `authorId` o `status`. Ejemplos de peticiones en [requests.http](requests.http).

## PostgreSQL y datos existentes

El adaptador de EF Core mapea las columnas existentes de `public.articles`. Para habilitarlo debes configurar `Database:Provider` como `Postgres` y la cadena `ConnectionStrings:Database` fuera del control de versiones. En Development solo se admite una base en localhost. Consulta el [esquema mínimo local](database/local-editorial.sql) si quieres preparar una base vacía independiente.

**El arranque no crea tablas, no aplica migraciones ni siembra datos.** No ejecutes el esquema local sobre el proyecto de la comunidad. La compatibilidad de mapeo se prueba sin conexión; todavía no se ha probado con un servidor PostgreSQL real ni con los datos de producción.

La conexión directa de EF utiliza el rol PostgreSQL de su cadena de conexión. No hereda automáticamente el JWT de cada usuario ni las políticas RLS de la Data API. Por eso la API realiza sus controles de acceso en los casos de uso; el usuario de base debe tener los permisos mínimos y la integración con RLS debe revisarse antes de habilitar una base remota. No hace falta usar `service_role` para este adaptador.

## Estructura DDD

```text
src/
  FnafhsSchoolNews.Api/
    Editorial/
      Domain/                     # Article, comandos y contratos de repositorio
      Application/                # Casos de uso y permisos editoriales
      Infrastructure/             # Persistencia temporal y PostgreSQL
      Interfaces/REST/            # Controlador y recursos HTTP
      EditorialRegistration.cs
    IdentityAndAccess/
      Application/Contracts/      # Actor verificado, sesión y puerto de identidad
      Infrastructure/             # Supabase Auth y validación JWT
      Interfaces/                 # REST y fachada de identidad (ACL)
      IdentityAndAccessRegistration.cs
    Community/                    # Casas, personajes, perfil y pertenencia
    Departments/                  # Clubes y solicitudes de participación
    Bands/                        # Bandas, integrantes, solicitudes y roles
    Kiosk/                        # Tiendas y catálogos vacíos
    SeasonalEvents/               # Disponibilidad y galería de Navidad
    Shared/                       # Único Shared, hermano de los contextos
      Domain/
      Application/
      Infrastructure/
      Interfaces/
    Program.cs                    # Composición de la aplicación
tests/
  FnafhsSchoolNews.Tests/          # Dominio, HTTP, seguridad y arquitectura
```

Cada contexto implementado agrupa sus capas. `Domain` y `Application` no dependen de ASP.NET, EF o Supabase. El contrato de repositorio pertenece al dominio; infraestructura lo implementa. Cada registro de contexto compone sus dependencias y `Program.cs` los invoca. Identidad delega las cuentas a Supabase: todavía no requiere un agregado propio ni una carpeta vacía `Domain`.

| Navegación de la comunidad | Contexto del backend | Estado |
| --- | --- | --- |
| Colegio y Acerca | Vistas informativas; no necesitan un contexto propio | Frontend existente |
| Periódico escolar, todas las secciones y Colabora | `Editorial` | Envío de texto, feed, filtros y revisión implementados |
| Noticias, rumores, entrevistas, eventos, avisos, cartas, batallas y ships | Categorías de `Editorial` | Filtro `category`; no son ocho contextos distintos |
| Acceso y sesión | `IdentityAndAccess` | Implementado; proveedor remoto pendiente de pruebas aisladas |
| Equipos HS: Los clásicos, Toys, Nightmare, Mai y Puppet, etc. | `Community` | Catálogo, perfil, hasta dos casas y personaje favorito |
| Departamentos: ciencias, computación, deportes, literatura, arte, etc. | `Departments` | Catálogo, solicitudes, revisión y designación |
| Bandas escolares | `Bands` | Creación, edición, reclutamiento, solicitudes, salida y disolución |
| Kiosko | `Kiosk` | Directorio público de tiendas provisionales y catálogos vacíos |
| Especial de Navidad y futuros especiales | `SeasonalEvents` | Estado de disponibilidad; galería bloqueada por defecto |

Cada contexto implementa sus casos de uso y mantiene sus adaptadores. Los catálogos proceden de la referencia actualizada al commit `8e85db6`. Navidad conserva sus datos, pero la API no expone sus medios mientras esté bloqueada. No se programa una fecha nueva. Los datos de módulos se guardan mediante repositorios propios sobre almacenamiento versionado, descrito en [application-integration.md](docs/application-integration.md). `Shared` es soporte transversal, **no un bounded context de negocio**, y no se repite dentro de los demás. Véase [la decisión de arquitectura](docs/architecture.md).

## Gitflow

- `main`: referencia de la versión estable recibida del repositorio.
- `develop`: integración del backend para revisión antes de una entrega estable.
- `feature/ddd-context-structure`: reorganización por contextos ya integrada.
- `feature/community-web-integration`: ampliación para conectar la nueva aplicación web; se publica y se integra en `develop` tras pasar CI.
- Funciones posteriores: `feature/<nombre>` desde `develop`, pruebas, PR e integración en `develop`. Las correcciones ordinarias pueden usar `fix/<nombre>`; `hotfix/<nombre>` se reserva para un fallo urgente de una versión publicada.
- CI comprueba las ramas `feature/**` y los PR a `develop`. Una entrega estable requiere un paso posterior hacia `main`; esta reorganización no lo hace.

Los commits siguen Conventional Commits: `feat:`, `fix:`, `refactor:`, `docs:`, `test:`, `build:` y `chore:` según el cambio. La reorganización usa `refactor(architecture): ...`; las integraciones usan `chore(gitflow): ...`. Las credenciales reales nunca forman parte de esos commits.

El código de integración se publica en `develop` cuando se autoriza su revisión. `main` conserva la base estable hasta preparar una entrega. La API necesita alojamiento que ejecute .NET cuando se decida desplegar; GitHub Pages solo sirve el frontend estático. Subir el código no despliega la API ni cambia la base de datos.

La [evaluación de hosting y ruta de despliegue](docs/deployment.md) explica qué contratar, qué puede conservarse en GitHub Pages, los costos separados de Supabase y los pasos pendientes para staging y producción.
