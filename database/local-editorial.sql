-- Solo para una base LOCAL, VACÍA e independiente.
-- No ejecutar sobre Supabase de producción. No se ejecuta al arrancar la API.
-- Este esquema mínimo no incluye cuentas, archivos ni módulos del frontend.
CREATE TABLE public.articles (
    id uuid PRIMARY KEY,
    author_id uuid,
    title text NOT NULL,
    subtitle text,
    content text NOT NULL,
    image_url text,
    video_url text,
    category text NOT NULL,
    day_of_week text NOT NULL CHECK (day_of_week IN ('lunes','martes','miercoles','jueves','viernes','sabado','domingo')),
    edition_date date NOT NULL,
    status text NOT NULL CHECK (status IN ('pending','published','rejected')),
    created_at timestamptz
);
CREATE INDEX articles_published_feed ON public.articles(created_at DESC) WHERE status = 'published';
