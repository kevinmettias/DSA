# DSA: capability-first data structures and algorithms

**An experiment in writing each algorithm against the weakest capability it actually needs,
rather than against a concrete data structure. The design is then stress-tested by composing
the library into solutions for more than a thousand LeetCode problems.**

Start here for the map over architecture rules, evidence, worklists and learning indexes:
- [DOCUMENTS.md](DOCUMENTS.md) — the human documentation map;
- [AGENTS.md](AGENTS.md) — the agent entry point;
- [DOCUMENTATION-INDEX.json](DOCUMENTATION-INDEX.json) — the machine-readable index of documents, headings, sections and work items.

C# · .NET 10 · ~24,100 lines of core-library code · 35 data-structure and 37 algorithm folders ·
1,105 problem solutions · 8,158 test methods · 4,558 benchmarks
<sub>(measured 2026-12-06: library lines exclude blanks and comments; folders are those holding code;
test methods are `[Fact]` and `[Theory]` declarations; benchmarks are what BenchmarkDotNet lists,
2,249 of them generated from the LeetCode catalog)</sub>

---

## The idea

Textbook code welds algorithms to data structures: Dijkstra takes a `Graph`, and binary search
takes an `int[]`. This library separates every structure along three independent axes, which
are written up in [ARCHITECTURE.md](ARCHITECTURE.md) (the rules in force); measurements and
generated-code inspections are in [ARCHITECTURE-EVIDENCE.md](ARCHITECTURE-EVIDENCE.md), how the
rules changed is in [ARCHITECTURE-HISTORY.md](ARCHITECTURE-HISTORY.md), worked examples are in
[ARCHITECTURE-EXAMPLES.md](ARCHITECTURE-EXAMPLES.md), representation decisions are in
[ARCHITECTURE-REPRESENTATIONS.md](ARCHITECTURE-REPRESENTATIONS.md), and folder/type inventories are
in [ARCHITECTURE-INVENTORY.md](ARCHITECTURE-INVENTORY.md), detailed rationale in
[ARCHITECTURE-RATIONALE.md](ARCHITECTURE-RATIONALE.md), and the generated index over all architecture
headings in [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md). The active work ledger,
owner queue and recorded objectives are in [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md),
detailed programme records in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md), and
the closed phase ledgers and loop-decision history in
[IMPROVEMENT-WORKLIST-HISTORY.md](IMPROVEMENT-WORKLIST-HISTORY.md), with the generated index
[IMPROVEMENT-WORKLIST-REFERENCE.md](IMPROVEMENT-WORKLIST-REFERENCE.md).

| Axis | Question it answers | Example |
|---|---|---|
| **Representation** | Where the data lives, and what reaching it *costs* | array, linked, arena and indices, or computed from geometry |
| **Topology** | Which shapes are admissible | general graph, DAG, tree, heap order, BST order |
| **Operations** | The algorithm built on the other two | fold, shortest path, sort, search |

A binary heap shows why the axes are separate. It has *tree* topology but *array*
representation, so it is one logical shape with a completely different physical layout and cost
profile.

### What the separation buys

- **Stronger promises let algorithms do less work.** Graph relations form a refinement chain:
  `ISuccessors → IDagSuccessors → ITreeSuccessors`. Each tier adds no members, only a stronger
  guarantee. The same fold therefore comes in three tiers. `CheckedFold` accepts any graph and
  defends against cycles at run time, `DagFold` knows there are no cycles and skips that
  defence, and `TreeFold` also skips visited-tracking. Each pays only for the defence its tier
  doesn't already rule out. A successor witness is a value carrying its own context, so a vertex
  can be an integer, a grid cell or a game state rather than a node object. A parallel chain of
  stateless `static abstract` witnesses (`IGraphTopology → IDagTopology → ITreeTopology`) stays as
  a C# convenience and forwards into the same algorithms.
- **Static dispatch, with the remaining cost measured.** Witnesses are `struct` type arguments,
  for example `Heap<T, TOrder> where TOrder : struct, IHeapOrder<T>`. The JIT specializes each
  instantiation into direct, non-virtual calls with no boxing. That removes dispatch and
  allocation overhead, not every cost of generality: what a general form still pays against a
  specialized one is a benchmark question, not an assumption.
- **One algorithm, one injected axis.** Dijkstra is A* closed over a zero heuristic, not a
  second implementation.
- **Complexity is a contract.** The type system can't state that `Heap` is O(log n) only
  because its backing array's `Get` is O(1). The obligation is written on the contract and the
  consequence on the algorithm, so a well-meant representation swap can't silently regress
  performance.

ARCHITECTURE.md also gives a checklist for adding anything. Name the operations and the laws
first, classify each law (topology witness, open runtime object, precondition, or complexity
law), and add an interface only when it names something the design needs: a law of its own, a
capability an algorithm requires, or the layer a strategy replaces. A second implementation is the
usual evidence, and a refinement that adds no capability, guarantee or restriction is folded away. Worked
examples cover heaps, binary search, union-find, merge sort, DFS, topological sort and
all-pairs shortest paths.

## What's in it

- **Data structures:** dynamic array, deque, stack and queue (composed, not duplicated), hash map
  and set, heap, disjoint set, Fenwick and segment trees (including lazy propagation), tries,
  suffix array, suffix automaton and suffix tree, Aho-Corasick, LRU and LFU caches, interval
  sets, rolling hashes, and graph, grid and tree families.
- **Algorithms:** shortest paths (Dijkstra/A*, Bellman-Ford, Floyd-Warshall), connectivity
  (components, strongly connected components, bridges and articulation points), minimum spanning
  trees, topological sort, bipartiteness, string matching (KMP, Z-function, Manacher),
  folding, reducing and walking engines, dynamic programming, backtracking, searching and
  sorting.

## The stress test: 1,105 problems

A library design proves itself only when many consumers use it. An agent workflow (Claude Code,
scripted under [`.claude/workflows/`](.claude/workflows/)) worked through a manifest of LeetCode
problems. Each solution was built by composing this library's primitives and had to pass a real
build and test run before it was recorded. Problems that needed a primitive the library lacked
were logged as blocked, with the reason, for a follow-up pass.

- **1,105 solutions**, most of which compose the library's own structures and algorithms rather
  than the BCL's.
- Each solution keeps every strategy it tried, the naive baseline included. BenchmarkDotNet
  compares them with memory diagnostics over seeded, reproducible workloads, and a test suite
  checks that every strategy agrees with every other.
- **The architecture rules are tests.** Layering tests keep the tiers in order (core library,
  mechanisms, domain, problems, harnesses), and coverage tests check that every problem's strategies
  are exercised.

To navigate the corpus by computation instead of by LeetCode topic, start at [the problem index](DSAExperimentation.Learning/Generated/Problems/README.md): all 1,105 problems are grouped as specializations of a shared computation, and each problem page states the full chain (model, operation, restrictions, algebra, representation, evaluation, eliminated machinery, complexity), why that structure fits, and what alternatives mismatch. The concepts behind those chains are the [concept index](DSAExperimentation.Learning/Generated/README.md).

The core library's design is mine, and much of it was implemented with AI agents. The problem
corpus was generated by an agent workflow. The code is checked by my code-conformance linter,
the Go prototype that became [Nomos](https://github.com/kevinmettias/nomos).

## Try it

Requires the .NET 10 SDK, at the feature band `global.json` pins. The build treats warnings as
errors, and CI runs the same build and every test project on each push.

```sh
# every test project at once
dotnet test DSA.slnx

# the core library's tests alone
dotnet test DSAExperimentation.Tests/DSAExperimentation.Tests.csproj

# record a benchmark run: every strategy for one problem
dotnet run -c Release --project DSAExperimentation.Benchmarks -- --filter "*AccountsMerge*"

# check that a harness runs, without recording anything: one dry iteration
dotnet run -c Release --project DSAExperimentation.Benchmarks -- --filter "*AccountsMerge*" --job dry
```

A recorded run uses the job `BenchmarkConfig` pins — 6 warmups, 15 iterations — and writes to
`BenchmarkDotNet.Artifacts/`. The `-report-full.json` file beside the readable Markdown and CSV
reports is the machine-comparable one; it is what a baseline is compared against. Passing `--job`
replaces the pinned job rather than adding to it, so a run whose numbers you intend to keep should
not pass one.

### Checking a change against the recorded baseline

`DSAExperimentation.Benchmarks/baseline.tsv` holds the last accepted timings for the
strategy-swap suites, one line per arm. Two commands use it, and each runs the benchmarks
unless `--report` points at reports that already exist:

```sh
# accept the current numbers as the baseline
dotnet run -c Release --project DSAExperimentation.Benchmarks -- baseline record --filter "*StrategySwaps*"

# compare a fresh run against it: exit 0 within tolerance, 1 past it, 2 if there is no verdict
dotnet run -c Release --project DSAExperimentation.Benchmarks -- baseline compare --filter "*StrategySwaps*"
```

An arm counts as worse when its mean time or its allocation rises past `--tolerance`
(default 0.10). The comparison also refuses rather than passing when the run was measured
under a different job, or when an arm the baseline knows about is missing from it: a run
that is not comparable to the baseline is not a run that agrees with it. The baseline's
header records the filter and job that produced it, and its host, which is context for
reading an old file rather than something checked.

## Layout

| Project | Contents |
|---|---|
| `DSAExperimentation` | The library, by the shape a thing is built from: `Values/`, `Products/` (sequences), `Relations/` (maps, orders, graphs and trees), `Operations/`, `Transformations/` (sorting, linear maps, codes), `Transitions/` (caches, allocators, games, differential equations) and `Recursion/`, and `Domain/` (what problems say about their world, such as arithmetic modulo LeetCode's 1e9+7) |
| `DSAExperimentation.LeetCode` | At the root of the solution tier: LeetCode's own notation (trees, intervals, wiring, quad trees, random lists, neighbour slots) and answer rules, plus the question, reach, domain, input-rewrite and strategy-role attributes every strategy declares |
| `DSAExperimentation.LeetCode.Tests` | The notation and answer helpers' own tests |
| `DSAExperimentation.LeetCode.Solutions` | One folder per problem, plus `Conventions/`: LeetCode's array notation for trees and lists, and its answer-equality rules |
| `DSAExperimentation.Tests` | Library and architecture tests; no reference to the solution tier |
| `DSAExperimentation.LeetCode.Solutions.Tests` | Per-problem `<Problem>SolutionTests` and the seams between problems and the library |
| `DSAExperimentation.LeetCode.Catalog` | What LeetCode says about every covered problem - difficulty, contest rating, acceptance rate, topics, link, signature, constraints - and every case the harnesses run, read from the checked-in `Snapshot/` |
| `DSAExperimentation.LeetCode.Catalog.Sync` | The command-line tool that refreshes `Snapshot/` from leetcode.com, zerotrac's contest ratings and LeetCodeDataset; run weekly by `.github/workflows/leetcode-catalog-sync.yml` |
| `DSAExperimentation.LeetCode.Catalog.Tests`, `DSAExperimentation.LeetCode.Catalog.Sync.Tests` | The catalog's and the sync tool's own tests, offline, and checks over the whole snapshot |
| `DSAExperimentation.Benchmarks` | BenchmarkDotNet suites, one per problem, plus strategy-swap comparisons, and a generated `<Problem>CatalogBenchmarks` class timing every catalog case for each solution that names its LeetCode question |
| `DSAExperimentation.Benchmarks.Generators` | The source generator that writes those catalog benchmark classes at build time (ARCHITECTURE §17.13) |
| `DSAExperimentation.LeetCode.Harness`, `DSAExperimentation.LeetCode.Harness.Tests` | What both harnesses share to run an enrolled solution's strategies over the catalog's cases and judge the answers, and its tests; `CatalogCaseTests` in the solutions' tests is the one test those strategies need for LeetCode's cases |
| `DSAExperimentation.Benchmarks.Tests` | Checks that benchmark arms agree and that their workloads are reproducible |
| `DSAExperimentation.Learning` | The concept index and the study views (ARCHITECTURE §21.4, §21.7): the relationship model, the derived `Generated/relationships.tsv`, the curated relationships and specialization records, and the `index`, `pages` and `study` commands that write `Generated/` |
| `DSAExperimentation.Learning.Tests` | The learning project's tests: the model's rules, the slices' relationships and authored prose, the generated pages' freshness, and the two vertical slices' walk |
