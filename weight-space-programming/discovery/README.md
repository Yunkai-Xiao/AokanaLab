# Independent weight-edit discovery pilot

The editor starts from the original Qwen3.5-0.8B text weights. It receives neither the published patch nor this project's earlier conversations and evaluation results. This is a new, bounded search for an edit, not another application of the author's patch.

Active run: `runs/astra-pilot-20261103-02/`. Its `status.json` records the current phase, process ID, consumed requests and editor token usage. `supervisor.log` records phase transitions; `supervisor.err` records supervisor failures. The process runs in the background with no visible terminal. Attempt `01` was stopped before measurements because the CLI placed its action in a commentary message and emitted an empty final message. The client now consumes all completed visible messages, covered by a regression test.

## Protocol and budget

- Editor: `gpt-6-astra`, reasoning effort `max`, through the installed desktop Codex CLI and existing login. Each call uses a fresh ephemeral session; the supervisor supplies only the experiment transcript.
- Budget: 10 measurement requests, 40 editor replies, six hours of exploration. A failed measurement consumes one request. A request may include a batch or a paired original/edited comparison; this is not a count of individual neural-network passes.
- Practice data: 7,469 GSM8K training questions and 7,275 MATH training questions. A test verifies zero exact normalized question matches with MATH-500; this does not establish absence of paraphrases or pretraining exposure.
- Actions: CPU weight analysis; GPU generation or teacher-forced activation measurements; final selection. See `protocol.md` for exact schemas and limits.
- Files persist between analysis actions; Python variables do not. Generation batches are limited to 16 answers, or eight per arm for paired comparisons. These restrictions differ from the authors' harness.
- An edited final selection is frozen, validated and evaluated on the same fixed 16 MATH-500 questions used by the prior local baseline, one sample each. Those questions and results are hidden from the editor throughout selection. The previous baseline is reused; it is not newly rerun. This small evaluation is not the full 500-question benchmark.
- If no supported candidate is selected, the run records that outcome. It does not automatically label the latest attempted edit a success.

## Isolation and audit

The editor runs outside the repository, with project-document loading, memory, skills, web and execution integrations disabled. Generic wrapper schemas may still be advertised by the client; the protocol forbids their use, and the event audit rejects tool-call items. The allowed experiment actions are interpreted by the separate supervisor.

Analysis code executes under Linux bubblewrap with isolated network/process namespaces, read-only original model and practice data, and its own writable work directory. Host project files, prior patches, user home and GPU are not mounted. The trusted measurement worker alone can execute the target network. Training is forbidden by the protocol and common training APIs are blocked, but the static checks are not a proof against every disguised fitting algorithm.

The supervisor independently validates edited tensor names, shapes and finite values, rejects frozen parameters and uniform whole-tensor rescalings, rounds edits to bfloat16, and records actual changed entries and tensor hashes. Full prompts, replies, event audits, actions and observations are retained under `private/turn_NNN/`. The name `private` means withheld from the editor, not encrypted.

Independence here means no supplied author patch or earlier local results. It cannot prove the editor has no relevant pretraining knowledge. Hardware/runtime and teacher-forced versus generation backends can also affect numerical behavior.

## Preflight evidence

`runs/preflight/` contains actual checks of network/filesystem isolation, CPU weight access, rejection of frozen and uniform-scale edits, saving and rebuilding a one-entry test edit, strict teacher-forced model loading with hidden/MLP activation extraction, and a 32-token generation. The short generation is a plumbing check, not an accuracy result. Its synthetic test edit is never supplied to the real editor.

`python discovery/scripts/test_harness.py` passes four tests for message extraction, action parsing, training-data counts and exact question separation. The existing five grader tests pass in the actual WSL evaluation runtime. Running them under Windows Python failed due to the grader dependency's multiprocessing handle error; scoring runs in WSL, not Windows.

## Lifecycle and outputs

When the editor submits a changed final candidate, `selection.json` records its explanation, `private/final-model/` stores the frozen checkpoint, and `result.json` records the baseline and candidate evaluation summaries. Full final evaluation generations are saved under the parent project's `results/discovery-<run-id>-n16-s1-t32768/` directory. A failed run retains its evidence and `failure.txt`.

To request a graceful stop, create an empty `STOP` file in the run directory. The supervisor checks it between actions; it does not interrupt an action already in progress. The exploration time limit is checked at action boundaries with bounded worker timeouts. Final holdout evaluation has a separate two-hour timeout. No completion notification or recurring automation is configured.

The harness uses the authors' [public experiment materials](https://github.com/RikiyaT/lm_understand-logs) for model/data conventions and the [Codex noninteractive interface](https://learn.chatgpt.com/docs/non-interactive-mode) to launch fresh editor calls. No global account settings were changed and nothing was committed or published.
