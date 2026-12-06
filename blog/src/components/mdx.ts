// Components available in every .mdx file without an import.
// (Interactive React islands still need an explicit import + client:* directive.)
import Callout from './Callout.astro';
import Demo from './Demo.astro';
import Embed from './Embed.astro';

export const mdxComponents = { Callout, Demo, Embed };
