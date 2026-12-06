// One place for everything you might want to change about the site.
export const SITE = {
  name: 'AokanaLab',
  tagline: 'Notes, experiments and small things you can try.',
  description:
    'AokanaLab is a lab notebook kept in public: what I learn each day, longer write-ups, and proof-of-concept demos you can try in the browser.',
  author: 'AokanaLab',
  locale: 'en',
  links: {
    github: 'https://github.com/Yunkai-Xiao',
    repo: 'https://github.com/Yunkai-Xiao/AokanaLab',
  },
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
