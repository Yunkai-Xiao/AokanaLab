"""Trusted supervisor operations. This file is never mounted in the editor sandbox."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys

DISC = Path(__file__).resolve().parents[1]
PROJECT = DISC.parent
BASE = PROJECT / 'models/base'
PYTHON = '/home/misaki/venvs/vllm/bin/python'


def analyze(run, action):
    bwrap = DISC / 'tools/extracted/usr/bin/bwrap'
    args = [str(bwrap), '--unshare-all', '--die-with-parent', '--new-session', '--clearenv',
            '--ro-bind', '/usr', '/usr', '--symlink', 'usr/bin', '/bin', '--symlink', 'usr/lib', '/lib',
            '--symlink', 'usr/lib64', '/lib64', '--dir', '/etc', '--ro-bind', '/etc/ld.so.cache', '/etc/ld.so.cache',
            '--proc', '/proc', '--dev', '/dev', '--tmpfs', '/tmp',
            '--ro-bind', '/home/misaki/venvs/vllm', '/home/misaki/venvs/vllm',
            '--ro-bind', '/home/misaki/.local/share/uv/python', '/home/misaki/.local/share/uv/python',
            '--ro-bind', str(BASE), '/model', '--ro-bind', str(DISC / 'practice'), '/practice',
            '--bind', str(run / 'work'), '/work', '--ro-bind', str(DISC / 'scripts/kernel.py'), '/harness/kernel.py',
            '--ro-bind', str(action), '/harness/action.py', '--chdir', '/work']
    for key, value in {'PATH': '/usr/bin:/bin', 'HOME': '/tmp', 'CUDA_VISIBLE_DEVICES': '',
                       'HF_HUB_OFFLINE': '1', 'TRANSFORMERS_OFFLINE': '1', 'OMP_NUM_THREADS': '2',
                       'OPENBLAS_NUM_THREADS': '2', 'TOKENIZERS_PARALLELISM': 'false'}.items():
        args += ['--setenv', key, value]
    args += [PYTHON, '/harness/kernel.py']
    result = subprocess.run(['timeout', '--kill-after=5s', '240s'] + args, capture_output=True)
    if result.returncode:
        return {'ok': False, 'returncode': result.returncode,
                'output': result.stdout.decode(errors='replace')[-12000:] + result.stderr.decode(errors='replace')[-3000:]}
    return json.loads(result.stdout.decode())


def snapshot(run, destination):
    import numpy as np
    import torch
    from safetensors.torch import load_file, save_file
    tensors = load_file(str(BASE / 'model.safetensors'))
    folder = run / 'work/edited'
    changed = []
    for file in sorted(folder.glob('*.npy')):
        if file.is_symlink() or file.resolve().parent != folder.resolve():
            raise ValueError('Edit paths must be ordinary files in the edit folder')
        name = file.name[:-4]
        if name not in tensors or name in ('model.language_model.norm.weight', 'model.language_model.embed_tokens.weight', 'lm_head.weight'):
            raise ValueError('Unknown or frozen edit tensor: ' + name)
        original = tensors[name].float()
        new = torch.from_numpy(np.load(file, allow_pickle=False)).float()
        if new.shape != original.shape or not torch.isfinite(new).all():
            raise ValueError('Invalid tensor: ' + name)
        a, b = original.flatten(), new.flatten()
        if not torch.equal(a, b):
            scale = torch.dot(a, b) / torch.dot(a, a).clamp_min(1e-30)
            if torch.linalg.vector_norm(b - scale * a) <= 1e-6 * torch.linalg.vector_norm(b).clamp_min(1e-20):
                raise ValueError('Forbidden scalar edit: ' + name)
        rounded = new.to(tensors[name].dtype).contiguous()
        n = int(torch.count_nonzero(rounded != tensors[name]))
        if n:
            changed.append({'name': name, 'changed_entries': n,
                            'sha256': hashlib.sha256(rounded.view(torch.uint16).numpy().tobytes()).hexdigest()})
            tensors[name] = rounded
    destination.mkdir(parents=True, exist_ok=False)
    for file in BASE.iterdir():
        if file.suffix != '.safetensors':
            shutil.copyfile(file, destination / file.name)
    save_file(tensors, str(destination / 'model.safetensors'), metadata={'format': 'pt'})
    report = {'changed_tensors': len(changed), 'changed_entries': sum(t['changed_entries'] for t in changed), 'tensors': changed}
    (destination / 'edit-manifest.json').write_text(json.dumps(report, indent=2))
    return report


if __name__ == '__main__':
    ap = argparse.ArgumentParser()
    ap.add_argument('operation', choices=['analyze', 'snapshot'])
    ap.add_argument('run', type=Path)
    ap.add_argument('path', type=Path)
    args = ap.parse_args()
    result = analyze(args.run.resolve(), args.path.resolve()) if args.operation == 'analyze' else snapshot(args.run.resolve(), args.path.resolve())
    print(json.dumps(result))
