"""CPU-only analysis interface mounted inside an isolated filesystem."""
import ast
import contextlib
import io
import json
import os
from pathlib import Path
import resource
import traceback

resource.setrlimit(resource.RLIMIT_AS, (16 * 1024**3, 16 * 1024**3))
resource.setrlimit(resource.RLIMIT_CPU, (180, 185))
import numpy as np
import torch
from safetensors import safe_open
from transformers import AutoTokenizer

torch.set_num_threads(2)
torch.set_grad_enabled(False)
MODEL = Path('/model/model.safetensors')
EDIT = Path('/work/edited')
EDIT.mkdir(exist_ok=True)
with safe_open(MODEL, framework='pt', device='cpu') as f:
    NAMES = list(f.keys())
tok = AutoTokenizer.from_pretrained('/model', local_files_only=True)


def load_original(name):
    if name not in NAMES:
        raise ValueError('Unknown tensor')
    with safe_open(MODEL, framework='pt', device='cpu') as f:
        return f.get_tensor(name).float()


def load(name):
    if name not in NAMES:
        raise ValueError('Unknown tensor')
    path = EDIT / (name + '.npy')
    return torch.from_numpy(np.load(path, allow_pickle=False)).float() if path.exists() else load_original(name)


def save_edit(name, tensor):
    if name in ('model.language_model.norm.weight', 'model.language_model.embed_tokens.weight', 'lm_head.weight'):
        raise ValueError('Frozen tensor')
    original = load_original(name)
    tensor = torch.as_tensor(tensor).detach().cpu().float().contiguous()
    if tensor.shape != original.shape or not torch.isfinite(tensor).all():
        raise ValueError('Shape mismatch or non-finite values')
    if torch.equal(tensor, original):
        drop_edit(name)
        return {'changed': False}
    a, b = original.flatten(), tensor.flatten()
    scale = torch.dot(a, b) / torch.dot(a, a).clamp_min(1e-30)
    if torch.linalg.vector_norm(b - scale * a) <= 1e-6 * torch.linalg.vector_norm(b).clamp_min(1e-20):
        raise ValueError('Whole-tensor scalar rescaling is out of scope')
    np.save(EDIT / (name + '.npy'), tensor.numpy(), allow_pickle=False)
    return {'changed': True, 'name': name, 'entries_float32': int(torch.count_nonzero(tensor != original))}


def drop_edit(name):
    if name not in NAMES:
        raise ValueError('Unknown tensor')
    (EDIT / (name + '.npy')).unlink(missing_ok=True)


def edited():
    return sorted(p.name[:-4] for p in EDIT.glob('*.npy'))


class LimitedOutput(io.StringIO):
    def write(self, value):
        remaining = max(0, 12000 - self.tell())
        if remaining:
            super().write(value[:remaining])
        return len(value)


def execute(code):
    tree = ast.parse(code)
    forbidden = {'backward', 'requires_grad_', 'enable_grad', 'set_grad_enabled', 'train',
                 'from_pretrained', 'eval', 'exec', 'compile', '__import__'}
    for node in ast.walk(tree):
        if isinstance(node, ast.Call):
            name = getattr(node.func, 'attr', getattr(node.func, 'id', ''))
            if name in forbidden:
                raise ValueError('Forbidden API in analysis code: ' + name)
        if isinstance(node, ast.ImportFrom) and (node.module or '').startswith(('torch.optim', 'torch.autograd')):
            raise ValueError('Training imports are forbidden')
        if isinstance(node, ast.Attribute) and node.attr in ('autograd', 'optim'):
            raise ValueError('Training APIs are forbidden')
    namespace = dict(globals())
    if tree.body and isinstance(tree.body[-1], ast.Expr):
        last = tree.body.pop()
        exec(compile(tree, '<analysis>', 'exec'), namespace)
        value = eval(compile(ast.Expression(last.value), '<analysis>', 'eval'), namespace)
        if value is not None:
            print(repr(value))
    else:
        exec(compile(tree, '<analysis>', 'exec'), namespace)


if __name__ == '__main__':
    output = LimitedOutput()
    ok = True
    with contextlib.redirect_stdout(output), contextlib.redirect_stderr(output):
        try:
            execute(Path('/harness/action.py').read_text())
        except BaseException:
            ok = False
            traceback.print_exc(limit=5)
    print(json.dumps({'ok': ok, 'output': output.getvalue(), 'edits': edited()}))
