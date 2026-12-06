-- ONLY for an isolated local/staging database. Never run against the community database without a reviewed migration.
-- New storage for API modules; does not import or modify legacy profiles/bands/departments.
BEGIN;
CREATE TABLE IF NOT EXISTS public.school_news_module_documents (
  scope text NOT NULL,
  id uuid NOT NULL,
  payload jsonb NOT NULL,
  version bigint NOT NULL CHECK (version > 0),
  PRIMARY KEY (scope, id)
);
CREATE TABLE IF NOT EXISTS public.school_news_module_claims (
  scope text NOT NULL,
  member_id uuid NOT NULL,
  document_id uuid NOT NULL,
  PRIMARY KEY (scope, member_id),
  FOREIGN KEY (scope, document_id) REFERENCES public.school_news_module_documents(scope, id) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS school_news_claims_document ON public.school_news_module_claims(scope, document_id);
-- No direct public Data API access. The API requires a separately provisioned least-privilege DB role.
ALTER TABLE public.school_news_module_documents ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.school_news_module_claims ENABLE ROW LEVEL SECURITY;
REVOKE ALL ON public.school_news_module_documents, public.school_news_module_claims FROM PUBLIC;
COMMIT;
