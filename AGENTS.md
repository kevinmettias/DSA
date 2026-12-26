# Agent entry point

[DOCUMENTS.md](DOCUMENTS.md) maps the repository. The table says where each kind of question is answered.

| Question | Read |
| --- | --- |
| What is open, and what waits for the owner | [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md), all of it: it is short |
| The programme in progress | [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md) |
| A rule or an invariant | [ARCHITECTURE.md](ARCHITECTURE.md), one section: `grep -n '^##' ARCHITECTURE.md` lists them |
| Why a rule exists; measurements; examples; representation decisions | the companion that carries the same section number, named in [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md) |
| What a type is built from, and what can take its place | the learning [library pages](DSAExperimentation.Learning/Generated/Library/README.md), written from the code |
| Which types exist in a folder | `git ls-files DSAExperimentation/<folder>` |
| A problem or a concept to study | the [problem index](DSAExperimentation.Learning/Generated/Problems/README.md) or the [concept index](DSAExperimentation.Learning/Generated/README.md) |
| A nomos rule, N1 to N172 | one entry of [NOMOS-REQUESTS.md](NOMOS-REQUESTS.md) |
| New LeetCode problems, or moving old ones | [RUNBOOK.md](.claude/leetcode-coverage/RUNBOOK.md) and [MIGRATION-RUNBOOK.md](.claude/leetcode-coverage/MIGRATION-RUNBOOK.md) |
| How something came to be, or an id that the worklist does not have (P2.7, AR2.3, X4) | the archive in git: [DOCUMENTS.md](DOCUMENTS.md#archive) has the commands |

[DOCUMENTATION-INDEX.json](DOCUMENTATION-INDEX.json) has the same map for programs. Query it with `jq` and never read it whole:

- which documents carry a section: `jq -r '.documents[] | select(any(.headings[]; .section == "17.9")) | .path' DOCUMENTATION-INDEX.json`
- the headings of one document: `jq -r '.documents[] | select(.path == "ARCHITECTURE.md") | .headings[].text' DOCUMENTATION-INDEX.json`

[knowledge-model.json](DSAExperimentation.Learning/Generated/knowledge-model.json) carries the concepts, relationships,
specialization records and invariants.

## Keeping the documents short

- **Finished work is deleted, not marked.** The commit that finishes an item deletes it from the worklist and says what was
  done. A rule that came out of it goes into the section of `ARCHITECTURE.md` it belongs to.
- **A rule says what holds now.** How it was reached, with dates and commit ids, belongs in the commit message.
- **A list that code can give is not kept by hand,** such as the types of a folder.
- A section keeps its number, because comments in the code cite it: rewrite it in place. The id of an item is not used again.

## Field coverage

What the library should cover is in [COVERAGE-OBJECTIVES.md](COVERAGE-OBJECTIVES.md).
[WORKLIST-REQUIREMENTS.json](WORKLIST-REQUIREMENTS.json) quotes it word for word, one requirement for each clause, and
[FIELD-COVERAGE.json](FIELD-COVERAGE.json) and [COVERAGE-OUTLINES.json](COVERAGE-OUTLINES.json) say how far each is met.

- `covered` and `witnessed` name a source file that has the symbol and a test file that has the test. `witnessed` means a finite
  witness whose other side is acknowledged as open, and is not `covered`.
- An objective is `implemented` only when every requirement of it is `covered`, `out-of-scope` or `context`.
- Extend the outline or the requirement, and give every item a disposition. Do not add a list from memory.
- Before saying that coverage is complete, run `dotnet run --project DSAExperimentation.Learning -- field-coverage`. Exit 0 is
  complete, exit 1 lists what is open, and exit 2 means that the inventory is invalid.

## Working rules

- Generated Markdown and JSON is refreshed and never edited. After changing a heading or a worklist item run
  `dotnet run --project DSAExperimentation.Learning -- docs`; the learning pages have `pages`, `problems`, `study`, `library`,
  `index` and `export`.
- The architecture and test guards are part of the specification. Follow them.

## Tests and benchmarks

There are about 42,000 tests and 1,184 benchmark classes, so what runs depends on the change. Build first with
`dotnet build DSA.slnx --no-restore`; the script does not build.

| When | Run |
| --- | --- |
| While working | `bash .claude/tests.sh affected`: the tests that name a changed type, and the guards that read the changed files |
| Once, before the request is closed | `bash .claude/tests.sh all`: every test, in parts, four at a time |
| Then, on a quiet machine | the benchmarks that `bash .claude/tests.sh benchmarks` names and whose timed code can really have moved |

- `affected` goes by name and one step deep: a type that is reached only through another type is found by the full run.
- For work already committed, give the commit it started from: `bash .claude/tests.sh affected <commit>`.
- A change to documents, comments or tests moves no benchmark.
- After a fix that follows the full run, run `affected` again and not everything.
