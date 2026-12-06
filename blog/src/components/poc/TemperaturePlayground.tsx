// A small proof-of-concept: how temperature and top-p reshape a language
// model's next-token distribution. Pure client-side React, no backend.
import { useMemo, useState } from 'react';
import './TemperaturePlayground.css';

type Candidate = { token: string; logit: number };

const PROMPTS: { prompt: string; candidates: Candidate[] }[] = [
  {
    prompt: 'The cat sat on the',
    candidates: [
      { token: 'mat', logit: 4.1 },
      { token: 'floor', logit: 3.4 },
      { token: 'sofa', logit: 2.9 },
      { token: 'windowsill', logit: 2.3 },
      { token: 'keyboard', logit: 1.7 },
      { token: 'roof', logit: 1.2 },
      { token: 'moon', logit: -0.4 },
      { token: 'spreadsheet', logit: -1.3 },
    ],
  },
  {
    prompt: 'My favourite programming language is',
    candidates: [
      { token: 'Python', logit: 3.6 },
      { token: 'Rust', logit: 3.0 },
      { token: 'TypeScript', logit: 2.8 },
      { token: 'Go', logit: 2.4 },
      { token: 'C++', logit: 2.0 },
      { token: 'Haskell', logit: 1.1 },
      { token: 'COBOL', logit: -0.2 },
      { token: 'Excel', logit: -0.9 },
    ],
  },
];

function softmax(logits: number[], t: number) {
  const scaled = logits.map((l) => l / Math.max(t, 1e-3));
  const m = Math.max(...scaled);
  const exps = scaled.map((s) => Math.exp(s - m));
  const z = exps.reduce((a, b) => a + b, 0);
  return exps.map((e) => e / z);
}

/** Keep the smallest set of tokens whose cumulative probability reaches p, then renormalise. */
function topP(probs: number[], p: number) {
  const order = probs.map((q, i) => [q, i] as const).sort((a, b) => b[0] - a[0]);
  const keep = new Set<number>();
  let acc = 0;
  for (const [q, i] of order) {
    keep.add(i);
    acc += q;
    if (acc >= p) break;
  }
  const kept = probs.map((q, i) => (keep.has(i) ? q : 0));
  const z = kept.reduce((a, b) => a + b, 0);
  return kept.map((q) => q / z);
}

const entropyBits = (probs: number[]) => -probs.reduce((s, q) => (q > 0 ? s + q * Math.log2(q) : s), 0);

function sample(probs: number[]) {
  let r = Math.random();
  for (let i = 0; i < probs.length; i++) {
    r -= probs[i];
    if (r <= 0) return i;
  }
  return probs.length - 1;
}

export default function TemperaturePlayground() {
  const [promptIdx, setPromptIdx] = useState(0);
  const [temperature, setTemperature] = useState(1);
  const [p, setP] = useState(1);
  const [samples, setSamples] = useState<string[]>([]);

  const { prompt, candidates } = PROMPTS[promptIdx];
  const probs = useMemo(
    () => topP(softmax(candidates.map((c) => c.logit), temperature), p),
    [candidates, temperature, p],
  );
  const maxProb = Math.max(...probs);

  const draw = (n: number) =>
    setSamples(Array.from({ length: n }, () => candidates[sample(probs)].token));

  return (
    <div className="tp">
      <div className="tp-prompt">
        <label className="tp-label" htmlFor="tp-prompt">Prompt</label>
        <select
          id="tp-prompt"
          value={promptIdx}
          onChange={(e) => {
            setPromptIdx(Number(e.target.value));
            setSamples([]);
          }}
        >
          {PROMPTS.map((x, i) => (
            <option key={x.prompt} value={i}>{x.prompt} …</option>
          ))}
        </select>
      </div>

      <div className="tp-controls">
        <div className="tp-control">
          <label className="tp-label" htmlFor="tp-temp">
            Temperature <output>{temperature.toFixed(2)}</output>
          </label>
          <input id="tp-temp" type="range" min={0.05} max={2.5} step={0.05} value={temperature}
            onChange={(e) => { setTemperature(Number(e.target.value)); setSamples([]); }} />
        </div>
        <div className="tp-control">
          <label className="tp-label" htmlFor="tp-p">
            Top-p <output>{p.toFixed(2)}</output>
          </label>
          <input id="tp-p" type="range" min={0.05} max={1} step={0.05} value={p}
            onChange={(e) => { setP(Number(e.target.value)); setSamples([]); }} />
        </div>
      </div>

      <ul className="tp-bars" aria-label="Next-token probabilities">
        {candidates.map((c, i) => (
          <li key={c.token} className={probs[i] === 0 ? 'cut' : ''}>
            <span className="tp-token">{c.token}</span>
            <span className="tp-track">
              <span className="tp-fill" style={{ width: `${(probs[i] / maxProb) * 100}%` }} />
            </span>
            <span className="tp-pct">{probs[i] === 0 ? 'cut' : `${(probs[i] * 100).toFixed(1)}%`}</span>
          </li>
        ))}
      </ul>

      <div className="tp-footer">
        <span className="tp-stat">
          Entropy <strong>{entropyBits(probs).toFixed(2)}</strong> bits ·{' '}
          {probs.filter((q) => q > 0).length}/{candidates.length} tokens in play
        </span>
        <span className="tp-actions">
          <button type="button" onClick={() => draw(1)}>Sample 1</button>
          <button type="button" onClick={() => draw(20)}>Sample 20</button>
        </span>
      </div>

      {samples.length > 0 && (
        <p className="tp-samples" aria-live="polite">
          {samples.map((s, i) => (
            <span key={i}>{prompt} <mark>{s}</mark></span>
          ))}
        </p>
      )}
    </div>
  );
}
