# Comunidad: casas y perfil

Catálogo de siete casas, 27 personajes, perfil propio y pertenencia explícita a un máximo de dos casas. Los seis clásicos forman una casa y el personaje favorito pertenece a la primera casa elegida. GET nunca modifica pertenencia. PUT usa el usuario del JWT y una versión esperada.

Domain mantiene reglas y puertos; Application coordina el caso de uso; Infrastructure carga el catálogo y persiste perfiles; Interfaces aloja REST. No se importan perfiles existentes de Supabase.
