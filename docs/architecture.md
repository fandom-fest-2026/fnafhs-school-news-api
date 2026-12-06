# Arquitectura por contextos

## Monolito modular y distribución de Vigía

Una sola aplicación ASP.NET Core ejecuta el backend. Dentro de `src/FnafhsSchoolNews.Api`, los contextos son carpetas hermanas y cada uno aloja sus capas. La referencia es la distribución del proyecto local `VigiaPlatform.API`: contexto primero, capas dentro, registro por contexto y `Shared` transversal en un solo lugar.

Se reemplaza la distribución anterior de cuatro proyectos globales por un proyecto web y uno de pruebas. Se conservan C# / .NET 10, las rutas REST y las reglas existentes. Las restricciones que antes separaban proyectos ahora se comprueban sobre namespaces y dependencias compiladas mediante NetArchTest.Rules. Dentro de una misma aplicación, mantener estas pruebas es parte del control de la arquitectura.

```text
FnafhsSchoolNews.Api/
  Editorial/           Domain, Application, Infrastructure, Interfaces
  IdentityAndAccess/   Application, Infrastructure, Interfaces
  Community/           alcance documentado, implementación pendiente
  Departments/         alcance documentado, implementación pendiente
  Bands/               alcance documentado, implementación pendiente
  SeasonalEvents/      alcance propuesto, implementación pendiente
  Shared/              Domain, Application, Infrastructure, Interfaces
  Program.cs
```

Identidad delega las cuentas a Supabase: no se inventa un agregado vacío para completar cuatro carpetas. Los contextos pendientes cuentan con un README propio y recibirán capas cuando se implemente su comportamiento.

## Lenguaje del negocio y límites

Un bounded context delimita reglas y vocabulario propios. Un enlace del menú puede mostrar una vista de un contexto o combinar información de varios; no crea automáticamente otro contexto. Estos límites son una propuesta inicial basada en el frontend existente y la descripción del producto.

| Contexto | Responsabilidad | Fuera de su alcance | Estado |
| --- | --- | --- | --- |
| Editorial | Publicación, categoría, edición, autor, pendiente, revisión, aprobación y rechazo. Incluye Colabora y el periódico escolar. | Cuentas, afiliación a casas e integrantes de bandas. | Implementado para texto. |
| IdentityAndAccess | Sesión, identidad validada, tokens y permisos administrados. | Perfil comunitario completo y reglas de publicación. | Implementado; falta probar con Supabase aislado. |
| Community | Equipos HS como casas, pertenencia, personaje favorito y perfil/credencial. | Bandas y clubes. Visitar una casa nunca implica unirse. | Pendiente. |
| Departments | Clubes de ciencias, computación, deportes, literatura, arte, teatro, etc.; participación y actividades. | Afiliación a una casa y composición de bandas. | Pendiente. |
| Bands | Banda escolar del evento, liderazgo, integrantes, reclutamiento, género y roles musicales. | Casas y clubes generales. | Pendiente, separado aunque su enlace esté bajo Departamentos. |
| SeasonalEvents | Especiales como Navidad, ventana de apertura y participación específica de temporada. | Noticias etiquetadas como evento y calendario editorial. | Límite propuesto; pendiente validar reglas e implementar. |

Colegio y Acerca son vistas informativas. Noticias, rumores, entrevistas, eventos, avisos, cartas, batallas y ships son categorías de Editorial. Una noticia sobre Navidad pertenece a Editorial; las reglas de apertura y participación de un especial pertenecerán a SeasonalEvents. Un departamento podrá publicar una noticia mediante un caso de uso de Editorial, sin escribir directamente en su repositorio.

No se renombra navegación, se activa Navidad, se implanta i18n ni se modifica el frontend en este cambio.

## Capas, contratos y composición

- `Domain`: agregados, comandos y contratos de repositorio sin EF, HTTP ni Supabase. En Editorial, `Article` conserva reglas y transiciones; `IArticleRepository` define el puerto de persistencia.
- `Application`: coordina casos de uso y permisos con dominio y contratos permitidos. `ArticleService` usa el contrato `Actor` de Identidad y el repositorio editorial.
- `Infrastructure`: implementa puertos y conecta proveedores. Editorial contiene sus repositorios y `EditorialDbContext`; Identidad contiene Supabase Auth, opciones y validación JWT/JWKS.
- `Interfaces`: controladores REST, recursos y fachadas de integración. `ActorAccess` adapta claims ya verificados al contrato `Actor`.
- `EditorialRegistration` e `IdentityAndAccessRegistration`: puntos de composición de cada módulo. `Program.cs` los invoca y configura HTTP.

Editorial solo consume `IdentityAndAccess.Application.Contracts` y la fachada `IdentityAndAccess.Interfaces.ACL`. No consume el cliente Supabase, opciones JWT ni controlador de acceso. Identidad no depende de entidades o repositorios editoriales. `CanReview` forma parte del contrato de identidad actual; el caso de uso editorial sigue comprobándolo antes de revisar.

`Shared` es un único hermano de los contextos, no un contexto de negocio. Alberga excepciones del protocolo común, validación de configuración y conversión de errores HTTP. No conoce agregados, repositorios ni servicios de los contextos. No se crea una entidad global `Group` para casas, bandas y clubes.

Las pruebas de arquitectura verifican que dominio y aplicación no dependan de adaptadores o frameworks; que los contextos solo crucen el límite de identidad autorizado; que infraestructura no invoque interfaces HTTP; y que Shared no dependa de contextos. Los tipos compartidos deben tener una sola raíz de namespace.

## Comportamiento conservado

El controlador editorial valida la petición y obtiene un actor del JWT comprobado. El caso de uso coordina repositorio y agregado; Article determina reglas de creación y revisión. La escritura de una revisión conserva la condición de concurrencia para no reemplazar otra decisión.

El feed solo muestra publicaciones publicadas. Una pendiente ajena devuelve 404 aunque se conozca su UUID; autor y estado no se aceptan en el envío. El frontend deberá representar el contenido como texto o sanitizarlo antes de ofrecer HTML enriquecido.

Supabase conserva las cuentas. La API comprueba firma, emisor, audiencia, vencimiento y UUID mediante claves asimétricas y caché JWKS. El permiso editorial procede de `app_metadata.editorial_role` firmado, no de datos editables por el usuario. No se guardan contraseñas ni se implementan todavía sesiones web con cookies HttpOnly / BFF.

## Datos y transición

InMemory continúa como modo local temporal. PostgreSQL mantiene el mapeo de `public.articles`, sin crear tablas ni aplicar migraciones al arrancar. Las pruebas de mapeo no abren una conexión real. Antes de habilitar una base remota se requieren permisos mínimos, revisión del esquema y pruebas de integración aisladas.

El frontend de referencia es `fandom-fest-2026/fnafhs-school-news`, consultado sin modificarlo. Continúa usando su conexión actual. Esta reorganización solo se integra en develop del repositorio API; no publica una versión estable, no despliega y no modifica Pages ni Supabase. La futura integración trasladará operaciones una por una y revisará también los accesos directos a la Data API.

## Referencias

- [Frontend de la comunidad](https://github.com/fandom-fest-2026/fnafhs-school-news).
- [ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/overview?view=aspnetcore-10.0).
- [DDD y capas](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/ddd-oriented-microservice).
- [NetArchTest](https://github.com/BenMorris/NetArchTest).
- [Claves de firma de Supabase](https://supabase.com/docs/guides/auth/signing-keys).