# LeetCode coverage build-out — agent runbook

Navigation: [AGENTS.md](../../AGENTS.md) · [DOCUMENTS.md](../../DOCUMENTS.md).

> **Two standing jobs share this manifest.** This one ADDS coverage for problems
> not yet solved. Its companion, `MIGRATION-RUNBOOK.md`, CONVERTS already-covered
> problems onto the ARCHITECTURE.md §17 tiered shape. They are safe to alternate,
> and each is self-contained.

This is a standing job, not a one-off. Paste the block below to any Claude Code
agent/session (this one or a fresh one — nothing here depends on conversation
history) to make progress on it.

## Prompt to give an agent

> Continue the LeetCode coverage build-out for the DSA repo at `F:\repos\DSA`.
> Repeatedly call `Workflow({ name: "leetcode-coverage", args: { batchSize: 12, clusterSize: 3 } })`
> (falls back to `Workflow({ scriptPath: "F:\repos\DSA\.claude\workflows\leetcode-coverage.js" })`
> if it isn't registered by name yet) until a call returns `{ done: true }`. Each
> call is self-contained — it reads `.claude/leetcode-coverage/manifest.json`,
> picks the next batch of `status: "pending"` problems, implements a test +
> benchmark for each by composing this repo's existing primitives, verifies
> with a real build/test pass, and records the outcome back into the manifest
> — so no state needs to carry over between calls, sessions, or agents. Between
> runs: spot-check a few of the newly created files for quality (don't just
> trust the green build), and if `blocked` count is nonzero, leave those alone
> — they're logged with a reason (real missing primitive, or a failed
> build/test) for a dedicated follow-up pass, not something to force through.
> Every few runs, `git status`/`git diff` the new files and ask the user before
> committing. This job skips per-item Nomos gate checks for throughput, so
> periodically run this repo's Nomos gate tool over the newly added
> directories and fix real findings in a batch, the way prior phases did.

## State

- Manifest: `.claude/leetcode-coverage/manifest.json` — 1,127 problems parsed
  from `C:\Users\kmett\Downloads\leetcode questions.txt`. Each entry:
  `id`, `title`, `difficulty`, `acceptance`, `status`
  (`pending`/`done`/`blocked`/`skipped`), `skipReason`, `testPath`,
  `benchmarkPath`, `primitivesUsed`, `notes`.
- On 2026-12-25: 1,110 `done`, 13 `blocked`, 4 `skipped` and none `pending`.
  **So this job has nothing left to start.** A call returns `{ done: true }`
  until problems are added to the manifest or a blocked one is reopened.
- The 13 `blocked` ones each say why in `notes`. They need a pass of their own.
- Of the 1,110, 918 carry `architectureTier: "section-17"`. The other 192 are
  the work of the companion job, `MIGRATION-RUNBOOK.md`.
- 4 marked `skipped` (192/193/194/195 — LeetCode's Shell category, no
  algorithmic content).
- These numbers go stale. The command below prints the live ones.

## Checking progress

```
jq '[.problems[] | .status] | group_by(.) | map({(.[0]): length}) | add' .claude/leetcode-coverage/manifest.json
```

## Workflow script

`.claude/workflows/leetcode-coverage.js` — 4 phases per run: Select (jq-filter
the manifest for the next batch), Implement (one agent per cluster of
`clusterSize` problems — writes the test + benchmark), Verify (real
`dotnet build`/`dotnet test` on the touched projects), Record (writes results
back to the manifest; a batch that fails Verify gets marked `blocked` instead
of `done`, so it's retried after a human looks at it, not silently lost).
