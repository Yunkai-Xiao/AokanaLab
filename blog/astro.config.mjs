// @ts-check
import { defineConfig } from 'astro/config';
import mdx from '@astrojs/mdx';
import react from '@astrojs/react';
import sitemap from '@astrojs/sitemap';
import { satteri } from '@astrojs/markdown-satteri';
import { katexPlugin } from './src/lib/markdown/katex.mjs';

// Change SITE_URL once the domain is live (or set it in the Cloudflare build settings).
const site = process.env.SITE_URL ?? 'https://aokanalab.com';

export default defineConfig({
  site,
  trailingSlash: 'always',
  integrations: [mdx(), react(), sitemap()],
  markdown: {
    processor: satteri({
      features: { math: true },
      mdastPlugins: [katexPlugin],
    }),
    shikiConfig: {
      themes: { light: 'github-light', dark: 'github-dark' },
      defaultColor: false,
      wrap: false,
    },
  },
  prefetch: { prefetchAll: true },
});
