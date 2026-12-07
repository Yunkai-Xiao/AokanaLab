// One place for everything you might want to change about the site.
export const SITE = {
  name: 'AokanaLab',
  tagline: 'Notes, experiments and small things you can try.',
  description:
    'AokanaLab is a lab notebook kept in public: what I learn each day, longer write-ups, and proof-of-concept demos you can try in the browser.',
  locale: 'en',
  links: {
    github: 'https://github.com/Yunkai-Xiao',
    linkedin: 'https://www.linkedin.com/in/yunkai-xiao',
    repo: 'https://github.com/Yunkai-Xiao/AokanaLab',
  },
} as const;

// The person who writes the site. The name is printed as the byline on every article and in the
// schema.org data; `profiles` become the Person's `sameAs` links, which is how search engines and
// AI assistants tie this site to the same person elsewhere. Add LinkedIn, X and so on here.
export const AUTHOR = {
  name: 'Yunkai Xiao',
  // One sentence, used in the About page's structured data and in /llms.txt.
  bio: 'Yunkai Xiao builds machine-learning projects, mostly around small language models, and writes up what he learns and checks at AokanaLab.',
  profiles: ['https://github.com/Yunkai-Xiao', 'https://www.linkedin.com/in/yunkai-xiao'],
  languages: ['en', 'zh'],
} as const;

// Comments are stored in Cloudflare D1 and served by worker/index.ts (see README → "Comments").
// Readers need no account; Cloudflare Turnstile keeps bots out. The site key is public.
// While turnstileSiteKey is empty, comment boxes are not rendered.
export const COMMENTS = {
  turnstileSiteKey: '0x4AAAAAAGjU4RK6Noqts_rY',
} as const;

export const NAV = [
  { href: '/posts/', label: 'Posts' },
  { href: '/notes/', label: 'Notes' },
  { href: '/lab/', label: 'Lab' },
  { href: '/about/', label: 'About' },
] as const;
