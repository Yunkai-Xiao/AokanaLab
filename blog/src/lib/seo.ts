// schema.org JSON-LD builders. Base.astro prints whatever these return in the page head.
import { SITE } from '@/site.config';

export type Crumb = { name: string; href: string };

const CONTEXT = 'https://schema.org';
const abs = (href: string, site: URL) => new URL(href, site).href;

const author = (site: URL) => ({
  '@type': 'Person',
  '@id': abs('/about/#author', site),
  name: SITE.author,
  url: abs('/about/', site),
  sameAs: [SITE.links.github],
});

export const websiteLd = (site: URL) => ({
  '@context': CONTEXT,
  '@type': 'WebSite',
  '@id': abs('/#website', site),
  url: abs('/', site),
  name: SITE.name,
  description: SITE.description,
  inLanguage: 'en',
  publisher: author(site),
});

export function articleLd(
  a: {
    type: 'BlogPosting' | 'TechArticle';
    title: string;
    description: string;
    path: string;
    image: string;
    date: Date;
    updated?: Date;
    lang: 'en' | 'zh';
    tags: string[];
  },
  site: URL,
) {
  const url = abs(a.path, site);
  return {
    '@context': CONTEXT,
    '@type': a.type,
    headline: a.title,
    description: a.description,
    url,
    mainEntityOfPage: url,
    image: abs(a.image, site),
    datePublished: a.date.toISOString(),
    dateModified: (a.updated ?? a.date).toISOString(),
    inLanguage: a.lang === 'zh' ? 'zh-CN' : 'en',
    ...(a.tags.length > 0 && { keywords: a.tags.join(', ') }),
    author: author(site),
    publisher: author(site),
    isPartOf: { '@id': abs('/#website', site) },
  };
}

export const breadcrumbLd = (crumbs: Crumb[], site: URL) => ({
  '@context': CONTEXT,
  '@type': 'BreadcrumbList',
  itemListElement: crumbs.map((c, i) => ({
    '@type': 'ListItem',
    position: i + 1,
    name: c.name,
    item: abs(c.href, site),
  })),
});

/** Serialise for a <script type="application/ld+json">; "<" is escaped so text can't close the tag. */
export const ldJson = (data: unknown) => JSON.stringify(data).replace(/</g, '\\u003c');
