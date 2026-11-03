"""Bounded independent editor loop. Runs on Windows; GPU/code work runs in WSL."""
import argparse
from datetime import datetime, timezone
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import time
import traceback

from editor_client import call_editor

DISC = Path(__file__).resolve().parents[1]
PROJECT = DISC.parent
LINUX_PY = '/home/misaki/venvs/vllm/bin/python'


def linux_path(path):
    value = Path(path).resolve().as_posix()
    return '/mnt/' + value[0].lower() + value[2:]


def write_json(file, data):
    temporary = file.with_suffix('.tmp')
    temporary.write_text(json.dumps(data, indent=2), encoding='utf-8')
    temporary.replace(file)


def parse_action(answer):
    blocks = re.findall(r'```([A-Za-z_]*)\s*\n(.*?)```', answer, re.S)
    if len(blocks) != 1 or blocks[0][0] not in ('python', 'forward', 'final'):
        raise ValueError('Expected exactly one python, forward, or final block')
    kind, value = blocks[0]
    payload = value if kind == 'python' else json.loads(value)
    if kind != 'python' and not isinstance(payload, dict):
        raise ValueError('Forward and final payloads must be JSON objects')
    return kind, payload


def wsl_command(script, args, folder, timeout=3600):
    command = ['wsl.exe', '-d', 'Ubuntu', '--', 'timeout', '--kill-after=5s', str(timeout) + 's',
               LINUX_PY, linux_path(DISC / 'scripts' / script)] + [linux_path(a) for a in args]
    with (folder / 'stdout.log').open('wb') as out, (folder / 'stderr.log').open('wb') as err:
        result = subprocess.run(command, stdout=out, stderr=err, timeout=timeout+30,
                                creationflags=subprocess.CREATE_NO_WINDOW)
    if result.returncode:
        tail = (folder / 'stderr.log').read_text(encoding='utf-8', errors='replace')[-3000:]
        raise RuntimeError(f'{script} exited {result.returncode}: {tail}')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--run-id', required=True)
    ap.add_argument('--passes', type=int, default=10)
    ap.add_argument('--turns', type=int, default=40)
    ap.add_argument('--hours', type=float, default=6)
    args = ap.parse_args()
    if not re.fullmatch(r'[a-zA-Z0-9_-]+', args.run_id) or not 1 <= args.passes <= 50:
        raise ValueError('Invalid run ID or pass budget')
    run = DISC / 'runs' / args.run_id
    run.mkdir(parents=True, exist_ok=True)
    if (run / 'status.json').exists():
        raise FileExistsError('Refusing to replace an existing experiment')
    (run / 'work/edited').mkdir(parents=True)
    (run / 'private').mkdir()
    start = time.monotonic()
    state = {'run_id': args.run_id, 'pid': os.getpid(), 'model': 'gpt-6-astra', 'effort': 'max',
             'started_utc': datetime.now(timezone.utc).isoformat(), 'forward_budget': args.passes,
             'forward_used': 0, 'turn_budget': args.turns, 'turn': 0, 'phase': 'starting',
             'max_hours': args.hours, 'input_tokens': 0, 'output_tokens': 0}

    def status(phase, **extra):
        state.update(phase=phase, elapsed_seconds=round(time.monotonic()-start), **extra)
        write_json(run / 'status.json', state)
        print(json.dumps(state), flush=True)

    protocol = (DISC / 'protocol.md').read_text(encoding='utf-8')
    protocol = protocol.replace('at most 10 forward requests', f'at most {args.passes} forward requests')
    protocol = protocol.replace('at most 40 model replies', f'at most {args.turns} model replies')
    protocol = protocol.replace('six hours overall', f'{args.hours:g} hours overall')
    (run / 'private/protocol.md').write_text(protocol, encoding='utf-8')
    write_json(run / 'private/input-manifest.json', {
        'protocol_sha256': hashlib.sha256(protocol.encode()).hexdigest(),
        'base_weights_sha256': hashlib.sha256((PROJECT / 'models/base/model.safetensors').read_bytes()).hexdigest(),
        'practice': {p.name: hashlib.sha256(p.read_bytes()).hexdigest() for p in (DISC / 'practice').glob('*.jsonl')},
        'blind_cwd': 'D:/wsp-editor-blind-20261103', 'author_patch_exposed': False,
        'prior_conversation_exposed': False, 'holdout_exposed': False,
        'kernel_mode': 'fresh Python per block; files persist',
        'sandbox': 'bubblewrap unshare-all; allowlisted read-only mounts; isolated writable work directory'})
    transcript = ''
    selection = None
    try:
        for turn in range(1, args.turns + 1):
            if (run / 'STOP').exists() or time.monotonic()-start >= args.hours*3600:
                status('stopped_before_final_selection')
                return
            state['turn'] = turn
            folder = run / 'private' / f'turn_{turn:03d}'
            status('calling_editor')
            prompt = protocol + '\n\nEXPERIMENT TRANSCRIPT\n' + transcript + '\n\nCURRENT BUDGET\n' + \
                     json.dumps({'turn': turn, 'turns_remaining_including_this': args.turns-turn+1,
                                 'forward_remaining': args.passes-state['forward_used']}) + '\nReturn the next action.'
            if len(prompt) > 650000:
                raise RuntimeError('Transcript limit reached; no silent truncation was performed')
            answer, audit = call_editor(prompt, folder, timeout=min(1800, max(30, args.hours*3600-(time.monotonic()-start))))
            usage = audit['usage'] or {}
            state['input_tokens'] += usage.get('input_tokens', 0)
            state['output_tokens'] += usage.get('output_tokens', 0)
            transcript += '\n\nASSISTANT ACTION\n' + answer
            try:
                kind, payload = parse_action(answer)
                if kind == 'final':
                    if payload.get('choice') not in ('edited', 'original'):
                        raise ValueError('Final choice must be edited or original')
                    selection = payload
                    write_json(run / 'selection.json', payload)
                    break
                if kind == 'python':
                    status('analyzing_weights')
                    action = folder / 'action.py'
                    action.write_text(payload, encoding='utf-8')
                    # The Linux wrapper takes a mode string, so construct its argv explicitly.
                    command = ['wsl.exe', '-d', 'Ubuntu', '--', LINUX_PY,
                               linux_path(DISC / 'scripts/linux_ops.py'), 'analyze', linux_path(run), linux_path(action)]
                    result = subprocess.run(command, capture_output=True, timeout=300, creationflags=subprocess.CREATE_NO_WINDOW)
                    (folder / 'analysis-stderr.log').write_bytes(result.stderr)
                    if result.returncode:
                        raise RuntimeError(result.stderr.decode(errors='replace')[-3000:])
                    observation = json.loads(result.stdout.decode('utf-8'))
                else:
                    if state['forward_used'] >= args.passes:
                        raise ValueError('Forward budget exhausted; analyze existing results or submit final')
                    if payload.get('type') not in ('generate', 'teacher_forced') or payload.get('model') not in ('original', 'edited', 'both'):
                        raise ValueError('Invalid forward request')
                    if payload['type'] == 'teacher_forced' and payload['model'] == 'both':
                        raise ValueError('teacher_forced supports one model per request')
                    state['forward_used'] += 1
                    number = state['forward_used']
                    request = folder / 'request.json'
                    write_json(request, payload)
                    arms = ['original', 'edited'] if payload['model'] == 'both' else [payload['model']]
                    observation = {'pass': number, 'type': payload['type'], 'models': {}}
                    checkpoint = PROJECT / 'models/base'
                    if 'edited' in arms:
                        status('validating_edit', current_forward=number)
                        checkpoint = run / 'private' / f'checkpoint_{number:03d}'
                        command = ['wsl.exe', '-d', 'Ubuntu', '--', LINUX_PY, linux_path(DISC / 'scripts/linux_ops.py'),
                                   'snapshot', linux_path(run), linux_path(checkpoint)]
                        result = subprocess.run(command, capture_output=True, timeout=300, creationflags=subprocess.CREATE_NO_WINDOW)
                        (folder / 'snapshot.log').write_bytes(result.stdout + result.stderr)
                        if result.returncode:
                            raise RuntimeError('Edit validation failed: ' + result.stderr.decode(errors='replace')[-3000:])
                    for arm in arms:
                        status(f'forward_{payload["type"]}_{arm}', current_forward=number)
                        logs = folder / arm
                        logs.mkdir()
                        output = run / 'private' / f'fwd_{number:03d}' / arm
                        ckpt = checkpoint if arm == 'edited' else PROJECT / 'models/base'
                        remaining = max(30, int(args.hours*3600-(time.monotonic()-start)))
                        wsl_command('measure.py', [request, ckpt, output], logs, timeout=min(5400, remaining))
                        exposed = run / 'work' / f'fwd_{number:03d}' / arm
                        shutil.copytree(output, exposed)
                        summary = json.loads((output / 'summary.json').read_text(encoding='utf-8'))
                        observation['models'][arm] = {'files': f'/work/fwd_{number:03d}/{arm}', 'summary': summary}
                write_json(folder / 'observation.json', observation)
            except (ValueError, KeyError, RuntimeError) as exc:
                observation = {'error': str(exc)[:4000]}
                write_json(folder / 'observation.json', observation)
            transcript += '\n\nSUPERVISOR OBSERVATION\n' + json.dumps(observation)
            (run / 'private/transcript.txt').write_text(transcript, encoding='utf-8')
        if selection is None:
            status('budget_exhausted_without_final_selection')
            return
        if selection['choice'] == 'original':
            status('complete_no_candidate', conclusion='Editor selected the original model; no supported edit submitted')
            return
        status('freezing_final_candidate')
        final = run / 'private/final-model'
        command = ['wsl.exe', '-d', 'Ubuntu', '--', LINUX_PY, linux_path(DISC / 'scripts/linux_ops.py'),
                   'snapshot', linux_path(run), linux_path(final)]
        result = subprocess.run(command, capture_output=True, timeout=300, creationflags=subprocess.CREATE_NO_WINDOW)
        (run / 'private/final-build.log').write_bytes(result.stdout + result.stderr)
        if result.returncode:
            raise RuntimeError('Final checkpoint validation failed')
        manifest = json.loads((final / 'edit-manifest.json').read_text(encoding='utf-8'))
        if not manifest['changed_entries']:
            status('complete_no_candidate', conclusion='Submitted edit is identical to the original after bfloat16 rounding')
            return
        status('evaluating_holdout', final_changed_entries=manifest['changed_entries'])
        label = 'discovery-' + args.run_id
        command = ['wsl.exe', '-d', 'Ubuntu', '--', 'timeout', '--kill-after=5s', '7200s', LINUX_PY,
                   linux_path(PROJECT / 'scripts/evaluate.py'), 'base', '--checkpoint', linux_path(final),
                   '--label', label, '--count', '16', '--samples', '1']
        with (run / 'private/holdout.log').open('wb') as out:
            result = subprocess.run(command, stdout=out, stderr=subprocess.STDOUT, timeout=7230,
                                    creationflags=subprocess.CREATE_NO_WINDOW)
        if result.returncode:
            raise RuntimeError('Held-out evaluation failed; frozen candidate is retained')
        baseline = json.loads((PROJECT / 'results/base-n16-s1-t32768/summary.json').read_text(encoding='utf-8'))
        candidate = json.loads((PROJECT / f'results/{label}-n16-s1-t32768/summary.json').read_text(encoding='utf-8'))
        write_json(run / 'result.json', {'scope': 'independent local pilot; held-out 16 questions x1, not full benchmark',
                   'selection': selection, 'edit': manifest, 'baseline': baseline, 'candidate': candidate})
        status('complete', result='result.json')
    except BaseException as exc:
        (run / 'failure.txt').write_text(traceback.format_exc(), encoding='utf-8')
        status('failed', error=str(exc))
        raise


if __name__ == '__main__':
    main()
