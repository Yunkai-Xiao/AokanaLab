"""Trusted GPU measurements. Only practice inputs reach the editor."""
import argparse
import gc
import hashlib
import json
import os
from pathlib import Path
import sys

os.environ['VLLM_USE_FLASHINFER_SAMPLER'] = '0'
os.environ['HF_HUB_OFFLINE'] = '1'
os.environ['TOKENIZERS_PARALLELISM'] = 'false'
DISC = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(DISC.parent / 'scripts'))
from grade import correct, extract


def practice_rows():
    rows = {}
    for file in (DISC / 'practice').glob('*_train.jsonl'):
        for line in file.read_text(encoding='utf-8').split('\n'):
            if not line.strip():
                continue
            row = json.loads(line)
            rows[row['id']] = row
    return rows


def generate(req, checkpoint, output):
    from transformers import AutoTokenizer
    from vllm import LLM, SamplingParams
    bank = practice_rows()
    rows = [bank[key] for key in req.get('problems', [])]
    rows += [{'id': 'custom_' + hashlib.sha256(p.encode()).hexdigest()[:16], 'problem': p, 'answer': None}
             for p in req.get('prompts', [])]
    n = int(req.get('n', 1))
    maximum = int(req.get('max_tokens', 32768))
    limit = 8 if req.get('model') == 'both' else 16
    if n < 1 or not 1 <= len(rows) * n <= limit or not 1 <= maximum <= 32768:
        raise ValueError('Generation limit: <=16 answers (8 per model for both), max_tokens <=32768')
    if req.get('activations'):
        raise ValueError('Use a separate teacher_forced request for internal measurements')
    tok = AutoTokenizer.from_pretrained(checkpoint, local_files_only=True)
    expanded = [(row, sample) for row in rows for sample in range(n)]
    prompts = [tok.apply_chat_template([{'role': 'user', 'content': row['problem'] +
               '\nPlease reason step by step, and put your final answer within \\boxed{}.'}],
               tokenize=False, add_generation_prompt=True, enable_thinking=True) for row, _ in expanded]
    params = [SamplingParams(temperature=0.6, top_p=0.95, top_k=20, presence_penalty=1.5,
              max_tokens=maximum, seed=int(hashlib.sha256(f"{r['id']}:{s}".encode()).hexdigest()[:8], 16) % (2**31))
              for r, s in expanded]
    llm = LLM(model=str(checkpoint), dtype='bfloat16', max_model_len=34816, gpu_memory_utilization=0.55,
              max_num_seqs=16, compilation_config={'cudagraph_capture_sizes': [1, 2, 4, 8, 16]}, seed=0,
              disable_log_stats=False)
    generations = llm.generate(prompts, params)
    records = []
    for (row, sample), gen in zip(expanded, generations, strict=True):
        answer = gen.outputs[0]
        if answer.finish_reason not in ('stop', 'length'):
            raise ValueError('Incomplete generation')
        pred = extract(answer.text)
        records.append({'id': row['id'], 'sample': sample, 'problem': row['problem'], 'gold': row['answer'],
                        'pred': pred, 'correct': correct(pred, row['answer']) if row['answer'] is not None else None,
                        'tokens': len(answer.token_ids), 'finish_reason': answer.finish_reason, 'text': answer.text})
    (output / 'generations.jsonl').write_text(''.join(json.dumps(r) + '\n' for r in records))
    graded = [r for r in records if r['correct'] is not None]
    return {'answers': len(records), 'graded': len(graded), 'correct': sum(r['correct'] for r in graded),
            'accuracy': sum(r['correct'] for r in graded) / len(graded) if graded else None,
            'cut_share': sum(r['finish_reason'] == 'length' for r in records) / len(records),
            'mean_tokens': sum(r['tokens'] for r in records) / len(records), 'max_tokens': maximum,
            'per_item': [{k: r[k] for k in ('id', 'sample', 'correct', 'tokens', 'finish_reason')} for r in records]}


def teacher(req, checkpoint, output):
    import numpy as np
    import torch
    from safetensors.torch import load_file
    from transformers import AutoConfig, AutoModelForCausalLM, AutoTokenizer
    torch.set_grad_enabled(False)
    torch.set_num_threads(4)
    tok = AutoTokenizer.from_pretrained(checkpoint, local_files_only=True)
    if sum(bool(req.get(k)) for k in ('texts', 'chats', 'token_ids')) != 1:
        raise ValueError('Provide exactly one of texts, chats or token_ids')
    if req.get('texts'):
        sequences = [tok.encode(t, add_special_tokens=False) for t in req['texts']]
    elif req.get('chats'):
        sequences = [tok.apply_chat_template(chat, tokenize=True, add_generation_prompt=False,
                     enable_thinking=bool(req.get('enable_thinking', True))) for chat in req['chats']]
    else:
        sequences = req['token_ids']
    if not 1 <= len(sequences) <= 8 or any(not 1 <= len(s) <= 4096 for s in sequences) or sum(map(len, sequences)) > 16384:
        raise ValueError('Teacher-forced limit: 1..8 texts, <=4096 tokens each, <=16384 total')
    if any(type(t) is not int or not 0 <= t < len(tok) for s in sequences for t in s):
        raise ValueError('Invalid token id')
    returns = req.get('return', {})
    hs = list(dict.fromkeys(returns.get('hidden_states', [])))
    mlps = list(dict.fromkeys(returns.get('mlp_act', [])))
    if any(type(x) is not int or not 0 <= x <= 24 for x in hs) or any(type(x) is not int or not 0 <= x < 24 for x in mlps):
        raise ValueError('Invalid layer index')
    if returns.get('attn_layers'):
        raise ValueError('Attention maps are not available in this pilot')
    k = int(returns.get('topk', 0))
    keep = int(req.get('keep_last', 128))
    if not 0 <= k <= 20 or not 1 <= keep <= 256:
        raise ValueError('topk <=20 and keep_last <=256')
    config = AutoConfig.from_pretrained(checkpoint, local_files_only=True)
    model = AutoModelForCausalLM.from_config(config, dtype=torch.bfloat16)
    weights = load_file(str(checkpoint / 'model.safetensors'))
    mapped = {name.replace('model.language_model.', 'model.', 1): value for name, value in weights.items()}
    if config.tie_word_embeddings and 'lm_head.weight' not in mapped:
        mapped['lm_head.weight'] = mapped['model.embed_tokens.weight']
    model.load_state_dict(mapped, strict=True, assign=True)
    model.tie_weights()
    model = model.to('cuda').eval()
    del weights, mapped
    gc.collect()
    metadata = []
    for i, ids in enumerate(sequences):
        folder = output / f'sample_{i:03d}'
        folder.mkdir()
        positions = list(range(max(0, len(ids) - keep), len(ids)))
        np.save(folder / 'token_ids.npy', np.array(ids, dtype=np.int32))
        np.save(folder / 'positions.npy', np.array(positions, dtype=np.int32))
        handles = []
        for layer in mlps:
            def capture(module, inputs, layer=layer):
                np.save(folder / f'mlp_{layer}.npy', inputs[0][0, positions].detach().float().cpu().numpy())
            handles.append(model.model.layers[layer].mlp.down_proj.register_forward_pre_hook(capture))
        with torch.inference_mode():
            result = model.model(input_ids=torch.tensor([ids], device='cuda'), use_cache=False, output_hidden_states=True)
            for layer in hs:
                np.save(folder / f'hidden_{layer}.npy', result.hidden_states[layer][0, positions].float().cpu().numpy())
            if k or returns.get('token_logprobs'):
                h = result.last_hidden_state[0, positions]
                logps, tops, topvs = [], [], []
                for offset in range(0, len(positions), 16):
                    logits = model.lm_head(h[offset:offset+16]).float()
                    lp = logits.log_softmax(-1)
                    for j, pos in enumerate(positions[offset:offset+16]):
                        logps.append(float(lp[j, ids[pos+1]]) if pos+1 < len(ids) else None)
                    if k:
                        vals, inds = lp.topk(k, dim=-1)
                        tops.extend(inds.cpu().tolist())
                        topvs.extend(vals.cpu().tolist())
                (folder / 'next_token.json').write_text(json.dumps({'positions': positions, 'next_logprobs': logps,
                                                                  'top_ids': tops, 'top_logprobs': topvs}))
        for handle in handles:
            handle.remove()
        metadata.append({'sample': i, 'tokens': len(ids), 'positions': positions,
                         'hidden_states': hs, 'mlp_act': mlps, 'folder': folder.name})
        del result
    (output / 'meta.json').write_text(json.dumps(metadata, indent=2))
    return {'samples': len(sequences), 'total_tokens': sum(map(len, sequences)), 'hidden_states': hs,
            'mlp_act': mlps, 'keep_last': keep, 'metadata': 'meta.json', 'strict_weights_loaded': True}


if __name__ == '__main__':
    ap = argparse.ArgumentParser()
    ap.add_argument('request', type=Path)
    ap.add_argument('checkpoint', type=Path)
    ap.add_argument('output', type=Path)
    args = ap.parse_args()
    request = json.loads(args.request.read_text(encoding='utf-8'))
    args.output.mkdir(parents=True, exist_ok=False)
    if request['type'] == 'generate':
        result = generate(request, args.checkpoint, args.output)
    elif request['type'] == 'teacher_forced':
        result = teacher(request, args.checkpoint, args.output)
    else:
        raise ValueError('Unknown forward type')
    (args.output / 'summary.json').write_text(json.dumps(result, indent=2))
    print(json.dumps(result), flush=True)
