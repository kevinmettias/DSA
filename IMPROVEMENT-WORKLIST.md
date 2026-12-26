# DSA improvement worklist

Open work only. **An item that is finished is deleted in the commit that finishes it:** the commit says what was done, and
a rule that came out of it goes to [ARCHITECTURE.md](ARCHITECTURE.md). `WorklistTests` fails when an entry says it is done
or when this file grows past 40 KB.

Two other lists stand beside this one, because other readers use them: what DSA asks of nomos
([NOMOS-REQUESTS.md](NOMOS-REQUESTS.md), N1 to N172, once the section "Nomos tooling issues" of this file) and the goals
the coverage guard checks ([COVERAGE-OBJECTIVES.md](COVERAGE-OBJECTIVES.md)). All documents: [DOCUMENTS.md](DOCUMENTS.md).

An id that is not here (P2.7, AR2.3, X4, W11 and the like, which code comments cite) belongs to finished work. Its full
record is in git; *Archive* in [DOCUMENTS.md](DOCUMENTS.md#archive) has the command that finds it.

## In progress

### Program Y: one compositional system (owner, 2026-12-24)

Mathematics, data structures and algorithms stop being separate parts of the library: every structure is defined by what
sets it apart from its parent, and at least one version of it is built from that parent. The design, the decisions and
what is open are in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md). It comes before everything below.

## Requested by the owner

- **L2. The Domain plan's rest.** Digraphs beyond the six (wh, gh, kn, wr, the vowel digraphs); accents other than
  Received Pronunciation (General American needs rhoticity); clicks, implosives and ejectives; and whether ñ is a letter of
  its own. `CalendarMonth`/`CalendarMonths` and
  `DnaBase`/`DnaBases` both draw check-tree-legibility, unwaived.
- **L3. The games program.** "always generalized them as much as possible and make use of composition, generics and
  functional design" (2026-11-02). Since 2026-12-07 the priority is the computation beneath the games and not the number
  of games: a new domain needs a new mathematical rule, a computational requirement or a specialization to show. Left:
  - the optimal Mastermind average of 4.34 (Koyama and Lai), a search over whole strategies;
  - draughts' other national rules;
  - dominoes, which wait for the owner: a double-n set forms one ring exactly when n is even, an Eulerian circuit, and
    building it would be the first algorithm here that needs an edge to have an identity.
- **L5. Data structures composed at compile time.** Left, each a choice for the owner: a slot store for the suffix tree
  and a lazy store for its leaves' empty maps; and a range-add, point-query configuration for LC 2528, 3515 and 3943,
  which read single points only, so it would cut their queries to a quarter.
- **L6. A contract for every specialized layer.** A structure written by hand "must create a interface or contract for
  exactly the layer it wants to swap in for and what invariantes that layer guarantees", with one contract suite and a
  strategy benchmark against the modular template. Done for LC 208, LC 2932 and the counted bit trie. Left: find the other
  structures written by hand in the solutions, and give each its layer's contract.
- **L7. The most general form.** Left: LC 497 takes `PrefixSumSampler`, a change to a solution that has to be measured.
- **L8. One source per fact.** Left: the digit idiom `c - '0'` and `'0' + d` in 21 solutions. For the owner:
  whether the harness's rule that a power of ten is a copy also holds for the solutions, which would retire about a dozen
  `AllowedCopies` entries.
- **L9. The fastest C# on LeetCode, and other strategies worth comparing.** The fetch tool is built. Waits for O1.
- **L10. New LeetCode problems enter by themselves** (recorded 2026-11-05, not approved). The weekly sync finds new
  questions; a scaffold writes each folder and signature and flags its promises and answer checks instead of guessing
  them; the fastest C# of L9 is the baseline; a gated, scheduled agent composes library strategies; and a missing
  primitive becomes a proposal for the library.
- **P2.8f. Keep the source of every excluded dataset case.** When the LeetCode tiers reopen, pin the upstream revision and
  keep each excluded record with where it came from and why it was excluded.

## Measurements

All wait for a quiet machine, and are best taken in one pass. Each keeps matched workloads, an A/A comparison and the
evidence of correctness beside the numbers, and an inconclusive result is recorded as that. "Deferred" is the owner's
ruling of 2026-12-04; the A/A of P5.3 waits until the redesign of the repository is finished.

| Id | What is measured | The question |
| --- | --- | --- |
| D6 | Record `baseline.tsv` again (`baseline record`); it is from 2026-10-03 and older than most of the library | The base every comparison reads |
| P5.3 | Generated strategy arms against the same arms written by hand (A/A) | Did generating them move anything? The last open part of phase 5 |
| Y1 | `ConjugateGradient` over `SparseMatrix`, before and after | The step is its inner loop now |
| Y2 | A guarantee checked on every call, checked once, by sorting, and maintained | What does establishing it cost apart from searching? |
| Y3 | A formula over doubles, as data against as code | What does the description cost? |
| Y4 | `SlotReduceOrder` against a walk written by hand | Does the two-stage specialization cost anything? |
| Y5 | `EightPointTransform` and `SixteenPointTransform` against `HalvingInPlace` | Which of them should `FastFourierTransform` use? |
| Y6 | `ComposedIntervalOverlaps` against `IntervalSearchTree` | The same tree node for node: is it also as fast? |
| Y7 | `FoldMaintenanceBenchmarks` | When does each way of keeping a fold pay? |
| M | Static topology adapters; computed against stored heap adjacency; cursors; `RankSelect` with and without PDEP; stamped storage; reusable workspaces; the min-plus numbers | Deferred. One row each in the archived record of Program B, item M |
| D10 | The five ways of running a product of two folds (`BinaryTreeFoldFormBenchmarks`) | Which one to keep. Deferred |
| D5 | Balanced Binary Tree and Binary Tree Maximum Path Sum on the span fold | Does it beat what they use? |
| D1 | Eleven grid benchmarks never measured: Rotting Oranges, Shortest Path in Binary Matrix, Spiral Matrix I to IV, Swim in Rising Water, Unique Paths III, Zero One Matrix, Walking Robot Simulation, Robot Bounded in Circle | What the lattice types cost there |
| D2 | LC 2577 and 3341 at 20 × 20 (4 to 5% slower), Bricks Falling When Hit at 60 (8 to 9%), since `c37fe537` | No cause found |
| D3 | LC 773, 1 to 3% slower since `7408f14b` | Find the cause, or close it as noise |
| D9 | Linked List Random Node at 200 nodes: 3.8 us in some processes and 8 us in others | Two speeds with one workload. The seeded `Random` under dynamic PGO is the guess |
| D7 | LC 1591's `ColorNode` as an alias of `AdjacencyNode` (§13.3) | A change to a solution |
| L3 | LC 843 reading `ExactMatches` | A change to a solution |

## Waiting on the owner

- **O1.** The LeetCode session cookie, for L9 and for importing cases through the Run endpoint.
- **O2.** The GitHub setting "Allow GitHub Actions to create and approve pull requests", which the weekly catalog sync needs.
- **O3.** Keep the catalog's hand-sized `[Params]` workloads, or generate them? Recommended: keep.
- **O4.** Delete `SparseArrayChildren`? Only its own test uses it.
- **O5.** Make `CircularBuffer` abstract, and split `IntervalSet` by bound? Both have low priority.
- **O6.** nomos: declare `peer_groups` for check-sibling-symmetry, and run nomos in CI?
- **O7.** A distance array made for grids, for breadth-first search from several sources (`FromAll`)?
- **O8.** What do the empty TODOs in `EuclideanPlane.cs` and `EuclideanPolygons.cs` mean?
- **O9.** `BenchmarkClass`: a waiver for its size, or a split of its static index? And a sixth check-literals family for the
  roughly 40 constants of problem statements in the solutions, or pay them down?
- **O10.** Deferred by the owner: geometry beyond the exact cases, "fully general when we have everything else stablized".
- **O11.** Confirm six questions enrolled as `AnyOrder` (Word Search II, Majority Element II, Expression Add Operators,
  Concatenated Words, Palindrome Pairs, Word Ladder II) by submitting reordered answers under the owner's account. Needs O1.
- **O13.** Which families may use a mechanism, meaning a transition with a rule of its own (§17.6b)? Algorithms and domain
  code may, since 2026-12-24. The others were not asked about, and `LayeringTests` holds them back until this is answered.
- **O14.** Exact cover: reuse the links between solves (LC 37 allocates 57 KB a call), and Knuth's organ-pipe column order for
  n-queens?

## Built when something needs it

Looked at and left out on purpose, because no code asks for it yet. Take one up together with its first consumer.

- Cursors over linked successors and over computed neighbourhoods. The hashed trie and the folds have theirs.
- A bounded form of `CheckedFold` and of the algorithms that produce lists. Depth-first walks, low links, strong components
  and reductions have theirs.
- `DijkstraByDecreaseKey` over vertices that are not a dense universe.
- A labeled transition over compressed paths, for the suffix tree and the radix trie.
- Full-or-none arity as a contract that an algorithm may rely on.
- English month and weekday names, for LC 1185 or 1507.
- Changes to a tree that keep its invariant, as a strategy of their own. The nodes stay mutable, and that the result is a
  tree stays the caller's promise (answered 2026-12-06, §21.7).
- What depends on a port to Rust waits for the owner's own (§21.8).
