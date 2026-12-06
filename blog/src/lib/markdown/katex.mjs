// Renders `$inline$` and `$$display$$` math to static KaTeX HTML at build time,
// so readers download no math JavaScript.
import katex from 'katex';

const render = (value, displayMode) =>
  katex.renderToString(value, { displayMode, throwOnError: false, output: 'html' });

/** @type {import('satteri').MdastPluginDefinition} */
export const katexPlugin = {
  name: 'aokanalab-katex',
  math(node) {
    return { rawHtml: `<div class="math-display">${render(node.value, true)}</div>` };
  },
  inlineMath(node) {
    return { rawHtml: render(node.value, false) };
  },
};
