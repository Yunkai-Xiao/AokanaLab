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

// Comments use giscus (GitHub Discussions). Fill in the four values from
// https://giscus.app once Discussions is enabled on the repo below.
// While repoId is empty, comment boxes are not rendered.
export const GISCUS = {
  repo: 'Yunkai-Xiao/AokanaLab',
  repoId: 'R_kgDOVFq3IQ',
  category: 'Announcements',
  categoryId: 'DIC_kwDOVFq3Ic4DM05Z',
} as const;

export const NAV = [
  { href: '/posts/', label: 'Posts' },
  { href: '/notes/', label: 'Notes' },
  { href: '/lab/', label: 'Lab' },
  { href: '/about/', label: 'About' },
] as const;
