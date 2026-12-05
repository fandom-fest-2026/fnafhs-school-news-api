# Decisión de arquitectura

## Un monolito modular para la comunidad

La forma de navegar por el frontend y la arquitectura del backend son decisiones diferentes: una single page application puede consumir un monolito modular. La API se despliega como una sola aplicación; DDD organiza sus modelos y responsabilidades internamente. No se añaden microservicios, mensajería ni infraestructura distribuida a esta primera etapa.

Los proyectos de la solución permiten comprobar las dependencias al compilar:

```text
Domain <- Application <- Infrastructure
             ^               ^
             +----- Api -----+
```

## Contextos

| Contexto | Responsabilidad | Estado |
| --- | --- | --- |
| Editorial | Envío, visibilidad y revisión de publicaciones | Implementado para texto |
| IdentityAndAccess | Sesiones delegadas a Supabase, identidad y autorización | Implementado; integración remota pendiente de credenciales de pruebas |
| Community | Casas, personaje favorito, perfiles comunitarios | Pendiente |
| Bands | Bandas, roles e integrantes del evento | Pendiente |
| Departments | Participación y operaciones de departamentos | Pendiente |

Las elecciones se delimitarán al desarrollar sus reglas; no se decide que todo apartado del menú sea un contexto independiente. Shared contiene únicamente contratos o errores transversales, no reglas de todos los módulos.

## Publicaciones como primer recorrido completo

El controlador valida la forma de la petición y obtiene un actor del JWT comprobado. El caso de uso coordina repositorio y agregado. Article determina las reglas de creación y transición de estado. El repositorio no decide quién tiene permiso de revisar; guarda la decisión con una condición de concurrencia para no reemplazar otra revisión.

El feed solo consulta publicaciones publicadas. Un ID conocido no permite leer una pendiente ajena: el caso de uso devuelve 404. La entrada no admite autor ni estado. La API no trata como HTML de confianza el texto guardado; el frontend deberá mostrarlo como texto o sanitizarlo antes de ofrecer formato enriquecido.

## Identidad y permisos

Supabase conserva las cuentas. La API no emite tokens de acceso propios ni guarda hashes de contraseñas. Verifica claves públicas asimétricas con caché JWKS. El permiso editorial procede de metadata administrada firmada, no de metadata editable por usuarios.

La API REST devuelve la sesión al cliente; la integración web debe decidir la estrategia de sesión, preferentemente con un diseño que limite la exposición de tokens. El cambio del frontend a un patrón de cookies HttpOnly / BFF requeriría además diseñar protección CSRF y gestión de sesiones en servidor; no se afirma implementado aquí.

## Datos y transición

InMemory es un modo local temporal, no una base de producción. PostgreSQL es un adaptador preparado que mapea la tabla existente y no se conecta hasta seleccionarlo. Antes de habilitar Supabase real se necesitan un entorno aislado, permisos mínimos, pruebas de integración PostgreSQL y una transición revisada del esquema existente. No se aplican migraciones al arrancar.

El frontend continúa usando su conexión actual. La futura integración debe trasladar una operación por vez a la API y revisar los permisos directos de la Data API para que las reglas del servidor no se puedan evitar mediante una ruta alternativa. Crear el repositorio de la API no cambia por sí solo los permisos de Supabase.

## Fuentes de referencia

- [ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/overview?view=aspnetcore-10.0).
- [Capas y modelo de dominio](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/ddd-oriented-microservice).
- [Validación de JWT](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0).
- [Claves de firma de Supabase](https://supabase.com/docs/guides/auth/signing-keys).
- [EF Core con PostgreSQL](https://www.npgsql.org/efcore/).
