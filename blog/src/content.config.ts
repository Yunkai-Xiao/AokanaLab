import { defineCollection } from 'astro:content';
import { glob } from 'astro/loaders';
import { z } from 'astro/zod';

// Every entry is a folder: src/content/posts/<slug>/index.mdx (English, required)
// plus an optional index.zh.mdx (Chinese). Images live next to the text.
const folderId = ({ entry }: { entry: string }) => entry.split('/')[0];

const posts = defineCollection({
  loader: glob({ base: './src/content/posts', pattern: '*/index.{md,mdx}', generateId: folderId }),
  schema: ({ image }) =>
    z.object({
      title: z.string(),
      description: z.string(),
      date: z.coerce.date(),
      updated: z.coerce.date().optional(),
      // "post" = longer write-up, "note" = short thing learned today
      type: z.enum(['post', 'note']).default('post'),
      tags: z.array(z.string()).default([]),
      cover: image().optional(),
      coverAlt: z.string().optional(),
      draft: z.boolean().default(false),
      comments: z.boolean().default(true),
    }),
});

// Chinese translations. Only title/description are needed; the rest comes from the English entry.
const postsZh = defineCollection({
  loader: glob({ base: './src/content/posts', pattern: '*/index.zh.{md,mdx}', generateId: folderId }),
  schema: z.object({
    title: z.string(),
    description: z.string(),
    updated: z.coerce.date().optional(),
  }),
});

// Lab = proof-of-concepts people can try. Each one gets its own page at /lab/<slug>/.
const lab = defineCollection({
  loader: glob({ base: './src/content/lab', pattern: '*/index.{md,mdx}', generateId: folderId }),
  schema: z.object({
    title: z.string(),
    description: z.string(),
    date: z.coerce.date(),
    status: z.enum(['live', 'wip', 'archived']).default('live'),
    tags: z.array(z.string()).default([]),
    repo: z.url().optional(),
    post: z.string().optional(), // slug of a related post
    draft: z.boolean().default(false),
    comments: z.boolean().default(true),
  }),
});

export const collections = { posts, postsZh, lab };
