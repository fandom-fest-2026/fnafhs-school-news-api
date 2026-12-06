# Despliegue de FNAFHS School News

Evaluación del 5 de diciembre de 2026. Referencias de precios en USD, antes de impuestos, dominio y consumo adicional. Las promociones, renovaciones y disponibilidades dependen del país y del plazo contratado; confirmar el importe total antes de comprar.

## Qué está publicado y qué falta

El código está en `develop` del repositorio de la API. Publicarlo en GitHub permite revisarlo y ejecutar CI; no crea un servidor ni proporciona todavía una URL pública de la API. `main` conserva la versión estable inicial. La página pública existente sigue usando su conexión directa a Supabase.

El backend inicial implementa acceso mediante Supabase y publicaciones. Casas, bandas, perfiles completos, departamentos y archivos todavía no se han trasladado a la API. La seguridad del resto de la aplicación no cambia al publicar este repositorio.

## Dónde vive cada parte

| Parte | Función | Ubicación posible |
| --- | --- | --- |
| Frontend | Pantallas, navegación y formularios | GitHub Pages u otro hosting estático |
| API .NET | Reglas del negocio, permisos y operaciones | Servicio de contenedores o VPS |
| Supabase | PostgreSQL, cuentas y archivos del sistema actual | Proyecto de Supabase |
| Dominio | Nombre con el que se accede | Registrador de dominios y configuración DNS |

```mermaid
flowchart LR
    U[Persona en el navegador] --> F[Frontend estático]
    F -->|HTTPS y token de acceso| A[API ASP.NET Core]
    A --> D[PostgreSQL de Supabase]
    A --> I[Supabase Auth]
```

El login debe viajar por HTTPS al servicio de identidad/API. GitHub Pages sirve archivos estáticos, no ejecuta el servidor .NET. Un dominio propio no agrega memoria, CPU ni capacidad a GitHub Pages. La memoria del servidor de la API y la de la base de datos se dimensionan por separado. [Funcionamiento de Pages](https://docs.github.com/en/pages/getting-started-with-github-pages/what-is-github-pages).

Una SPA puede consumir un monolito modular: no es obligatorio convertir el frontend a páginas renderizadas en el servidor para ordenar el backend. La exposición a fallos depende de autenticación, autorización, validación y configuración, no solo de que la interfaz sea una SPA.

## Opciones para ejecutar esta API

| Opción | Precio de referencia del servidor | Uso recomendado y límites |
| --- | --- | --- |
| Render Free con Docker | USD 0 dentro de sus límites | Pruebas y demostraciones. Se suspende tras 15 minutos sin tráfico y puede tardar alrededor de un minuto en reactivarse. Tiene 750 horas gratuitas compartidas por workspace y otras cuotas. No lo elegiría como servicio estable para la comunidad. |
| Render de pago con Docker | Desde USD 7/mes para una instancia de 512 MB | Menos administración del sistema operativo. Se debe medir el consumo real de la API y revisar el plan de workspace y el consumo adicional. |
| Hostinger VPS KVM 1 | Equivalente a USD 6.49/mes, pagando USD 155.76 por 24 meses; renovación publicada USD 11.99/mes por 24 meses | 1 vCPU y 4 GB de RAM. Adecuado técnicamente para preparar la API con Docker o .NET. Exige administración del servidor. La oferta no es un pago mensual de USD 6.49. |
| DigitalOcean Basic Droplet | USD 12/mes para 1 vCPU y 2 GiB de RAM; existe una opción de 1 GiB por USD 6/mes | VPS con control del servidor. La opción de 2 GiB ofrece margen inicial para API, sistema y proxy; se confirma con mediciones. Backups y otros servicios pueden agregar cargos. |
| HostGator VPS | Solicitar cotización y renovación del plan concreto | Su oferta VPS permite control del sistema. Confirmar soporte de .NET 10 o Docker y el sistema operativo antes de contratar. No se verificó un precio final comparable en su página dinámica. |

Fuentes por opción: [Render Free](https://render.com/docs/free), [tarifas de Render](https://render.com/pricing?trk=public_profile__reactions-text), [soporte Docker de Render](https://render.com/docs/docker), [Hostinger VPS](https://www.hostinger.com/vps-hosting?lang=en), [ASP.NET en Hostinger](https://www.hostinger.com/support/8184984-how-to-launch-an-asp-net-application-at-hostinger/), [DigitalOcean](https://www.digitalocean.com/pricing/droplets), [HostGator VPS](https://www.hostgator.com/vps-hosting).

La comparación anterior del chat «Comparar opciones de hosting» sirve como referencia para frontend y planes generales. En este proyecto, los planes que anuncian Node.js, WordPress o PHP no demuestran compatibilidad con la API .NET. Hostinger documenta ASP.NET Core en VPS; elegir el producto concreto es importante.

## El costo de Supabase es independiente

Se puede empezar con Supabase Free para pruebas: incluye 500 MB de base de datos y 1 GB de archivos; los proyectos se pausan tras una semana sin actividad. Pro parte de USD 25/mes, incluye el primer proyecto y backups diarios con retención de siete días. Los proyectos adicionales y el consumo fuera de cuota pueden incrementar el costo. [Precios de Supabase](https://supabase.com/pricing).

Ejemplo orientativo: Render desde USD 7 + Supabase Pro desde USD 25 suma una base de USD 32/mes, antes de dominio, impuestos y extras. Un Droplet de USD 12 + Supabase Pro suma USD 37/mes bajo las mismas exclusiones. Son sumas de tarifas base, no cotizaciones cerradas ni garantías de capacidad.

Pagar Supabase no sustituye el servidor que necesita esta API .NET. Tampoco es necesario migrar inmediatamente fuera de Supabase: reemplazarlo implicaría planificar las cuentas, archivos, reglas y funciones actuales, además de mover PostgreSQL.

## Ruta de despliegue propuesta

1. **Entorno de pruebas.** Tener acceso al panel de Supabase y usar un proyecto separado o un entorno de staging. Ser owner de GitHub no concede ese acceso. Confirmar que el proyecto de pruebas use firma JWT asimétrica compatible con la API.
2. **Base y permisos.** Revisar el esquema real y los permisos con una cuenta de base dedicada. Probar el adaptador PostgreSQL y el flujo de publicaciones. No ejecutar `database/local-editorial.sql` sobre la base existente; es solo un esquema mínimo para una base local vacía.
3. **Servidor de staging.** Conectar el hosting al repositorio de la API, seleccionar `develop` y construir con el Dockerfile de la raíz. La imagen escucha en 8080. También puede publicarse con `dotnet publish` y ejecutarse detrás de un proxy HTTPS en un VPS.
4. **Variables del hosting.** Reemplazar los marcadores de `.env.example` en el panel del proveedor: `Database__Provider=Postgres`, `ConnectionStrings__Database`, `Supabase__Url`, `Supabase__PublishableKey`, `Supabase__Audience`, `AllowedHosts` y los orígenes CORS. No guardar esos valores en GitHub ni en la imagen. Los valores `UPC 123` son marcadores y el servidor los rechaza.
5. **HTTPS y proxy.** Configurar el dominio de la API, certificado y proxy. Ajustar las IPs de confianza de `ReverseProxy__KnownProxies__0`, etc., al entorno real. No confiar en cabeceras de cualquier cliente. Usar `/health/live` para la comprobación interna; solo comprueba el proceso.
6. **Pruebas completas.** Comprobar login, renovación, cierre de sesión, autoría, aislamiento de pendientes, revisión y publicación, además de expiración de tokens y permisos de base. Verificar roles editoriales administrados en `app_metadata`; `profiles.role` no se sincroniza automáticamente.
7. **Integrar el frontend después.** Agregar una URL base para la API y trasladar primero publicaciones, adaptando sus nombres de campos y la sesión. El resto de módulos puede seguir en la ruta actual durante una transición revisada. Revisar también el acceso directo de la Data API para que no permita evitar las reglas del nuevo backend.
8. **Producción por entrega.** Cuando staging esté probado, preparar la entrega desde `develop`, revisarla e integrarla a `main`. Configurar el despliegue de producción desde esa versión y conservar la posibilidad de volver a la versión anterior. El CI actual solo compila y prueba; no despliega ni aplica migraciones.

## Dominio propio

Es opcional para las pruebas: se pueden usar las direcciones del proveedor y de GitHub Pages. Si se compra un dominio, una distribución posible es `www.tudominio.com` para la web y `api.tudominio.com` para la API. Son ejemplos, no dominios contratados.

En CORS se configura el **origen** del frontend, sin la ruta del repositorio. Con la web actual sería `https://fandom-fest-2026.github.io`, no `https://fandom-fest-2026.github.io/fnafhs-school-news/`. Las URL de retorno de Auth se revisan en el proyecto de pruebas y pueden necesitar la ruta completa.

El registro y la renovación del dominio se presupuestan aparte. No hace falta contratar el dominio personalizado de la API de Supabase para tener un dominio propio del frontend y de nuestra API.

## Recomendación para esta etapa

Empezar por staging sin cambiar la página pública: Supabase de pruebas y un servicio de contenedores. Render Free permite una demostración con limitaciones; para uso continuo, evaluar una instancia de pago. Si se elige Hostinger, contratar VPS, con conocimiento del prepago, renovación y mantenimiento. Mantener Supabase simplifica la transición de usuarios y archivos.

No se contrató hosting, no se compró dominio y no se desplegó a producción durante esta tarea. La imagen Docker no se pudo construir en este entorno porque Docker usa un contexto remoto inaccesible. Se verificaron compilación, pruebas y paquete Release sin archivos locales; la construcción de imagen y las pruebas PostgreSQL/Supabase reales siguen pendientes antes de un despliegue.
