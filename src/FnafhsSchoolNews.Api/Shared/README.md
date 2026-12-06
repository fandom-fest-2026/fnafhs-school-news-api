# Soporte transversal

Único Shared de la aplicación, al mismo nivel que los contextos. No es un bounded context de negocio y no se replica dentro de los módulos.

- Domain: excepción para violaciones de reglas.
- Application: errores del protocolo común de casos de uso.
- Infrastructure: validación de marcadores de configuración.
- Interfaces: transformación común de excepciones a respuestas HTTP.

No debe depender de contextos ni contener sus entidades o reglas. Las pruebas de arquitectura comprueban este límite. Un elemento específico de un módulo debe permanecer allí, salvo que forme parte explícita del protocolo transversal.
