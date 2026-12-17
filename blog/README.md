# AokanaLab blog

The source of the AokanaLab site: posts, short daily notes, and proof-of-concept demos people can try in the
browser. It is built with [Astro](https://astro.build) into plain static HTML and deployed on Cloudflare.

## Quick start

```bash
cd blog
npm install
npm run dev        # http://localhost:4321, reloads as you edit
npm run build      # production build into dist/
npm run preview    # serve dist/ locally
```

Node 22.23.4 or newer is required (`.node-version` pins 24).

## Writing

### A new post or note

```bash
npm run new -- "What I learned about KV caches"          # long post
npm run new -- "Python's walrus operator in loops" note   # short note
npm run new -- "Tokenizer explorer" lab                   # lab demo page
```

The command creates `src/content/posts/<slug>/index.mdx` (or `src/content/lab/<slug>/index.mdx`) with
`draft: true`. Drafts appear in `npm run dev` but not in the production build. Set `draft: false` and push to
publish.

Front matter fields for posts and notes:

| Field | Required | Notes |
|---|---|---|
| `title` | yes | |
| `description` | yes | One or two sentences. Shown in lists, search results and link previews. |
| `date` | yes | `YYYY-MM-DD`, or a UTC timestamp such as `2026-12-06T22:28:00Z`. Lists sort newest first, so same-day entries need the time to order correctly |
| `type` | no | `post` (default) or `note` |
| `tags` | no | `[llm, til]` |
| `updated` | no | Date of a meaningful revision |
| `cover` / `coverAlt` | no | Relative path to an image in the same folder |
| `draft` | no | `true` hides it from production |
| `comments` | no | `false` turns the comment box off for this page |

### Images

Put image files next to `index.mdx` and use normal Markdown:

```md
![What the image shows](./figure.png)
```

Astro converts them to WebP, resizes them and adds width and height attributes.

### Code and math

Fenced code blocks are highlighted at build time. Write math as `$inline$` or `$$display$$`. KaTeX renders it to
HTML at build time, so readers download no JavaScript for it.

### Chinese versions (optional)

Add `index.zh.mdx` next to `index.mdx`. Only `title` and `description` are needed in its front matter; the date,
tags and type come from the English post. The translation is served at `/zh/posts/<slug>/`, and both versions show
a language switch. Both versions share one comment thread.

Every translated post is listed at `/zh/posts/` (`src/pages/zh/posts/index.astro`), and `/zh/` redirects there
(`redirects` in `astro.config.mjs`). The footer links to the listing on every page.

### Built-in MDX components

These work in any `.mdx` file without an import:

```mdx
<Callout type="tip" title="Optional title">Text. Types are note, tip and warn.</Callout>

<Embed src="https://huggingface.co/spaces/..." title="My Space" height={600} />

<Demo title="my-demo" caption="Optional caption" wide>
  ...an interactive component...
</Demo>
```

## Interactive demos (PoCs)

A demo is a React component in `src/components/poc/`. Import it in a post and give it a `client:` directive, which
tells Astro to ship its JavaScript and run it in the browser:

```mdx
import TokenizerExplorer from '@/components/poc/TokenizerExplorer';

<Demo title="tokenizer-explorer" wide>
  <TokenizerExplorer client:visible />
</Demo>
```

- `client:visible` loads the component when it scrolls into view. Use it inside articles.
- `client:load` loads it right away. Use it when the demo is the whole page, as in a lab entry.

`TemperaturePlayground.tsx` is a working example. Everything else on the page stays static HTML.

For a demo that is not React, such as a plain HTML/JS page, a Pyodide notebook or a WebGPU toy, put it under
`public/embeds/<name>/` and use `<Embed src="/embeds/<name>/index.html" ... />`. To show a demo hosted elsewhere,
pass that URL to `Embed` instead.

When a demo needs a backend (running a model, storing data), host it separately, for example on a VPS at
`api.aokanalab.com`, and call it from the component. The blog itself stays static.

## Comments

Readers comment with a nickname; no account is needed. The site serves a small API from a Cloudflare Worker
(`worker/index.ts`), which stores comments in a D1 database (`aokanalab-comments`). Static pages are still served
straight from `dist/`: only `/api/*` runs the Worker (`run_worker_first` in `wrangler.jsonc`).

- `GET /api/comments?term=posts/<slug>` lists the published comments of one thread.
- `POST /api/comments` adds one. The English and Chinese versions of a page share one thread (`term`).

Spam protection:

- [Cloudflare Turnstile](https://developers.cloudflare.com/turnstile/) checks each post. It runs only when the reader
  clicks "Post", and usually shows nothing. The public site key is `COMMENTS.turnstileSiteKey` in
  `src/site.config.ts`; the secret is the Worker secret `TURNSTILE_SECRET`.
- At most 5 comments per IP address per 10 minutes. Only an HMAC of the IP is stored, never the IP itself.
- A hidden honeypot field catches naive bots.
- A comment with two or more links is saved as `pending` and only shows after you publish it.
- Comment text is rendered as plain text, never as HTML. Names are limited to 40 characters and comments to 2000.
- Comments are only accepted for pages that exist on the site.

### One-time setup

Already done for aokanalab.com; repeat for a new account or domain.

1. Create the database: `npx wrangler d1 create aokanalab-comments`, and put its id in `wrangler.jsonc`.
2. Create the table: `npx wrangler d1 migrations apply DB --remote`.
3. Create a Turnstile widget (dashboard → **Turnstile**, mode "Managed") for the site's domains. Put its site key in
   `src/site.config.ts`.
4. Store the widget's secret key on the Worker: `npx wrangler secret put TURNSTILE_SECRET`, or in the dashboard under
   **Workers & Pages → aokanalab → Settings → Variables and Secrets** (type "Secret").

Schema changes go in a new file under `migrations/`; apply it with step 2 before pushing code that needs it.

### Moderating

Comments show at once unless they hold for review. Use the D1 console in the Cloudflare dashboard
(**Storage & Databases → D1 → aokanalab-comments → Console**), or `npx wrangler d1 execute DB --remote --command "..."`:

```sql
-- Comments waiting for review
SELECT id, term, name, body FROM comments WHERE status = 'pending' ORDER BY created_at DESC;
-- The latest comments everywhere
SELECT id, term, name, body, status FROM comments ORDER BY created_at DESC LIMIT 50;
-- Publish one, or hide one
UPDATE comments SET status = 'published' WHERE id = 42;
UPDATE comments SET status = 'hidden' WHERE id = 42;
```

### Trying it locally

`npm run dev` (Astro) has no Worker, so the comment box shows "Comments could not be loaded". To test comments:

```sh
cp .dev.vars.example .dev.vars   # Turnstile's test secret, which always passes
npm run preview:worker           # build, create the local D1 table, serve on http://localhost:8787
```

On localhost the page uses Turnstile's test site key, so no real check runs. Local comments live in `.wrangler/` and
never reach the live database.

## SEO and sharing

- Every page has a title, description, canonical URL and Open Graph and Twitter tags (`src/layouts/Base.astro`).
- Pages carry schema.org JSON-LD, built in `src/lib/seo.ts`: `WebSite` on the home page, `BlogPosting` on posts and
  notes, `TechArticle` on lab pages, and a `BreadcrumbList` on everything below the home page.
- The author is set once, in `AUTHOR` in `src/site.config.ts`: the name is the byline on every article and the
  `Person` in the JSON-LD, and `profiles` (GitHub, and LinkedIn or X once added) become that Person's `sameAs`
  links. The About page is a `ProfilePage` for the same Person.
- `/llms.txt` (`src/pages/llms.txt.ts`) is a plain-text map of the site for AI assistants: one line per post, note,
  lab entry and Chinese version, with its description and dates. It is generated at build time.
- Share images (1200×630) are generated for every post and lab page at `/og/...png` by
  `src/pages/og/[...slug].png.ts`.
- `/rss.xml`, `/sitemap.xml` and `/robots.txt` are generated at build time. The sitemap
  (`src/pages/sitemap.xml.ts`) gives each URL a last-modified date taken from `updated`, or `date` when there is
  no `updated`. Set `updated` in the front matter when you revise a post. The article then shows "Updated" next to
  the publish date and the JSON-LD `dateModified` follows.
- English and Chinese versions link each other with `hreflang`, in the page head and in the sitemap. English is the
  `x-default`.
- A tag page with fewer than three entries is marked `noindex` and left out of the sitemap, because it only repeats
  its entries. It becomes indexable once the tag has three. The threshold is `MIN_INDEXED_TAG` in
  `src/lib/content.ts`.
- `public/_headers` sets a one-year cache on the hashed files under `/_astro/` and a one-day cache on share images
  and icons.
- The raster icons in `public/` are rendered from `favicon.svg`. Run `npm run icons` after changing the mark.

After the first deploy, add the domain to [Google Search Console](https://search.google.com/search-console) and
[Bing Webmaster Tools](https://www.bing.com/webmasters), and submit `https://aokanalab.com/sitemap.xml` in each.

## Deploy (Cloudflare)

The site is static: `npm run build` writes everything to `dist/`. `wrangler.jsonc` sets it up as a Cloudflare
Worker with static assets.

One-time setup in the Cloudflare dashboard:

1. **Workers & Pages → Create → Import a repository**, then pick `Yunkai-Xiao/AokanaLab`.
2. Set **Root directory** to `blog`, the **build command** to `npm run build` and the **deploy command** to
   `npx wrangler deploy`.
3. Under **Build watch paths**, include only `blog/*` so pushes to other projects don't trigger a rebuild.
4. Set the build variable `SITE_URL` to `https://blog.aokanalab.com`. This is also the Astro default.
5. The custom domains `aokanalab.com`, `www.aokanalab.com` and `blog.aokanalab.com` are declared under `routes` in `wrangler.jsonc`.
   The separate agency Worker handles `aokanalab.com/*` ahead of the root custom domain. Keep the underlying
   domains attached for routing and rollback. The blog runs at `blog.aokanalab.com` and retains the comments database.
6. A Redirect Rule on the `aokanalab.com` zone (**Rules → Redirect Rules**, from the "Redirect from WWW to root"
   template) sends `www.aokanalab.com/*` to `aokanalab.com/*` with a 301 and keeps the query string.

7. A WAF custom rule (**Security → WAF → Custom rules**, "Block scanners probing for secrets, backups and
   WordPress") blocks requests that only scanners make: dot-files and dot-folders anywhere in the path (except
   `/.well-known/`), WordPress paths (`/wp-admin`, `/wp-login`, ...), and files ending in `.php`, `.sql`, `.bak`,
   `.pem`, `.key`, `.env`, `.yml`, `.log` and similar. The site serves none of these. If a post ever needs such a
   file (say, a `.yml` download), edit that rule first.

After that, every push to `main` that touches `blog/` redeploys the site in about a minute.

Pushes to any other branch build a preview instead (`npx wrangler preview`), and the pull request shows the result
as a check. Previews use the `previews` block in `wrangler.jsonc`: their comments go to a separate D1 database,
`aokanalab-comments-preview`, which has the same table as the live one. When a new file is added under
`migrations/`, run its SQL on that database too (dashboard → **Storage & Databases → D1 →
aokanalab-comments-preview → Console**). `TURNSTILE_SECRET` is not set for previews, so comments can be read there
but not posted.

Optional: turn on **Web Analytics** in the Cloudflare dashboard to get privacy-friendly page-view counts without
cookies or a consent banner.

## Design

The look is a clear summer sky: wide type, rounded cards, and a light nod to
*Aokana: Four Rhythms Across the Blue*. No art or logos from the game are used.

- **Type:** Sora (a wide geometric sans) for headings and the wordmark, Geist for body text, Geist Mono for
  code. Chinese and Japanese text falls back to the system fonts.
- **Colour:** deep navy text on a pale sky background, one blue accent, and one coral signal colour
  (`--signal`) for small highlights such as the lit buoy and the "Live demo" dot. Dark mode is a night sky
  with stars.
- **Mark:** four buoys on a rising course, the last one lit (`components/Buoys.astro`, `public/favicon.svg`).
- **Home:** `SkyMasthead.astro` builds the sky as one SVG at build time: cumulus made of flat two-tone puffs
  from a seeded random, and flat-bottomed distant clouds. The contrail that draws itself across four buoys is
  a second, small SVG that hangs off the corner of the wordmark and scales with its font size, so the two
  cannot overlap at any window size. It is hidden below 1024px.
  `FeaturedPost.astro` is the card that rises out of the cloud bank. It shows the newest post; the
  "More writing" list below it starts from the second newest.
- **Lists:** posts and notes are whole-row links with a hover highlight (`PostList.astro`). Lab items are
  cards (`LabGrid.astro`).
- **Articles:** `layouts/Article.astro` adds a sticky "On this page" list on wide screens when a page has
  three or more headings, a scroll progress bar, and page-to-page view transitions. All three are CSS-first
  and degrade to nothing in browsers that lack them.
- **Share images:** `pages/og/[...slug].png.ts` renders the same sky and wordmark for each page.

All tokens (colours, fonts, radii, shadows) live at the top of `src/styles/global.css`.

## Layout

```
blog/
├── astro.config.mjs        site URL, integrations, Markdown (Shiki and KaTeX)
├── wrangler.jsonc          Cloudflare deploy config (Worker, assets, D1)
├── worker/index.ts         the comments API (/api/*)
├── migrations/             D1 schema
├── scripts/new-post.mjs    `npm run new`
├── scripts/make-icons.mjs  `npm run icons`
├── public/                 copied as-is (icons, web manifest, _headers, embeds/)
└── src/
    ├── site.config.ts      name, tagline, author, links, nav, Turnstile site key
    ├── content.config.ts   schemas for posts, postsZh and lab
    ├── content/
    │   ├── posts/<slug>/   index.mdx, optional index.zh.mdx, images
    │   └── lab/<slug>/     index.mdx
    ├── components/         Header, PostList, Comments, Callout, Demo, Embed, ...
    │   ├── poc/            interactive demos (React)
    │   └── sketches/       static previews for lab items, keyed by slug (home feature and lab cards)
    ├── layouts/            Base (head and SEO), Article (posts and lab pages)
    ├── lib/                content helpers, JSON-LD builders, KaTeX plugin
    ├── pages/              routes: /, /posts, /notes, /lab, /tags, /zh/posts, /about, rss, sitemap, llms.txt, og images
    └── styles/global.css   design tokens, light and dark themes, prose styles
```
