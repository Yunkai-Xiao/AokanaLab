"""A fresh, tool-free Codex invocation; no inherited conversation or repository docs."""
import json
import os
import subprocess
from pathlib import Path

CODEX = Path("C:/Program Files/WindowsApps/OpenAI.Codex_26.1027.6604.0_x64__2p2nqsd0c76g0/app/resources/codex.exe")
BLIND = Path("D:/wsp-editor-blind-20261103")
DISABLED = ("shell_tool", "unified_exec", "shell_snapshot", "code_mode", "apps", "plugins",
            "remote_plugin", "browser_use", "browser_use_external", "in_app_browser", "computer_use",
            "image_generation", "multi_agent", "memories", "hooks", "plugin_hooks", "goals",
            "workspace_dependencies", "skill_mcp_dependency_install", "tool_suggest", "chronicle",
            "code_mode_host", "view_image", "sleep_tool", "skill_search", "unified_exec_tty",
            "browser_use_full_cdp_access")


def response_text(events):
    # Some CLI responses put the action in commentary and emit an empty final.
    # Preserve all completed visible messages so action validation stays strict.
    return '\n\n'.join(e['item']['text'] for e in events
                        if e.get('type') == 'item.completed'
                        and e.get('item', {}).get('type') == 'agent_message'
                        and e['item'].get('text', '').strip())


def call_editor(prompt, folder, effort="max", timeout=1800):
    folder = Path(folder).resolve()
    folder.mkdir(parents=True, exist_ok=False)
    (folder / "prompt.txt").write_text(prompt, encoding="utf-8")
    args = [str(CODEX), "exec", "--ignore-user-config", "--ephemeral", "--json",
            "--skip-git-repo-check", "-C", str(BLIND), "-s", "read-only", "-m", "gpt-6-astra",
            "-c", f"model_reasoning_effort={effort}", "-c", "web_search=disabled",
            "-c", "project_doc_max_bytes=0", "-c", "tools.view_image=false",
            "-c", "features.skip_host_skill_discovery=true", "-c", "features.omit_skill_descriptions=true",
            "-c", "agents.enabled=false",
            "-c", f'model_instructions_file="{(BLIND / "instructions.txt").as_posix()}"',
            "-o", str(folder / "answer.txt")]
    for feature in DISABLED:
        args += ["-c", f"features.{feature}=false"]
    args += ["-"]
    env = os.environ.copy()
    env.pop("CODEX_THREAD_ID", None)
    with (folder / "events.jsonl").open("wb") as stdout, (folder / "stderr.log").open("wb") as stderr:
        process = subprocess.run(args, input=prompt.encode("utf-8"), stdout=stdout, stderr=stderr,
                                 env=env, timeout=timeout, creationflags=subprocess.CREATE_NO_WINDOW)
    events = []
    for line in (folder / "events.jsonl").read_text(encoding="utf-8").split('\n'):
        try:
            events.append(json.loads(line))
        except json.JSONDecodeError:
            pass
    forbidden = [e for e in events if e.get("item", {}).get("type") not in
                 {None, "error", "reasoning", "agent_message"}]
    completed = [e for e in events if e.get("type") == "turn.completed"]
    audit = {"model": "gpt-6-astra", "effort": effort, "exit_code": process.returncode,
             "completed": bool(completed), "tool_calls": len(forbidden),
             "usage": completed[-1].get("usage") if completed else None}
    (folder / "audit.json").write_text(json.dumps(audit, indent=2), encoding="utf-8")
    if forbidden or process.returncode or not completed:
        raise RuntimeError(f"Editor call failed or used a tool: {audit}; inspect {folder}")
    answer = response_text(events)
    (folder / "response.txt").write_text(answer, encoding="utf-8")
    return answer, audit


if __name__ == "__main__":
    root = Path(__file__).resolve().parents[1]
    answer, audit = call_editor('Return only JSON with keys ready (true) and tools (the names of callable tools exposed to you this turn, or an empty list). Do not call tools.', root / "probe04", effort="max")
    print(answer)
    print(json.dumps(audit))
