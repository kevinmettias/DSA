# Agent entry point

Start with [DOCUMENTS.md](DOCUMENTS.md) for the human navigation map and
[DOCUMENTATION-INDEX.json](DOCUMENTATION-INDEX.json) for the machine-readable one. The generated
indexes list every document, heading, line, stable section number, and active/historical work-item
id.

## Where to look

- **Architectural rules and invariants:** [ARCHITECTURE.md](ARCHITECTURE.md). Use
  [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md) to resolve a stable `§N` citation to every
  document carrying that number.
- **Why a rule exists or how it changed:** [ARCHITECTURE-HISTORY.md](ARCHITECTURE-HISTORY.md) and
  [ARCHITECTURE-RATIONALE.md](ARCHITECTURE-RATIONALE.md).
- **Measurements and generated-code evidence:** [ARCHITECTURE-EVIDENCE.md](ARCHITECTURE-EVIDENCE.md)
  and the learning [measurement evidence](DSAExperimentation.Learning/Generated/Evidence/README.md).
- **Representation decisions, examples, inventories:** [ARCHITECTURE-REPRESENTATIONS.md](ARCHITECTURE-REPRESENTATIONS.md),
  [ARCHITECTURE-EXAMPLES.md](ARCHITECTURE-EXAMPLES.md), and [ARCHITECTURE-INVENTORY.md](ARCHITECTURE-INVENTORY.md).
- **Current work, open questions and item ids:** [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md),
  with detailed records in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md) and closed
  history in [IMPROVEMENT-WORKLIST-HISTORY.md](IMPROVEMENT-WORKLIST-HISTORY.md). The generated
  [worklist index](IMPROVEMENT-WORKLIST-REFERENCE.md) lists every heading and item id with its line.
- **Problems, concepts and study views:** start at the learning [concept index](DSAExperimentation.Learning/Generated/README.md)
  or [problem index](DSAExperimentation.Learning/Generated/Problems/README.md).
- **Machine-readable knowledge:** [knowledge-model.json](DSAExperimentation.Learning/Generated/knowledge-model.json)
  carries concepts, relationships, specialization records and invariant assurances.

## Working rules

- Section numbers in `ARCHITECTURE.md` and work-item ids in the worklist are stable citations; rewrite
  a section in place and do not renumber it.
- Do not edit generated Markdown or JSON by hand. Refresh with the commands recorded in
  [DOCUMENTS.md](DOCUMENTS.md):
  - documentation references/index: `dotnet run --project DSAExperimentation.Learning -- docs`
  - learning pages: `pages`, `problems`, `study`, `index`, `export`
- Verify with `dotnet build DSA.slnx --no-restore` and `dotnet test DSA.slnx --no-build`.
- Follow the repository's architecture and test guards; they are part of the specification, not
  optional checks.
