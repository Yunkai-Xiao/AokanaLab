// Small static previews for lab items, keyed by lab slug. A lab item with a
// sketch gets it on the home page feature and on its card. Add new ones here.
import TemperatureSketch from './TemperatureSketch.astro';

export const sketches: Record<string, unknown> = {
  'temperature-playground': TemperatureSketch,
};
