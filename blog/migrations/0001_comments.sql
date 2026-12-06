-- Comments for posts, notes and lab pages. `term` is the thread key, e.g. "posts/hello-aokanalab";
-- the English and Chinese versions of a page share it.
CREATE TABLE comments (
  id         INTEGER PRIMARY KEY AUTOINCREMENT,
  term       TEXT    NOT NULL,
  name       TEXT    NOT NULL,
  body       TEXT    NOT NULL,
  lang       TEXT    NOT NULL DEFAULT 'en',
  -- published: shown. pending: held for review (e.g. contains links). hidden: removed by the owner.
  status     TEXT    NOT NULL DEFAULT 'published' CHECK (status IN ('published', 'pending', 'hidden')),
  -- HMAC of the client IP, only used for rate limiting. The raw IP is never stored.
  ip_hash    TEXT    NOT NULL,
  created_at INTEGER NOT NULL -- unix milliseconds
);

CREATE INDEX comments_term ON comments (term, status, created_at);
CREATE INDEX comments_ip ON comments (ip_hash, created_at);
