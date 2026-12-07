# Especiales de temporada

Navidad está bloqueada por defecto. GET /api/v1/specials/christmas/status devuelve únicamente estado y mensaje; GET /api/v1/specials/christmas devuelve 423 mientras está cerrada, sin fotos, videos ni enlaces de medios.

La galería original de 38 imágenes y 21 videos permanece conservada. Solo SeasonalEvents:Christmas:Enabled=true, configurado expresamente en el servidor, permite servirla. La interfaz permanece cerrada si no puede comprobar la disponibilidad. No hay contraseña ni fecha de apertura nueva.

Las noticias sobre Navidad siguen perteneciendo a Editorial. Esta configuración solo afecta a la API y aplicación nuevas; no modifica el sitio original ni Supabase.
