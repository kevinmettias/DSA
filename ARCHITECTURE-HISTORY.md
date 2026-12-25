# Architecture history

[ARCHITECTURE.md](ARCHITECTURE.md) states each rule as it stands. This file keeps how the rules got
there: the reorgs that moved the tree into its present shape, and the readings of a rule that were
wrong before they were right. Each part is filed under the section it explains, so the history of
§13.5 is under that number here. Paths are as they stood at the time; ARCHITECTURE.md §13.3 says
where everything lives now. Nothing here is a rule, and where this file and ARCHITECTURE.md
disagree, ARCHITECTURE.md is right.

The commit named beside a step is the one that wrote it down; `git show` it for the change itself.
The migration decision log moved here from ARCHITECTURE.md §17.10 on 2026-12-19; the active rules
stay there and this file keeps the historical waves and decisions.

Navigation: [DOCUMENTS.md](DOCUMENTS.md) · [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md).

## §1 Purpose, and the caveat §3–§12 carried

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1-purpose).

ARCHITECTURE.md began (08e02cda, 2026-08-24) as a description of a classification that already
governed `DSAExperimentation/Graph/**` without being written down, so that the next work —
`DSAExperimentation/Collections/**` — would follow it deliberately instead of by accident. §3–§12
were written against that domain-first tree: `Graph/**`, `Collections/Heap/**`, `Searching/**`,
`Sorting/**`, `Traversal/**`. Once §13's reorgs made the axes physical, each of those sections
opened with a note that its paths were as they stood before the reorg, and §2 said the same for all
of them at once. On 2026-10-16 every section was rewritten at current paths and the narrative moved
here; the section numbers did not change, because source comments cite them.

## §5 Retrofitted first, then run forward

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#5-how-to-add-anything-here--a-capability-first-checklist).

`Searching/BinarySearch` (§9) was the first addition built by running the checklist forward, in
order. `Collections/Heap` (§4) and `Graph/**` (§3) arrived at the same shape retrofitted, with the
Topology witness pulled out after the fact rather than named first. Both routes landed in the same
place because the domains were small enough to fix in hindsight; the checklist exists so that stays
true as things grow.

## §6 The first gate pass over `Collections/**`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#6-gate-compliance-notes).

When `Collections/**` first went through the gate, the fixes were real: a shared `ArrayGrowth`
constant replaced three independent copies of the same tuning numbers, `HashMap`'s `Set`/`Remove`/
`Grow` were split into named helpers, and `HeapArrayIndex.RightChild` became `LeftChild + 1` instead
of a bare literal. `Sorting/MergeSort.cs` hit two genuine findings, a five-parameter `SortRange` and a
six-parameter `Merge`, both fixed by grouping the range into `SortBounds`, and a five-section `Merge`
was shortened to one counted loop (`MergeRunsIntoBuffer`) instead of three merge/drain loops.

The waivers that remained then were `check-class-size`'s "two disjoint call-graph clusters" on
`Heap`, `DynamicArray`, `CircularBuffer`, `Stack` and `Collections/DisjointSet/DisjointSetForest.cs`;
test-file `check-literals`/`check-function-cohesion`/`check-responsibility-extraction` findings,
reasoned as for `ContiguousGroupBufferTests.cs`/`TraversalTests.cs`; and `check-test-coverage`'s
attribution gap for generically named members (`Count`, `Get`) exercised only transitively. Of the
class-size waivers, only `Heap`'s and `CircularBuffer`'s remain, and the §18 entry below records
what became of the coverage waivers.

## §7 Three asymmetries, fixed

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#7-mirrors-self-hosting-and-stated-preconditions).

- `DSAExperimentation.Tests/Engines/**`, `Algorithms/**` and `Contracts/Ordering/**` used to drop the
  `Graph/` prefix segment the main project used under `DSAExperimentation/Graph/**`, a leftover of
  `48e4c0b3` (2026-08-24), which restructured the traversal library around the Graph/Dag/Tree tiers
  before the test tree followed. They moved under `DSAExperimentation.Tests/Graph/**`.
  `Collections/Heap`'s tests mirrored `Buffers/ContiguousGroupBufferTests.cs`'s convention instead,
  since `Buffers`, not `Graph`, was the sibling-domain precedent for a small standalone structure.
  §13's reorgs later made the whole test tree mirror `DataStructures/` and `Algorithms/` exactly.
- `Graph/Algorithms/ShortestPaths/ShortestPath.cs`'s Dijkstra/A* used the BCL
  `PriorityQueue<TNode,TWeight>` until they moved onto `Collections/Heap`'s `Heap<T,TOrder>`, through a
  `(TNode Node, TWeight Priority)` element ordered by a priority-only `IHeapOrder` witness. Neither
  `Heap` nor `HeapArray` needed a change.
- `IPathHeuristic.cs`'s contract used to require only an *admissible* heuristic (de17f14f), weaker
  than `ShortestPath.Traverse`'s settle-once design needs; it now requires a consistent one.
  `ShortestPath.cs` gained its note on the non-negative-edge-weight precondition in the same pass.

## §9 `BinarySearch`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#9-worked-example-productssequencessearchingbinarysearch).

`Searching/BinarySearch` (de17f14f) was the repo's first domain outside Graph and Collections, and
its first algorithm bound to a Representation contract it defined for itself. The array overloads of
§9.5 came from a survey of the solution tier: eighty-eight solution call sites spelled out
`MergeSort.Sort<T, ArrayIndexedSequence<T>>(new ArrayIndexedSequence<T>(items))`, and more than forty
solutions built an `ArraySequence` only to search it. `MonotonePredicateSearch` (§9.6, 3beca31e)
replaced twenty-odd solutions' spelling of binary search on the answer as an
`IRandomAccessSequence<bool>` handed to `LowerBound(sequence, true)`; three of them truncated or
threw on ranges LeetCode's own limits allow.

## §10 `DisjointSet`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#10-worked-example-relationsgraphsacyclicforests).

`Collections/DisjointSet` (60007b0f) was the first equivalence-class structure, and §10.3's
namespace collision was the first time a non-generic type shared its folder's name. §10.4 predicted
that a generic consumer would most likely be a Kruskal's MST under `Graph/Algorithms`, and that the
right shape would be a `DisjointSet<T>` wrapper composing the dense forest plus a
`Dictionary<T,int>`. It arrived as `KeyedDisjointSet<TKey>`, composing `HashMap<TKey,int>` rather
than `Dictionary` for §7's self-hosting reason, and `MinimumSpanningTree.Kruskal` is its consumer.

`MergeInto` (§10.1, caa0d0ac) was added for LC 3161, which had driven `DisjointSetForest` directly
with its own copy of `Find` because `Union` could not link one way.

## §11.1 The sorting domain's own contract, before the fold

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#111-one-contract-per-capability-the-sorting-domains-refinement-was-folded).

Until 2026-12-06 `MergeSort` named `IIndexedSequence<T>`, and §11.1 gave domain separation as the
reason for it: sorting is a distinct domain from searching, so by §5's domain-reuse rule it named
its own Representation contract rather than reusing the search side's, whatever the overlap in
operations. Stating "it needs `Set` and `IRandomAccessSequence<T>` has none" as the only reason
would have implied that a sorting algorithm needing only `Get` could reuse the search side's
interface, and the rule fired on ownership, not on method lists. The 2026-12-04 sequence
refinement kept the name but made the read/write relationship a refinement:
`IMutableRandomAccessSequence<T>` added `Set` to the read contract, and `IIndexedSequence<T>`
derived from it, adding nothing. §21.9 (2026-12-03) had already let contracts be shared where
their laws are shared, and the external review of 2f68b5bc asked for a law or capability to justify
the empty refinement. None existed, and the owner folded it (5c8c495da recorded the question,
e98663178 the answer).

## §11.4 Element algebras, before the chain

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#114-element-algebras-one-chain-across-three-structures-and-why-111-does-not-split-it).

Until 23bcd0ae (2026-10-03) each range structure declared its own algebra: `ICombineOperation` in
`SegmentTree/`, `IGroupOperation` in `FenwickTree/`, `IScaledGroupOperation` in `RangeFenwickTree/`
(the one that did refine its neighbour), and an `IRangeUpdateOperation` that redeclared
`Identity`/`Combine` rather than inherit them — each citing §11.1's domain separation. The cost was
concrete: two byte-identical `SumOperation`s, a third (`ScaledSumOperation`) with the same body plus
`Scale`, and a private `BuildCombine` adapter inside `LazySegmentTree` whose only job was to
re-present `TOperation`'s `Identity`/`Combine` under the other contract's name so both trees could
share one build recursion. The chain replaced one witness per structure with one per algebra, let
one `SumOperation` serve all three summing structures, and deleted `BuildCombine`. The structures'
own constraints read exactly as before.

## §12 `DepthFirstSearch`, and the third answer

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#12-worked-example-relationsgraphstraversaldepthfirstdepthfirstsearch).

`Traversal/DepthFirstSearch` (60007b0f) was the first algorithm with no Representation axis, built
entirely outside `Graph/**`. §12.3 first attributed its value-typed example to "the essay's own
implicit-graph illustration", a chess position generated on demand; the essay is not in this
repository, and the example now rests on `DepthFirstSearchTests`' `Position` struct.

Before §12.4's rule was written down (7e588e1e, 2026-10-03), five fold algebras read their per-call
values from a static `Prepare`, the in-order and level-grouped hooks kept theirs in `AsyncLocal`
slots, and every test fixture that recorded a walk needed a marker type per test to keep its static
log apart. Making those contracts instance members on a struct type parameter retired all three.
When the fold tiers were unified onto one recursion, the tree tier paid four runtime lookups per
node — 40% on `FoldTierBenchmarks.TreeTier` — until it got a recursion of its own back.

## §13 Physical layout: seven reorgs

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#13-physical-layout).

Until 2026-08-25 the tree was domain-first. `Graph/**`, `Collections/Heap/**`, `Searching/**`,
`Sorting/**` and `Traversal/**` each held one domain's Representation, Topology and Operations files
together, and the three-axis classification was a convention the file tree didn't enforce. Seven
reorgs made it physical:

1. **Split by axis** (60007b0f, documented in 117bc80f). Every file in `DSAExperimentation/` and
   `DSAExperimentation.Tests/` moved under exactly one of `DataStructures/` (Representation and
   Topology) or `Algorithms/` (Operations). Both sides initially kept the same domain-name
   subfolder underneath: `DataStructures/Graph/Engines/Reducing/`,
   `Algorithms/Graph/Engines/Reducing/`, and so on.
2. **`Algorithms/` by utility, not domain** (117bc80f). A domain-name subfolder under `Algorithms/`
   was still domain-first, one level down: it filed `ShortestPath`/`ConnectedComponents`/`Reduce`/the
   `Fold` family under a top-level `Graph/` folder, as if they belonged to "Graph" the data
   structure, when what distinguishes them is what each one does. `DataStructures/` needed no second
   pass, since a structure's identity is its representation and topology.
3. **Operations rejoins Representation** (b14cc528). The utility-first rule still left nine
   Operations types under `Algorithms/`, each named after the one structure it belongs to:
   `Buffers`, `Heap`, `HashMap`, `DynamicArray`, `DisjointSet`, `Deque`, and — one level removed, each
   hardcoding one of those rather than a Storage class of its own — `Stack`, `Queue`, `Set`. They
   moved back into `DataStructures/`, beside their Storage or into a sibling folder next to the type
   each composes. `DisjointSet` dropped its `Collections/` wrapper in the same step.
4. **`Searching`/`Sorting` become `Sequence`** (7e3ab643). `DataStructures/Searching/` and
   `DataStructures/Sorting/` were named after the algorithms that consume them — the second reorg's
   mistake made in the opposite direction — and moved together to `DataStructures/Sequences/`. The
   check surfaced `SearchRange.cs` and `SortBounds.cs` sitting in those folders as if they were
   Representations of the sequence; they moved to `Algorithms/Sequences/Searching/` and `Algorithms/Sequences/Sorting/`,
   correcting a misclassification that predated every reorg.
5. **`BinaryTree` rejoins `Graph`; `ICache`** (0f690716). `BinaryTree` sat as a sibling of `Graph/`
   even though `BinaryTreeTopology.cs` implements `ITreeTopology` and its own doc comment said it
   "mirrors GridTopology exactly"; it moved to `Graph/Engines/Dags/Trees/`. `LruCache`/`LfuCache`,
   documented as "peer implementations of an almost-identical public contract", moved from top-level
   siblings into `Cache/` beside a new `ICache.cs`, which made that contract real.
6. **`LowercaseTrie`** (0f690716). `Trie.cs`, `BitTrie.cs` and `SuffixTree.cs` had all justified
   staying witness-less with some form of "nothing for a witness to parametrize". §13.8 named that as
   the wrong question and added `LowercaseTrie`, which had been rehearsed non-generically as a
   test-only fixture first; that fixture was deleted once `LowercaseTrieTests` and
   `SparseArrayChildrenTests` checked everything it had.
7. **`BitTrie` gets a witness** (0f690716). `BitTrie.cs`'s doc comment argued "no Topology witness
   here" because `BitTrieNode` is only ever created internally, so no external shape could violate
   the invariant — §13.8's wrong question again, not yet corrected for that file. Applying the
   two-part test of §13.9 promoted it.

Two test-tree changes rode along. A second, test-only trie fixture group, superseded by the
production `LowercaseTrie`, was deleted. `GraphTests.cs` was a cross-cutting test file whose every
test drove exactly one graph-safe entry point, so §18's pass dissolved it into those entry points'
own test classes, and its cyclic sample became `TestGraphs`.

### §13.4 `suppressions.json`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#134-suppressionsjson).

The waiver ledger was first built on 2026-08-24 (023cdce8). It was deleted at the start of the axis
reorg (60007b0f) and left deleted while files moved, so every judgment call it had waived — the
`check-class-size` "two clusters" pattern, several test-file literal findings, a
`check-test-coverage` attribution gap — resurfaced as a raw finding. It was rebuilt the same day
(56db09fc) and has been maintained since, but §13.4 went on saying it was deleted and not rebuilt
until 2026-10-16.

## §14 The order the decompositions were done in

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#14-worked-example-the-three-storageoperations-decompositions).

The three Storage/Operations decompositions were done cheapest first, so the pattern was rehearsed
before it carried risk: `Buffers` (no consumers anywhere at the time), then `HashMap`, then
`DynamicArray`, the highest fan-out. Each was checked against the full test suite before the next.
`MarkCurrentKeyConsumed`'s keep-the-stale-key behaviour had no test until the `Buffers` split added
one, and `DynamicArray`'s consumers needed only a `using`-line repoint.

## §15 and §16 Naming and failure reporting

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#15-worked-example-relationsgraphsacyclicorderings).

§15.3 (5cebd437) recorded `TopologicalSort` as the first `Algorithms/` folder whose category and sole
technique share a name. §16.3's first design (8b77a925) leaned on `ShortestPath.Dijkstra`/`.AStar`
and `MinimumSpanningTree.Kruskal` as precedent for an eponymous `FloydWarshall` method on the
descriptively named `AllPairsShortestPaths`; asking what licenses those three eponymous methods — an
uncheckable precondition — turned it into `TryComputeDistances`.

The dense matrix was later built by `DenseDistanceMatrix.cs` rather than inside the walk. §16.6 said
the `MaxValue` sentinel was a guard "no caller action can violate or satisfy". That was true of the
overflow guard and not of the sentinel itself, since seeding rejects an edge weight equal to
`TWeight.MaxValue` with an `ArgumentOutOfRangeException`, so the section now states both halves.

## §17 The tiers above the library

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#17-the-tiers-above-operations-mechanisms-domain-solutions-and-harnesses).

§17 was written (a7b4bb42, 2026-09-01) when the LeetCode coverage moved out of the test and
benchmark projects into a solution tier of its own.

### §17.1 What the solution tier was built to undo

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#171-why-a-solution-is-written-once-in-a-tier-of-its-own).

A LeetCode coverage entry was a test *and* a benchmark, written independently, and before the tier
existed:

- **The solution was written twice, and drifted.** `AddBinaryTests` carried a
  `private static string Add(...)`; `AddBinaryBenchmarks` re-implemented the same carry walk as
  `StackBits`. `TwoSumTests` solved for the pair of *indices*; `TwoSumBenchmarks`'s `HashMapOnePass`
  returned a *bool*. The benchmark was not measuring the function the test proved correct, and
  nothing in the repo required it to.
- **Every naive baseline was untested.** A benchmark's `[Benchmark(Baseline = true)]` arm was never
  asserted against anything.
- **Domain types were copy-pasted across projects.** `Fixtures/LockNode.cs` in the benchmarks
  project opened with the comment *"Mirrors DSAExperimentation.Tests' OpenTheLock LockNode
  fixture"*. `WordNode`/`WordTopology` existed in two test folders, again as
  `WordLadderNode`/`WordLadderTopology` in the benchmarks project, and a fourth and fifth time as
  `GeneNode`/`GeneMutationNode` for LC 433 — five copies of one Hamming-distance graph, with
  `IsOneLetterApart`/`IsOneCharApart` written out four times.
- **Test-project code reached across its own layers.** `MinimumTimeVisitingAllPointsTests`, a
  LeetCode coverage test, imported `DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures` to
  borrow `WeightedGridNode` and `ChebyshevHeuristic`.

The pilot migration alone took `TwoSum`, `AddBinary` and `OpenTheLock` from 4 assertions to 28.

### §17.2 The matrix of permitted reads, and the two edges that crossed it

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#172-the-tiers).

Until 2026-12-24 the library's four families were an order of reading. A matrix said which family may
read which: DataStructures read no algorithm, Algorithms and Domain read structures and each other,
and Mechanisms read all three while none of them read a mechanism. `LayeringTests` held every file
of the project to its row.

Two edges crossed it and were allowed by name, each entry giving the file and the one namespace it
could reach: `IntervalSet.cs` reaching `Algorithms.Sequences.Searching`, because `IntervalSet`
composes `BinarySearch.LowerBound` through a private `IRandomAccessSequence` view rather than
carrying a second bisection loop, and `PositionalDag.cs` reaching
`Algorithms.Graphs.TopologicalSort`, because it proves its graph acyclic with `TopologicalSort.TrySort`
rather than carrying a second Kahn peeling (program S's DAG-derived arm, 2026-12-08). A companion
test failed once a file's code no longer named its namespace, so an entry could not outlive its edge.

Program Y withdrew the matrix (owner, 2026-12-24): a structure defined by what sets it apart from its
parent uses that parent wherever the parent sits, so both edges are ordinary uses and the exception
list is gone. What the matrix refused and the cycle check that replaced it does not is exactly that
read, from DataStructures to Algorithms.

One row of the matrix briefly outlived it as a rule of its own, `NoFamily_ReadsAMechanism`, until the
owner had decided about it. The reason given was that a mechanism applies a rule whose effect the caller
observes, so a type that used one would carry that effect into a family whose types do not have it. With
it stood an older sentence of §17.6b: a domain type holds no mechanism, because Domain states what is
true of a world whatever machinery runs it. No type of any family read one while the rule stood, but it
shaped new code. `Verified<TValue, TProperty>` went under `DataStructures/Values/` because under
`Mechanisms/` only the tests could have reached it. The owner allowed the read the same day, for
algorithms and domain code, as long as no two parts end up depending on each other. The cycle check holds
that condition, so the sentence went, and of the rule only the part about the four families the owner had
not been asked about stayed. Nothing was moved for it.

### §17.5 The numbers and their algebra leave `Domain/Mathematics` (2026-12-25)

`Domain/Mathematics/Algebra` held the laws of operations, the number types, how numbers are written and the procedures
over them in one tree, and `Operations/` and `Values/` held the newer half of the same things. The two orders kept them
apart: `Domain/` was the tier of what a problem says about its world, and a monoid says nothing about a world. Batch 4 of
Program Y ended it. The laws are in `Operations/`, in one chain from `IMagma` to `IField`; the numbers are in
`Values/Numbers/`, each with its storage and its notation; the permutations are in `Transformations/`, beside the sorts; and a
procedure is beside the number or the law it needs, where the old rule sent it to `Algorithms/NumberTheory`.

The first arrangement of the new folders had two cycles, and each named something misfiled. `IntegerSquareRoot` is a
search, so beside the plain integers it made them read `BinarySearch`, which reads them: it is in `Roots/`. The extended
Euclidean algorithm was written twice, because the version for longs could not read the one for any ring without a cycle
between `Domain/` and `Operations/`; in one tree the version for longs is a call.

### §17.6 The criterion that first got `Domain/` wrong

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#176-tier-3-what-a-problem-says-about-its-world).

The first draft of §17.6 said a type earns `Domain/` when it is "(a) too specific to be a data
structure or algorithm, and (b) used by more than one problem." That was wrong, and the failure is
seductive: (b) is a sharing test, not a classification test. The duplication was the visible,
countable evidence — five copies of one Hamming graph — so it did all the work, (a) was never given
teeth, and every shared-but-not-obviously-generic type got swept into `Domain/`. Three
misclassifications followed, all caught on review:

| Was | Is now | Why the original was wrong |
| --- | --- | --- |
| `Domain/Grids/WeightedGridNode`, `WeightedGridTopology`, `WeightedGrid` | `DataStructures/Graphs/Grids/` | `DataStructures/Graphs/Grids/` already held `Grid`/`GridNode`/`GridTopology`/`GridChildren` — the unweighted (`IGraphTopology`) sibling of the same thing. Splitting siblings across two tiers is indefensible. |
| `Domain/Grids/ManhattanHeuristic`, `ChebyshevHeuristic` | `Algorithms/Graphs/ShortestPaths/` | They implement `IPathHeuristic`, an `Algorithms/` contract, and belong beside `ZeroHeuristic`. `IPathHeuristic`'s own doc comment already read *"Every heuristic in this codebase (ZeroHeuristic, ManhattanHeuristic) is consistent"*. |
| `Domain/RootedTrees/*`, `Domain/Hamming/*` | `DataStructures/Graph/Engines/Dags/Trees/`, `DataStructures/Graphs/Hamming/` (+ `Algorithms/Graphs/ShortestPaths/Hamming/HammingDistances.cs`) | Pure Representation + Topology. `RootedTreeNode` is the n-ary sibling of `BinaryTreeNode`, already in that folder, and the Hamming graph's edge rule is a shape rule like `GridTopology`'s. |

That left three folders in `Domain/`: `Locks`, `Modular` and `SlidingPuzzle`.

On 2026-10-16 the tier itself was retired. All three folders were LeetCode's: its 1e9+7 modulus,
LC 752's lock and LC 773's board, used by 66 LeetCode files, four benchmark files and one
benchmark test, and by nothing else in the library. §17.9 already put LeetCode's `-1` at the
LeetCode tier's root by the argument that had put the modulus in `Domain/Modular`, so one argument
kept its two values in two assemblies. The lock and the board moved into their problems' folders,
the modulus to `LeetCode/Modular/` beside `LeetCodeAnswer`, and their tests to
`DSAExperimentation.LeetCode.Tests`. The number 3 was left free rather than reused, so "tier 4" and
"tier 5" kept their meaning. Until then §17.6 was headed "Tier 3: what earns a `Domain/` folder".

The retirement read §17.6's narrow rule — Domain only "fixes content" — and concluded the tier was
three LeetCode leftovers. The owner reversed it the next day with a wider remit: Domain isolates
what problems say about their world (models, rules, constants, output formats) from any one
problem, so that knowledge is named, tested once and shared, the way algorithms already are, and a
problem folder keeps only its strategies. It may use data structures and algorithms; the point is
isolating domain concepts and logic from specific problems, not keeping them orthogonal to the
library. The three folders moved back as a folder in the library, with their types made public
because the library had meanwhile stopped granting its internals to the solution tier. The same
change added `Mechanisms/`, unnumbered between tiers 2 and 3 because code already cited tiers by
number, taking the LRU and LFU caches out of `DataStructures/`, and added the rule that nothing
below the harness touches the machine (§17.6b, §17.6c), whose first run found LC 380 and LC 381
drawing from an unseeded `Random` as well as LC 528. Domain is still to absorb the knowledge the
problem folders carry; §17.10 records the plan.

### §17.6a How the tier order came to be enforced

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#176a-how-the-boundaries-are-enforced).

The tiers were a convention the file tree implied and nothing checked, and four files under
`DataStructures/` were reaching up into `Algorithms/` unnoticed. Three only wanted
`AlgorithmConstants`' two integers, so that type moved down to `DataStructures/` despite its name.
The test projects were split the same way later: 1,159 solution-facing files had sat in the core
test project, and none of its 188 core files referenced them.

### §17.8 One measurement changed on purpose

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#178-every-arm-returns-the-whole-answer).

`WordLadderIIBenchmarks` had both arms *count* shortest sequences rather than build them, to avoid
materializing a potentially exponential result set. Once both arms were the methods
`WordLadderIISolutionTests` proves correct, they built LeetCode's actual answer, and the harness
was changed to return it whole rather than its `.Count`, so the generic arm check compares the
sequences themselves — a deliberate change in what is measured.

### §17.9 Drafts the gate corrected

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#179-gate-compliance-notes-for-the-new-tiers).

- `HammingSearch` first exported an `Unreachable = -1` sentinel, and `check-constant-placement` was
  right that a public constant on a search type is a smell; it returns `int?` instead.
- `Unreachable = -1` had also been copied into two unrelated solution classes, which
  `check-duplicate-constant` caught; `LeetCode/LeetCodeAnswer.cs` was created to declare it once.
- `LockWheels` was split out of `LockGraph` when the tier was created, doing exactly what
  `check-constant-placement` prescribes, and the check still fired on it.
- A first draft of §17.9 asserted that `check-test-coverage` demands `Test_<Member>_Should_...`
  names in a file beside the source, that no test in this repo used either, and therefore that
  writing tests could not clear the finding — and waived it on that basis. All three claims were
  wrong. The waivers were withdrawn and replaced with real tests: 15 new files covering all 23
  flagged members across `DataStructures/Graph/{Hamming,Grids}`, `DataStructures/Graph/Engines/Dags/Trees`,
  `Algorithms/Graphs/ShortestPaths` and both `Domain/` folders. Two of those tests failed on first run, both
  bugs in the tests rather than the code.
- 620 benchmark companion test files that compared a class's arms only with each other were
  deleted once `BenchmarkArmsTests` made that check generic.
- The rule against `<remarks>` was established by the registry harness's `IBoundWorkload`, whose
  design essay was moved into this document rather than waived; the rule outlived the registry.
- §17.9 ended by noting two `check-nested-call` finding families in benchmark files of problems not
  yet migrated (`CountUnreachablePairsOfNodesInAnUndirectedGraph`, `DeleteGreatestValueInEachRow`,
  `LongestIncreasingSubsequenceII`, `SellingPiecesOfWood`), expected to clear as they migrated. All
  four had migrated by 2026-10-16, and the note was dropped.

### §17.11 The registry harness

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1711-what-every-harness-shares-leetcodes-conventions-a-project-of-their-own).

For a time a second harness shape existed beside the hand-written one: a problem could add a
`<Problem>Registration` describing its strategies, cases and benchmark workloads, and one generic
test and one generic benchmark class ran every registered arm. It was built to carry the migration,
and the migration landed on the hand-written shape instead: ten problems were ever registered, each
kept its hand-written test and benchmark as well, and nothing else used it.

It was retired rather than finished (527a541d, 2026-10-03), for two reasons. Finishing meant
generating the 1,100 hand-written benchmark classes from registrations — and a registration sized
its workloads inside tier 4, which is the measurement decision §17.7 assigns to tier 5. And its one
unique enforcement, that a solution's every strategy is asserted, held for every problem through
`LeetCodeStrategyCoverageTests` rather than for the ten that were registered. The cases a
registration carried beyond its problem's own test were ported into that test before deletion, and
what every harness had used from it stayed, as `Conventions/`.

## §18 The coverage pass

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#18-testing-policy-every-tier-tests-itself).

§18 was written (a7b4bb42) with a pass that gave tiers 1–3 their direct unit tests. The repo had
**59 `check-test-coverage` waivers** across `DataStructures/` and `Algorithms/`, most arguing that
the members were exercised transitively and that the check was mis-attributing, and §17.9's first
draft claimed writing tests could not clear the check at all. The error compounded: one bad reading
of the tool produced a waiver, and the waiver then stood in for the missing tests. `HeapTests.cs`
had been passing the check all along with ordinary names.

Direct unit tests were written for about 50 source files in that pass — the whole
`Graph/Contracts/Ordering` witness family, the `Graph/Hamming` and weighted-`Grids` structures, the
rooted-tree primitives, `Walking/**` (which had no tests at all), `TopDownTraversal`/`TopDownWalk`
(likewise), the tree/trie/grid topology witnesses, the metric algebras, the three storage internals,
and both `Domain/` folders, for which `Tests/Domain/**` was created — taking the suite from about
2,900 to about 3,550 tests and retiring 35 waivers outright. The witness types were the largest
single block of untested surface.

The rest of that backlog was listed file by file in `suppressions.json`, each waiver naming its
members and stating that it recorded debt rather than an exemption. It closed three ways:
family-named test files were renamed after the type they test (`FoldTests.cs` became
`TreeFoldTests.cs`, `MetricsTests.cs` became `TreeMetricsTests.cs`); `TraversalTests.cs` and
`GraphTests.cs` were split into one class per entry point; and the tests that were genuinely missing
were written. The last member open was `HooksStep.Seed`, then nested in `BreadthFirstWalk` and
`DepthFirstWalk` and dead: each engine's void `Walk` overload started from `default(Unit)` and never
read it. It closed when traversal hooks became instance values that each traversal threads through
`Reduce` as the state; `HooksStep` moved into the traversals, and their `(root)` overloads start from
it, so `Seed` is the starting hook of every walk handed no hook of its own, and a test names it.

`LeetCodeStrategyCoverageTests` (§18.5) came later. Before it, the `check-test-coverage` waiver over
the solution tier called the tier "complete by construction" on a claim alone, and
`KthSmallestElementInABSTSolution` had no caller at all.

## 17.10 Migration status and decision log

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1710-migration-status).

[ARCHITECTURE.md §17.10](ARCHITECTURE.md) keeps the two rules in force; the migration waves and chronological decisions below are history, not rules.

A second wave took the four subjects that more than one folder restated, or that sat in tier 1
by mistake:

- **Chess.** `ChessRules` (LC 999, LC 1222, LC 2056) is the 8x8 board and which lines each
  sliding piece moves along. The lines themselves stay `GridDirections`' tables, because they are
  grid shapes that problems other than chess walk. The knight problems are played on other boards
  and keep `GridDirections.LShaped`. On 2026-11-03 the owner ruled the steps and their tables more
  general than any one game or domain, so they moved from tier 1 to `Domain/Mathematics/Lattices`,
  where a baseline may read them too.
- **The compass.** `CompassHeading` and `CompassRules` (LC 874, LC 1041) are four headings,
  quarter turns and a unit step. The step is given as east and north, because the problems
  disagree on axes.
- **English's vowels.** `EnglishVowels` serves LC 1641, LC 2063 and LC 3227.
- **DNA's bases.** `DnaBases` left tier 1's `StandardAlphabets`, a graph's folder. The `Alphabet`
  record they filled has since folded into the alphabet contract (§19.6).

Measuring the wave found two costs that moving a rule into `Domain/` can carry. Both were fixed
before the step landed:

- A foreach over an `ImmutableArray` inside an iterator keeps the enumerator in the iterator's
  object, so it allocates more. LC 2056 walks its lines by index.
- A rule written as a switch can be too big for the JIT to inline into a hot loop. `StepOf` began
  as a four-way switch, and LC 874 made a call per step and ran 10% slower. It reads a table now.

It also found one trap in reading the measurements. Some arms drift more between two builds of the
same code than the change under test moves them. LC 1222's set arm read ±20% against itself, so
its result needed a pass of HEAD against HEAD to interpret.

A third wave took the subjects that only one folder stated, and the owner's rulings settled the
ones the second wave left open:

- **Moved, each as the general rule with LeetCode's variant as its configuration.** These are:
  - the phone keypad (E.161, LC 17);
  - Life-like rules, with Conway's B3/S23 as a preset (LC 289);
  - Zuma's collapse, with the classic game's shortest vanishing group as a preset (LC 488);
  - a die of any face count, with the six-sided die as a preset (LC 2318);
  - letters numbered from 1 (LC 91, LC 2156);
  - folder-path notation (LC 1233).
- **Geometry names its plane.** `EuclideanPolygons` and `EuclideanPlane` state the flat-plane facts
  that LC 976, LC 2971, LC 3024, LC 3899 and LC 1610 use. `ConstantCurvatureSurface` gives the
  angle sum on a sphere or a hyperbolic plane, so the triangle's 180° reads as the flat case of a
  general rule.
- **Invented rules stayed.** The race car's motion (LC 818) and the ATM's banknotes (LC 2241) are
  rules those problems invent, so they stay in their folders (§17.6).

`Domain/` was then grouped by field: Mathematics, Games, Devices, Language, Science and Computing.
It is a peer of `DataStructures/` and `Algorithms/`. Any of the three may read another, and
`LayeringTests` refuses a cycle between their folders (§17.6a).

Three subjects were then generalized, each on the evidence the rule above asks for:

- **The combination lock** (`Domain/Devices/Locks`) takes any wheel count and symbol range. LC
  752's four decimal wheels are the `FourDigitLock` preset.
- **The sliding puzzle** (`Domain/Games/SlidingPuzzle`) takes any board of at least 2x2, and
  decides which arrangements can be solved by the parity law, read since F4 off the tiles'
  permutation (`Domain/Mathematics/Algebra/Monoids/Groups/Permutations`). `EightPuzzle` and `FifteenPuzzle`
  are presets, and LC 773 configures its own 2x3 board.
- **The modulus** (`Domain/Mathematics/Modular`) is `IModulus` and `IPrimeModulus`. The
  arithmetic over one, Fermat inverses and a factorial table, is in `Algorithms/NumberTheory`.
  LeetCode's 10^9 + 7 is `LeetCodeModulus`, at the root of the LeetCode tier. The least modulus
  is 1, the zero ring, which the owner ruled in (2026-11-02) so that LC 3525's moduli k = 1 to 5
  are `IModulus` witnesses too. Reading the `long` modulus as an `int` where k sizes an array
  measured no different from the problem's own `int` witnesses.

The lock and the puzzle present themselves as state spaces, and tier 1's `StateGraph` builds
their graphs. LC 818 builds its graph the same way, over its own state space.

Ledger L7's compass rose followed (2026-12-07). `Domain/Devices/Compass`'s `CompassRose<TPoints>` is
a rose of any number of points, the four cardinal points to the mariner's thirty-two as presets:
turns, opposites and bearings are exact for every count, names exist where the count divides 32,
and lattice steps only on the eight directions, each limit stated rather than approximated. The
four-point compass the problems read is unchanged, so no solution or benchmark moved; a test holds
the four-point rose to its turns and steps.

L7's Life on any neighborhood and boundary came next (2026-12-07). `Domain/Games/Life`'s
`LifeBoard<TRule>` steps a Life-like rule on a finite board, every cell from the previous
generation, under any table of lattice steps up to eight, the B/S notation's limit, and on an edge
that bounds or wraps (`Domain/Mathematics/Lattices`' `GridRegion`, new, which Lights Out's grid
presses now read too, so the wrapping arithmetic is written once). The tests hold LC 289's first
example, a block, a blinker, a glider lapping an 8x8 torus in exactly 32 generations, B1/S growing
into the von Neumann and Moore neighborhoods, and random bounded and toroidal boards under both
neighborhoods against a reference count; nine mutations of the region, the step and the presses
were each killed. LC 289's arms keep their own boards, so no solution or benchmark changed. The
hexagonal and other lattices (B9) are still open, and with them Life on a hexagonal board.

B9's hexagonal lattice followed (2026-12-07). The hexagonal step a test fixture held, to prove the
lattice contract was not the square's alone, is a library type (`Domain/Mathematics/Lattices`'
`HexStep`), with its six neighbors clockwise from east (`HexDirections`, the east step's orbit).
Read with r as rows and q as columns, a parallelogram of the hexagonal grid is a rectangle of the
square lattice's numbering, so a board laid out with `GridRegion` needs only the hexagonal
neighborhood (`HexDirections.AxialNeighbors`): Life on a hexagonal board is a `LifeBoard` under it,
and Hex's rhombus is one too. Four mutations, of the step's rotation, distance and grid reading and
of the neighbors' order, were each killed. Still open: the triangular grid, whose up and down cells
are two orbits and so no lattice, and Z^n beyond the plane.

The grid's steps (2026-11-03). The owner ruled that `GridStep` and `GridDirections` "should be
more general than any one game or domain", "all useful values that agree with the topology of the
grid", and "generalizable to satisfy a wide range of topologies". A plan in nine phases followed:

- **The steps are the square lattice's** (`Domain/Mathematics/Lattices`, 1a9ffc87), so a baseline
  reads them. Their algebra is on the step (3ca6577a): steps add and negate, a quarter turn and a
  mirror generate the square's symmetries, and a table agrees with the lattice when it is a union of
  orbits, which the tests check for each one. `Clockwise` is the turning cycle.
- **Every solution reads them** (a8914353, 25156000). The chess baselines read `ChessPiece`'s moves,
  about thirty solutions read `GridDirections` instead of their own tables, the spirals and the
  compass turn along `Clockwise`, and `LatticeTableCopies` refuses a new literal copy.
  - LC 3001's baseline walks a span of the piece's moves: passed the `ImmutableArray` itself, the
    walk read 12 to 13% slower at 100,000 queries, and as a span it reads within the spread of
    identical code.
  - Measuring it found that LC 3001's and LC 1222's benchmarks drew their squares into a
    `HashSet<(int, int)>` and took them in its order, which follows hashes .NET seeds afresh in
    every process. Each process ran a different workload, and an A/A pass read 23% apart. Both now
    keep the order drawn.
- **`GridChildren` reads a mask**, one bit per step that leads somewhere open, so `Count` is a
  population count and `Get(i)` the i-th set bit. Engines ask `Count` on every turn of their loop.
- **The board's surface** (`Domain/Mathematics/Surfaces`): the rectangle, cylinder, torus, Mobius
  strip and Klein bottle, read back by their Euler characteristic and boundary circles.
  `GridSize.HasCell` is the bounded rectangle's rule.
- **A board carries its steps** (`Grid.Steps`), so a search moves along any table, and LC 1091 has
  an 8-connected arm on the engine.

The element algebra (2026-11-05). The laws the range structures need of their elements moved from
`DataStructures/ElementAlgebra` to `Domain/Mathematics/Algebra`, since they are mathematics, and
took the mathematics' names at the owner's ruling: `IMonoid`, `IAbelianGroup` and
`IIntegerModule`, with `Addition`, `Minimum`, `Maximum` and `BitwiseXor` as presets. Every user
names them so; the move changed what each compiles to in nothing but the names.

The time units, English's number words and the per cent (2026-11-05). Another session began them
on 2026-11-03, and the owner asked for them to be finished. Each states facts a problem's arms
read, and leaves how they are combined to the arms:

- **Time units** (`Domain/Science/Time`). Each unit, the microsecond to the week, is a struct
  carrying its length, a constant read from .NET's `TimeSpan` (the name it carried then moved to
  `EnglishTimeUnitWords` in the TODO plan's B7), so the platform stays
  their one source and the week's seven days is the one count stated here. LC 1348 reads the
  seconds in a minute, an hour and a day as `TimeUnit.Minute.Ticks / TimeUnit.Second.Ticks`, a
  constant expression, so its switch on a frequency's name is three literals, as when it held its
  own numbers. Code generic over its units has `TimeUnit.Count<TUnit, TIn>`. Two first forms cost
  LC 1348 time. As named values whose length was a `TimeSpan`, the units had LC 1348 count seconds
  on every query, 4-13% slower in both passes of an A/B (a value fixed for a configuration is a
  constant: the owner's ruling of 2026-11-04). Calling `Count` from the switch folded each arm to
  its number, but the switch's IL grew past what the JIT would inline into the query, which then
  paid a call on every query and read 7-21% slower. A day example in LC 1348's tests, tweets at
  86,399 and 86,400 seconds, holds only for a day of exactly 86,400 seconds.
- **English's number words** (`Domain/Language/English`, since the TODO plan's B6
  `Language/English/NumberNames`). `EnglishNumberWords` gives every word with the number it names
  (`NumberWord`): zero to nineteen, the tens, a hundred and the short scale's powers of a
  thousand. LC 273 builds its capitalized tables from them once, and reads the
  thousand it groups by, the hundred, and the twenty numbers below the tens from the words
  themselves. How the words compose is not stated here; the owner's TODOs below take it up. LC 273
  has tests of its own beside the catalog's three cases, a number for every word it spells.
- **The per cent** (`Domain/Mathematics/Numerals`). `IPartsPerNotation` writes a proportion as
  parts of a fixed whole, with per cent, per mille, per myriad (finance's basis point) and parts per
  million as presets. LC 1357 and LC 2303 divide by `Percent.PartsPerWhole`, a constant. Taking a
  share of an amount is not stated: in floating point, dividing by the whole last and multiplying by
  a rate worked out once round differently, and which a problem does is its arms' choice.

Every value a problem adopted was mutated in turn, and one of that problem's own tests failed for
each: LC 1348's for the second, minute, hour and day, LC 1357's and LC 2303's for the hundred, and
LC 273's for each of the 32 words an int needs and for the hundred and the thousand. Measured as
landed against the commit before them, in two passes, no arm moved one way beyond what unchanged
code reads apart: LC 1348's query compiles to 1,711 bytes against 1,705 and makes no call, and
LC 273's divides and multiplies by the same constants as before.

The owner's TODOs (2026-11-04). The owner left 47 TODOs in 14 Domain files and ruled to keep every
subject they raise, each organized on its own terms: "not everything needs a problem that uses it,
the problems are just the inspiration." A value fixed for a configuration is a constant, or a static
member of a struct witness that the JIT folds, never derived again at run time. Each batch removes
the TODOs it answers:

- **Small fixes.** `EnglishUppercase` has `LastLetter`, derived from `FirstLetter` and the count as
  the lowercase run's is, and `EnglishConsonants` is the alphabet's other 21 letters, read from the
  vowels. The 15-puzzle's TODO asked whether it needs a type of its own: a board type is how
  `SlidingPuzzle<TBoard>` gets its rows and columns as constants, which its comment now says. The
  degree's TODO asked whether a turn is 360 degrees off a flat surface, which `AngleUnits` already
  answered: the unit is a definition, and only the angles around a point need flatness to make a
  turn.
- **Chess in Betza notation.** A piece is a name and a list of moves (the owner's choice of shape),
  each a `PieceMove`: its steps, a reach in place of `IsSliding`, and the conditions under which it
  may be made. A rider's reach is no number rather than `int.MaxValue`, which a solution's own
  sentinels share. The pawn is three moves facing its side, and `BetzaNotation` reads the notation
  the tests hold every preset to. LC 999, 1222, 2056 and 3001 read the steps of a piece's one move.
- **Language.** Accented letters are another alphabet's, not English's (the owner, 2026-11-05),
  and spelling, sound and script are different subjects, so each got a place. English's written
  vowels and consonants moved to `Language/English/Orthography`, beside its digraphs (ch, sh, th,
  ph, ng, ck) and trigraph (tch); a multigraph is the languages' general type in `Language/`.
  `Language/Phonetics` holds the IPA's vowel and consonant charts as named values, the inventory a
  language configures, and reading a transcription back into it. `Language/English/Phonology` is
  Received Pronunciation's 44 phonemes as that configuration, each vowel named by its lexical set,
  with y's two roles: a consonant letter that spells j, KIT and PRICE. `Language/Scripts/Latin`
  takes a letter apart into its basic letter and diacritics through Unicode's canonical
  decomposition, which only the accented alphabets (Spanish, French and German as presets) reach.
  The alphabet types stay in `Language/English`, English's configuration of the script. Only the
  vowels' and consonants' namespace moved for their three problems and LC 567's benchmark, so no
  arm's code changed.
- **Calendars, and the units' names.** The Gregorian calendar's rule is three constants: a leap
  year every 4 years, except every 100, except every 400. The Julian calendar is the same rule with
  every century year kept (4, 100, 100). Each calendar is a struct witness whose static abstract
  members fold in a caller (`Domain/Science/Time/Calendars`). The common year's 365 days are the
  sum of the twelve months' constant lengths. The 146,097 days of a Gregorian cycle are derived
  from the rule, and the tests count them year by year. A month and a year are a calendar's units
  rather than `TimeUnit` lengths, which answers the TODO asking for them; a custom unit of a fixed
  length is a struct implementing `ITimeUnit`. A unit's English name moved from `ITimeUnit.Name` to
  `EnglishTimeUnitWords`, named values carrying their unit's length as `EnglishNumberWords` carries
  numbers, which answers the TODO asking `TimeUnit` to follow that pattern. Only the units' own
  tests read the names. The tier-1 code showed that the JIT kept the Julian calendar's century
  test, a remainder by 100 compared with itself, until the calendar's equal cycles were tested
  first; now its leap test is one test of the year's low two bits. No solution states a calendar
  fact, since the five calendar problems (LC 1154, 1185, 1360, 1507 and 2409) are not covered, so
  no arm changed.
- **Latin squares and Sudoku.** The Sudoku TODOs asked for generic solving, validating and generating, and for 6x6, 16x16 and jigsaw grids. Validation is the rule, which `Sudoku<TGrid>` already held and now also states whole as `IsSolved`. Solving and generating are algorithms: exact cover, Knuth's Algorithm X with dancing links, is recorded as a later `Algorithms/` item, not built. For the grids, Sudoku became a Latin square (`Mathematics/Combinatorics/LatinSquares`, a new subject) plus a partition of its cells into n regions of n cells. `IBoxPartition` gives a box its rows and columns as static abstract constants that `BoxPartition`'s divisions fold, and answers the region members from them, so a preset states only its box. `IRegionMap` is the jigsaw's table, a witness of its own, so classic Sudoku pays nothing for it. The 6x6 (2x3 boxes) and 16x16 (4x4) grids are presets beside the classic one, and `BoxOf` became `RegionOf`, which LC 36's Set arm reads. LC 37's engine arm reads `CanPlace` and `IsComplete` as before, and the tier-1 code under it is the same instruction for instruction as at 1330a351, in two passes a side: the candidate filter 257 bytes, `CanPlace` 242, the row-and-column scan 216, the box scan 152 and `IsComplete` 91. LC 36's digit-recording helper compiles to the same 6,708 bytes.
- **Exact cover (worklist D8, 2026-11-07).** B4 recorded exact cover as a later `Algorithms/`
  item; it is now built. The problem is mathematics, `Mathematics/Combinatorics/ExactCovers`
  (`IExactCoverProblem`, and `ExactCover.IsCover`, the definition), and the search is
  `Algorithms/Search/ExactCover`: Knuth's Algorithm X over dancing links in the flat layout of his DLX1,
  every link an int index into arrays, the column with the fewest rows chosen at each level, and
  secondary columns kept off the list that choice reads, so a row meeting one covers it and takes
  out every other row that does. A visitor struct passed by reference says what each cover is for,
  so finding one (`TryFindCover`), counting them (`CountCovers`) and a caller's own (`TrySearch`)
  are one recursion. Sudoku on any grid reduces to it (`SudokuCover<TGrid>`, the region family
  read off the grid's partition): the tests solve a classic, a 6x6, a 16x16 and the 5x5 jigsaw
  puzzle, each held to `Sudoku.IsSolved` and to its givens, find no cover for an impossible board,
  and count the 4x4 grid's 288 solutions, half its 576 Latin squares, which only the region
  constraints tell apart. The n-queens puzzle reduces to it too (`NQueensCover`, in `Games/Chess`),
  its diagonals secondary; its covers number 1, 0, 0, 2, 10, 4, 40 and 92 for n = 1 to 8. LC 37
  (Sudoku Solver) gained a third strategy, `TrySolveByExactCover`, and LC 51 and LC 52 (N-Queens,
  N-Queens II) one each, `SolveByExactCover` and `TotalNQueensByExactCover`; their other
  strategies did not change. In rough in-process timing (Release, on the slower cores, not
  BenchmarkDotNet), LC 37's example took about 40 us by exact cover, against about 400 us by the
  specialized recursion and 1,070 us by the backtracking engine, since Algorithm X branches on the
  most constrained cell or unit where the other two fill the next empty cell. On LC 51 and LC 52 it
  fell between the textbook recursion and the engine. Polyomino tilings (worklist L3) reduce to it
  as well.
- **Metrics.** The `GridDirections` TODOs asked for distance metrics beyond Manhattan and
  Chebyshev, and for Euclidean or custom weighted ones. `Mathematics/Metrics`, a new subject,
  holds the Lp norms on R^n: `LpNorm` for any p of at least 1, by powers, and L1, L2 and L∞
  as presets of `ILpNorm` with code of their own, no power for L1 or L∞ and the square
  root of a sum of squares for L2, whose squared forms serve comparisons. The tables' own
  distances are `Lattices`' `GridDistances`: L1 over `Orthogonal` steps, L∞ over
  `Octilinear` ones, and a closed form of its own for the L-shaped jumps, each held to a
  breadth-first search on bounded boards. Euclidean distance is L2 on R^n, not a step metric,
  since a count of steps is a whole number and a diagonal neighbour is the square root of 2
  away; a weighted distance is a path's cost, which `Algorithms/Graphs/ShortestPaths` already
  computes, so nothing was built for it. `GridDirections`' comment says both. The heuristics
  were to read the L1 and L∞ presets with their hot paths compiled to the same code, and
  they do not: in tier-1 code every way of handing a preset the displacement did more work than
  their own `Math.Abs`. The arguments are spilled to temporaries, so the two `sub reg, [mem]`
  folds are lost, and the generic `T.Abs` also moved the negative branch out of line. A*
  calls the heuristic out of line, through shared generic code, and `ManhattanHeuristic.Estimate`
  grew from 54 bytes to 68 with the generic form and 60 with an `int` planar distance; LC 1266's
  loop grew from 344 bytes to 358 with the generic form, and LC 4020's kept one more
  instruction even with the `int` distance. So `ManhattanHeuristic` and `ChebyshevHeuristic`
  keep their own arithmetic, and their tests hold it to the presets on every pair of a grid.
  No solution's code changed. The third TODO, other lattices, topologies and dimensions, is B9's.
- **Positional games.** The tic-tac-toe TODOs asked for generic win checks and move validation,
  larger boards and connect-n, other player counts and turn orders, custom winning conditions, and
  other board shapes and holes. A positional game answers all five: a board less its holes
  (`BoardMask`), its winning sets as a hypergraph (`WinningSets`) and a turn order
  (`Domain/Games/Turns`), with the win check, move validation and a replay to the outcome on
  `PositionalGame` (`Domain/Games/PositionalGames`). `MnkGame<TShape>` generates the m,n,k games'
  lines once from the lattice's new `GridDirections.LineDirections`, with the board's columns, rows
  and the run that wins static abstract members of the shape: tic-tac-toe is 3,3,3, Gomoku 15,15,5
  and Connect Four 7,6,4 under `Gravity`, a placement witness free placement pays nothing for. A
  custom winning condition is a `WinningSets` passed directly, and a hole drops every set through
  it. The turn orders are two players alternating, round robin over a constant P, and simultaneous
  moves. `TicTacToeRules` stays the 3,3,3 configuration with the constants LC 1275 reads: its turn
  rule now reads `TwoPlayersAlternating`, through round robin over two players, and the
  running-counts arm's tier-1 code is identical instruction for instruction (454 bytes, its line
  tally 229). LC 1275 gained a third arm that replays the moves through `TicTacToeRules.Game`, an
  instructive arm beside its two. Pentago, Quarto and strong play (alpha-beta, pattern evaluation)
  are the family's next steps.
- **Numbers: the mathematics.** The number-word TODOs asked about infinity and NaN, complex,
  hypercomplex and transfinite numbers, categories of numbers, and the numeral apart from its name,
  and the primes' TODO for more utilities. Each concept went to a subject of its own, kept apart from
  its English name (B6b's `NumberNames`) and its notation. `Mathematics/NumberSystems` is the
  hierarchy and the Cayley-Dickson doublings as named values, each the laws it keeps, and the tests
  hold the doublings to exact integer arithmetic: the quaternions' i·j = k = -j·i, the octonions'
  failed associativity, the sedenions' zero divisor. `Mathematics/SetTheory` has the cardinals, finite
  or a beth number, and the ordinals below ω², where 1 + ω = ω ≠ ω + 1 while cardinal addition
  commutes. `Mathematics/ExtendedReals` has the affine and projective extensions of the line, each
  operation answering false where the limits disagree, and the seven indeterminate forms as named
  values. `Computing/FloatingPoint` is IEEE 754's binary64, read from `double`'s own constants:
  `double.Epsilon` is the smallest subnormal, so the machine epsilon is stated beside it. The
  notations are `Mathematics/Numerals`': the Roman numerals, each symbol and subtractive pair a named
  value, every number to 3,999 making a round trip, and the digit groupings (thousands, Indian,
  myriads) as struct witnesses. The procedures over primes exist (`Algorithms/NumberTheory`), so
  `Primes` gained the facts they agree on: the smallest odd prime and the 6k ± 1 form, with unique
  factorization the contract the tests hold the sieve and trial division to. A public constant equal
  to a number solutions use is read as their source (SharedValueCopyTests), so the new widths, group
  sizes and repeat limit are properties over private constants. It found one real copy: LC 866's
  trial division began at its own 3, and now begins at `Primes.SmallestOdd`, the same constant to the
  compiler. No other solution's code changed.
- **Numbers: the English names.** The number-word TODOs asked for the long scale, ordinals,
  fractions, compound, negative, decimal and percentage words, mixed numbers, infinity, complex,
  hypercomplex and transfinite readings, googol and googolplex, and one function composing them all.
  `EnglishNumberWords` moved to `Language/English/NumberNames`, where English's rules for combining
  the words now are: a scale is a struct witness whose group sizes are the numeral groupings'
  constants (short, long, Indian), and one composer, generic over it, writes a number's words into a
  sink, so the three scales are three configurations of it. Ordinals and fractions follow suffix rules
  with their exceptions as named values; negatives, decimals, percentages and mixed numbers are built
  on the composer; googol and googolplex are named powers of ten, not scale steps; and the readings
  name the concepts B6a placed, from "aleph-null" to "three plus four i". The tests read the Indian
  rows' numbers written in the Indian grouping, 1_00_00_000 being one crore. "Twentieth percent" and
  "twenty-first percent" are not English constructions, so those two TODOs are answered by a comment,
  not code. LC 273 gained `NumberToWordsByShortScaleComposer`, an instructive arm beside its two: the
  composer reads the groups highest first, so nothing is reversed, and a sink spells each word in
  LC 273's notation from the vocabulary's own tables. It runs on the catalog's cases, its tests' cases
  and a new benchmark arm. The two existing arms' source did not change; the vocabulary's only change
  is the namespace of `EnglishNumberWords`.

All four subjects the owner opted into on 2026-11-02 are done: the time units, English's number
words, the per cent, and the element algebra above.

The games program (2026-11-05). The owner asked for games beyond LeetCode's, logical and
mathematical ones generalized as far as they go, and approved a plan that interleaves them with
the compile-time composition of the data structures (worklist L3 and L5). Games no problem covers
get strong play of their own beyond the generic solvers, and a game's positions are functional
values unless that measures slower than making and unmaking moves. The foundations came first:

- **A game contract and two solvers.** `Domain/Mathematics/GameTheory` states what a game is to a
  solver, and `Algorithms/Search/GameSearch` holds negamax, a position worth its best gain less the
  opponent's value after it, and Sprague-Grundy, a position's number the minimum excludant of its
  options'. Each is a recurrence `Memoizer` runs. LC 1406 (Stone Game III) gained a negamax
  strategy over its row, and LC 292 (Nim Game) and LC 1025 (Divisor Game) a Sprague-Grundy one, the
  last over a table of proper divisors sieved once. Each is an instructive arm beside the problem's
  fastest, not a replacement for it. The plan's turn orders wait for the positional games, the first
  that use them; both solvers assume two players alternating, which the contract states.

  Seven more adopters followed, each beside its problem's own strategies. Negamax took LC 877
  (Stone Game) and LC 486 (Predict the Winner), whose rows lose a pile from either end; LC 1140
  (Stone Game II), where Alice's stones are half the row plus the difference she can force;
  LC 1690 (Stone Game VII); and LC 1872 (Stone Game VIII) as it is played, a turn ending at any
  later boundary, which costs O(n^2) where the problem's recurrence folds that choice into O(n).
  Sprague-Grundy took LC 1510 (Stone Game IV) and LC 464 (Can I Win), the second over its
  used-numbers mask, an impartial game under normal play once the pool can reach the total. A
  move's number is the order the recursion tries it in, and so sets how deep the recursion goes:
  LC 1510 tries the largest square first and holds at most 8 piles on the stack from 10^5 stones,
  against 100,001 smallest first, and LC 1872 tries the furthest boundary first and holds two.
  Five problems did not fit, and keep their own strategies. LC 1563 (Stone Game V) is one
  player's choices, since the other discards the larger half by rule. LC 1686 (Stone Game VI)
  and LC 810 (Chalkboard XOR Game) have a position for every subset of up to 10^5 and 1,000
  items. LC 2029 (Stone Game IX) and LC 1927 (Sum Game) fit the contract's form, but their
  positions number in the billions at their constraints, where a closed form answers.

  The turn orders came with the positional games (the TODO plan's bullet above):
  `Domain/Games/Turns` holds two players alternating, the order both solvers assume, beside round
  robin and simultaneous moves. A test-only game over `MnkGame`'s lines values tic-tac-toe as a draw
  and the 4,3,3 game as a first-player win through negamax, the first games here whose positions are
  boards.

  Retrograde analysis followed, for games that can return to a position, which the memoized
  recursions cannot value: a cycle overflows the stack. `RetrogradeAnalysis` works back from the
  positions an `IGameGraph`'s rules decide. A position with a move to a loss is a win, one whose
  every move leads to a win is a loss, found by counting each position's undecided moves down,
  and whatever is never decided is a draw. It decides positions breadth-first, so the order also
  gives the length of best play, the winner hurrying and the loser holding out
  (`SolvedGame.MovesToEnd`). LC 1728 (Cat and Mouse II) gained it as a strategy beside its two
  recursions. A draw is the cat's, and the statement's 1,000 turns need no turn count in the
  position: the mouse wins within them exactly when its win lasts no longer. Over the catalog's
  well-formed cases best play ends within 11 moves from the start and 16 from any position.
  LC 913 (Cat and Mouse) is not covered in the repository, so it gained nothing.

  One catalog case taught the representation lesson from the other side. Cat and Mouse II's case 31
  answered true through both recursions and false through retrograde analysis and the recorded output,
  which read as a disagreement about a cyclic game until the input itself was checked: the grid
  `["######","#M...#","#.#F#.","#.....","######"]` has no `C` at all, though the statement says
  "There is only one of each character 'C', 'M', and 'F' in grid". Checking that constraint against
  the catalog found six cases breaking it - 5 and 29 have no food, 31 and 45 no cat, 14 only a cat,
  and 51 only the food - so six dataset inputs posed a game the statement does not define. Each arm
  had mapped a missing mark differently. `Locate` returns the origin cell (0, 0), where the
  recursions leave Cat for the whole game in case 31 while Mouse walks to the food in two jumps and
  wins. The retrograde game numbers the floor cells in row order and leaves a wall at zero, and
  (1, 1), the first floor cell, is Mouse's own, so that game starts with Cat on Mouse and is lost.
  Neither answer is a verdict on the problem's game, and the recorded false matches the retrograde
  collision rather than the rules. A game graph is only as sound as the promise that vetted the input
  it was built from: Cat and Mouse II's promise now states the one-of-each constraint beside
  rectangularity, and the harness drops the eight cases that break either (L12 P0.1-W3).

  Alpha-beta came next, for games too large to value every position of, with Connect Four's
  strong play as its first configuration (the owner's answer of 2026-11-05: each game gets
  search or evaluation of its own where the generic solvers are weak, benchmarked against the
  solver it improves on). `AlphaBeta` and `Negamax.ValueToDepth` run one recursion,
  `DepthLimitedSearch`: negamax to a fixed depth with an `IStaticEvaluation` at the limit, its
  cutoff, move order and transposition table struct witnesses, so plain negamax is the same code
  with the cutoff compiled out. A value the table remembers answers only a search to its own
  depth, so every configuration finds plain negamax's value at that depth; the tests check it on
  the take-away and end-pick games, tic-tac-toe, the 4,3,3 game and Connect Four, and check it
  to the end against `Negamax`'s exact value on a 4 by 4 board with three in a row and from the
  middle of 5 by 4 games. `AlphaBeta.BestMoveByDeepening` searches to each depth in turn over
  the table, each pass trying first the moves the last found best. Connect Four is
  `BitboardGame<Gravity<ConnectFourBoard>>` searched with `OpenLinesEvaluation`, where a set one
  player alone holds counts by the cells it lacks (one short, a threat; two short, an open two),
  and `CentreFirstColumns`. From four fixed positions to depth 8, every search agreeing on the
  value, plain negamax reached 2.8 to 5.6 million positions; alpha-beta 30,000 to 139,000 trying
  the columns left to right, 29,000 to 100,000 centre first and 68,000 to 620,000 edges first;
  15,000 to 34,000 with the table; and 1,100 to 13,000 deepening over it. Over the four in
  Release that took 4.3 s plain, 66 ms left to right, 51 ms centre first, 25 ms with the table
  and 12 ms deepening; to depth 10, 745, 464, 102 and 35 ms. Deepening without the table
  searched more than one pass (159,000 positions against 100,000), so it comes only with the
  table. With the table and the cutoff off, the recursion's tier-1 code holds no lookup and
  times as a copy written without the axes. Gomoku's evaluation, the same rule over its lines of
  five, came with a wider position (below).

  The functional position's measurement, owed since the game contract (the owner's ruling of
  2026-11-05: functional unless measured slower than make/unmake), was taken on Connect Four,
  the first game whose position is a board. The same alpha-beta over the same masks, evaluation
  and order searched the same 2.9 million positions to depth 10 from the four positions in 400
  to 484 ms as the library's functional form, 380 to 440 ms with one board made and unmade, and
  389 to 480 ms as the same hand-written code passing positions as values: level within the
  spread of runs on identical code, because the evaluation at the leaves is most of the time.
  With an evaluation of nothing, which leaves only the moves, make/unmake took 206 to 226 ms,
  the hand-written functional code 220 to 251 ms and the library 250 to 271 ms: carrying a
  24-byte position costs about a tenth of move generation, and the contract's numbered moves
  about a tenth more. Positions stay functional, since the search as played measures level; an
  incremental evaluation, which would shrink the leaves' share, is where make/unmake could pay.

  Gomoku's strong play came next (ledger L3), the first game on more than 64 cells. Its 225 cells
  do not fit `BitboardPosition`'s ulong masks. Making the position generic over a mask witness,
  ulong's for 64 cells and a 256-bit struct beyond, was measured first, in its most favourable
  form: every mask operation on Connect Four's path routed through a ulong witness's static
  methods, the fields left ulong, which is what a struct type argument compiles to. It changed
  Connect Four's tier-1 code: under the `inlining` verb 9 of 18 listings differed, every root tried
  more inlines (`BestOf` 151 to 183, the deepening `BestMove` 264 to 312), and the deepening
  search's `ValueOf` gained a call per node, `BitboardPosition.Claimed` failing as "unprofitable
  inline". So the wide board is a strategy behind the layer both forms now meet, `IBitboardGame`
  (§17.5's rule as the owner applied it to `TwoFieldBitTrie`): `InARowGame<TShape, TOverline>` on
  `Bitboard256Position`, whose rule is k in a row judged by shifts rather than any family of
  winning sets. `BitboardGameContractTests` is the layer's one suite over both forms, and
  `BitboardGameBenchmarks` (`StrategySwaps`) times them under the same alpha-beta on the 7,6,4 game
  under free placement. There the template is the faster: in process the shifted form took 1.3 to
  2.5 times as long (to depth 4, 5.7 against 3.5 ms and 44 against 33 ms), four words and a
  whole-board win test against one word and the few sets through the claimed cell, so
  `BitboardGame` stays the form for boards that fit a ulong. Connect Four's tier-1 code is
  unchanged by the batch: with dynamic PGO off the same 18 listings, instruction for instruction,
  and with it on the same inlining decisions, the listings differing only in block layout from
  different call counts, untouched methods among them.

  Standard gomoku's exactly five is `ExactlyK`, an `IOverlineRule` constant, with `KOrMore` the
  preset; no family of winning sets can state it, which is why `PositionalGame` plays freestyle.

  The strong play is `ContinuousFours`, victory by continuous fours (Allis, 1994, the threat
  search that solved Gomoku): every move of the attacker makes a four, so every reply is forced
  and the search branches only on the attacker's fours. When the defender's block makes a four of
  its own, the attacker's next four must take its winning cell, and two such cells end the line.
  The search deepens a four at a time, so the win it returns is a shortest: depth first, it once
  returned a 37-ply win where a 3-ply one was there. A position found lost is remembered with the
  fours it was searched with. The tests replay every win against `MnkGame`'s lines read one at a
  time, each reply checked to be forced and the defender unable to win first. So that alpha-beta
  can play Gomoku at all, `ShiftedOpenLinesEvaluation` is `OpenLinesEvaluation`'s rule counted by
  shifting, equal to it on every Connect Four position tested, and `ThreatsFirstCells` tries wins,
  blocks, fours and threes first, then the cells next to a stone. In process on the E-cores,
  alpha-beta to the depth of each position's shortest win against the search: three plies deep,
  44,079 positions in 29 ms against 6 in 0.006 ms; five plies deep, 223,449 in 243 ms against 8 in
  0.011 ms; and a win thirteen plies deep, found among random positions, which alpha-beta to depth
  5 does not see (221,082 positions, 199 ms), the search finds in 204 positions, 0.115 ms.
  Victory by continuous threats, threes as well as fours, is left, and so is a forward-pruning
  axis that would let alpha-beta skip the cells far from every stone: `IMoveOrdering` writes every
  move, so they come last rather than not at all.
- **Polyominoes (the games plan's F5, 2026-11-07).** `Domain/Mathematics/Polyominoes` (new) holds
  a polyform in its general form, a connected set of cells on any planar lattice, with the joining
  steps and the order of cells as a witness (`IPolyformCells`). Polyominoes are its square-lattice
  configuration (`SquareCells`), and polyhexes and polyplets prove the two axes, test-only. The cells
  are steps from the origin, so turning and mirroring a piece are `LatticeSymmetry.Turn` and the
  step type's `Reflect`; no rotation table was written and `LatticeSymmetry` did not change. The
  hexagonal step `LatticeSymmetryTests` held privately became a shared test fixture for both. The
  fixed, one-sided and free equivalences are struct witnesses giving the turns and sides allowed,
  constants per lattice, and a piece's orientation count is computed two ways, by listing its
  distinct images and by the orbit-stabilizer theorem from its own symmetries, which the tests hold
  equal for every tetromino and pentomino. The presets are named values, each held to its drawing,
  and their orientations make 5, 7 and 19 tetrominoes and 12, 18 and 63 pentominoes, the counts in
  the three equivalences. `Algorithms/Search/Enumeration`'s `PolyformGrowth` lists every polyform of n
  cells, and the tests hold its counts to OEIS: fixed, one-sided and free polyominoes for n = 1 to 7
  (A001168, A000988, A000105: 760, 196 and 108 at n = 7), polyhexes for n = 1 to 6 (A001207,
  A006535, A000228: 814, 147 and 82), and fixed and free polyplets for n = 1 to 5 (A006770, A030222:
  638 and 94). The classes it finds at four and five cells are the presets. A separate Python program
  found every count again, the fixed ones by Redelmeier's method rather than growth. A tiling is an
  exact cover (`PolyformTiling`): a region of any cells, pieces placed in the orientations an
  equivalence allows, and each piece used exactly once, at most once or any number of times as a
  primary, a secondary or no column. The tests count dominoes on 2 by n rectangles (Fibonacci), 3 by
  4 (11) and 4 by 4 (36), none on an odd count or a board missing two opposite corners (4, 6 and 8
  on a side), L tetrominoes on 2 by 4 (two free tilings, one one-sided), the three supplies told
  apart on two small regions, none for the five free tetrominoes on 4 by 5 (the T's colouring), and
  the twelve pentominoes on 3 by 20: 8 covers, 2 tilings up to symmetry times the rectangle's group
  of order 4, each cover read back as a tiling. The larger rectangles agree with the literature but
  are too slow for a unit test: 4 by 15 gives 1,472 covers (368 tilings x 4), 5 by 12 4,040
  (1,010 x 4) and 6 by 10 9,356 (2,339 x 4), in 4.3, 11.9 and 19.7 s here (Debug, on the E-cores),
  and the Python program found the same covers and the same rows (1,696, 1,936 and 2,056). No
  benchmark was added: the exact cover search is D8's, already benchmarked, and the reduction is
  built once per problem. No covered LeetCode problem tiles with polyominoes or reads tetromino
  shapes, so no solution changed. This feeds Tetris (the games plan's family 5) and the polyomino
  tilings of ledger L3.
- **Octal games (ledger L3's Nim, 2026-12-07).** Nim in its most general exact form is the octal
  games, the take-and-break family whose code says, for each number of counters a move takes,
  whether it may empty the heap, leave one or split the rest in two (`Domain/Games/OctalGames`, new),
  with Nim, Kayles and Dawson's Kayles as presets. Since every octal game is a sum of independent
  heaps, `Algorithms/Search/GameSearch/OctalGames` fills a heap's Grundy number from the smaller
  heaps' through the Sprague-Grundy sum (`OctalGrundyTable`), the specialized form of
  `SpragueGrundy`'s search over whole positions; `OctalPlay` reads a winning move off the table
  under normal play, an option worth the heap's number XOR the position's nim-sum, which exists
  because a heap's number is the mex of its options'; and `NimPlay` is Bouton's closed form for
  Nim, under normal play and under misere play, where only the endgame differs. Misere play of octal
  games in general has no such closed form and is not attempted. The tests hold the tables to the
  definition: a test-only game over whole positions, its moves written from the digits with no use
  of `OctalGame`, is valued by `SpragueGrundy` and by `Negamax` (normal and misere), and every
  position of up to three heaps of five (four, for Nim's closed forms), and single heaps to ten, agrees for the presets and four
  codes chosen so each digit shape appears (0.333, LC 292's rule; 0.137, Dawson's chess; 0.4, split
  only; 0.6, never empty). Kayles and Dawson's Kayles are held to OEIS A002186 and A002187 and to
  their periods, 12 from 71 counters on and 34 from 53 on, each last exception pinned; a separate
  Python program found the same sequences and periods, and that Dawson's chess, 0.137, is Dawson's
  Kayles one counter shorter, which a test holds too. Eleven mutations of the rules, the table, the
  sum and the misere endgame were each killed by a test. No LeetCode problem adopts them (LC 292's
  rule is the 0.333 fixture), so no benchmark and no solution changed.
- **Lights Out (ledger L3, 2026-12-07).** Lights Out in its most general exact form is any number of
  light states and any press patterns (`Domain/Games/LightsOut`, new): a grid's cell and its
  neighborhood steps, wrapping or not, or patterns written out, as Merlin's magic square's are.
  Solving a board is the linear system M x = -b over the states, and `Algorithms/LinearAlgebra`
  (new) solves linear systems modulo a prime by Gauss-Jordan elimination: rank, one solution and a
  null-space basis. The rules hold for any number of states; the solver for primes, since a
  composite modulus has residues without inverses and needs Hermite or Smith normal form, which
  nothing asks for yet. The elimination is held to enumeration of every vector on 900 seeded random
  systems modulo 2, 3 and 7, and to hand-worked systems with negative entries and products near
  10^18 under 10^9 + 7. The square classic boards' null spaces for n = 1 to 20 are OEIS A075462 (2
  at 5x5: a quarter of the boards solvable, each four ways), the 5x5 board with three states has a
  null space of three, and Merlin's square none, each found again by a separate Python program.
  Every solution found darkens its board when played; a board is solvable exactly when it is
  orthogonal to the null space of the transpose, on classic, three-state, wrapping, king's and
  Merlin boards; and each of the 512 3x3 boards is solved by exactly the presses that made it.
  Twelve mutations of the elimination, the residues, the neighborhood and its wrap, Merlin's
  cross, the target and the matrix's multiplicities were each killed. No covered problem plays
  Lights Out, so no solution or benchmark changed. Open: the fewest presses among a board's
  solutions, which enumerates the null space's combinations, and composite numbers of states.
- **Code breaking (ledger L3's Mastermind, 2026-12-07).** Mastermind in its most general exact form
  is a code space (positions, symbols, repeats or not) and a rule answering a guess
  (`Domain/Games/CodeBreaking`, new), with Mastermind, Super Mastermind and Bulls and Cows as
  presets and black-and-white or black-only answers. `Algorithms/Search/GameSearch/CodeBreaking`
  (new) holds Knuth's minimax guess, the first consistent guess, and a breaker that narrows the
  candidates by an answer and counts every secret's guesses at once by walking the strategy's
  decision tree, since a strategy chooses from the candidates alone and each node's choice is made
  once rather than once per secret. The tests hold Knuth's published numbers: the opening 1122, at
  most five guesses and 5,801 in all over the 1,296 classic codes, distributed 1, 6, 62, 533 and
  694; and the first consistent guess's nine and 7,471 on classic, nine and 28,024 on Bulls and
  Cows, each found again by a separate Python program. LC 299's examples score as its bulls and
  cows, the answer takes fourteen values over classic Mastermind (never three exact and one
  misplaced), and the tree's counts match playing each secret alone. A strategy's guess must be a
  candidate or split them, or the game makes no progress; a broken answer can break that, so the
  eleven mutations killed ran under a test-host hang timeout. No problem adopts the games, so no
  solution or benchmark changed.
- **Hex (ledger L3's connection game, 2026-12-07).** `Domain/Games/Hex` (new) plays Hex on a
  rhombus of the hexagonal grid, a `GridRegion` under B9's hexagonal neighborhood, a player's
  connection judged by union-find with a node for each of their sides, as the games plan said.
  The Hex theorem holds on every full 3x3 and 4x4 board, exactly one winner each; negamax finds the
  first-player win Nash's strategy-stealing argument promises on sides 1 to 3, and the 3x3 center
  opening wins. Six mutations of the board's sides, its unions, the game's mover and its move
  numbering were each killed. Larger boards need Hex's own strong play (virtual connections,
  H-search), which is open; no problem plays Hex, so no solution or benchmark changed.
- **Minesweeper (ledger L3, 2026-12-07).** `Domain/Games/Minesweeper` (new) holds the rules on any
  board of the square lattice, bounded or toroidal, under any neighborhood: counts, the cascade
  that opens an empty area, a cleared board, and Windows' three levels. What the numbers prove is
  `Algorithms/Search/GameSearch/Minesweeper`'s (new): every placement on the frontier is tried by
  backtracking, pruned while no number can be exceeded or left short, and a cell is certain when
  every placement agrees. That is exact and, at worst, exponential, since deciding whether numbers
  can hold at all is NP-complete (Kaye, 2000); the mines left are not counted, so a cell no number
  touches stays undetermined. The tests hold the 1-2-1 pattern, a lone 1, inconsistent numbers, and
  300 random boards against trying every placement on the hidden cells; ten mutations of the board
  and the inference were each killed. LC 529 is not covered, so no solution or benchmark changed.
- **Pentago (ledger L3's k in a row, 2026-12-07).** `Domain/Games/PositionalGames/InARow/Pentago`
  (new) is Pentago in its general form, a square m,n,k board of square blocks that turn, beneath the
  m,n,k games as tic-tac-toe is: the classic shape, the blocks' quarter turns as cell maps, the lines
  as masks, and the game for a generic solver, a winning marble ending the game before its turn and
  a turn that completes both players' lines drawing. The tests hold the 32 classic lines, every
  block's turn, four turns and a turn and its reverse changing nothing, the three outcomes, and a
  one-ply search finding a waiting fifth marble; nine mutations were each killed. Strong play on the
  classic board, a first-player win (Irving, 2014), needs a search of its own and is open.
- **Reversi (ledger L3's capture family, 2026-12-07).** `Domain/Games/Reversi` (new) plays Reversi
  on any even board up to eight, Othello's the preset: the discs a move turns over along the eight
  directions, the legal moves and the opening on bit masks, and the game for a generic solver, a
  pass the one move of a player with none, scored by the final disc difference. Random 6x6
  positions agree with a reference that walks each direction itself, and negamax solves 4x4 as a
  second-player win by 11 discs to 3, the literature's result, found again by a separate Python
  program; eight mutations of the runs, the opening, the pass and the score were each killed. Go and
  checkers, the capture family's other two, are left.
- **Quarto (ledger L3's k in a row, 2026-12-07).** `Domain/Games/PositionalGames/InARow/Quarto` (new)
  closes the k-in-a-row family: an m,n,k board whose pieces carry binary attributes, the opponent
  choosing each piece placed and a full line winning when its pieces agree on one. Negamax finds the
  2x2 games with two and three attributes lost by the player who chooses the opening piece, as a
  separate Python program found (it finds 3x3 with three attributes lost too, too slow for a unit
  test). Seven mutations were each killed, and an equivalent mutation showed a redundant condition,
  which was removed. Classic Quarto's draw (Goossens, 1998) needs a search of its own.
- **The Rubik cube n x n x n (ledger L3, 2026-12-07).** `Domain/Games/TwistyPuzzles` (new) is the
  cube of any size as a permutation puzzle, its stickers numbered once and every layer's quarter
  turn derived from one integer rotation of the cubies' coordinates, the permutation groups' first
  game, as the plan said. `Algorithms/PermutationGroups` (new) holds a group known from its
  generators as Sims's stabilizer chain, built by Knuth's formulation of Schreier-Sims, so its order
  and membership follow. The tests hold the symmetric groups' n!, an alternating group, cyclic and
  dihedral groups, and 150 random generator sets against brute-force closure; and on the cube, the
  single cubie's 24 rotations, the 2x2x2's 88,179,840 arrangements and the 3x3x3's
  43,252,003,274,489,856,000, R U of order 105 and R U R' U' of order 6, and each face turn's
  direction, the far faces' included. Eight mutations of the chain and the cube were each killed.
  Open: God's number and solving (Kociemba's two-phase, Thistlethwaite), and other twisty puzzles.
- **Tetris (ledger L3, 2026-12-07).** `Domain/Games/Tetris` (new) is the well for any polyomino set,
  the tetrominoes of the classic game among them, as the polyominoes item said it would feed: where
  a piece fits and lands, dropping it to lock, and full rows vanishing. The tests drop pieces flat,
  upright and onto one another, clear a row and four rows at once, place a T by its box, and end a
  game whose piece cannot enter; seven mutations were each killed. Open: rotation systems with wall
  kicks, and play (placement search, the T-spin's rules).
- **Go (ledger L3's capture family, 2026-12-07).** `Domain/Games/Go` (new) holds Go's rules on any
  board: captures by liberties, and the two legality choices rule sets differ on, suicide and the ko
  rule, as a witness with Tromp-Taylor's and the simple-ko rules as presets; passes; and area
  scoring, the exact one, territory scoring needing an agreement on dead stones no rule decides. The
  tests play captures, a stone into no liberties that captures, suicide under both rule sets (a lone
  stone's suicide refused by superko for repeating the board), the classic ko and its recapture
  after a threat, an earlier position refused only by superko, and two passes; nine mutations were
  each killed. Strong play is open, as is checkers, the capture family's last.
- **Draughts (ledger L3's capture family, 2026-12-07).** `Domain/Games/Draughts` (new) holds checkers,
  the capture family's last game, as the four choices the draughts rule sets differ on, a witness:
  the board's side and the rows of men, men capturing backward, flying kings, and the longest
  capture compulsory, with English and international draughts as presets. Captures are compulsory
  and continue while they can; the pieces taken block until the move ends and are never jumped
  twice; a man crowns when its move ends on the far row. Perft from the opening matches the
  published counts, English to depth six (36768) and international to depth five (27117), as a
  separate Python program did. Positions are 64-bit masks, so a rule set past 64 dark squares, such
  as Canadian draughts' 12x12, is refused rather than played wrong; sixteen mutations were each
  killed. Open: rule sets whose choices are not these four (Russian draughts crowning mid-capture,
  Italian draughts' capture priorities), wider boards, and strong play, which needs the draw rules
  tournaments add.
- **Minesweeper's layouts (ledger L3, 2026-12-07).** `Algorithms/Search/GameSearch/Minesweeper`
  counts, with the board's mine total, every layout of the whole board that agrees with the revealed
  numbers, and how many hide a mine on each cell (`MineLayouts`): the frontier's placements are
  counted by how many mines each holds, and a placement of k mines completes in C(untouched,
  total - k) ways. When mines are placed uniformly at random every such layout is equally likely, so a
  cell's chance is its count over the total, exactly; the total also decides cells no number touches.
  The counts reach C(480, 99) on an untouched expert board, so `Algorithms/NumberTheory` gains
  `BinomialRow`, one row of Pascal's triangle in big integers. 300 random boards at three totals each
  agree with trying every layout; fourteen mutations were each killed. Open: searching the
  frontier's independent parts apart, and the first click's safety, which makes layouts unequal.
- **Lights Out's fewest presses (ledger L3, 2026-12-07).** `Algorithms/LinearAlgebra`'s
  `ModularLinearSystem` gains `TrySolveLeastSum`: of a solvable system's solutions modulo a prime,
  the one whose residues, read as 0 to p - 1, add up to the least, which for Lights Out is the fewest
  presses, each residue a button's press count. One solution and the null space's basis come from
  the elimination, and an odometer over the basis's coefficients visits all p^nullity solutions,
  each from the last by adding a vector per digit it changes. That is exact and exponential in the
  nullity; with two residues it is a coset's least weight, NP-hard (Berlekamp, McEliece and van
  Tilborg, 1978). Every light on takes 5 presses on 3x3, 4 on 4x4 and the known 15 on 5x5, as a
  separate Python program found, and 900 random systems agree with trying every vector; six
  mutations were each killed. Open: composite numbers of states.
- **Z^n (ledger B9, 2026-12-07).** `Domain/Mathematics/Lattices` gains the integer lattice of any
  dimension: `LatticeVector`, a point or step of Z^n; `LatticeBox`, a box of any sides, bounded or
  wrapped into the n-torus, its cells numbered with the last axis fastest, so in the plane it is
  `GridRegion`; and `LatticeNeighborhoods`, Moore's box and von Neumann's diamond of any range. The
  box holds (2r + 1)^n - 1 neighbors and the diamond D(n, r) - 1, the centred octahedral numbers in
  three dimensions (OEIS A001845); in the plane at range 1 they are the king's and the rook's steps,
  and every step of range 2 from every cell of a 4x6 box lands where `GridRegion`'s does, bounded and
  wrapped. Twelve mutations were each killed. Life on Z^n is next on them; the triangular grid stays
  open.
- **Larger than Life on Z^n (ledgers L7 and B9, 2026-12-07).** `Domain/Games/Life` gains Larger than
  Life (Evans, 1996), Life over Moore's box or von Neumann's diamond of any range, read and written in
  Golly's notation, Rr,Cc,Mm,Ss..s,Bb..b,Nn, with whether a cell counts itself, survival and birth
  intervals, and Generations-style dying states when there are more than two; Bosco's rule is a
  preset. The shapes exist in every dimension, so the board is a `LatticeBox` of Z^n: Bays's
  three-dimensional Lives 4555 and 5766 are R1 rules on a cube. Range 1 on the plane's box without the
  middle steps random boards exactly as `LifeBoard` steps Conway's Life, and live counts generation
  by generation match a separate Python program's for Bosco's rule, Bays's 4555 and 5766, and rules
  on a line, a three-dimensional diamond and a four-dimensional torus; a 2x2x2 block is still under
  5766. Fifteen mutations were each killed. Golly's other neighborhoods are refused, not
  approximated; Life on the triangular grid stays open with the grid.
- **Lights Out with any number of states (ledger L3, 2026-12-07).** `Algorithms/LinearAlgebra` gains
  `ResidueRingLinearSystem`, linear systems modulo any number: over a composite modulus a pivot need
  not have an inverse, so the matrix is diagonalized by the Smith normal form's unimodular moves, a
  pivot and an entry combined by Bézout's coefficients into their gcd and 0, the entries staying
  residues. Each diagonal equation d y = c holds exactly when gcd(d, m) divides c, by gcd(d, m)
  values, so a system's solutions are counted exactly and its least-sum solution, Lights Out's fewest
  presses, found by an odometer over them. `Algorithms/NumberTheory` gains `ExtendedEuclid`, and
  `ModularInverse` the inverse modulo any number. Random systems modulo 4, 6, 8, 9, 12 and 7 agree
  with trying every vector, and Lights Out boards with four and six states have the solutions and
  fewest presses a separate Python program found; fifteen mutations were each killed.
- **The triangular grid (ledger B9, 2026-12-07).** `Domain/Mathematics/Lattices` gains
  `TriangularGrid`: the triangular tiling is no lattice, its up and down triangles two orbits, but
  its cells grid as rows alternating up and down, the cell in row r and column c pointing up when
  r + c is even, bounded or wrapped into a torus of even sides, each cell's neighbors fixed offsets
  mirrored between the directions, three across its edges and twelve at its vertices. The tests give
  every triangle its corners in the plane and find each cell's edge neighbors to be exactly the
  triangles sharing two corners and its vertex neighbors those sharing one; seven mutations were each
  killed. Life on it is next.
- **Larger than Life on the triangular grid (ledger B9, 2026-12-07).** The triangular tiling has no
  steps, so a rule's box and diamond are distances there: on the square lattice the box of range r is
  every cell within r king's steps, across vertices, and the diamond every cell within r rook's
  steps, across edges, so on the triangular grid they are the triangles within r steps across
  vertices and across edges, and a rule means the same on both. `LargerThanLifeBoard` takes a
  `TriangularGrid`, each cell's neighbors its breadth-first ball, and every board now finds each
  cell's neighbors once, when it is made. On a full torus each cell counts 12, 36 and 72 triangles
  across vertices at ranges 1 to 3 and 3, 9 and 18 across edges, and live counts generation by
  generation match a separate Python program's, which derives neighbors from shared corners; six
  mutations were each killed. B9 is done.
- **The 2x2x2 cube solved (ledger L3, 2026-12-07).** `Algorithms/Search/GameSearch/TwistyPuzzles`
  (new) solves the 2x2x2 optimally in the half-turn metric: the right, up and front faces never move
  the left-down-back corner, so with it held the other seven corners' arrangement and twists, a rank
  and a base-3 code, make 3,674,160 positions, and a breadth-first search over the nine moves' tables,
  built from `RubiksCube`'s own sticker permutations, gives every position's distance. A position is
  solved by stepping one move nearer at a time; one with its fixed corner elsewhere is first turned
  as a whole cube, and the solution's faces turned back. The distances are the known distribution, so
  God's number for the cube is 11, and 200 scrambles of all six faces are solved in their distance,
  every face one color on the stickers; ten mutations were each killed. `FaceMove` (new, in
  `Domain/Games/TwistyPuzzles`) is a half-turn move. Larger cubes stay open.
- **Take-and-break games past the octal codes (ledger L3, 2026-12-07).** `Domain/Games/TakeAndBreak`
  (new) writes a take-and-break game's rules as the octal code widened: hexadecimal digits, each
  take's bits the numbers of heaps it may leave up to three, a digit for taking nothing, and a flag
  for heaps that must differ, so the hexadecimal games and Grundy's game (4.0, unequal heaps, a
  preset), which no octal code states, are written at last; it lists every option of a heap.
  `Algorithms/Search/GameSearch/TakeAndBreak` (new) fills their Grundy numbers as the octal table
  does. Grundy's game's numbers are OEIS A002188, Kayles and Dawson's Kayles written as codes have the
  octal table's numbers to 150, and two hexadecimal codes match a separate Python program; nine
  mutations were each killed. Digits past F, four heaps left or more, stay open.
- **Misère octal games (ledger L3, 2026-12-07).** Under misère play the last player to move loses,
  and a position's heaps are no longer independent, so no Grundy table answers and only Nim has a
  closed form. `OctalMisereSearch` (new, `Algorithms/Search/GameSearch/OctalGames`) searches whole
  positions, each a sorted multiset of heaps remembered once: won when it has no move or some move
  reaches a loss. It agrees with Bouton's misère Nim on every position of up to four heaps of 6, and
  Kayles' and Dawson's Kayles' losses match a separate Python program's search; four mutations were
  each killed. Exact and exponential; the octal games' items are done.
- **Minesweeper's frontier in parts (ledger L3, 2026-12-07).** `MinesweeperInference` splits the
  frontier into the parts no number joins, searches each alone, and convolves their counts by mines
  held, a cell's counts its part's convolved with the others', so a board of many separate clusters
  costs the sum of their searches, not the product, and stays exact. Forty independent pairs along a
  line count 2^40 layouts at once; every earlier test passes unchanged; six mutations were each
  killed. The first click's safety, which makes layouts unequal, stays open.
- **Cardinality model counting, Minesweeper its first consumer (the review of cc92615f, finding 10,
  2026-12-07).** The survey found Minesweeper's inference to be general computation written inside
  its game. `Domain/Mathematics/Constraints/BooleanCardinalityConstraint` (new) bounds how many of
  listed boolean variables are true, exactly, at most, at least or between, with bounds nothing meets
  allowed and unsatisfiable; `Algorithms/Search/ModelCounting` (new) counts the assignments meeting a
  set of them by how many variables they make true, in all and per variable, the parts split by
  `DisjointSet` rather than `ConnectedComponents` (a constraint is a hyperedge, so uniting its members
  needs no adjacency), each part backtracked with bounds pruning, the counts convolved, and the free
  variables completed by binomials when a total is asked. `MinesweeperInference` now only states the
  board as constraints (a hidden cell a variable, a number exactly that many of its hidden
  neighbors) and reads certainty and layouts off the counts; every Minesweeper test passes unchanged.
  The counter agrees with trying every assignment on 400 random systems, at every total; seven
  mutations (either bound's pruning, the union, the others' convolution, the memberless constraint's
  check, both free completions) were each killed.
- **Go's flood fills through the grid walks (the review of cc92615f, finding 10, 2026-12-07).**
  `GoBoard` kept a flood fill of its own (a `HashSet` and a list) four times: a stone's group, its
  liberties, the dead groups and area scoring's empty regions. Each is now the graph library's: the
  points holding one color are a `Grid` (`Grid.Where` over a color filter, made once per color, the
  board being immutable), a group is `Reduce.Graph` from its stone over its color's grid, dead groups
  and empty regions are `ConnectedComponents.ReduceEach` with value states (a group's liberty flag,
  a region's size and borders), and what a walk asks about other colors is a cell's open neighbors
  on their grids. The board no longer reads `GridRegion`. Every Go test passes unchanged; on 300
  random boards each query agrees with a plain flood fill; seven mutations (the color filter, the
  liberty fold, a region's borders, territory's both-colors rule, the per-color cache, the
  liberties' grid, the point-to-cell map) were each killed.
- **The quad tree's occurrence identity (the review of cc92615f, program B's first item, option (c),
  2026-12-07).** Item 1 built the identity witness (option (a)) and left the occurrence representation
  waiting for a consumer that shares subtrees; its recommendation named both, so it is built.
  `QuadTreePath` (depth, row, column: the square a run of quadrant choices names) and
  `QuadTreeOccurrence` (a node at a path, equal by path alone) make the review's first reading of a
  quad tree, the tree of occurrences, beside the other two: structural identity on `QuadTreeNode` (the
  compressed DAG) and reference identity (one object, one vertex). `QuadTreeOccurrenceSuccessors` is a
  tree witness whatever the nodes share, refusing malformed nodes by asking `QuadTreeSuccessors`. A leaf
  object hung in all four quadrants is now five vertices to a graph-tier walk, as the tree tier enters
  it; on 200 random grids built into quad trees and hash-consed so equal subtrees share one object, the
  graph-tier walk over occurrences enters what the tree tier enters and each leaf's path names the
  square it paints. Five mutations (equality, the row step, a child's path, full-or-none, the depth
  limit) were each killed; the first survived until a same-depth sibling case was added.
- **The arenas' and `IndexedHeap`'s identities (program B's first item, its remaining cases,
  2026-12-07).** Item 1 named four cases; the quad tree and the vertex maps were done, and these two
  were left for item 3, which entered through the memoizer instead. Neither needs a new contract: an
  arena issues its keys itself (`TryInsert` returns the handle), so a write contract keyed by a
  caller's handle has no meaning for it, and `IndexedHeap` keys by caller-assigned dense ints, the
  dense storage's identity. What composes across the families is the handle as a key of general
  property storage, and `ArenaHandleIdentityTests` (3) pins it: a hashed map or set keyed by handles
  under their own equality never hands a removed value's state to the value reusing its slot, while
  the same map under a slot-only identity witness does - the generation is load-bearing in the storage,
  not only in the arena.
- **Resumable access and the bounded depth-first reduce (C1 and C2, the owner's decisions of
  2026-12-07).** Resumable access is a capability apart from its cursor's lifetime: `HashMapPosition` is
  the hash map's live-walk state as a plain value (three ints), resumed by `HashMap.TryAdvance`, whose
  step the ref-struct enumerator now shares; `IResumableChildren` offers it on a children view, and the
  hashed trie's view does. What a traversal frame keeps of a node's children is `IFrameCursor`, four
  strategies built for comparison - indexed (the recursive walk's), resumed (C1's option (b), only the
  position), carried (option (a), view and position) and materialized (option (c), a copy per node).
  Their first engine is C2's first consumer: `BoundedReduce`, the depth-first reduce over a caller's
  `BoundedStack` of `WalkFrame`s with a stated capacity. It enters and exits exactly as the recursive
  walk does, which the tests hold every strategy to over random hashed tries and random graphs; past
  the capacity it stops with `FramesExhausted`, the reduce so far as its state and the open path on the
  stack, a node never entered without a frame; finished or stopped by its algebra it leaves the stack
  empty. Over a fixed buffer the resumed and carried cursors allocate nothing per node, and the
  materialized one does. Seven mutations (exit depth, entering without a frame, the early stop's
  clear, the position's version check, the capacity test, the materialized copy, the graph root's
  marking) were each killed. The recursive reduce is unchanged; the speed comparison is item M's.
- **Tarjan and bridges under bounded execution (C2's second and third consumers, 2026-12-07).**
  `StronglyConnectedComponents.TarjanBounded` runs Tarjan over a caller's `BoundedStack` of frames and a
  separate `BoundedStack` for its component stack, each with its own capacity as the owner asked, the
  per-vertex state in `TarjanMaps`, and each vertex's component number written to a sink in drain order
  in place of the list of lists; a vertex opens only when both stacks have room, and the outcome names
  the one that ran out (`FramesExhausted`, `WorkStackExhausted`). They genuinely run out apart: a hub
  with back edges fills the component stack while the frames stay two deep. Every component written
  before a stop is a whole component of the graph, since a component drains only after everything
  reachable from its root has finished. `BridgesAndArticulationPoints.FindBounded` needs no stack of
  its own: `LowLinkFrame`s carry what the recursive calls kept in locals (parent, the parent-edge skip,
  a root's tree children), `LowLinkMaps` the per-vertex state, and the output goes to two caller sets,
  the bridges keyed by the edge - a non-graph key the general property contracts serve. Everything it
  writes before running out is a true bridge or articulation point. Against the recursive forms on 300
  random graphs each (multigraphs with parallel edges and self-loops for bridges) both agree exactly
  with room, and write only true results without; eleven mutations were each killed. The recursive
  forms are unchanged.
- **Names scoped to their issuer (B2, the owner's development order item 02, 2026-12-07).** The survey
  of identity and addressing (equality, resolution, invalidation, relocation, scope; the ledger's B2)
  found scope unchecked: an `ArenaHandle` from one arena resolved in another of the same type, silently,
  to whatever held that slot and generation, and a `HashMapPosition` from one map walked another's
  storage. Both now carry their issuer's scope id from `ScopeIssuer` (a process-wide counter from 1, so
  a default name belongs to no issuer), and resolution refuses a foreign one: an arena answers as for a
  stale handle, a map throws. An arena takes its id when made; a map takes one on its first
  `StartPosition`, so a map never walked by position - a trie node's - pays nothing. Dense indexes,
  `IndexedHeap`'s keys and occurrence paths keep scope as the caller's precondition, where it is already
  a type argument or the caller's own. Three mutations (each check, and the default position on a map
  that never started one) were each killed; the last survived until that case was tested. The
  allocation tests now take the least of three measured runs, after one failed once in the parallel
  suite with 4520 bytes charged to the thread, which the tiered JIT can do during a run.
- **A segmented buffer (B3, the owner's development order item 03, 2026-12-07).** The storage survey
  (dense and sparse, contiguous and segmented, ownership and borrowing; the ledger's B3) found no
  segmented representation: every growable buffer doubles and copies, relocating every element.
  `SegmentedIndexedBuffer` is `IIndexedBuffer`'s third witness: chunks of 2^k elements, an index split by
  shift and mask, growth adding a chunk and moving nothing, chunks kept for reuse. `DaryHeap` and
  `BoundedStack` run over it unchanged, which the tests show by sorting with a d-ary heap over it and
  over the doubling buffer. Growth leaves earlier chunks the same arrays; a refill allocates nothing.
  Four mutations (the offset mask, a chunk moved on growth, chunks reallocated on refill, the chunk
  size bound) were each killed; the third survived until the refill's allocation was measured.
- **Property storage through a heap, and the ordered sets' law (B4 and B6, 2026-12-07).**
  `IndexedHeap` kept each key's position and priority in arrays indexed by a dense int, so its three
  users each need a dense universe. `KeyedIndexedHeap` holds the same law with that per-key state in
  caller-chosen `IPropertyMap`s (hashed for any key type, dense over a universe, stamped for reuse) and
  its keys in an `IIndexedBuffer` - the general property contracts' first consumer that is a data
  structure rather than an algorithm. Under random pushes, updates, pops and lookups it answers exactly
  as `IndexedHeap` does over hashed and dense maps, down to which key pops among equal priorities, and
  a decrease-key Dijkstra over string vertices finds what repeated relaxation finds. `IndexedHeap` and
  its users are unchanged; five mutations were each killed. For B6, the five ordered sets share
  `Insert` and `Has` (four also `TryDelete`) and nothing is written against what they share, so no
  contract is added (the owner's caution against speculative universal ones): `OrderedSetLawTests`
  holds all five to a sorted-set model and the order-statistic treap's `Select` and `RankOf` to the
  model's order instead, its bite shown by a mutated `RankOf`.
- **The heap family's specialization frontier (program S, S2, 2026-12-08).** The first family developed
  under §21.10. Maintenance became a surface: `IHeapMaintenance` (sift up, sift down) is swapped with the
  order, shape and storage held, through `ComposedHeap`, whose four dimensions are all type arguments.
  Three sifts keep a stronger contract than heap order - from the same array they leave the same array -
  and the tests check it after every operation at arities two to five over three storages: `SwapSift`
  (`DaryHeap`'s), `HoleSift` (one write per level) and `BottomUpSift` (Floyd's: d - 1 comparisons a level
  on the way down, then a short climb). Every rung releases the same elements in the same order, ties
  included: `ComposedHeap` under each sift, `DaryHeap`, `BinaryHeap` and `Heap`. The shared
  `IPriorityQueue` suite now covers every implementation the inventory found outside it (both linked
  heaps, a quaternary shape, the segmented buffer, the composed and binary heaps); breaking either
  linked heap's merge now fails it. The decrease-key queue gained its substitution boundary,
  `IIndexedPriorityQueue`, which `IndexedHeap` (dense int keys) and `KeyedIndexedHeap` (keys of any type)
  satisfy under one contract suite, and its first consumer: `SemiringPathSearch` is written once against
  the contract and a keying (internal `DenseKeying`, `SelfKeying`), so `FromSourceByKey` searches graphs
  whose vertices have no dense numbering, agreeing with the dense search under min-plus and max-min.

  | Heap family rung (§21.10) | Implementation | Order | Shape | Storage | Maintenance |
  | --- | --- | --- | --- | --- | --- |
  | 2 statically composed | `ComposedHeap` | open | open | open | open |
  | 3 partially bound | `ComposedHeap<…, BinaryHeapIndex, …>` | open | bound | open | open |
  | 4 closed | `ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>, SwapSift>` | bound | bound | bound | bound |
  | 5 partially specialized | `DaryHeap` | open | open | open | eliminated (swap) |
  | 5 partially specialized | `BinaryHeap` | open | eliminated (binary) | open | eliminated (swap) |
  | 5, most specialized (order open) | `Heap` | open | eliminated | eliminated (`HeapArray`) | eliminated |
  | 5, linked (order open) | `PairingHeap`, `LeftistHeap`, `SkewHeap` | open | linked | nodes | merge |
  | 6 fully specialized | `IntMinBinaryHeap` (R4) | eliminated (`<` on int) | eliminated | eliminated (`int[]`) | eliminated |
  | 7 problem-minimal | 0-1 BFS's deque, Dial's `BucketQueue` | - | - | - | - |
  | 1, 8 | none | | | | |

  Configuration status, for `ComposedHeap`'s space (two shape witnesses, three storages, any order, three
  sifts - four since S9 added the general walk): every combination is compatible and implemented; verified
  are the sifts at arities two to five over growable, segmented and fixed storage (each sift over one storage per run), the binary
  configurations against every other rung, and the suite's configurations; none is measured (item M);
  `HeapArray` and `DynamicArrayStorage` are excluded by the struct constraint on storage, being classes.
  Records: `DaryHeap` from `ComposedHeap` binds the maintenance to the swap sift and eliminates its
  abstraction, keeping order, shape and storage open; `BinaryHeap` additionally eliminates the shape
  witness (proof: its unrolled test takes the d-ary loop's child at d = 2, checked array for array);
  `Heap` additionally eliminates the storage abstraction and keeps the order open - the most specialized
  heap along shape, storage and maintenance, not a rung 6, as the table first said (corrected after the
  owner's review of 2026-12-08); `HoleSift` and `BottomUpSift` replace the
  maintenance alone, removing writes and comparisons respectively, with the same resulting array as the
  proof obligation, checked; `IndexedHeap` from `KeyedIndexedHeap` eliminates key identity to a dense
  index and the maps to arrays. Eleven mutations were each killed: six in the sifts and heaps (two of
  them changing only how ties are broken), both linked heaps' merges against the now-wider suite, and
  three in the keyed search, one of which made the search loop forever and was caught as a hang. The
  keyed search's refusal test first gave no evidence - the search's own push of the source also threw -
  and now preloads a key the search would never push. Left: rung 1 and rung 8, the general walk over `DaryHeapSuccessors` as a fourth
  maintenance, Prim and decrease-key Dijkstra onto the contract, a meld contract, and measurement.
- **The range family's dedicated rung restored, and the ordered sets' contracts (S3 and S4, 2026-12-08).**
  The inventory found no dedicated rung in range aggregation: `LazySegmentTree` had been merged into
  `SegmentTree` (§13.10) and the hand-written Fenwick loops replaced by `ParentChain` (§13.13), so §21.10's
  own example - a dedicated sum segment tree beside the monoid tree configured for addition - had nothing
  to stand on. `SumSegmentTree` (iterative, bottom-up, 2n slots) and `SumFenwickTree` (low-bit loops, a
  linear build) restore it beside the general trees, which are unchanged; each replaces only its general
  tree's addition configuration, under a named intersection that fixes the boundary:
  `IPointAssignRangeQuery` (`SegmentTree`, `SumSegmentTree`) and `IPointAddRangeQuery` (`FenwickTree`,
  `SumFenwickTree`). One contract suite holds each rung to an array under random updates and queries, and
  every structure whose algebra a workload allows to a fixed sequence - `SparseTable` only under minimum,
  since it needs an idempotent operation, the compatibility rule the configuration statuses record.

  | Range rung (§21.10) | Segment family | Fenwick family |
  | --- | --- | --- |
  | 2 statically composed | `SegmentTree<E, U, Op, Action>` (element, monoid, range action open) | `FenwickTree<E, Group>` |
  | 3 partially bound | `SegmentTree<E, Op>` (action bound to none) | `RangeFenwickTree<E, Module>` (the product group) |
  | 4 closed | `SegmentTree<int, Addition<int>>` | `FenwickTree<int, Addition<int>>` |
  | 5 partially specialized | `BottomUpSegmentTree<E, Monoid>` (R5: action, recursion and arena eliminated; algebra open; 2n slots) | none |
  | 6 fully specialized | `SumSegmentTree<T>` (algebra, action, recursion and arena eliminated; 2n slots) | `SumFenwickTree<T>` (algebra and engine eliminated) |
  | 7 problem-minimal | the solutions' hand-written prefix arrays, square-root blocks | |
  | 1, 8 | none | none |

  Statuses: compatible combinations follow the algebra each structure demands (monoid for the segment
  tree, abelian group for range Fenwick queries, idempotent monoid for the sparse table); verified are the
  configurations the suite names; none is measured; excluded are, for example, the sparse table under
  addition and the Fenwick tree under minimum. Records are in each dedicated type's comment (replaced
  contract, bound and open dimensions, removed state and operations, resource change, proof obligation).
  For the ordered sets, B6's decision is reversed under §21.9 as revised: `IOrderedSet` (membership and
  the two extremes, so the contract is genuinely ordered), `IRemovableOrderedSet` and
  `IOrderStatisticSet` are the boundaries the five trees satisfy, each tree answering its extremes through
  `SearchTreeExtremes`, and the delegate-bound law test is now one contract suite in three layers. Six
  mutations were each killed (both dedicated trees' boundaries and builds, the rightmost walk, a tree's
  minimum). Left: a static order witness for the trees beside their runtime comparers; the range family's
  rungs 1, 5 and 8; measurement. **Rung 5 built (R5, 2026-12-08):** `BottomUpSegmentTree` takes
  `SumSegmentTree`'s decomposition and evaluation and leaves the algebra open, so the general-to-dedicated
  step splits into two that can be told apart - the machinery eliminated with the algebra held, then the
  algebra eliminated with the machinery held. The dedicated tree's query adds its two boundaries into one
  sum, which only commutativity allows; the rung keeps a left and a right part and combines them in
  sequence order, so it reads a non-commutative monoid correctly. Verified in the range suite under
  addition and minimum, and under permutations of four points (`SymmetricGroup`) against `SegmentTree` and
  a left-to-right composition. Five mutations were each killed; the sixth, collapsing the two parts into
  one accumulator as the dedicated tree does, survives every integer test and is killed only by the
  permutation test, which is therefore load-bearing. Record in the type's comment.
- **The fold family: records name what they replace, and the binary rung moves into the library (S5,
  2026-12-08).** §21.10 asks every specialization record for the layer it replaces; the Learning project's
  records carried §21.4's eight aspects. Three more are now required of every record by its test - the
  replaced contract, the dimensions bound and left open, and the resource change - and all six existing
  records (graph to DAG fold, DAG to tree fold, tree fold to range aggregation, range aggregation to prefix
  difference, and the two boundary searches) carry them. The binary-tree fold existed in the library only
  as `TreeFold` over a binary topology, which compacts absent slots away, and as a benchmark-tier form;
  `BinarySlotFold` makes it a rung (arity bound to two named slots, the children view, span and result
  stack eliminated, representation and algebra open), the fold-form experiment's slot arm now runs it, and
  the tree fold's seventh record states the specialization in all eleven aspects. It agrees with
  `TreeFold` on height and size and with a hand recursion on sums over random trees, and only it can tell a
  lone left child from a lone right one; three mutations were each killed, the swapped sides only by that
  position-sensitive test. Left for the folds: an iterative DAG fold (the DAG tier is recursive only),
  caller-supplied fold workspace, cursor access in the folds, and the records the inventory found missing
  (graph to tree reduce, recursive to bounded, indexed to cursor, reference to value identity).
- **State-space search: the depth-limited search's axes made a public surface (S6, 2026-12-08).** The
  inventory found `DepthLimitedSearch` already composing five dimensions as struct witnesses - the game,
  the static evaluation, the move ordering, the cutoff rule and the transposition table - behind three
  public configurations: `Negamax.ValueToDepth` (no cutoff, no table, moves in number order),
  `AlphaBeta.Value` and `BestMove` (alpha-beta, no table) and `AlphaBeta.BestMoveByDeepening` (alpha-beta,
  a dictionary table). The witnesses were internal, so no caller could choose cutoff and table apart, and a
  table could only be a dictionary under the position's own equality. `GameTreeSearch` is the family's
  rung-2 surface, `Value` and `BestMoveByDeepening` with every axis a type argument; the cutoff and table
  witnesses and what a table holds (`TableEntry`, `ScoreBound`) are public, while `TableEntry.CanAnswer`,
  `SearchWindow` and the engine stay internal - a table stores and returns entries, and only the search
  decides what an entry answers. `PropertyMapTranspositionTable` makes the table's storage a substitution:
  any `IPropertyMap` keyed by position, a hashed map under a chosen identity, a dense map over a numbered
  state space, or a map cleared between searches and reused.

  | Game-search rung (§21.10) | Configuration |
  | --- | --- |
  | 2 statically composed | `GameTreeSearch` (evaluation, ordering, cutoff and table open over any game) |
  | 3 partially bound | `AlphaBeta.Value`, `BestMove` (cutoff bound to alpha-beta, table to none); `AlphaBeta.BestMoveByDeepening` (table bound to a dictionary); `Negamax.ValueToDepth` (cutoff and table to none, ordering to move number) |
  | 4 closed | the Connect Four, Gomoku and bitboard benchmarks' calls, every witness named |
  | 1, 5, 6, 7, 8 | none |

  Exact negamax (`Negamax.Value`, memoized), retrograde analysis and the octal games' Grundy tables are
  not rungs of this family: they compute a different contract (the exact value, or a game's value by
  decomposition), so they are alternative computations under §21.10's distinction, not specializations.
  Statuses: every cutoff and table pair is compatible over every game, since each finds plain negamax's
  value at the same depth; verified are the six pairs `GameTreeSearchTests` holds to `Negamax.ValueToDepth`
  at every depth of random end-pick rows, deepening under three of them, and a map table cleared and
  reused across games; none is measured; plain negamax with a table, newly reachable, is possible as a
  Connect Four benchmark arm but not admitted until item M. Six mutations were each killed by
  `GameTreeSearchTests` alone: the map table inflating a remembered depth, `Value` one ply short,
  deepening a pass short, a shallower entry answering a deeper search, every bound remembered as exact,
  and the reuse test without its clearing. Left: symmetry reduction (a position's canonical form as the
  table's identity), a replacement policy for a bounded table, and the delegate-only `Backtrack` and
  `BranchAndBound`.
- **The decrease-key frontier opened in its three consumers (S7, 2026-12-08).** S1 found the
  decrease-key frontier hard-wired to `IndexedHeap` in Prim, decrease-key Dijkstra and the semiring search;
  S2 gave the contract (`IIndexedPriorityQueue`) and opened the semiring search's keyed form only. Each
  consumer now has a form taking any empty queue under the contract keyed by the universe's index -
  `MinimumSpanningTree.Prim`, `ShortestPath.DijkstraByDecreaseKey` and `SemiringPathSearch.FromSource`, one
  type argument more than their closed forms - and the closed forms delegate to it over a fresh
  `IndexedHeap`, unchanged for callers; the semiring search's `IndexedHeap` workspace form keeps its capacity
  check, which the contract cannot express. Each frontier is constrained to `class`, as the lazy cores'
  are - S1 counted that constraint as coupling, and it is kept deliberately: the search mutates the queue
  across calls (Prim hands it to a helper per vertex) and the workspace rule has the caller reuse it, so
  it must have reference semantics, which only `class` guarantees; a struct queue copied with its state
  would lose pushes silently. The keyed form S2 left unconstrained carries it now too. A struct handle
  would earn its own JIT instantiation where every class shares one - the compile-time specialization
  §21.10 asks about - so the constraint is lifted only if item M measures that sharing as a cost, and
  then by passing the frontier by reference inside each search. Statuses: `IndexedHeap` and `KeyedIndexedHeap` over hashed and over stamped
  dense maps are verified as each consumer's frontier - Dijkstra's distances against the lazy Dijkstra, an
  independent search, Prim's forest against Kruskal's count and weight with every edge real and acyclic, the
  semiring search against its closed form under min-plus and max-min - with a frontier and a stamped map
  reused across searches and a frontier holding a key refused by each; none is measured. Six mutations were
  each killed: the three emptiness checks dropped, Dijkstra raising instead of lowering and pushing a wrong
  distance, and Prim's lowering forgetting the new parent. The first draft held Dijkstra's frontier form
  only to its own closed form, which now shares its body, so the raise mutation survived until the lazy
  Dijkstra became the reference.
- **The gcd declares the laws it has (S8, 2026-12-08).** S1 found `GcdOperation` declared only a
  monoid, though the gcd is commutative and idempotent, so the sparse table (which needs an idempotent
  operation) and the prefix-only structures (a commutative one) could not take it. It now declares
  `ICommutativeMonoid` and `IIdempotentMonoid`, both holding over its domain, the non-negative integers,
  as its identity already did - a negative x combines to |x|. The law tests hold it to all three over
  non-negative samples, and on every range of random sequences the sparse table answers what the segment
  tree and a fold answer. Status: the sparse table over the gcd moves from excluded to verified; the
  range-gcd solutions keep their segment trees (LeetCode-tier changes are deferred). Two mutations were
  each killed: idempotence broken, and commutativity broken by halving the gcd when the left argument is
  the larger.
- **The general walk as a heap maintenance (S9, 2026-12-08): S2's plan finished.** S2 (b) named three
  maintenance strategies to swap through `ComposedHeap` - the swap sift, a hole sift and the general walk
  over `DaryHeapSuccessors` - and built the first two, with a bottom-up sift, but not the walk, which
  stayed in `HeapByTopology`, welded to binary arity and `HeapArray`; the one experiment S1 found (hand
  sift against the general walk, about 88x to 260x) therefore varied shape and storage along with the
  sift. `WalkSift` is that walk as an `IHeapMaintenance` over any complete tree and buffer: a
  one-successor path up (the parent, while it is outranked) and down (the first of the highest-priority
  children, while it outranks), each step a swap, the children read from the tree's own witness and the
  path returned as an index range, so no path array is allocated. It leaves the same array as the other
  three sifts after every operation at arities two to five, joins the priority-queue suite at a
  quaternary shape, and releases the same sequence as every rung, `HeapByTopology` now included. Four
  mutations were each killed: the last of equal children taken, children compared against the parent
  only, the upward walk stopping below the root, and a step writing only the child. Status: verified; the
  like-for-like comparison - the walk against the hand sifts with shape, storage and order held equal - is
  admitted as `HeapSiftConfigurations`' four composed arms (`ComposedSwapSift`, `ComposedHoleSift`,
  `ComposedBottomUpSift`, `ComposedWalkSift`), over `ComposedHeap<..., BinaryHeapIndex, GrowableIndexedBuffer<int>, ...>`.
- **The memoizing folds' evaluation dimension (S10, 2026-12-08).** S5 left an iterative DAG fold: the
  tree tier has two evaluation strategies, while the DAG and graph tiers ran only `FoldRecursion`, so a DAG
  or graph deeper than the call stack could not be folded, and `CheckedFold`'s comment held that an
  iterative form would need a topological sort, since reverse breadth-first discovery is wrong once an
  edge skips a level. `FoldIteration` needs none: it is the recursion with its stack made explicit - a
  frame holds the vertex, its ordered children, the next child and where its children's results begin on
  the shared `FoldStack` - so it replays the depth-first post-order and makes exactly the recursion's
  `TryRecall`, `TryOpen`, `Combine` and `Close` calls under any memo policy, a cycle under
  `CycleCheckedFold` ending the walk where the recursion would. `DagFold.FoldIteratively` (hashed and dense
  memo) and `CheckedFold.TryFoldIteratively` (hashed) expose it. Its record: replaces `FoldRecursion` under
  the memoizing tiers' contract (each reachable vertex combined once, after its children, children in
  `TOrder`); binds nothing new, keeping the topology tier, memo, order and algebra open; eliminates the
  call stack as the walk's storage; resource change: depth no longer bounded by the thread's stack, at the
  cost of a frame array per call. Statuses: verified against the recursion on random DAGs (result and
  Combine calls, hashed and dense) and random graphs with cycles (verdict and calls), on a ladder whose
  path count shows each rung combined once, and on a 200,000-vertex chain, open and closed into a cycle;
  not measured. Five mutations were each killed: children reversed, a cycle not ending the walk, a vertex
  never closed, a vertex combining every result since the root, a finished child folded again. The last
  two first ended in timeouts, the unmemoized ladder of sixty rungs refolding exponentially, until the
  ladder was cut to thirty, so a lost memo fails the call count at once. Left: the dense form of
  `TryFoldIteratively` and the reference-node entry points, which no caller has asked for, and
  caller-supplied fold workspace.
- **Meld under one contract (S11, 2026-12-08).** S1 found meld on all three linked heaps under no
  contract and two names - `PairingHeap.Meld` (link two roots, O(1)), `LeftistHeap.MergeWith` and
  `SkewHeap.MergeWith` (merge the right spines, O(log n) worst case and amortized) - so the operation that
  distinguishes the linked heaps from the array ones could not be compared or held to one meaning.
  `IMeldablePriorityQueue<Element, TOrder, TSelf>` refines `IPriorityQueue` with `Meld(TSelf)`: the partner
  is the implementing type, since melding needs its representation. The laws - this queue releases the
  union in order, the other is left empty and usable, a null partner and the queue itself are refused -
  are one contract suite over the three heaps under both orders. Holding them to it found a defect: a
  leftist or skew heap merged with itself merged its tree with itself and then cleared the partner's root,
  its own, emptying the heap silently, where the pairing heap refused; both now refuse, and the pairing
  heap refuses a null partner as the others did. `MergeWith` is renamed `Meld`, its callers only tests.
  Status: verified for the three heaps; the meld comparison (O(1) link against spine merges) is admitted
  as `MeldImplementationConfigurations`' eight arms and `MeldImplementationBenchmarks`, measured in runs 12, 18
  and 31. Five mutations were each killed: the self-merge restored
  in the leftist and in the skew heap, the pairing heap accepting a null partner or leaving its count,
  and the skew heap leaving the partner's tree.
- **Rungs 1 and 8 decided rather than left open (2026-12-08).** Every family's rung table so far ends
  "1, 8: none", and the follow-on lists carried both. Rung 1 is runtime composition, and §21.2 already
  fixes where it lives: "dispatch measured, never library code". Its whole content is the cost of the
  dispatch, so a rung-1 configuration is an arm of an experiment - an interface-typed call path beside
  the generic one - and it enters each family with item M, in the experiment graph rather than the
  implementation graph. Rung 8 is a hardware realization, and its only justification is performance the
  portable form leaves unused; unlike a dedicated rung such as `SumSegmentTree`, which removes stated
  machinery whose absence a test can see, a hardware rung has no observable difference to verify beyond
  agreeing with the portable form. So a family gains one when measurement shows the portable form leaves
  something unused, and `RankSelect`'s PDEP selection remains the one instance. Neither is a gap in the
  frontiers S2 to S11 developed; both wait for item M by rule.
- **The search trees' order as a dimension (S12, 2026-12-08).** S1 found the five search trees taking
  a run-time `IComparer` (and requiring `IComparable` besides) where the heaps, windows, Pareto frontier
  and identity witnesses take static witnesses, and the two kinds of order coexisting without a
  comparison; S4 left a static order witness. `BinarySearchTree`'s comment had declined a witness under
  §10.1's test - a reversed comparer is not a second kind of tree - which is right about semantics and
  silent on §21.10's question, whether binding the order removes the indirection: every comparison is an
  interface call through a stored object. No new interface is needed for the answer: the dimension is what
  `IComparer<T>` already names, so the tree takes `TComparer : struct, IComparer<TValue>` and a struct
  comparer gets its own instantiation. `AvlTree<TValue, TComparer>` is the engine; `NaturalOrderComparer`
  (the value's own `CompareTo`, nulls first as `Comparer<T>.Default` orders them) is the static order,
  `RuntimeComparer` carries any comparer object, and the one-argument `AvlTree<TValue>` is the engine over
  `RuntimeComparer`, unchanged for callers. Its record: replaces the comparer field under
  `IRemovableOrderedSet`; binds nothing by itself, opening the order where it was fixed to run-time
  dispatch; a static order eliminates the interface call and the stored object; resource change: one
  field fewer per tree with a static order, and code per order instantiated rather than shared. The AVL
  tree is the family's representative: the other four trees compare exactly as it does, so the question
  is answered for the family by one, and they keep their comparers. Statuses: the static and run-time
  configurations verified in the ordered-set contract suite, a descending struct order of the test's own
  verified against a sorted set under the reversed comparer, the comparers verified against
  `Comparer<T>.Default`, nulls included; measured in run 22, where the struct comparer read 1.01, 0.98
  and 0.99 against the runtime comparer, level within that pass's error, and run 26 kept that verdict. Five mutations were
  each killed: the natural order reversed, nulls ordered last, a null comparer accepted, the comparer
  object ignored by the one-argument tree, and that tree forwarding the wrong extreme. The fourth would
  have survived the first draft, which never gave the one-argument tree a comparer of its own.
- **The folds' reusable workspace (S13, 2026-12-08).** §21 gives an algorithm up to three surfaces -
  one that owns its workspace, one that accepts a reusable one, one bounded by caller storage - and the
  workspace table recorded every search and connectivity algorithm but no fold: each fold built its result
  stack per call, and the memoizing tier its memo, so a consumer folding many roots rebuilt both each time.
  `FoldWorkspace<TResult>` lends a fold the result stack; a fold pushes onto it and pops back to where it
  began, so it is left as found and keeps the capacity the deepest fold grew it to. `TreeFold.Fold` takes
  one; `DagFold.Fold` takes one with a caller's memo, any `IVertexMap`, presumed empty and filled with every
  reached vertex's result, so each sub-DAG's fold is readable after the call, and a stamped map clears it in
  O(1) between roots. Its record: replaces the per-call stack and memo under the same fold contract; opens
  the workspace dimension (internal or caller-lent) and, for the DAG tier, the memo's representation, which
  the allocating overloads fix to a hashed or a dense map; resource change: allocation-free once warm over
  non-allocating successors and algebra and a stamped memo, where the allocating overloads allocate a
  stack (and memo) each. The table gains the two rows. A fold that throws leaves entries behind that a later
  fold does not read - each works from the top it found - and `Clear` drops them. Statuses: verified that
  one workspace serves a tree fold of every random tree and one workspace and memo a DAG fold from every
  vertex, the memo holding each reached vertex's own fold, that warm folds allocate under the repository's
  1 KiB allowance where the allocating overload exceeds it, and that a throwing fold leaves the workspace
  serving; not measured. Left: the iterative evaluation's frames, typed by vertex and children, which the
  workspace does not hold, and `CheckedFold`, whose memo and path set would take it past the parameter
  limit without a combined state type no caller has asked for. Four mutations were each killed: each
  fold ignoring the workspace, the caller's memo left empty, and `Clear` dropping nothing; the last two
  survived the first draft, whose memo check read only entries that existed and which never looked at
  the stack after `Clear`.
- **Program S brought to the code standards (2026-12-08).** S2 to S13 landed without the code-standards
  sweep the implementation contract asks for. Run over the 78 C# files they changed, every check of every
  phase that applies to this repository found 174 findings on changed lines, 86 in library code. The
  library's are now none: most were fixed and the rest waived where this repository already waives the
  same shape. Fixed: the frontier, buffer and self-meld refusals, a private constant repeated in eleven
  files, now `QueueWorkspace`'s, with the searches' emptiness check one call; the sifts' unbounded loops,
  one primitive (`HeapChildren.HighestPriority`, the first of a position's highest-priority children) now
  serving the swap, hole and bottom-up sifts, each loop stating its end, and `BinaryHeap` its own binary
  form; `FoldIteration`'s mutable frame and unbounded loop, the frame now replaced on advance and the step
  split into `TryAdvance` and `Finish`; Prim's growth and the decrease-key offer extracted; the new types'
  single-letter names, member order, restated docs, conditional arms and literals. Waived, each with its
  reason in `suppressions.json`: the five- and six-axis signatures (as `AlphaBeta` and `FoldRecursion`
  are), the TryGet `default!` (as `Heap` is), `Contains` as the membership name, the class-and-constructor
  prefix the responsibility check counts as a hidden module, and two loops whose split would only move the
  finding into a parameter count. In the tests, which the gate does not judge, the cheap findings went with
  them: partial classes, three suites' configurations nested in a container as `PriorityQueueCapabilityTests`
  nests its own, a switch's arms extracted, clearer names. Three mutations of the new shared pieces were
  each killed, and every suite passes unchanged in count.
- **The folds' access dimension (S14, 2026-12-08).** The folds read a vertex's children by index, and
  for a view whose index read costs O(i) - a hashed trie's, whose rank fetch walks the map - the recursive
  tree fold reads a node's k children in O(k^2). C1 built the frame cursors that read such a view in one
  pass and the walks use them; no fold did. `FoldIteration`'s frame is now a frame cursor, a type argument:
  the memoizing tiers' ordered forms pass `OrderedFrameCursor` (the children in `TOrder`'s order, read by
  index, so they fold exactly as before), and `TreeFold.FoldByCursor` walks a tree over the same frames
  with any cursor - resumed, carried, indexed or materialized - through `UnmemoizedFold`, the tree tier's
  empty policy (a tree reaches each vertex once). Its record: replaces the recursion's indexed child access
  under the tree fold's contract (each vertex combined once, after its children, children in the order
  `Get` names them); binds the child order to the natural one, which every C1 cursor gives; opens the
  access dimension; resource change: one pass per vertex over a resumable view instead of k index reads,
  and a frame array instead of the call stack, so a tree deeper than the stack folds. Statuses: on random
  hashed tries every cursor folds what the indexed recursion folds under a position-sensitive algebra,
  combining each node once; a trie 200,000 deep folds to its height; the ordered cursor, driven through
  `FoldIteration.Visit` under a reversing order, folds as the recursion does under that order; not
  measured. Three mutations were each killed: the ordered cursor reading in reverse, the empty policy
  claiming to remember, and the walk dropping the advanced cursor (by timeout, the walk never ending). The
  tests sit in the companion classes the coverage standard names (`TreeFoldTests`, `FoldIterationTests`,
  `OrderedFrameCursorTests`, `UnmemoizedFoldTests`), each member leading a test's name. Left: a cursor
  form for the DAG tier, which waits for a DAG over hashed adjacency to fold.
- **The heap family's record in the Learning project (S15, 2026-12-08).** S1 found the Learning
  project's specialization records - the machine-checked, concept-level ones §21.4 defines and S5 extended
  to §21.10's eleven aspects - only for the folds, range aggregation and the boundary searches, none for
  heaps, ordered sets or search; §21.10 asks that records be extended across the library, not kept mainly
  for the folds. Two concepts join the frontier-exploration family's study order, between the general
  loop and the weighted search: `PriorityQueue` (the contract every heap answers, with three variations
  naming what a queue is used to keep - bounded selection, merged streams, keyed priorities) and
  `BinaryHeap` (arity bound to two). The record `PriorityQueue.ToBinaryHeap` names the composed and d-ary
  heaps on one side, `BinaryHeap` and `Heap` on the other, and the heap-sift experiment as evidence; the
  binary heap's page states it in all eleven aspects, among them the replaced contract (the general heap's
  binary configurations only) and the dimensions bound (shape, maintenance) and left open (storage,
  order). The family's prose now reads four concepts in that order. Code-level records for the other
  families' rungs stay where Program S put them, in each dedicated type's comment and this log; a concept
  enters the Learning project when it is a concept of its own, as the priority queue is. Left: the ordered
  sets' concept and its order-statistic record, and the folds' four records S1 named.
- **The ordered sets' record in the Learning project (S16, 2026-12-08).** `OrderedSet` joins the
  boundary-maintenance family's study order after the general monotone search: the sorted domain kept
  searchable through insertions and deletions, its contracts `IOrderedSet` and its refinements, its
  implementations the five search trees, with two variations (order statistics, rolling extremes). Its
  record runs to `LowerBoundSearch`, the concept a stored sorted array already specializes the monotone
  search to: once the set stops changing, its in-order walk lays it out as a sorted array searched by
  bisection, dropping the nodes, links, balance fields and rotations. The record's eleven aspects are on the
  lower-bound page beside the monotone search's; the replaced contract is `IOrderedSet`'s membership and
  lower-bound reading over a set that no longer changes, not the removable contract. An order-statistic
  record was weighed and not written: augmenting the tree with subtree sizes adds state and operations, so
  it is a refinement of the contract (`IOrderStatisticSet`), not a specialization that removes machinery.
  The evidence is the closest-nodes experiment, which flattens a search tree once and bisects it per query
  against a rescan per query; the per-query tree descent it lacks is the arm the measurement round adds.
- **The folds' four remaining records, written as implementation records (S17, 2026-12-08).** S1 named
  four records missing from the walks and folds: graph to tree reduce, recursive to bounded, indexed to
  cursor, and reference to value identity. Each varies how one computation is realized - the topology
  tier it trusts, how it evaluates, how it reads children, how it names a vertex - and none changes what is
  computed, so under §21.10's rule that semantic and implementation variation are kept apart they are not
  Learning concepts, whose records connect computations (S15 and S16 added two). They are recorded here,
  the home Program S gives implementation records, each with §21.10's fields:
  - *Graph reduce to tree reduce.* Replaces `Reduce.Graph` over a tree topology. Guarantee added: unique
    ancestry (`ITreeSuccessors`; the tree laws `TreeSuccessorsContractTests` holds every witness to).
    Removed: the visited set and its membership test per edge (`SetVisitGuard` becomes `UnguardedVisit`).
    Bound: the topology tier; open: the order, the algebra, the representation. Proof obligation: the
    witness keeps the tree laws. Fails when false: a shared vertex is reduced twice and a cycle never ends.
    Resource change: no O(V) set and no hashing per visit. Evidence: `VisitGuardBenchmarks`, the same
    reduce entered through both tiers.
  - *Recursive to bounded.* Replaces the depth-first reduce whose state is the call stack. Guarantee
    added: a stated frame capacity (`BoundedStack`). Removed: the call stack as storage; added: explicit
    `WalkFrame`s holding a frame cursor. Bound: the evaluation; open: the order, the cursor, the guard and
    the storage. Proof obligation: the same visit order as the recursion, and exhaustion reported as a
    `RunOutcome` rather than an overflow. Resource change: storage bounded by the capacity, allocation-free
    over a fixed buffer (the workspace table's `BoundedReduce`, `TarjanBounded` and `FindBounded` rows).
    Evidence: `BoundedReduceTests`; the folds' unbounded explicit form is S10's.
  - *Indexed to cursor.* Replaces reading a vertex's children by index under the walks (C1) and the folds
    (S14). Guarantee added: the children view is resumable (`IResumableChildren`). Removed: the per-child
    index read, O(i) over a hashed view. Bound: the access; open: the cursor's representation (resumed,
    carried, materialized). Proof obligation: a cursor gives the children in the order `Get` names them.
    Resource change: O(k) instead of O(k^2) per vertex over a hashed trie. Evidence: `SweepReduceTests` and
    `TreeFoldTests.FoldByCursor`.
  - *Reference to value identity.* Replaces the reference-node overloads (a class node, a static topology
    through `StaticTreeSuccessors`) with the successor chain's value vertices. Guarantee added: a vertex
    is a value whose equality is its identity. Removed: the node object per vertex and its references.
    Bound: the identity; open: the representation behind the successor value. Proof obligation: distinct
    vertices compare unequal under the default comparer, which dense universes and arena handles keep.
    Resource change: no node allocation per vertex over an implicit tree. Evidence:
    `ArrayTreeWalkBenchmarks`, one fold over class nodes and over a parent array's ids.
  With these, every record S1 found missing is written, at the level where it belongs.
- **A composite contract as the substitution boundary, and the frontier's branches (owner's review,
  2026-12-08; specified, not built).** The heap family's next experiment (IMPROVEMENT-WORKLIST.md, R4)
  compares a fully composed heap, three partially specialized ones and a dedicated one at a boundary
  narrower than `IPriorityQueue`: `ICompleteTreeHeap<Element, TOrder, TTree>` adds the read-only
  positional view of the heap's own tree and two laws, completeness and heap order over the shape's
  arithmetic, and its closed instance over `BinaryHeapIndex` is the binary-heap contract. The decision
  worth keeping is what is not added: a named `IBinaryHeap` would need adapters on the generic heaps,
  since C# cannot implement an interface only for some type arguments, so the closed constructed
  interface is the boundary and no arm is wrapped. The inventory of the frontier's other branches (R5)
  keeps only the rows that answer a question: storage eliminated with shape and maintenance open was a
  candidate (does the storage witness defeat bounds-check elimination), later excluded until item M because
  the sifts are written against the storage abstraction and the row would need a second copy of each;
  shape eliminated with the
  maintenance open, and the order eliminated inside the composition, are excluded with their reasons;
  the dedicated minimum binary heap, the family's first rung 6, isolates the order against `Heap`.
  **Built (R4, 2026-12-08, at the directive's loop):** `ICompleteTreeHeap` in
  `DataStructures/Capabilities/PriorityQueues/`; `ComposedHeap` and `DaryHeap` declare it over their shape,
  `BinaryHeap` and `Heap` over `BinaryHeapIndex`, each with a public `ElementAt` (the first two had an
  internal one for the sift tests); `IntMinBinaryHeap` is the dedicated heap; `HeapTreeSelection.Best` is the
  consumer, one body over all of them. Configuration status at the binary boundary: fourteen
  configurations verified by `CompleteTreeHeapContractTests` (the composed heap under four sifts over two
  storages each, `DaryHeap`, `BinaryHeap` over fixed and segmented storage, `Heap` under both orders, the
  dedicated heap); none measured; d-ary arms excluded from this experiment by the type, not by a test.
  Record, `Heap` to `IntMinBinaryHeap`: replaces `Heap<int, MinHeapOrder<int>>` under the binary-heap
  contract; binds the element type to int, which lets it eliminate the order witness and `HeapArray`'s list
  and accessors, keeping the swap sift and the tie rule, so the pair differs in the order and that list
  alone; nothing remains open; proof obligation, that `<` agrees with `MinHeapOrder<int>` and the sift
  keeps `Heap`'s tie rule, checked by leaving `Heap`'s array after every operation of random scripts;
  resource change, a doubled `int[]` in place of a `List<int>`, no witness calls; evidence waits for item M.
  Six mutations were each killed (the dedicated sift comparing the wrong way, its `ElementAt` off by one,
  its pop leaving the last slot counted, the consumer skipping a second child, the consumer offering
  children before taking their parent, a stale count in `BinaryHeap.ElementAt`); a mutation that only
  changes which equal child is taken survived the contract suite, showing it fixes no ties, and was
  killed by the dedicated heap's array-for-array test.
- **The associative family's shared boundary (R5's prerequisite, 2026-12-08).** S1 found `HashMap` under no
  contract while the property maps - Dictionary-backed, dense, stamped - shared `IPropertyMap`, so the
  library's own hash table could be neither substituted for them nor compared with them. `HashMap` gains
  `Clear` (in place, arrays kept, the version moved on so a live walk stops), the one member the contract
  asked that it lacked, and `HashMapVertexMap` puts it under `IVertexMap`, hence `IPropertyMap`: every memo,
  distance table and search that takes a property map now runs over a chained table written here, the
  platform's table or direct addressing, at one boundary. It is a witness, as `HashVertexMap` is over a
  Dictionary, not a declaration on `HashMap`: the contract requires keys that are not null and `HashMap`
  admits any key, so declaring it would constrain every generic caller of `HashMap`, the LeetCode tier
  among them. The witness's forwarding is part of that arm's cost (§21.10). Verified by the property-map
  suite's dictionary model and default-value law beside the other three maps; four mutations were each
  killed, one by hanging (a clear that kept the bucket heads sent a chain walk into a cycle, which the
  mutation run stopped by hand). Configuration status: compatible and verified for any key with equality;
  not measured. Open addressing and a static equality witness are the next candidates (R5).
  **Open addressing built (R5, 2026-12-08):** `ProbingVertexMap<TVertex, TValue, TIdentity>` over
  `ProbingTable`, linear probing in two flat arrays of power-of-two length, doubled before half full, the
  home slot a golden-ratio multiple of the identity's hash. The property contracts have no removal, so no
  tombstone is needed. Beside `HashVertexMap<TVertex, TValue, TIdentity>` - Dictionary's chaining under the
  same static identity - it changes collision resolution and layout alone; the static identity witness the
  candidate list named already existed (`IVertexIdentity`) and is shared by both, so no second arm was
  built for it. Verified by the property-map suite, plus growth through several doublings, keys whose
  hashes all collide, and reference identity keeping equal strings apart. Four mutations were each
  killed, two by hanging (a clear that kept the filled marks, growth deferred until the table was full -
  both leave a probe with no empty slot to stop at); a fifth, sending every key to slot 0, survives: the
  table's correctness does not depend on the hash, only its probe lengths do, which is measurement's
  question.
- **An ordered set that is not a tree (R5, 2026-12-08).** R1 rewrote the ordered-set page to define the
  concept by its contract, with balanced search trees one family of realizations; the library had only
  trees, so nothing showed the contract was independent of them. `SkipList` - a sorted linked list whose
  nodes stand in random express lanes, a lane higher with probability one half, searched in expected
  O(log n) - satisfies `IRemovableOrderedSet` and runs the ordered-set contract suite unchanged beside the
  five trees. It has no rotation, balance field or parent; its balance comes from heights that do not
  depend on the values, so the expected bound holds for any order of updates. The order is a comparer
  object, as the treap's is, and the heights come from the caller's `Random`, so a run is reproducible.
  Four mutations were each killed (deletion unlinking only the base lane, duplicates kept, lanes stepping
  onto equal members, the maximum walk stopping a lane early); a fifth, every tower of height one,
  survives: the lanes buy speed, not correctness, and the base list alone is a correct ordered set.
  Configuration status: verified under the removable contract with the default and a reversed comparer;
  not measured. The balanced-tree composition with balance and augmentation as policies stays a candidate.
- **Backtracking and branch and bound gain a rules surface (R5, 2026-12-08).** S1 found `Backtrack` and
  `BranchAndBound` open only to delegates, so every configuration was composed at run time - rung 1 by
  shape, in library code - and none could be compiled into the engine. `IBacktrackingRules` and
  `IBranchAndBoundRules` are the two searches' rules as contracts, instance structs carrying the problem's
  input as an alternating game's rules do, and each engine gains a form generic over them (rung 2).
  `BacktrackingSteps` and `BranchAndBoundSteps` implement the contracts by calling their delegates, so the
  delegate entry points forward to the generic engines and every existing caller - the LeetCode tier's
  among them - is unchanged: the delegate steps are now one configuration of the engine, not the engine.
  The backtracking stop hook is `ShouldStopAt` on the contract (the steps' `OnSolution`); the seed is
  `TryGetInitialSolution`. Verified by a queens rules struct counting the boards of four to seven exactly
  as the delegate steps do and stopping at the first solution when asked, and a stepped-cost rules struct
  finding the delegate steps' optimum with and without a seed; five mutations were each killed. Symmetry
  reduction in game search was scoped and not built: a transposition entry carries the best move, and an
  alternating game numbers its moves per position, so recalling a position through its mirror needs a
  game-specific witness that maps moves as well as positions - a specification item, not a composition of
  the existing identity witnesses.
- **A bounded transposition table and its replacement policy (R5, 2026-12-08).** The two tables the
  search had are unbounded (the dictionary, and any property map), so the resource dimension a game engine
  lives with - a table of fixed size - and the surface it opens, which entry stays when two positions want
  one slot, were absent. `BoundedTranspositionTable<TState, TScore, TIdentity, TReplacement>` is a
  power-of-two array of slots under a static identity, recalling only for the very position a slot holds;
  `ITableReplacement` is the policy, consulted only when two different positions collide (the same
  position's newer search always replaces its older one, as `ITranspositionTable` promises), with
  `AlwaysReplace` and `DeeperReplaces` the two classic policies. The table only saves work, so its proof is
  that the search's values do not depend on it: a four-slot table, evicting constantly, finds plain
  negamax's value at every depth under both policies and both cutoff rules, and iterative deepening
  reaches the same value. Four mutations were each killed - a recall that ignored which position the slot
  holds failed the search itself as well as the table's tests; a fifth, sending every position to slot 0,
  survives, since values never depend on where a position lands, only how much is remembered.
- **The right-to-left binary tree, a named composite (the directive's worked example, 2026-12-08; built
  at the owner's correction).** A first pass recorded the example as realized by composition with no
  named interface, reasoning that a named composite adds a boundary nothing consumes. The owner corrected
  it: the named interface is the strategy surface, the one type that a fully configurable graph, a DAG, a
  tree configurable in arity and order, and a dedicated tree with nothing to configure all satisfy, so that
  their costs can be compared under one meaning; the composite earns its name as that boundary, with no
  member of its own (§21.10). Built:
  - *Contracts.* `IBinaryTree<TVertex, TChildren, TSlots>`, a tree whose vertices expose their two slots
    (`ITreeSuccessors` and `IBinaryChildSlotsSource`); `IRightToLeftTree<TVertex, TChildren>`, a tree whose
    own enumeration is right to left - a structural promise, told apart from the injected `IChildOrder`;
    and `IRightToLeftBinaryTree<TVertex, TChildren, TSlots>`, their composite, whose law joins the two:
    the children view holds the right slot's child first, then the left.
  - *Arms, from general to dedicated - one per derivation path.* Graph-derived:
    `PositionalGraphAsRightToLeftBinaryTree` configures `PositionalGraph`, a compressed graph of
    position-labelled edges with topology, arity and order all open (`PositionalGraphSuccessors<TOrder,
    TOrdered>` is graph tier only); it checks at construction that every position is 0 or 1 and that the
    edges form a rooted tree, forwards to the general witness under `ReverseChildOrder`, and reads a slot by
    scanning the vertex's edges for its position. DAG-derived: `PositionalDagAsRightToLeftBinaryTree`
    configures `PositionalDag`, the same graph proved acyclic when it is made by the library's topological
    sort, whose witness `PositionalDagSuccessors` states the DAG tier over the same reads; the configuration
    checks positions, single parents and one root, and skips the reachability walk
    (`TreeShapeCheck.RootOfAcyclic`). Tree-derived: `BoundedTreeAsRightToLeftBinaryTree` configures
    `BoundedTree<BinaryArity>`, a tree whose arity is a static `IArity` witness and whose order is injected
    (`BoundedTreeSuccessors<TArity, TOrder, TOrdered>`): topology eliminated, arity and order bound.
    Binary-derived (added at the owner's request that the composite have many implementations):
    `SlotTreeAsRightToLeftBinaryTree<TVertex, TSlots, TSource>` configures any binary slots source - the
    representation stays open, binary is the representation's shape, the order is bound - and is run over
    two representations, the arena `BinaryTreeForm` (through `BinaryTreeFormSlotsSource`, now the library's,
    replacing the test and benchmark tiers' private copies) and linked `BinaryTreeNode`s. Dedicated:
    `RightToLeftBinaryTree`, two child arrays with every dimension eliminated - right then left by
    construction, nothing configurable. Six implementations in all. The configurations are the adapters
    §21.10 counts as the general arms' cost: C# cannot make a general witness closed over the reverse order
    implement the composite, so a struct declares it and forwards.
  - *The composite's parents have implementations of their own.* `IBinaryTree` in its natural order:
    `SlotTreeAsBinaryTree<TVertex, TSlots, TSource>` over any slots source, in `Trees/Binary/` because the
    depth-layout rule keeps a type from implementing a contract declared beneath its folder, so
    `SlotTreeSuccessors` in `Trees/` could not state it. `IRightToLeftTree` at any arity:
    `BoundedTreeAsRightToLeftTree<TArity>`, a right-to-left tree that need not be binary.
  - *Consumer.* `RightToLeftBinaryTreeViews`: the right side view (a level walk keeping each level's first
    vertex) and reverse in-order (an explicit stack down each right spine, read through the slots), one
    body each, constrained on the composite alone.
  - *Representation against algorithm.* `BinaryTreeDerivationMatrixTests` crosses the representations
    in their natural order with the algorithm tiers (`DerivationMatrixTiers`) on one tree with lone
    children on both sides: the positional graph reaches only the graph column, the DAG the graph and DAG
    columns, the bounded tree three, and the slot tree over the form and over linked nodes all four.
    `RightToLeftBinaryTreeDerivationMatrixTests` runs the six arms through all four columns. Every reachable
    cell agrees, in its row's child order, and an unreachable one does not compile.
  - *Verification.* `RightToLeftBinaryTreeContractTests`, one abstract suite over random relabelled trees,
    run by all six arms - generic in the vertex type, reading each vertex back as its label, so linked nodes
    run it as indices do: the children order, the slots, slot 2 refused, and both views equal to recursive
    models. Nineteen mutations were each killed, the last the linked arm's answer dropping its first label: the dedicated children reading left first; the positional
    slots matching the wrong position; the bounded slots swapping left and right; the bounded children
    skipping the last position; the right side keeping a level's last vertex; reverse in-order descending
    the left spine; the shape check skipping reachability; the positional graph allowing a repeated
    position; the dedicated and the bounded trees keeping the caller's arrays, which a later write would
    change under a checked shape; the acyclic root walking reachability after all; the DAG accepting a
    cycle; the DAG configuration skipping its shape check; the positional arity check accepting
    position 2; the DAG's vertex universe missing its last vertex; and, in the benchmarks, the minimal
    right side reading left first, the minimal reverse in-order skipping left subtrees, and the workload's
    edges swapping positions.
  - *Benchmarks.* `RightToLeftBinaryTreeRightSideBenchmarks` (children-view access) and
    `RightToLeftBinaryTreeReverseInOrderBenchmarks` (slot access) run the one consumer over the six arms
    against a problem-minimal baseline over two arrays (`RightSideOverArrays`, `ReverseInOrderOverArrays`,
    rung 7: the same walk, no contract, no views, input trusted); the linked arm's row includes reading its
    answer's nodes back as labels (`LinkedNodeLabels`). `RightToLeftBinaryTreeConstructionBenchmarks` times
    each arm's construction from its own input form, apart from the readings, because that is where the
    arms' checks differ. Balanced and skewed trees of 1,000 and 100,000 vertices; every walk is iterative.
  - *Measured, one pass of the first four arms (2026-12-08, the pinned job, the owner's request).* Ratios to
    the dedicated arm at 100,000 vertices. Children views (right side), balanced: positional graph 1.03,
    positional DAG 1.09, bounded tree 1.31; the problem-minimal walk 0.78. Skewed: every arm within 5%, the
    walk's own per-level list allocation dominating. Slots (reverse in-order), balanced: bounded tree 0.98,
    positional graph 1.42, DAG 1.47, problem-minimal 0.88; skewed: bounded 1.33, positional 1.89 and 1.97,
    problem-minimal 1.02. Construction at 1,000 vertices: bounded 0.81, graph 1.20, DAG 1.43. Read: the
    representation matters more than the generality level - the general graph's compressed run enumerates
    children as cheaply as the dedicated tree, while the more specialized bounded tree is the slowest there
    because its children view rescans positions on every read (and the reversing view recounts them); the
    general graph pays where it must find a slot by scanning edge positions; the dedicated arm's 13-29% over
    the hand-written walk is the children view and slots re-branching per read in the consumer; stating the
    DAG tier costs nothing at traversal, its value being what DAG engines may skip; and the DAG's
    topological sort costs more than the reachability walk it saves. Construction at 100,000 vertices is not
    read: every arm allocates 11 to 24 MB per build in the shared LINQ-based shape check and edge listing,
    two rows were bimodal, and the ordering inverts - that row measures the collector, not the arms.
  - *Measured, a second pass with all six arms (2026-12-08).* At 100,000 vertices, ratios to the dedicated arm.
    Children views, balanced: graph 1.06, DAG 1.08, bounded 1.28, slot tree over the form 1.22, over linked
    nodes 1.66; the problem-minimal walk 1.01, against 0.78 the first pass - that row's spread was 9.9%, so the
    abstraction's cost on a balanced right side reads between nothing and a fifth. Slots, balanced: bounded
    1.03, slot tree over the form 1.01, positional 1.41 and 1.43, linked nodes 2.02, problem-minimal 0.87. The
    slot tree over the arena form costs what the dedicated arm costs wherever it reads slots - a generic slot
    view over two arrays compiles to the dedicated arm's reads - and pays a fifth more for its compacting and
    reversing children views; linked nodes pay twice, the pointer chase and the label read-back. Construction:
    the slot tree over the form builds in 3 to 10% of the dedicated arm's time and over linked nodes in 20 to
    34%, because the form validates with array passes while the four other arms share the LINQ-based shape
    check - confirming that check, not their representations, is what their construction rows measure.
  - *Records, one per derivation path into the dedicated tree.* Graph-derived: binds topology, arity and
    order by checking them once at configuration (ranges, single parents, one root, reachability, positions
    0 and 1); keeps the edge sort into compressed runs, the reversing view and a slot scan per slot read.
    DAG-derived: adds acyclicity, proved by the DAG's topological sort when it is built; removes the
    reachability walk from the configuration's check; keeps every read the graph-derived arm makes, and
    states the DAG tier, so a DAG engine skips the recursion-stack check - the check moved upstream rather
    than disappearing, which the construction benchmark charges. Tree-derived: topology eliminated (the
    bounded tree checks the full shape when built), arity a compile-time `Degree`; removes the edge sort and
    the slot scan - a slot is an index; keeps the injected order's reversing view. Dedicated: removes the
    reversing view and every policy - the children view is two fields read right then left, a slot is a
    field; keeps the full shape check at construction. Binary-derived: topology and arity are the
    representation's, so nothing is checked at configuration beyond what the form validated or the caller
    vouches for (linked nodes); removes the position scan and the arity witness; keeps a generic slot view, the
    compacting children view over it and the reversing view over that. Problem-minimal: removes the contract,
    the views and the construction check; it trusts its input, the narrower contract §21.10's rung 7 allows.
    Proof obligation for every arm, the contract suite; configuration status, six arms verified, four
    measured once.

- **Disjoint sets under one contract (the owner's direction that every data structure have many
  implementations, 2026-12-08).** The family had no contract: `DisjointSetForest.cs` declined one because
  there was exactly one representation, and `DisjointSet.cs` hard-coded rank linking because a worse policy
  "degrades silently with no failing correctness test". Both reasons fall under the owner's direction: a
  dimension that changes only cost is what an experiment compares, and its cost can be a test. Built:
  - *Contract.* `IDisjointSets` (`Capabilities/Partitions/`): `Count`, `Find`, `Union`, `IsConnected`, with
    the laws that two elements share a representative exactly when they share a set, a representative
    belongs to its set and stays put until a union touches it, a union changes no other membership, and an
    element outside the universe is refused; which element represents a merged set is left open.
  - *Arms, from general to hard-coded.* Graph-general: `ReachabilityPartition`, no union-find structure at
    all - a union adds an edge to a growing graph of `AdjacencyNode`s and a find is the library's
    breadth-first graph reduce to the component's least id (`LeastIdReduceAlgebra`), so the representative
    is canonical. Composed: `UnionFindForest<TLinking, TCompression>`, linking (`LinkByRank`, `LinkBySize`,
    `LinkNaively`) and compression (`FullCompression`, `PathHalving`, `NoCompression`) injected as static
    policies. Dedicated, the other trade-off: `QuickFind`, one label per element, a find one read and a
    union a relabel of the whole universe. Hard-coded: `DisjointSet`, rank and full compression, which
    stays the standard every consumer uses.
  - *Consumer.* `PartitionReadings` (`Algorithms/Partitions/`): the component count after a script of
    unions, and the first redundant edge, the one that closes a cycle; one body each over the contract.
  - *Verification.* `DisjointSetsContractTests`, run by seven configurations - the reachability partition,
    the forest under rank and full compression, size and halving, rank alone, naive linking alone, quick-find
    and `DisjointSet` - over seeded random scripts checked against a label model after every union. The
    policies' costs are tests too: `UnionFindForest.DepthOf` reads a tree's height without compressing, so
    rank and size are held to floor(log2 n) under the union order that builds a path when linking is naive,
    naive linking is shown to build that path, and full compression to leave it one link from its root.
    Eight mutations were each killed (rank's tie raising nothing, size forgetting to sum, full compression
    and halving rewriting the wrong link, quick-find relabelling one element, the reachability graph adding
    one direction, and each reading's off-by-one) - the last of them only after its first run survived: no
    test put a self-loop first, the edge that closes a cycle at once, and one now does.
  - *Benchmarks, harness-verified, not yet run.* `DisjointSetsBenchmarks`: random pairs and the chain,
    1,000 and 4,000 elements, every arm through one generic loop (`DisjointSetsRun.Of`) against the same
    loop written over `DisjointSet` directly, so the contract's own dispatch is a row; quick-find and the
    reachability partition grow quadratically, which bounds the sizes.
  - *Records.* Graph-general to forest: adds the knowledge that only merges happen and only representatives
    are asked for; removes the adjacency lists and the walk of a component per find; keeps the answer.
    Forest under rank and compression to `DisjointSet`: removes the policy parameters, keeps every
    operation. Forest to quick-find: trades the parent climb for one read and pays a universe-wide relabel
    per union. Configuration status: seven configurations verified, measured once.
  - *Measured, one pass (2026-12-08).* Ratios to the direct loop over `DisjointSet`, at 4,000 elements,
    random pairs and the chain. Through the contract 0.99 and 1.05 - dispatch within noise. The composed forest
    under DisjointSet's own policies, rank and full compression, 0.66 and 0.53: the hard-coded arm is the slower
    one, because every parent read climbs through DisjointSetForest's accessor - a range check and an out
    parameter behind a second object - where the composed forest checks the range once per find and reads its
    own array. Size and halving 0.31 and 0.60; rank alone 0.96 and 0.48, the chain's shallow trees needing no
    compression. Naive linking 12 and 247, the path the chain builds. Quick-find 82 and 159, the reachability
    partition 4,740 and 21,463 - the quadratic arms, as the records predict. Specializing by hand did not
    specialize the representation: the dedicated arm kept an object the composed one never had.
  - *Machine code (2026-12-09).* The Tier-1 listings of both finds, from an in-process run of their two rows with
    `DOTNET_JitDisasm`, show where the time goes. In `DisjointSet.Find` each step of the climb to the root
    null-checks the `DisjointSetForest` object twice, loads the parent array's reference through it, compares the
    id against zero and the array's length three times between them (the accessor's check, repeated because the
    loop reads the parent in its test and again in its body) and then lets the array check the bounds once more:
    about a dozen instructions and five conditional branches per step, 77 bytes of loop. The composed forest checks
    the id once on entry and climbs in 24 bytes: two loads, the array's bounds check, two conditional branches. The
    compression loop differs the same way, worse because `SetParent` repeats the accessor's checks before each
    store. Neither listing calls anything inside a loop - every accessor is inlined - so the cost is not dispatch;
    it is the checks an object boundary carries that the JIT does not prove away.
  - *Arm added (2026-12-09): the forest in one array.* The listings show the composed forest already compiles to
    what a forest written by hand over its own arrays would - its policies inlined, its id checked once - so a
    hand-inlined copy would add no row. What the policy interface cannot express is another representation:
    `SignedSizeForest` keeps one array, a child's slot holding its parent and a root's holding its set's size
    negated, so the sign tells them apart - union by size and full compression, the forest's own algorithms, over
    half its storage. `UnionFindForest<LinkBySize, FullCompression>` joins the configurations as the composed pair
    it fuses, so those two rows differ by representation alone. Verification: both run the contract suite, and
    `SignedSizeForestTests` holds size's log bound under the chain, the larger set's root surviving a union, and
    full compression leaving a found element one link from its root. Four mutations were each killed: the smaller
    set's root surviving, the sizes never summed, compression keeping every link, and a child of element 0 taken
    for a root. Benchmarks: both rows join `DisjointSetsBenchmarks`, and the one-array forest joins
    `KruskalPartitionBenchmarks`. Records: forest under size and full compression to the one-array forest adds the
    knowledge that only roots carry a weight and only children a parent, removes the weight array, and keeps every
    operation.
  - *Measured, one pass (2026-12-09, run 12).* Ratios to the direct loop over `DisjointSet`, random pairs and the chain
    at 1,000 and 4,000 elements. The composed forest under rank and full compression held its earlier ratios, 0.63 and
    0.69 on random pairs and 0.55 and 0.52 on the chain (the random-pairs rows ran while a stray process competed for
    the machine for two minutes, and read as the earlier pass did). The one-array forest allocated 5.0 KB and 19.6 KB
    against the composed pair's 9.0 KB and 35.3 KB, but ran slower than that pair: 0.74, 0.81, 0.64 and 0.74 against
    0.62, 0.58, 0.51 and 0.54. The difference was not the representation. Its compression loop rewrote every element
    up to the root, the one already pointing there included - a store on nearly every find - where `FullCompression`
    stops a step short; the loop now stops where the forest's does. In Kruskal the one-array forest read 0.91 and 1.00
    against `DisjointSet`, the forest under size and halving 0.87 and 0.96.
  - *Measured again after the fix (2026-12-09, run 13).* The one-array forest read 0.71, 0.53, 0.69 and 0.70 against
    the composed pair's 0.64, 0.40, 0.57 and 0.56 - in absolute time 12 to 34 percent slower where it had been 17 to
    40, still at 56 percent of the memory. The two build identical trees (`LinkBySize` keeps the first root on a tie,
    as the one-array forest does), and the Tier-1 listings of both finds show the same work: two loads and a bounds
    check per step of the climb, and in the compression loop one load and one store per step for the one-array
    forest against two loads and a store for the pair - the JIT proved the loop's `next != root` test redundant
    after the first step and dropped it. Both unions inline every call (560 and 588 bytes). The gap held over two
    passes, and the instructions that read the trees do not explain it; it is left open rather than explained.

- **Queues and stacks with their general and composed ends (the owner's direction, 2026-12-08).** `IQueue`
  had the circular and linked queues, `IStack` the array, linked and bounded stacks - every one written
  directly - and no contract suite: each implementation repeated the same laws in a capability test file
  of its own. Built:
  - *Arms.* General: `DequeAsQueue<Element, TDeque>` and `DequeAsStack<Element, TDeque>`, any `IDeque`
    restricted - configurations that remove capability and add none, the representation open (the
    circular or the linked deque) - and `BoundedDequeAsBoundedQueue`, any `IBoundedDeque` restricted to a
    bounded queue, under its own bounded-queue suite. Composed: `StackPairQueue<Element, TStack>`, a queue from any two
    `IStack`s, the inbox moved across only when the outbox is empty, O(1) amortized - a queue built from
    another contract's implementations, the classic interview derivation. Dedicated: the existing queues and
    stacks.
  - *Consumer.* The topological sort, whose FIFO frontier already took any `IQueue` and LIFO frontier any
    `IStack`: `ReadyFrontierArmsTests` runs it over every implementation of each.
  - *Verification.* One contract suite per interface (`QueueContractTests`, `StackContractTests`,
    `DequeContractTests`), seeded random scripts checked against the BCL's queue, stack and a linked list
    after every step, replacing the six per-implementation capability files whose laws they cover. Five
    mutations were each killed: either restriction reading the wrong end, the bounded one pushing at the
    front, and the stack pair refilling a non-empty outbox or accepting a non-empty stack.
  - *Benchmarks, harness-verified, not yet run.* `QueueImplementationBenchmarks` and
    `StackImplementationBenchmarks`: one script of insertions and removals through one generic loop over
    every arm, against the same loop written directly over `Queue` or `Stack`.
  - *Records.* Deque to queue or stack: removes the unused ends, keeps the deque's representation and one
    forwarding call. Two stacks to a queue: adds the transfer, which reverses arrival order once per element;
    removes a buffer of its own. Configuration status: six queue and five stack configurations verified,
    measured once.
  - *Measured, one pass (2026-12-08).* Ratios to the direct loop at 100,000 steps (1,000 in parentheses).
    Queues: circular through the contract 1.01 (0.95), deque restricted over the circular deque 1.08 (1.05),
    linked queue 1.57 (1.59), deque restricted over the linked deque 1.65 (1.96), two array stacks 1.20 (2.35),
    two linked stacks 2.02 (2.71). Stacks: array through the contract 0.98 (1.0), deque restricted over the
    circular deque 1.04 (1.13), linked 1.48 (1.60), over the linked deque 1.71 (2.07), bounded over a fixed
    buffer 0.94 (0.93). Removing capability costs one forwarding call; the representation decides the rest -
    links cost half again and allocate three to six times as much - and the stack pair's transfers weigh most
    on a small queue, whose elements are each moved a larger share of the time.

- **Prefix maps and sets beyond the trie (the owner's direction, 2026-12-08).** `IPrefixMap` and
  `IPrefixSet` were met only by the trie (its child store a policy, so several configurations of one
  engine) and LC 208's hand-written trie. Built:
  - *Contracts moved.* Both contracts, with the set view, to `Capabilities/Prefixes/` once implementations
    without a tree arrived, as the ordered-set contracts moved when the skip list did. `PrefixSet<TStore>`
    became `PrefixMapAsPrefixSet<TMap>`, the set view of any prefix map rather than of the trie alone; LC
    208's configurations name it over the trie.
  - *Arms.* Graph-general storage: `EdgeMapTrie`, the tree's edges as one map from a (state, letter) pair to
    a state - a labelled graph's adjacency holding a tree. Composed: the trie under its child stores (dense
    and packed slots, hashed children). No tree: `SortedPrefixMap`, the keys sorted, a lookup a binary search
    and a prefix the first key at or after it. Problem-minimal: `PrefixClosureMap`, every prefix of every key
    in one hash set.
  - *Consumer.* `PrefixReadings.ShortestRootOf` (`Algorithms/Prefixes/`), LC 648's replacement: the prefix
    query stops the search early, the key query answers it.
  - *Verification.* `TrieTests`' IPrefixMap facts and seeded dictionary script run over all six maps;
    `PrefixSetTests` over every map's set view; companions for each new type. Three mutations were each killed
    (the edge map not counting a new key, the sorted map testing the key before the insertion point, the
    closure adding only the whole key); a fourth, the shortest root never stopping early, survived at first -
    it changes the cost and not the answer - and a test counting the key queries asked now kills it.
  - *Benchmarks, harness-verified, not yet run.* `PrefixMapImplementationBenchmarks`: seeded words stored
    and probes answered by every map through one generic loop, the dense-slot trie the baseline.
  - *Measured, one pass (2026-12-08).* Ratios to the dense-slot trie at 10,000 words (1,000 in parentheses),
    allocation in brackets: packed slots 0.46 (0.85) [0.27], hashed children 1.78 (2.23) [1.10], the edge map
    0.98 (2.62) [0.40], the prefix closure 1.07 (1.98) [0.45], the sorted array 2.34 (2.15) [0.04]. The trie's
    own store decides more than leaving the tree does: packed slots beat every other arm on time and memory both,
    and hashing a store per node costs more than one shared edge table; the sorted array trades a little over
    twice the time for a twenty-seventh of the memory.
  - *Records.* Trie to edge map: removes the per-node child store, keeps the tree; each step hashes a pair
    into one shared table. Trie to sorted array: removes the tree; a set shifts every later key, a query is
    a binary search and one comparison. Trie to prefix closure: removes the tree and the walk; memory grows
    with the square of a key's length.

- **Order statistics beyond the treap (the owner's direction, 2026-12-08).** `IOrderStatisticSet` had one
  implementation, `OrderStatisticTreap`, and its laws lived in that type's own tests. Built:
  - *Arms.* Composed: the treap, a balanced tree augmented with subtree sizes. Contiguous, no tree:
    `SortedArraySet`, a rank an index - Select one read, RankOf one binary search, an update a shift of every
    later member. Specialized by value domain: `FenwickOrderStatisticSet`, integers of a bounded universe
    counted in the library's Fenwick tree - RankOf one prefix sum, Select a binary search over prefix sums -
    every operation O(log U) whatever the set holds, the contract narrowed to the universe.
  - *Consumer.* `OrderStatisticReadings` (`Algorithms/Sequences/Selection/`): the running k-th smallest and the
    ranks on arrival.
  - *Verification.* `OrderStatisticSetContractTests` over the three, seeded scripts of inserts and deletes
    checked against a sorted model after every step - count, membership, both ends, Select at every rank and
    RankOf at every value - and the refusal of a rank outside the members. Two mutations were each killed: the
    sorted array ranking one high, and the Fenwick select taking the boundary.
  - *Benchmarks, harness-verified, not yet run.* `OrderStatisticImplementationBenchmarks`: seeded values
    inserted with periodic Select and RankOf, the treap the baseline.
  - *Measured, one pass (2026-12-08).* Ratios to the treap at 20,000 values (1,000 in parentheses): the sorted
    array 0.83 (0.69), the Fenwick counts 0.17 (0.13). Specializing by value domain wins by six to eight times;
    the sorted array's O(n) shifts still beat the treap's pointer-chasing O(log n) at twenty thousand.
  - *Records.* Treap to sorted array: removes the tree and its sizes; trades O(log n) updates for O(n) shifts
    and O(1) selection. Treap to Fenwick counts: removes the tree and the comparisons; adds a count per value
    of the universe, so memory follows the universe, not the set. Not built: the balance-and-augmentation
    composition R5 left needing a design specification, which would make the treap one configuration of a
    general augmented tree.

- **Weighted graphs over integer vertices, and Kruskal's partition as a strategy (the owner's direction,
  2026-12-08).** `IWeightedSuccessors` had one implementation, the adapter over static node-based topologies, so
  every test that needed an integer-vertex weighted graph declared the same private struct - three copies. And
  `KruskalDense` built its `DisjointSet` inline, so the disjoint-sets family, measured alone, could not be
  measured inside the algorithm that uses it. Built:
  - *Representations.* `WeightedAdjacencyArray`, a growable list of (weight, target) pairs per vertex, the
    three copies made one library type; `CompressedWeightedGraph`, every edge in two parallel arrays, a vertex's
    edges one run located by offsets, read through `CompressedWeightedSuccessors`; `DenseRangeVertices`, their
    universe.
  - *The partition as a strategy.* `KruskalDense` gains an overload taking any `IDisjointSets` covering the
    universe; the existing one passes `DisjointSet`. Every implementation accepts the same edges in the same
    order, since only the partition's answers decide.
  - *Verification.* `WeightedSuccessorsContractTests` over both representations (each vertex's edges, weight and
    target, in the order given); `KruskalPartitionTests`, Kruskal under the reachability partition, two forest
    configurations and quick-find against the standard, and over both representations. Two mutations were
    each killed: the compressed offsets shifted a vertex, and Kruskal accepting disjoint sets of the wrong size.
  - *Benchmarks, harness-verified, not yet run.* `KruskalPartitionBenchmarks`, Kruskal over one compressed graph
    under each partition; `WeightedRepresentationBenchmarks`, Kruskal and Prim over each representation.
  - *Measured, one pass (2026-12-08).* Kruskal at 2,000 vertices (500 in parentheses), ratios to the standard
    `DisjointSet`: the forest under size and halving 0.94 (0.95), naive linking 6.8 (3.2), quick-find 2.9 (1.9),
    the reachability partition 2,161 (617), allocating 2.8 GB a run. Inside the algorithm the composed forest's
    34-47% lead over `DisjointSet` shrinks to 5-6%: sorting the candidate edges dominates, so a component's
    difference is diluted by the work around it. Representations, ratios to the adjacency array at 50,000
    vertices: Kruskal over the compressed runs 1.01, Prim 0.95 over them against 0.59 over the lists - the
    representation barely shows where an algorithm's own work dominates.

- **Maps and sets under the property contracts (the owner's direction, 2026-12-08).** `HashMap` and `Set` stated
  no contract, though `HashMap` already had `IPropertyMap`'s members and `Set` `IPropertySet`'s under other
  names; the vertex maps were the contract's only implementations. Built:
  - *Contracts stated.* `Set : IPropertySet` (its own names forwarded, `Clear` added). `HashMap` keeps reaching
    `IPropertyMap` through its existing adapter, `HashMapVertexMap`: stating it directly needs a `notnull` key,
    which cascades through every generic type built on the map - the keyed disjoint set, the state graph, both
    caches.
  - *Arms.* Hashing: the chained `HashMap` through `HashMapVertexMap`, the BCL dictionary (`HashVertexMap`), open addressing
    (`ProbingVertexMap`). Direct addressing over a dense universe (`DenseVertexMap`). Ordered and contiguous,
    no hash: `SortedArrayMap`, which `SortedPrefixMap` now composes instead of repeating. Problem-minimal:
    `AssociationList`, one list scanned by equality.
  - *Consumer.* `MapReadings.PairSummingTo` (`Algorithms/Associative/`), LC 1.
  - *Verification.* `PropertyMapContractTests` over all six, a seeded script of sets, lookups and clears against
    a dictionary, and the law that a key never set holds nothing beside one holding the default. Two mutations
    were each killed: the association list never matching, and the sorted map inserting at the front.
  - *Benchmarks, harness-verified, not yet run.* `PropertyMapImplementationBenchmarks`: a frequency count from a
    handful of keys up, where hashing's fixed cost can lose to a scan.
  - *Measured, one pass (2026-12-08).* Ratios to the chained `HashMap` at 4,096 steps (256; 16): the BCL
    dictionary 0.55 (0.81; 0.73), open addressing 0.57 (0.67; 0.61), direct addressing 0.10 (0.16; 0.18), the
    sorted array 12.3 (3.9; 2.0), the association list 109 (11; 1.11). The library's chained map is the slowest
    hash table, both alternatives beating it by a third to a half; direct addressing, the key's domain made the
    index, wins by five to ten times; and the association list draws level with hashing only at a handful of
    keys.

- **The longest common prefix under one contract (the owner's direction, 2026-12-08).**
  `LongestCommonPrefixQueries` declined a contract as "the one structure that answers this query naturally", and
  hard-coded a segment tree for its range minimum though its own comment named the sparse table as the other
  choice. Built:
  - *Contract.* `ICommonPrefixQueries` (`Capabilities/SubstringIndexes/`): the longest common prefix of two
    suffixes of one text, from which substring equality and a text's period follow.
  - *Arms.* Composed: `LongestCommonPrefixQueries<TRangeMinimum>`, the suffix array with its range minimum a type
    argument - a segment tree or a sparse table, both the library's. Probabilistic: `HashedCommonPrefix`, the
    rolling hash searched by length. Problem-minimal: `DirectCommonPrefix`, the characters compared.
  - *Consumer.* `PeriodReadings.SmallestDividingPeriodOf` (`Algorithms/Sequences/StringMatching/`), LC 459.
  - *Verification.* `CommonPrefixContractTests` over the four, every pair of positions of seeded two-letter
    texts against a direct count. Four mutations were each killed: the hashed search keeping the wrong half,
    the direct comparison reading past the end, the suffix array including one neighbour too many, and the
    period reading not requiring the period to divide the length - the last only once a text whose period
    does not divide it (abcab) was among the cases.
  - *Benchmarks.* `CommonPrefixImplementationBenchmarks`: random and periodic texts, preparation in every row.
  - *Measured, one pass (2026-12-08).* Ratios to the suffix array over a segment tree at 10,000 characters (1,000
    in parentheses), allocation in brackets. Random text: the sparse table 0.57 (0.56) [1.7], the rolling hash
    0.71 (0.72) [0.67], the direct comparison 0.01 (0.01) [0.07]. Periodic text: the sparse table 0.72 (0.60), the
    rolling hash 0.51 (0.54), the direct comparison 0.58 (0.08). Which arm wins is the text's to decide: on random
    text two suffixes share almost nothing, so the problem-minimal comparison answers a hundred times faster than
    any index; only a text with long repeats makes the index pay, and then the hash, not the exact suffix array,
    is fastest. The sparse table buys its 30-45% over the segment tree with half again the memory.
  - *Reproduced, and separated by stage (run 31, §21.17).* The bottom-up tree in the same slot,
    `SuffixArrayOverBottomUpTree`, reads 0.74 to 0.82 built and used, so about a fifth of the sparse table's lead is
    leaving the recursion. Used alone (`CommonPrefixUseBenchmarks`), the sparse table answers in 0.03 to 0.07 of the
    segment tree's time and the bottom-up tree in 0.34 to 0.54, while the rolling hash reads 1.49 to 2.11 - slower
    than every suffix-array arm. The hash's lead on periodic text is its cheap build; the ranking reverses between
    the stages.
  - *Retained (§21.19).* Beyond the shared suffix array, the sparse table holds 535 KB at 10,000 characters, the
    segment tree 160 KB and the bottom-up tree 80 KB: 3.3 times the segment tree's memory, not the half again its
    allocation read. The rolling hash holds 320 KB and the direct comparison nothing.

- **Rectangle queries under one contract (the owner's direction, 2026-12-08).** `MatrixPrefixSums` answered a
  matrix's rectangle totals with no contract, though a rectangle composes from the one-dimensional range queries
  the library already verifies, and no structure answered them under point updates. Built:
  - *Contracts.* `IRectangleQuery` (`Capabilities/RangeQueries/`): a fixed matrix's combined value over an
    inclusive rectangle; `IPointAddRectangleQuery` adds a combined delta to one cell.
  - *Arms.* Dedicated: `MatrixPrefixSums` (static, O(1) a query) and `MatrixFenwickTree` (dynamic, O(log rows log
    columns) both ways). General: `RowRangeQueries` and `RowPointAddRangeQueries`, any one-dimensional range
    query a row at a time, its type a type argument and its rows combined under a monoid - so rows of sparse
    tables under `Minimum` answer rectangle minimums, which no group-bound arm can. Composed and fixed:
    `RowPrefixSums` and `RowFenwickTrees`, the general arms' specializations, binding the row type so a row's
    query is a direct call. Problem-minimal: `MatrixScan`, O(area) a query and O(1) an update. A class cannot
    implement the dynamic contract only when its row type can add, so `RowPointAddRangeQueries` declares it and
    forwards its queries to a `RowRangeQueries` over the same rows. The bounds every arm checks are one internal
    record struct, `MatrixShape`.
  - *Consumer.* `RectangleReadings.BlockTotals` (`Algorithms/Sequences/`), LC 1314.
  - *Verification.* `RectangleQueryContractTests` over all eight, every rectangle of seeded matrices against a
    direct sum; `PointAddRectangleQueryContractTests` over the five dynamic arms, seeded deltas then every
    rectangle. Thirteen mutations were each killed: the two-dimensional tree's update stopping a row short, its rectangle
    dropping the corner, and its prefix walking every column; the fixed row sums skipping the bottom row and the
    general rows the top; the general dynamic rows dropping a delta and the fixed ones updating the wrong row; the
    scan skipping the right column and overwriting instead of adding; the block reading clipped short below and
    unclipped on the left; a shorter ragged row accepted; and a cell one column past the edge accepted - the last
    only once the refusal test asked a column as well as a row, since a row's own Fenwick tree refuses the column
    anyway.
  - *Benchmarks.* `RectangleQueryImplementationBenchmarks`, block totals at two radii read through all eight
    arms; `PointAddRectangleQueryBenchmarks`, one seeded delta and rectangle per cell through the five dynamic
    arms. Preparation is in every row.
  - *Measured, one pass (2026-12-08).* Static, ratios to the matrix prefix sums at a 256-cell side, radius 1
    (radius 16): the fixed row sums 1.35 (8.4), the general rows over prefix sums 1.62 (10.3), the two-dimensional
    Fenwick tree 18.4 (18.2), the fixed row Fenwick trees 3.6 (29.0), the general rows over them 4.0 (30.4) and
    over the dedicated sum tree 3.4 (28.8), the scan 1.30 (116). Dynamic, ratios to the two-dimensional Fenwick
    tree at side 256 (64): the fixed row trees 3.20 (1.22), the general rows over Fenwick trees 3.03 (1.03) and
    over the dedicated sum tree 3.02 (0.98), the scan 23.9 (2.65). Three findings. The injection's own cost is
    measurable and bounded: the general rows over prefix sums run 1.20-1.30 times the fixed composition in every
    workload, a row's query reached through a type argument that a reference type shares rather than a direct
    call; over Fenwick rows the gap is 1.05-1.14. Specializing inside the injection recovers it: the general rows
    over the dedicated sum tree match or beat the fixed composition over the general tree. And the problem-minimal
    scan beats every composed arm at radius 1, where a block is nine cells, while the two-dimensional Fenwick
    tree, built by adding each cell, pays O(n log^2 n) to build where the prefix sums pay O(n) and loses the static
    reading by eighteen times though it wins the dynamic one by three.
  - *Reproduced, with two corrections (run 31, §21.17).* The two-dimensional Fenwick tree reads 18.6 to 19.3 built
    and used at side 256 and 18.3 to 19.7 used alone (`RectangleQueryUseBenchmarks`): its static loss is the query,
    four O(log^2 n) prefix reads against four array reads, not the O(n log^2 n) build, which is about a third of
    its time as the prefix sums' build is of theirs. The scan's lead at radius 1 holds only built and used at side
    256 (1.32 to 1.36 against the fixed row sums' 1.38 to 1.44); at side 64, and used alone everywhere, the fixed
    row sums answer faster (1.33 to 1.40 against 1.87 to 1.96). The injection's cost over prefix sums is 1.24 to
    1.27 at radius 1, as above, but 1.40 to 1.68 at radius 16; over Fenwick rows 1.05 to 1.16, and the dedicated
    sum tree in the slot brings the general rows level with the fixed composition, 0.92 to 1.06.

- **Keyed disjoint sets under one contract (the owner's direction, 2026-12-08).** `KeyedDisjointSet` was the one
  partition over keys, composing the chained hash map and `DisjointSet` by hand, so none of the six integer
  partitions could answer a keyed caller and no keyed form could be measured against them. Built:
  - *Contract.* `IKeyedDisjointSets` (`Capabilities/Partitions/`): `IDisjointSets`' laws read by key, a key
    outside the universe answered with false rather than refused, since a keyed caller meets keys it has not seen.
  - *Arms.* General: `IndexedDisjointSets<TKey, TIndex, TSets>`, the keys numbered by any property map and the
    numbers partitioned by any `IDisjointSets`, both type arguments, so every map and every partition the library
    has answers keyed questions. Composed and fixed: `KeyedDisjointSet`, its specialization over the chained hash
    map and `DisjointSet`. Dedicated: `ParentMapForest`, union by size and path halving over dictionaries keyed by
    the keys themselves, no numbering. Problem-minimal: `MemberListPartition`, each key naming its representative
    and member lists merged smaller into larger.
  - *Consumer.* `KeyedPartitionReadings.IsSimilar` (`Algorithms/Partitions/`), LC 737.
  - *Verification.* `KeyedDisjointSetsContractTests` over seven configurations - the indexed partition over the
    reachability partition behind an association list, quick-find behind a sorted array, and the forest and
    `DisjointSet` behind the BCL dictionary; the composition; the forest in dictionaries; the member lists -
    seeded union scripts on word keys against a label model after every union. Nine mutations were each
    killed: the indexed numbering giving every key zero and its connectivity asking one key twice; the forest in
    dictionaries finding the key itself, linking a root to itself and checking only the first key of a union; the
    member lists keeping stale representatives and dropping the moved members; and the similarity reading
    ignoring the sentences' lengths - only once the mismatch was a sentence against its own prefix - and
    forgetting that equal words are similar.
  - *Benchmarks.* `KeyedDisjointSetsBenchmarks`, the disjoint-sets script over word keys through all eight arms,
    the indexed partition over the composition's own pair among them so the injection's cost is a row of its own.
  - *Measured, one pass (2026-12-08).* Ratios to the hand composition at 4,000 keys, random pairs (chain in
    parentheses): the indexed partition over the composition's own pair 0.99 (0.99), over the BCL dictionary and
    `DisjointSet` 0.92 (0.69), over the dictionary and the forest under size and halving 0.79 (0.63), over the
    dictionary and quick-find 10.2 (13.9), over a sorted array and the forest 13.4 (15.3); the forest in
    dictionaries 1.86 (1.73); the member lists 1.58 (1.18). The injection costs nothing: the general arm over the
    composition's own pair runs level with it. Its type arguments are where the speed is: swapping the chained
    hash map for the BCL dictionary and `DisjointSet` for the composed forest takes a fifth to a third off. The
    interview form, a forest kept in dictionaries over the keys, is the slowest exact arm, because it hashes a key
    at every step of every walk where the others number the keys once.

- **Range additions under one contract (the owner's direction, 2026-12-08).** The library answered range
  additions with range sums twice - `RangeFenwickTree`, a Fenwick tree over a product group, and the lazy segment
  tree under `RangeAddSumOperation` - with no boundary to compare them under, and the interval-overlap family's
  coverage arm needed one to be general over. Built:
  - *Contract.* `IRangeAddRangeQuery` (`Capabilities/RangeQueries/`): `IRangeQuery` with a delta combined into
    every element of a range.
  - *Arms.* Composed: `RangeFenwickTree`, which states it. General engine: `LazySumSegmentTree`, the lazy
    configuration under range-add, range-sum, absorbing the zero delta the tree reserves as "nothing pending".
    General: `DifferenceTrees<Element, TTree>`, the two difference sequences kept in any `IPointAddRangeQuery`, its
    type injected - the Fenwick tree under addition and the dedicated sum Fenwick tree both serve. Dedicated:
    `SumRangeFenwickTree`, the two difference arrays written by hand over any `INumber`. Problem-minimal:
    `RangeAddArray`, every element of a range touched.
  - *Consumer.* `RangeAdditionReadings.TotalsAfter` (`Algorithms/Sequences/`), LC 1109 and LC 370.
  - *Verification.* `RangeAddRangeQueryContractTests` over six configurations, seeded scripts of range additions,
    every range's sum against an array model after each. Seven
    mutations were each killed: the dedicated tree weighting by the next position and closing a range one short;
    the difference trees scaling the prefix one short and never closing a range; the lazy configuration passing a
    zero delta on; the array shifting each addition; and the reading taking prefix sums for positions.
  - *Benchmarks.* `RangeAddImplementationBenchmarks`, one range addition and one range sum per position through
    all six.
  - *Measured, one pass (2026-12-08).* Ratios to the range Fenwick tree at 16,000 positions (1,000 in
    parentheses): the lazy segment tree 9.8 (15.7) with 3.3 times the memory, the difference trees over the general
    Fenwick tree 1.11 (1.07) and over the dedicated sum tree 1.20 (1.24), the dedicated sum range tree 0.96 (1.24),
    the plain array 71.8 (14.0). Specialization barely pays here: the general tree over its product group runs level
    with the arrays written by hand, 4% behind at 16,000 and 24% ahead at 1,000, and dedicating the trees inside the
    difference scheme makes it slower, not faster.

- **Interval overlap under one contract (the owner's direction, 2026-12-08).** `IntervalSet` and
  `IntervalSearchTree` both answered "does any stored interval overlap this one" under different names, with no
  boundary to compare them under. Built:
  - *Contract.* `IIntervalOverlaps` (`Capabilities/Intervals/`): closed intervals added, and whether any shares a
    point with a given one; a reversed interval is outside the contract, since `IntervalSet` never refused one.
  - *Arms.* Dedicated: `IntervalSet`, which states it - merging keeps the union, and the overlap question only
    reads the union. Tree: `IntervalSearchTreeOverlaps`, the augmented treap holding each interval with its
    arrival number. General: `CoverageOverlaps<TRanges>`, each point's coverage counted in any
    `IRangeAddRangeQuery` over a bounded universe, its type injected. Problem-minimal: `IntervalList`, the
    intervals scanned in arrival order.
  - *Consumer.* `IntervalReadings.AcceptedBookings` (`Algorithms/Associative/`), LC 729.
  - *Verification.* `IntervalOverlapsContractTests` over six configurations, seeded scripts of intervals in a small
    universe, every query interval against a list model after each add. Six mutations were each killed: the list missing a shared endpoint;
    coverage needing two intervals to overlap and dropping each interval's last point; the tree configuration
    asking only the start; and the calendar adding, and asking, a booking closed at its end - the asking only once
    a booking ending where an accepted one starts was among the cases.
  - *Benchmarks.* `IntervalOverlapImplementationBenchmarks`, one seeded calendar through all six. Its use-only twin,
    `IntervalOverlapUseBenchmarks` (§17.10, "use-only twins for the two border classes"), asks the finished calendars
    instead, so the build-and-use rows less the twin's are the preparation and the additions together.
  - *Measured, one pass (2026-12-08).* Ratios to the merged sorted array at 10,000 bookings (1,000 in
    parentheses), allocation in brackets: the interval search tree 0.31 (0.75) [2.1], coverage counts in the range
    Fenwick tree 0.17 (0.67) [11.4] and in the dedicated sum range tree 0.17 (0.30) [11.4], in the lazy segment
    tree 0.85 (4.45) [51], the scanned list 14.1 (4.6). The general arm wins: counting coverage in a Fenwick tree
    over the bounded universe beats both structures built for intervals, the merged array paying O(n) shifts per
    insertion. It pays in memory, its counts spanning the universe where the others hold only the bookings.
  - *Reproduced, and separated by stage (run 32, §21.18).* Built and used, both passes read the record again: the
    tree 0.31 (0.75 to 0.83), coverage in the range Fenwick tree 0.16 to 0.17 (0.66), the scanned list 15 to 16 (4.4
    to 4.8). Asked alone, over calendars filled in setup (`IntervalOverlapUseBenchmarks`), the tree reads 1.07 to
    1.17 - slower than the merged array, its lead built and used being the merged array's insertions - while coverage
    in a Fenwick tree still reads 0.26 to 0.29: the general arm wins on questions too, not only by sparing the merged
    array its shifts.
  - *Retained (§21.19).* At 10,000 bookings the merged array and the list each hold 66 KB and the tree 284 KB, while
    coverage counts hold 1.6 MB in any Fenwick configuration and 6.4 MB in the lazy tree - 24 and 97 times the merged
    array, where allocation had read 11.4 and 51.

- **Sliding windows under one contract (the owner's direction, 2026-12-08).** `MonotonicDeque` was the one
  sliding-window structure, and it serves only a combination that picks one of its arguments, so a window sum or
  any other monoid had no structure and the deque nothing to be measured against. Built:
  - *Contract.* `IWindowAggregate` (`Capabilities/Windows/`): keys pushed at non-decreasing positions, the left
    edge moved forward, and the window's keys combined asked at any time.
  - *Arms.* Dedicated: `MonotonicDeque`, which states it, keeping only the keys that can still be the extremum.
    General: `TwoStackWindow<Key, TOperation>`, a queue as two stacks of running totals under any monoid, its
    operation injected - amortized O(1) for a sum or a greatest common divisor as for a maximum. Priority queue:
    `HeapWindow`, a binary heap with lazy deletion under any heap order. Problem-minimal: `ScanWindow`, every key
    combined afresh at each peek.
  - *Consumer.* `WindowReadings.AggregatesOf` (`Algorithms/Sequences/SlidingWindow/`), LC 239 under maximum and
    window sums under addition.
  - *Verification.* `WindowAggregateContractTests` under maximum over the four, seeded scripts of pushes at
    non-decreasing positions and forward evictions, each followed by a peek against a list model. Seven mutations
    were each killed: the two stacks totalling only the newest moved key, forgetting the back total, and keeping it
    after the move; the scan evicting one too many; the heap leaving evicted tops in place; the deque's peek reading
    nothing; and the reading evicting one position late.
  - *Benchmarks.* `WindowAggregateImplementationBenchmarks`, LC 239 over 100,000 seeded values at two widths
    through all four.
  - *Measured, one pass (2026-12-08).* Ratios to the monotonic deque over 100,000 values at width 1,024 (width 8
    in parentheses): two stacks under the maximum monoid 0.45 (0.86), the heap with lazy deletion 1.64 (7.1), the
    scan 38.1 (1.09). The general arm beats the dedicated one: two stacks of running maxima, each key moved once in
    a batch, outrun the deque's compare-and-evict at every push, and more so as the window widens. The scan ties at
    width 8, where a peek is eight comparisons.
  - *Over bounded storage (2026-12-10).* That reading credited compare-and-evict with the deque's whole cost, though
    the deque also fixes its storage, an unbounded circular buffer. `BoundedMonotonicWindow<Key, TOrder, TDeque>`
    runs the same technique over any injected `IBoundedDeque`; its configurations are the fixed array `BoundedDeque`
    and the circular buffer and the linked list behind `CappedDeque`'s cap, each holding the width plus one. Two of
    them keep the baseline's own storage: `BoundedDeque` derives from the circular buffer the deque composes, its
    capacity bounded, and `CappedDeque<Deque>` wraps exactly the deque's buffer. They differ only in where the bound
    lives, so between them they price the bounded contract's boundary; the linked list changes the storage
    (§17.10, "the sliding window's compare-and-evict over bounded storage").
  - *Measured, two passes (run 33, 2026-12-10).* The bound derived into the buffer reads level with the deque, 0.94 to
    1.03 in all four readings, inside the class's 5 to 7 percent spread. Wrapped, the same buffer reads 1.25 to 1.41,
    and the linked list 1.52 to 1.84, allocating 4.4 MB against 0.4 MB, a node per push. The two stacks read 0.79 to
    0.86 at width 8 and 0.44 to 0.45 at 1,024, ahead of every configuration: the deque loses to them on its technique,
    not its storage (§21.20).
  - *Over stacks (2026-12-14).* A fourth configuration composes across families: compare-and-evict over
    `StackTripleDeque`, the deque built from three array stacks (R8), behind the cap. It sets the technique over
    stacks beside the two stacks' own technique, running totals. That deque's peeks rebalance its stacks, and
    compare-and-evict peeks both ends at every key, a pattern R8's push bound never ran (§17.10, "the sliding window's
    compare-and-evict over bounded storage"). Run 35 read it at 2.9 to 3.2 times the deque at width 8 and 2.3 to 2.4
    at 1,024, the slowest bounded storage, while the two stacks under their own technique stayed the fastest arm
    (§21.21).

- **Multi-pattern matching under one contract (the owner's direction, 2026-12-08).** `AhoCorasick` was the one
  structure for a set of patterns, kept apart from the substring-index contracts (§13.12) and from the
  single-pattern searches, so nothing measured its one pass against searching each pattern alone. Built:
  - *Contract.* `IMultiPatternMatcher` (`Capabilities/PatternSets/`): every occurrence of every pattern in a text,
    by start and then by pattern index, as `PatternMatch` - the automaton's own match type, moved to the contract
    and renamed from `AhoCorasickMatch`, with the order every arm reports in.
  - *Arms.* Dedicated: `AhoCorasick`, which states it. General: `PerPatternMatcher<TSearch>`, one single-pattern
    search per pattern, the search injected through `IPatternSearch` - `PrefixFunctionPatternSearch`,
    `ZFunctionPatternSearch` and `RollingHashPatternSearch`, struct witnesses over the existing searches. Hashing:
    `LengthBucketMatcher`, the patterns bucketed by length and found by each window's rolling hash. Problem-minimal:
    `NaivePatternMatcher`, every pattern compared at every position.
  - *Consumer.* `PatternSetReadings.IndexPairsOf` (`Algorithms/Sequences/StringMatching/`), LC 1065.
  - *Verification.* `MultiPatternMatcherContractTests` over six configurations, seeded two-letter texts and pattern
    sets against a direct comparison. Eight mutations were each killed: one search per pattern
    leaving its matches unsorted; the length buckets missing the last window and never storing a new hash; the naive
    comparison reading one letter; the order reading starts backwards; the automaton giving every pattern the first
    length; and the index pairs keeping duplicates and ending one past the word.
  - *Benchmarks.* `MultiPatternImplementationBenchmarks`, 10 and 1,000 patterns over one 100,000-letter text
    through all six, preparation in every row.
  - *Measured, one pass (2026-12-08).* Ratios to the automaton at 1,000 patterns (10 in parentheses): one search
    per pattern under the prefix function 40.8 (2.25), the Z-function 57.0 (1.82) and the rolling hash 322 (14.0),
    the length buckets 2.31 (4.22), the naive comparison 14.3 (0.59). Which arm wins is the pattern count's to
    decide: at ten patterns comparing every one at every position beats building the automaton, and at a thousand
    the automaton's one pass beats everything, the length buckets nearest because the patterns come in seven
    lengths and the text is hashed once. Composing single-pattern searches costs the most: the rolling-hash search
    hashes the whole text again for every pattern, allocating 3 GB a run at a thousand patterns - the price of
    reusing a search that was written for one pattern.
  - *Correction (run 31, §21.17).* The naive comparison beats the automaton's matching, not its build: used alone
    (`MultiPatternUseBenchmarks`) it reads 0.64 at ten patterns in both passes, against 0.57 and 0.58 built and used,
    and the automaton built and used takes about the time it takes used alone. "Beats building the automaton" above
    is wrong in its reason; the ratios stand.

- **Orthogonal range counting under one contract (the owner's direction, 2026-12-08).** The second inventory named
  the quad tree as this family's existing structure, but `Graphs/Dags/Trees/Quad/` builds LC 427's grid quad tree
  and indexes no points, so the library had no spatial point structure at all; the family is new. Built:
  - *Contract.* `IPointRectangleCounts` (`Capabilities/Spatial/`): a growing multiset of integer points, asked how
    many lie in an inclusive axis-aligned rectangle; the internal `AxisBox` is the shape every arm compares against.
  - *Arms.* Dedicated: `PointKdTree`, a two-dimensional tree whose subtrees know their size and bounding box, in
    parallel arrays walked by an explicit stack. Hashing: `GridBuckets`, the plane cut into cells kept in a
    dictionary. General: `GridCounts<TRectangles>`, each cell's count kept in any `IPointAddRectangleQuery` over a
    bounded grid, its type injected - the rectangle family's dynamic arms all serve. Problem-minimal: `PointList`.
  - *Consumer.* `PlacementReadings.EmptyPlacementsOf` (`Algorithms/Geometry/`), LC 3025.
  - *Verification.* `PointRectangleCountsContractTests` over six configurations, seeded points in a small grid,
    every rectangle's count against a direct count after each add. Ten mutations were each
    killed: the k-d tree's boxes and sizes never growing and its count taking every cut node's point; the buckets
    rounding negative cells toward zero - only once a test put a negative neighbour beside a cell covered whole -
    and shrinking each cell's box; the grid counts clipping a column short and transposing the point; the list
    transposing each point; the box calling a touching box disjoint; and the placements needing a strict height.
  - *Benchmarks.* `SpatialCountImplementationBenchmarks`, a point then a rectangle per step in a 256-wide square
    through all six, preparation in every row.
  - *Measured, one pass (2026-12-08).* Ratios to the k-d tree at 16,000 points (1,000 in parentheses): the grid
    buckets 0.60 (1.04), counts in the two-dimensional Fenwick tree 0.04 (1.67), in the fixed row Fenwick trees
    0.07 (0.58) and in the general rows over sum Fenwick trees 0.07 (0.47), the list 7.45 (2.37). The general arm
    wins by twenty-five times: counting points per cell in the rectangle family's Fenwick tree over the bounded
    grid answers each rectangle in O(log^2) whatever the points, where the unbalanced k-d tree's depth grows with
    them. Its build over the whole grid is fixed, so at a thousand points it loses to the row compositions, whose
    build is cheaper.
  - *Reproduced (run 31, §21.17).* Every ratio above reads again within 3 percent: counts in the two-dimensional
    Fenwick tree 0.041 at 16,000 points and 1.66 to 1.67 at 1,000, the row compositions 0.07 and 0.47 to 0.58.
    Counting alone over every point added in setup (`SpatialCountUseBenchmarks`), the two-dimensional tree answers
    in 0.043 to 0.044 of the k-d tree's time and the rows in 0.30 to 0.31, so its loss at a thousand points
    is the fixed build, as stated.

- **Point additions given more arms (the third inventory, 2026-12-08).** `IPointAddRangeQuery` had two
  implementations, the Fenwick tree and its dedicated sum rung, though the rectangle rows, the difference trees
  and, through them, coverage counts all take a point-add structure as a type argument - so every arm added here
  multiplies across three families. Built:
  - *Arms.* General: `PointAssignAsPointAdd<Element, TOperation, TTree>`, any `IPointAssignRangeQuery` made to
    accumulate by reading a position and assigning it combined - the segment tree, the dedicated sum segment tree
    and the bottom-up tree each serve. Blocked: `SqrtBlocks`, values and block totals over blocks of about the
    square root of the length, O(1) an addition and O(sqrt n) a query, over any commutative monoid.
    Problem-minimal: `PointAddArray`.
  - *Consumer.* `InversionReadings.SmallerAfterEach` (`Algorithms/Sequences/`), LC 315, the counts over ranks.
  - *Verification.* The range frontier's contract suite (`RangeFrontierContractTests`) now holds nine point-add
    configurations to an array under random additions and queries, the new arms under addition and minimum.
    Six mutations were each killed: the accumulation
    assigning the delta instead of combining it; the blocks leaving a block's total behind, counting the last block
    whole and stopping the head one short; the array stopping before the right end; and the inversion reading
    counting equal values.
  - *Benchmarks.* `PointAddImplementationBenchmarks`, one addition and one range sum per position through all
    seven.
  - *Measured, one pass (2026-12-08).* Ratios to the Fenwick tree at 16,000 positions (1,000 in parentheses): the
    dedicated sum Fenwick tree 0.91 (0.81); made to accumulate, the segment tree 10.2 (18.3), the dedicated sum
    segment tree 2.64 (2.94) and the bottom-up tree 2.62 (2.98); the square-root blocks 2.31 (2.98); the plain array
    49.0 (10.3). Dedicating the Fenwick tree pays a tenth to a fifth. Accumulating through a point-assign tree costs
    a read and an assignment where the Fenwick tree adds once, and the general recursive segment tree pays most for
    it; the iterative trees cost under three times, level with the square-root blocks' O(sqrt n) query.

- **Decrease-key queues given more arms (the third inventory, 2026-12-08).** `IIndexedPriorityQueue` had two
  implementations, the binary `IndexedHeap` over dense keys and `KeyedIndexedHeap` over any keys, though Dijkstra
  by decrease-key already takes its frontier as a type argument. Built:
  - *Arms.* General: `IndexedTreeHeap<TPriority, TOrder, TIndex>`, the indexed heap over any complete tree, its shape
    a witness - `BinaryHeapIndex`, or `DaryHeapIndex` for a wider tree that makes a decrease-key cheaper and a pop
    dearer; `IndexedHeap` is its binary specialization. Problem-minimal: `ScanIndexedQueue`, the held keys in an
    unordered list scanned for the best, O(1) a push or a decrease and O(V) a pop - the textbook O(V^2) frontier.
    The two share the internal `IndexedQueueConstants`.
  - *Verification.* `IndexedPriorityQueueContracts` runs the contract suite over the tree heap's binary and 4-ary
    shapes and the scanned queue under both orders, beside the existing four. Four mutations were each killed: the tree heap's sift-down
    skipping the last child and its update never rising; the scan skipping the second held key and its pop
    leaving the moved key's place stale.
  - *Benchmarks.* `DecreaseKeyFrontierBenchmarks`, Dijkstra by decrease-key over one seeded graph of 2,000 vertices,
    sparse and dense, with every dense-key frontier.
  - *Measured, one pass (2026-12-08).* Ratios to the binary `IndexedHeap` at 256 edges per vertex (4 in
    parentheses): the general tree heap over the binary shape 1.02 (1.19), over a 4-ary shape 0.98 (1.08), over a
    16-ary shape 0.97 (1.17); the scanned queue 1.14 (4.04). The injection costs up to a fifth on the sparse graph,
    where the frontier is most of the work, and almost nothing on the dense one, where reading edges is; there the
    wider trees edge past the dedicated binary heap. The scanned frontier, the textbook choice for a dense graph,
    does not win even at 256 edges per vertex: most relaxations improve nothing, so decrease-keys stay few and every
    pop's O(V) scan is not repaid.

- **XOR sets and multisets given arms without a trie (the third inventory, 2026-12-08).** `IMaxXorSet` and
  `IXorMultiset` had two implementations each, all bit tries - the one trie through its views and the
  hand-specialized `TwoFieldBitTrie` and `PooledCountedBitTrie` - so nothing measured a trie against leaving the
  tree. Built:
  - *Arms.* Implicit trie: `SortedXorSet`, the values in one array sorted as unsigned bit patterns, where every
    prefix is one contiguous run - the trie's subtrees laid out in order with no nodes - so a maximum XOR narrows the
    run one bit at a time by binary search, O(32 log n) against the trie's O(32), in one array of n ints where the
    trie keeps up to 32n nodes. Problem-minimal: `ScanXorSet`, a hash set scanned for every prefix and maximum XOR.
    For the multiset, `SortedXorMultiset` keeps duplicates side by side, a run's length being the count a counted
    trie keeps at a node, so a count below a limit walks the bits as the trie does; `ScanXorMultiset` scans a list of
    copies. All four live in `Associative/Bitwise/`, structs with a static `Empty`, as the contracts ask.
  - *Verification.* Each inherits its contract's suite, `MaxXorSetContractTests` or `XorMultisetContractTests`,
    the suites the tries meet. Eleven mutations
    were each killed: the scanned set maximising the value instead of its XOR, and accepting a larger prefix for a
    matching one - only once a test asked a prefix below every held one; the shared runs wanting the matching bit and
    comparing signed; the sorted set keeping duplicates and starting a prefix at the value itself; the scanned
    multiset removing nothing and counting at the limit; and the sorted multiset not counting the run whose bit
    matches, following it under a set limit bit, and removing absent values.
  - *Benchmarks.* The set arms join `MaxXorSetQueryBenchmarks` and `MaxXorSetInsertBenchmarks`, the multiset arms
    `XorMultisetBenchmarks`, beside the tries.
  - *Measured, one pass (2026-12-08).* Another heavy process ran beside this pass, which ran about twice as slow in absolute terms as runs
    5 and 6 on unchanged code, so only its ratios within a class are read. Ratios to the hand-specialized trie at 50,000 values (50 in
    parentheses): maximum-XOR queries over the sorted array 1.38 (1.31) and the scan 135 (0.72); filling the sorted
    array 1.03 (0.12) and the hash set 0.03 (0.08). The multiset at 20,000 values (500): the sorted array 3.90 (1.90),
    the scan 26.4 (0.66). The sorted array is the memory arm: 512 KB against the trie's 25.7 MB for the set, 64 KB
    against 3.2 MB for the multiset - a fiftieth - for a third to three times the time. The scan wins every small set
    and loses by two orders of magnitude at scale.

- **Substring indexes given an arm without a suffix structure (the third inventory, 2026-12-08).** The substring
  index contracts had three implementations, all suffix structures - the array, the tree and the automaton - so
  nothing measured building one against reading the text directly. Built:
  - *Arm.* `HashedTextIndex` (`Sequences/Text/`): the text's rolling prefix hashes and nothing more, stating the
    counting, locating and longest-repeat contracts - a pattern found by sliding its hash over the text, O(n) a
    query, and the longest repeat by binary search over its length with each length's windows hashed, O(n log n).
    Its build is one pass.
  - *Verification.* The four substring-index contract tests run it beside the suffix structures. Four mutations were each killed: the slide
    missing the last window, the empty pattern not found at the end, the repeat search never recording a window, and
    its binary search skipping a length.
  - *Benchmarks.* It joins `SubstringIndexBenchmarks` as a fourth arm.
  - *Measured, one pass (2026-12-08).* Another heavy process ran beside this pass, which ran about twice as slow in absolute terms as runs
    5 and 6 on unchanged code, so only its ratios within a class are read. Ratios to the suffix array at 100,000 letters (1,000 in
    parentheses): building 0.04 (0.08), presence for a thousand patterns 2,256 (67.6), counting 3,072 (60.2), the
    longest repeat 1,825 (669) with 148 MB allocated. The trade is clean: building nothing is twelve to twenty-five
    times cheaper than building any suffix structure, and every query then pays a pass over the text, so a text
    asked a handful of times should not be indexed and one asked a thousand times must be.

- **Cross-family composition rows (2026-12-08).** The general arms take other families' contracts as type arguments,
  so the new arms of one family are new configurations of another without code of their own. Rows added to the
  existing experiments: the rectangle family's general rows over square-root blocks and over the sum segment tree
  made to accumulate; the difference trees over square-root blocks; coverage counts in the difference trees, a
  composition two families deep; and the range counter's grid counts in rows of square-root blocks. Each is held to
  its experiment's baseline by the experiment's harness.
  - *Measured, one pass (2026-12-08).* Another heavy process ran beside this pass, which ran about twice as slow in absolute terms as runs
    5 and 6 on unchanged code, so only its ratios within a class are read. Coverage counts in the difference trees over sum Fenwick
    trees, two families deep, run 0.19 (0.29 at 1,000 bookings) of the merged interval set, beside 0.17 (0.27) for
    the dedicated sum range tree: the deepest composition costs a tenth over the dedicated component. Rows of
    square-root blocks beat Fenwick rows where rectangles are short - 2.86 of the matrix prefix sums at radius 1 and
    side 256, against 3.65 for the fixed Fenwick rows - and lose where they are tall (52.6 against 28.3 at radius 16),
    their O(1) update unused by a static reading. Dynamically they trail the Fenwick rows (6.37 against 3.42 at side
    256), as does the accumulating sum segment tree (5.11); the difference trees over square-root blocks run 7.7 of
    the range Fenwick tree; and the range counter's grid counts in rows of square-root blocks 0.19 of the k-d tree at
    16,000 points, against 0.10 over Fenwick rows.

- **The reverse relation given arms (2026-12-08).** `IPredecessors` had one implementation, `ReversedSuccessors`,
  and the worklist recorded it as waiting for a consumer; `BidirectionalDistance` had since become one, taking its
  backward relation as a type argument. Built:
  - *Arms.* Dedicated: `CompressedPredecessors` (`Graphs/Adjacency/`), every edge's source in one array grouped by
    target, answering with the `OffsetChildren` slice every array-and-index witness returns. General:
    `SuccessorsAsPredecessors`, any symmetric successor relation answering the reverse question itself, nothing
    built - its law holds only for an undirected graph, which a caller states. Problem-minimal: `ScannedPredecessors`,
    every edge scanned at each question.
  - *Verification.* `PredecessorsContractTests` over the four, seeded undirected multigraphs with loops and repeated
    edges, every vertex's predecessors against every edge's source into it; and `BidirectionalDistanceArmsTests`,
    the consumer over every arm against the reversal. Three mutations were each
    killed: the compressed runs counting each edge one slot early and placing every source in one slot, and the scan
    keeping the edges that leave elsewhere.
  - *Benchmarks.* `PredecessorImplementationBenchmarks`, bidirectional search between seeded pairs with each arm as
    the backward relation, building it in every row.
  - *Measured, one pass (2026-12-09).* Ratios to the reversal into lists at 4,000 vertices (1,000 in parentheses):
    the compressed runs 0.59 (0.46) at half the memory, the symmetric relation's own successors 0.12 (0.24), the scan
    44.1 (9.8). The general arm wins outright where its law holds: an undirected graph's predecessors are its
    successors, and answering from them builds nothing, so the cost of a reverse relation is the cost of building one.
  - *Reproduced (run 31, §21.17).* Built and used, the compressed runs read 0.59 to 0.76, the symmetric reading 0.12
    to 0.36 and the scan 14 to 41. Used alone (`PredecessorUseBenchmarks`), walking the compressed runs or the
    symmetric reading is level with walking the reversed lists (0.82 to 1.31, the baseline moving 10 to 13 percent),
    and the reversed lists' walk is a third of their built-and-walked time at 1,000 vertices and an eighth at 4,000.
    The conclusion holds.
  - *Retained (§21.19).* At 4,000 vertices the reversed lists hold 344 KB and the compressed runs 80 KB - a quarter,
    not the half their allocation read - and the symmetric reading and the scan hold nothing beyond the forward
    successors they read.

- **Deques given more representations (2026-12-08).** `IDeque` had two implementations, the circular buffer and
  the linked list, though every queue and stack restriction (`DequeAsQueue`, `DequeAsStack`) is generic in it - so
  each deque added is a queue and a stack as well. Built:
  - *Arms.* Composed: `TwoStackDeque`, the front and back halves as two lists, the older half of one reversed onto
    the other when it runs out - amortized O(1) with no wraparound arithmetic. Chunked: `BlockDeque`, items in
    fixed-size blocks reached through a map that alone is copied and re-centred, the layout of C++'s `std::deque`;
    no item moves once placed, and an emptied block is let go. Problem-minimal: `ShiftingDeque`, one list whose
    front operations shift every item.
  - *Verification.* The deque contract suite runs all five. Five mutations were each killed: the two stacks moving
    the older half unreversed and peeking the far side's newest item; the blocks re-centring one position off - only
    once a test grew the map past its first two blocks at both ends, since the contract's scripts never filled them -
    and letting go of a block still holding items; and the shifting list popping its front from the back.
  - *Benchmarks.* Each joins `QueueImplementationBenchmarks` and `StackImplementationBenchmarks` through the
    restrictions, and `DequeImplementationBenchmarks` runs all five through one seeded script over both ends.
  - *Measured, one pass (2026-12-09).* Over both ends, ratios to the circular buffer at 100,000 steps (1,000 in
    parentheses): the two stacks 0.92 (0.84), the blocks 1.06 (1.17), the linked list 1.57 (2.91) at 3.7 times the
    memory, the shifting list 225 (4.1). Restricted to a queue, against the direct queue at 100,000: the two stacks
    1.06, the blocks 1.13, the shifting list 675; restricted to a stack, the two stacks 1.03, the blocks 1.14 and the
    shifting list 1.01. The composed two-stack deque is the fastest representation in every use, and each restriction
    picks its own loser: the shifting list ties the best as a stack, where only its back is used, and is the worst by
    far as a queue.

- **Mutable random-access sequences given more storage (2026-12-08).** `IMutableRandomAccessSequence` had two
  implementations, both array-backed, and no contract suite across them, though merge sort's general overload takes
  any of them. Built:
  - *Arms.* `ListIndexedSequence`, the BCL list read and written in place - what a caller holding a `List<T>` passes
    without copying. `SegmentedIndexedSequence`, the elements in power-of-two segments, an index split by a shift and
    a mask - two reads per access in exchange for no single allocation as large as the sequence.
  - *Verification.* `MutableSequenceContractTests` over all four, seeded values crossing several segments: reads,
    seeded writes, a copy's write seen by the original, and merge sort through the general overload. Three mutations were each killed: the segments read with half the mask and copied
    from half the stride, and the list writing every value to its first place.
  - *Benchmarks.* `MergeSortSequenceBenchmarks`, merge sort over one seeded array through its dedicated array
    overload and through the general overload over each sequence.
  - *Measured, one pass (2026-12-09).* Ratios to the dedicated array overload at 100,000 elements (1,000 in
    parentheses): the general overload over the array sequence 1.00 (1.02), the BCL list 1.21 (1.77), the dynamic
    array 1.28 (1.35), the segments 1.32 (2.05). The general overload costs nothing over the array it wraps, so the
    injected sequence is free when the storage is the same; the storage behind it is what costs. The list pays for
    the version check and bounds check on each access, which matters less once the sort's own work grows; the
    segments pay for the second read on every access. Only the dynamic array allocates more - 1,415 KB against
    781 KB - and that is its doubling growth while being filled one value at a time, which the row includes, not
    anything the sort does.

- **The cursor sequence given the editor's own structure (2026-12-08).** `ICursorSequence` had two implementations
  at opposite corners - two stacks that edit in O(1) and move in O(k), an indexed store that moves in O(1) and edits
  in O(n) - and was checked by one fixed script. Built:
  - *Arm.* `GapBufferCursorSequence`: one array with a gap at the cursor, an edit writing into or widening the gap
    and a move copying elements across it, so both cost only as far as the cursor goes, with one array where the two
    stacks keep two lists.
  - *Verification.* `CursorSequenceLawTests`, seeded edit scripts against a list model with a cursor index over all
    three, every count and element checked after every edit and each removal's and move's reach against the model's.
    Three mutations were each killed: the gap closing one short on a move left, growth dropping what follows the
    cursor, and a move right reaching past the end.
  - *Benchmarks.* `CursorSequenceImplementationBenchmarks`, one seeded editing session through all three.
  - *Measured, one pass (2026-12-09).* Ratios to the two stacks at 100,000 steps (1,000 in parentheses): the
    indexed store 0.99 (0.88), the gap buffer 0.77 (0.49), with the gap buffer allocating the least in both sizes.
    The editor's own structure beats both corners: one array whose gap moves with the cursor does the stacks' work
    without two lists. The indexed store's O(n) edits stay close to the stacks' O(k) moves at this session's mix,
    because a block copy within one array is cheap against element-by-element transfers between lists.

- **Meld given its general, dedicated and minimal arms (2026-12-09).** `IMeldablePriorityQueue` held the three
  linked heaps it was written for, with no consumer and nothing measured: the comparison S11 named - an O(1) link
  against merges along a path - waited. Built:
  - *Arms.* Dedicated: `BinomialHeap`, at most one binomial tree per order, so the orders it holds are the count's
    binary digits and a meld is binary addition, O(log n) in the worst case; `RandomizedMeldableHeap`, the leftist
    and skew heaps' merge with the balance left to a seeded coin that picks the child each merge descends into.
    General: `QueueAsMeldable<Element, TOrder, TQueue>`, any priority queue made meldable by moving the smaller
    queue's elements into the larger - it needs no representation, and over any sequence of melds each element moves
    O(log n) times. Problem-minimal: `ScanMeldQueue`, an unordered list that appends on push and meld and scans on
    pop.
  - *Consumer.* `MeldReadings` (`Algorithms/Sequences/Sorting/`): k runs merged into one order (LC 23) by melding one
    queue per run in rounds of pairs; `MeldedRuns` stops at the queue the tournament leaves, `MergedRuns` drains it.
  - *Verification.* The meld suite gains the four arms under both orders and the priority-queue suite gains each
    once. `BinomialHeap.OrdersHeld` and `RandomizedMeldableHeap.Height` read structure, so the binary digits and the
    coin's balance are tests: seven elements hold orders 0, 1 and 2, three melded into five leave one tree of order
    3, and 1,024 ascending pushes stay within an eighth of the path a one-sided merge would build.
    `QueueAsMeldableTests` counts the pushes a meld makes, so the smaller-into-larger rule is a test too.
    Nine mutations were each killed: the binomial heap standing the lower root above, never raising a linked tree's order (caught only by `OrdersHeld`) and dropping a popped root's later children; the randomized heap standing the lower root above and always descending left (caught only by `Height`); the general arm never swapping (caught only by the push count); the scanned list losing its last element on a pop and taking the worst for the best; and the tournament leaving its last queue unmelded.
  - *Benchmarks.* `MeldImplementationBenchmarks`: 16 and 512 seeded runs of eight, every arm through `MeldReadings`
    against the pairing heap, melded alone and then drained, so meld's cost reads apart from pop's.
  - *Records.* Any priority queue to a dedicated meldable heap: adds the representation, so a meld links roots or
    merges a path instead of moving elements, and removes the moves. Leftist or skew heap to the randomized heap:
    replaces the rank or the swap with a coin. The binomial forest trades the pairing heap's deferred work for a
    bound on every meld. The scanned list removes every structure and pays O(n) a pop.
  - *Measured, one pass (2026-12-09, run 12).* Ratios to the pairing heap at 16 and 512 runs of eight. Melded alone -
    pushes and melds - the pairing heap's O(1) link is the fastest heap: the leftist 1.50 and 1.44, the skew 1.46 and
    1.56, the binomial 1.36 and 1.45, while the scanned list, which appends, reads 0.88 and 0.95. Moving elements costs
    the general arm 3.46 and then 21.78 as the queues grow. Drained as well, the order changes: the skew heap reads
    1.07 and then 0.91, faster than the pairing heap at 512 runs, the leftist 0.93 and 1.18, the binomial 1.17 and 1.74,
    the general arm 1.48 and 3.04, and the scanned list's O(n) pop 3.22 and then 28.94. The randomized heap is slowest
    of the heaps in every row, 2.13 to 5.03, and allocates the most, 356 KB against the pairing heap's 220 KB at 512
    runs: each heap seeds its own `System.Random`, whose seeded generator is the legacy one, costly to build and to
    draw from, so the row measures its coin as much as its merge. The leftist and skew heaps allocate the least (200 KB),
    one node per element; the binomial heap's list of slots adds 68 KB.
  - *The coin replaced (2026-12-09).* The randomized heap's coin is now a 32-bit xorshift held in the heap - three
    shifts and three xors a flip, nothing allocated - so its row measures the merge rather than the generator. Its
    `Height` test holds the new coin's balance as it held the old one's, and two mutations were each killed: the coin
    always landing one way, and the merge always descending left.
  - *Measured again with the new coin (2026-12-09, run 18).* The randomized heap reads 1.28, 0.90, 1.36 and 1.26
    against the pairing heap - melded at 16 runs, drained at 16, melded at 512, drained at 512 - where it had read 4.60,
    2.13, 5.03 and 2.23, and allocates 200 KB at 512 runs, the leftist and skew heaps' amount, where it had allocated
    356 KB. The generator was the cost: with a coin of three shifts, the coin-chosen merge sits among the path merges.
  - *Reproduced (run 31, §21.17).* Moving elements over the pairing heap itself - `PairingHeapMovingElements`, the
    rung that changes the strategy alone - reads 4.8 to 5.4 melded at 16 runs and 18 to 20 at 512, the array heap
    under the same strategy 3.1 to 3.5 and 20.6 to 22.5. The 3.46 and 21.78 above are the meld strategy's, not the
    array heap's.

- **Least-recently-used eviction given its composed, general and minimal arms (2026-12-09).** `PolicyCache` composes
  any `IEvictionPolicy`, but LRU - the rule the dedicated `LruCache` hard-wires - was not among its policies, so the
  dedicated cache had nothing to be compared against under its own rule. Built:
  - *Arms.* Composed: `LruEvictionPolicy`, the dedicated cache's own `HashMap` and `DoublyLinkedList` behind the policy
    interface, so `PolicyCache` over it differs from `LruCache` only by keeping the map and the order apart - every use
    looks its key up twice. General: `StampedLruPolicy<TKey, TStamps>`, each use stamped with the next tick in an
    injected `IRemovableOrderedSet<long>` and the victim the key under the least stamp, so the ordered-set family's AVL
    tree, treap and skip list become the cache family's configurations. Problem-minimal: `ScanLruCache`, parallel
    arrays of keys, values and last-use ticks, every call a scan.
  - *Consumer.* `CacheReadings` (`Mechanisms/Caches/`, beside the caches, since the Algorithms tier may not read
    Mechanisms): the hits a read-through cache scores over a request trace (LC 146), a miss loading and setting its key.
  - *Verification.* `LruCacheContractTests` over six configurations - stamps in the three ordered sets, the linked
    policy, `LruCache` and the scanned arrays - holds each to a recency model under a seeded stream of sets and reads,
    count checked after every call, with a read refreshing a key and a capacity below one refused.
    `PolicyCacheLifecycleTests` holds both new policies to the lifecycle law under removals as well, and to never
    naming a removed key; the victim message FIFO and MRU each declared now lives in `CacheConstants`, the four
    policies sharing it. Six mutations were each killed: the linked policy leaving a used key where it was, the stamped policy naming the newest stamp and keeping a used key's old stamp beside its new one, the scanned arrays evicting the most recent slot and not refreshing a read, and the reading counting no hits.
  - *Benchmarks.* `LruCacheImplementationBenchmarks`: 50,000 seeded requests, four in five on a hot set half the
    capacity and the rest anywhere in a universe eight times it, at capacities 16 and 1,024, every arm through
    `CacheReadings` against `LruCache`.
  - *Records.* `PolicyCache` over the linked policy to `LruCache`: fuses the policy's map into the cache's, removing
    one lookup per use and the policy boundary. Stamped policy to linked policy: replaces an ordered set's O(log n)
    restamp with an O(1) relink, which needs the knowledge that a use always moves its key to one end. Scanned arrays:
    remove both structures and pay O(capacity) a call.
  - *Measured, one pass (2026-12-09, run 14).* Ratios to `LruCache` at capacities 16 and 1,024. The linked policy,
    the dedicated cache's own components split into a cache and a policy, reads 1.30 and 1.35: the price of the
    boundary is the second lookup each use makes. The stamped policy reads 6.40 and 9.67 over the AVL tree, 6.35 and
    8.39 over the treap and 11.45 and 14.35 over the skip list, and allocates six to seven times the memory - every
    use restamps its key, and every stamp is a new node in the ordered set and two dictionary entries. The scanned
    arrays read 1.12 at 16, within reach of the dedicated cache, and allocate 0.4 KB against its 370 KB - a miss in
    `LruCache` allocates a node, a miss in the arrays overwrites a slot - and then 17.47 at 1,024, where every call
    scans the capacity.

- **Lowest common ancestors under one contract (2026-12-09).** `PreOrderLowestCommonAncestor` answered the question
  alone and under no contract, hard-wired to a segment tree over a pre-order tour. Built:
  - *Contract.* `ILowestCommonAncestors` (`Capabilities/Ancestry/`): `Count` and `Find` over dense node ids, with the
    laws that `Find` is symmetric, a node is its own ancestor, and the answer is an ancestor of both that no child of
    it is. `PreOrderLowestCommonAncestor` states it, and shares its parent positions with the general arm.
  - *Arms.* General: `TourAncestors<TRangeMinimum>`, the same technique - the least parent position over a stretch of
    the tour is the ancestor's - with the range minimum injected, so the range-query family's sparse table (O(1) a
    query after O(n log n)) and bottom-up segment tree (O(log n) after O(n)) become configurations. Dedicated:
    `JumpPointerAncestors`, binary lifting, each node's ancestor at every power-of-two distance. Problem-minimal:
    `ClimbingAncestors`, parent and depth, the deeper node raised and then both a level at a time. The depths the
    climbing arms and the consumer read come from the internal `TourDepths`.
  - *Consumer.* `AncestryReadings` (`Algorithms/Graphs/Dags/Trees/Ancestry/`): each node pair's path length, the two
    depths less twice their ancestor's.
  - *Verification.* `LowestCommonAncestorsContractTests` over five configurations - the tour over the sparse table and
    over the bottom-up segment tree, the hard-wired tour, the jump pointers and the climb - on a hand-derived sample,
    every pair of a seeded random tree against a climb of the parent array, and a chain. Seven mutations were each killed: the jump pointers lifting without their lowest bit, rising together where they should hold, and one table level short; the climb raising only one node; the tour's range reaching back to the earlier node; the depths one short; and the reading subtracting the ancestor's depth once.
  - *Benchmarks.* `LowestCommonAncestorBenchmarks`: one pair per node over a shallow random tree and a chain of 1,000
    and 10,000 nodes, every arm prepared from the tour and answering through `AncestryReadings`, against the hard-wired
    tour. Its use-only twin, `LowestCommonAncestorUseBenchmarks` (§17.10, "use-only twins for the two border
    classes"), prepares every arm in setup, so the build-and-use rows less the twin's are each structure's preparation.
  - *Records.* Tour over any range minimum to the hard-wired tour: fixes the segment tree, removing the delegate that
    builds it and nothing else. Tour to jump pointers: drops the tour and the range structure for the parent relation
    tabled at powers of two. Jump pointers to the climb: drops the table and pays a level a step.
  - *Measured, one pass (2026-12-09, run 14).* Ratios to the hard-wired tour, one pair per node, over a random tree
    and a chain of 1,000 and 10,000 nodes. The hard-wired arm is the slowest of the tour's configurations: the same
    technique reads 0.13, 0.19, 0.15 and 0.11 over the sparse table and 0.42, 0.55, 0.47 and 0.46 over the bottom-up
    segment tree. What the hard-wired arm fixed was its component, the recursive segment tree, and the generic arm
    over the other two components beats it - the component in the slot decides, not whether the slot is open. The
    jump pointers read 0.16, 0.25, 0.34 and 0.36; the climb reads 0.06 and 0.14 on the shallow random tree, the
    fastest arm there, and 5.27 and 26.97 on the chain, where every pair climbs its depth. Allocation orders the arms
    the other way: a call that prepares and answers allocates 157 KB over the climb at 10,000 nodes, 196 KB over the
    bottom-up segment tree, 274 KB over the hard-wired tour, and 640 and 667 KB over the sparse table and jump
    pointers, each a table of logarithmic height - the reading's own depths and answers included, so these are not
    what each structure holds (§21.14).
  - *The same component injected (2026-12-09, run 21).* A sixth configuration runs the general tour over the very
    recursive segment tree the hard-wired arm fixes. It reads 1.00, 0.97, 0.99 and 1.01 against the hard-wired tour,
    with the same allocation: injecting the component through a type argument and a build delegate costs nothing
    measurable, so the hard-wired arm's whole deficit - 2 to 9 times against the other two components, which this pass
    reproduced within a few percent - is the component it chose, not the hard-wiring.
  - *Reproduced, and separated by stage (run 32, §21.18).* Used alone, every arm prepared in setup
    (`LowestCommonAncestorUseBenchmarks`), the hard-wired tour is still the slowest tour, its preparation 3 to 10
    percent of its time, so its deficit is the recursive tree's queries; the injected recursive tree reads 0.99 to
    1.05, the sparse table 0.05 to 0.08, its O(n log n) build half to three quarters of what it costs built and used,
    and the climb 0.06 and 0.16 on the random tree, its lead and its chain's 27-fold loss both its queries.
    *Correction:* the bottom-up segment tree on a chain of 1,000 nodes reads 0.17 to 0.24 built and used and 0.18
    alone, not the 0.47 above; the other three workloads read again.
  - *Retained (§21.19).* What each structure holds at 10,000 nodes, beyond the shared tour and pairs: the climb and the
    bottom-up segment tree 80 KB, the hard-wired tour and the injected recursive tree 160 KB each, the sparse table
    575 KB, the jump pointers 601 KB - the allocation figures' order at half their size or less.

- **Least-frequently-used eviction given its composed, general and minimal arms (2026-12-09).** The LRU entry's gap,
  repeated for the other rule `PolicyCache` could not express: `LfuCache` hard-wires frequency buckets with nothing to
  compare against. Built:
  - *Arms.* Composed: `LfuEvictionPolicy`, the dedicated cache's own `HashMap`s and `DoublyLinkedList` buckets behind
    the policy interface, the victim search moving up to the next count that holds a key when a removal empties the
    least. General: `RankedLfuPolicy<TKey, TRanks>`, each key ranked by its use count and then its last use's tick in
    an injected `IRemovableOrderedSet<(long Count, long Tick)>`, the victim the least rank. Problem-minimal:
    `ScanLfuCache`, parallel arrays of keys, values, counts and ticks.
  - *Verification.* `LfuCacheContractTests` over five configurations - ranks in an AVL tree and in a skip list, the
    bucket policy, `LfuCache` and the scanned arrays - holds each to a frequency model under a seeded stream of sets and
    reads, with an often-used key outlasting a newer rare one and a capacity below one refused;
    `PolicyCacheLifecycleTests` holds both policies to the lifecycle law under removals. Seven mutations were each killed: the buckets leaving a used key's count unraised, an insert leaving a stale least count, and the victim search never moving the least count up (by hanging); the ranked policy leaving a used key's count unraised and naming the greatest rank; the scanned arrays breaking a tie toward the most recent and not counting a use.
  - *Benchmarks.* `LfuCacheImplementationBenchmarks`: the LRU experiment's trace shape and capacities, every arm
    through `CacheReadings` against `LfuCache`.
  - *Records.* As for LRU: the bucket policy to `LfuCache` fuses two maps into one; the ranked policy to the buckets
    trades an O(log n) rerank for an O(1) move to the next count's list, which needs the knowledge that a use raises a
    count by exactly one; the scanned arrays remove every structure.
  - *Measured, one pass (2026-12-09, run 15).* Ratios to `LfuCache` at capacities 16 and 1,024. At 16 the dedicated
    cache is the slowest of the three O(1)-or-better designs and allocates the most - 6.7 MB for 50,000 requests,
    against 370 KB for `LruCache` on the same trace - because each key reaching a count no key held before gets a new
    bucket list, and in a small cache the hot keys climb counts without end. The bucket policy reads 1.06 there, the
    ranked policy 1.86 over the AVL tree and 3.26 over the skip list while allocating less than the dedicated cache
    (2.7 and 3.9 MB), and the scanned arrays 0.27 with 0.5 KB - four times faster than the dedicated cache, the
    largest win a problem-minimal arm has shown. At 1,024 the order returns to the LRU experiment's: the bucket policy
    1.32, the ranks 8.05 and 11.59, the scanned arrays 13.41.

- **Expiring sets given a general and a minimal arm, a consumer and a benchmark (2026-12-09).** `IExpiringSet` had the
  queue of lives and the TTL cache's set, held by one test class that looped over the two and a model test of the
  first alone, and nothing measured. Built:
  - *Arms.* General: `OrderedExpirySet<TKey, TLives>`, each key's current life an (expiry, sequence) pair in an
    injected `IRemovableOrderedSet`, replaced when the life starts again, a count deleting the least lives while they
    have ended - it needs nothing of the lifetime's shape. Problem-minimal: `ScanExpiringSet`, keys and expiries in a
    scanned list. `ExpiringSet`, the dedicated arm, is what a fixed lifetime allows: lives end in the order they start,
    so a queue replaces the ordered set and a replaced life can wait in it.
  - *Consumer.* `ExpiryReadings` with `ExpiryCommand` (`Mechanisms/Timed/`, since the Algorithms tier may not read
    Mechanisms): a script of sets, renewals and counts replayed through any expiring set (LC 1797).
  - *Verification.* `ExpiringSetLawTests` over five configurations - lives in an AVL tree and in a skip list, the TTL
    cache's set, the queue of lives and the scanned list - holds each to a lifetime model under a seeded script, with a
    renewal restarting a life and a backward time refused; it replaces the looping test class and the single-arm model
    test. The time-backwards message the deadline queues and the queue of lives each declared now lives in
    `TimedConstants`. Six mutations were each killed: the ordered set keeping an ended life a tick longer, leaving a key's old life beside its new one and renewing a life at its end; the scanned list keeping an ended life a tick longer and adding a second entry for a key; and the reading answering zero to every count.
  - *Benchmarks.* `ExpiringSetImplementationBenchmarks`: 50,000 seeded commands over 2,000 keys, time advancing up to
    two units a command, at lifetimes 8 and 1,024, every arm through `ExpiryReadings` against the queue of lives.
  - *Records.* Lives in an ordered set to the queue of lives: adds the knowledge that one fixed lifetime makes start
    order expiry order, replacing O(log n) ordered deletes with O(1) queue steps and leaving replaced lives to be
    skipped. The scanned list removes every structure and pays the live keys a call.
  - *Measured, one pass (2026-12-09, run 16).* Ratios to the queue of lives at lifetimes 8 and 1,024. At 8, where few
    keys live at once, the scanned list is the fastest arm, 0.95; the TTL cache's set reads 1.94, lives in the AVL tree
    2.16 and in the skip list 3.45. At 1,024 the queue of lives leads by more: the TTL cache's set 2.59, the AVL tree
    3.29, the skip list 4.12 and the scanned list 8.28. The ordered sets allocate four times the queue's memory, a node
    per life. The scanned list allocated 1.7 MB in both rows, which nothing in its design needs: each count's
    `RemoveAll` captured `now` in a new closure. Its count now compacts the list in place.
  - *Measured again after the fix (2026-12-09, run 17).* The scanned list reads 0.80 at lifetime 8, faster than
    before, and allocates 322 KB, the queue of lives' own amount, where it had allocated 1.7 MB; at 1,024 it reads 9.12.
    The other arms held their ratios within three percent.
  - *Lives in any deadline queue (2026-12-09).* `QueueExpirySet<TKey, TLives>` keeps each key's current expiry in a
    hash map and one queued life per start in any `IDeadlineQueue`, the key itself the queued item: a taken key goes
    only when its current expiry has also arrived, and expiries never move earlier, so the stale life a renewal leaves
    is skipped without the recorded expiry `TtlSet`'s cache compares. The deadline family's arms become expiring-set
    configurations - the binary heap, the bucketed ring with a horizon of one life, the priority queue over a pairing
    heap and the scan - in the law suite, and the heap, the ring and the scan in the benchmark. Three mutations were
    each killed: the purge dropping renewed keys, a renewal reviving a lapsed key, and a life one unit short.
    Measured (run 29, 2026-12-09), against the queue of lives at lifetimes 8 and 1,024: over the binary heap the
    general arm reads 1.48 and 2.46 where `TtlSet`, the same heap inside a TTL cache with a value map and a recorded
    life per entry, reads 1.79 and 2.53 - the cache's layers cost 17 percent at the short lifetime and nothing at the
    long one. The bucketed ring reads 1.80 and then 1.78, the best queue at 1,024, where a heap pays O(log n) for each
    of many pending lives and the ring O(1). The scanned deadline queue reads 1.43 at 8, few lives pending, and 17.08
    at 1,024. The scanned list stays the fastest arm at 8, 0.70, and the queue of lives the fastest at 1,024.

- **Deadline schedules given a general and a minimal arm, a consumer and a benchmark (2026-12-09).** `IDeadlineQueue` had
  the binary heap and the ring of buckets, each tested alone, and nothing measured. Built:
  - *Arms.* General: `PriorityDeadlineQueue<TItem, TQueue>`, the entries `DeadlineQueue` keeps in the library's binary
    heap kept in any injected `IPriorityQueue` under the same `DeadlineOrder`, so the priority-queue family's pairing,
    skew and binomial heaps become configurations; `DeadlineQueue` is this arm with the heap fixed. Problem-minimal:
    `ScanDeadlineQueue`, a list appended to and scanned for the earliest deadline. `BucketedDeadlineQueue` stays the
    dedicated arm: a bounded horizon lets a ring of one bucket per moment replace the ordering altogether.
  - *Consumer.* `DeadlineReadings` (`Mechanisms/Timed/`): a timer service, every timer due at a schedule's moment
    firing before it, the rest at the latest deadline.
  - *Verification.* `DeadlineQueueLawTests` over six configurations - the three heaps through the general arm, the
    fixed binary heap, the buckets and the scanned list - holds each to an earliest-due model under a seeded script,
    deadlines within the horizon, with equal deadlines taken in scheduling order and a backward time refused.
    Four of five mutations were each killed: the general arm and the scanned list each taking an item a moment before it is due, the general arm breaking ties against scheduling order, and the scanned list taking the later of two equal deadlines. The fifth, the reading firing due timers after each schedule rather than before, survived and is equivalent: no timer is due before its moment, so either order fires the timers in deadline order, and it changes only how many the queue holds, which is what the benchmark measures. The scanned expiring set's in-place count was mutated too (an ended life kept a tick) and killed.
  - *Benchmarks.* `DeadlineQueueImplementationBenchmarks`: 50,000 seeded timers at horizons 16 and 1,024, every arm
    through `DeadlineReadings` against the fixed binary heap.
  - *Records.* Any priority queue to the fixed binary heap: fixes the component, nothing else. Binary heap to the
    buckets: adds the knowledge that every deadline lies within a bounded horizon, replacing O(log n) ordering with a
    ring swept in time order. The scanned list removes every structure and pays the pending timers a take.
  - *Measured, one pass (2026-12-09, run 17).* Ratios to the fixed binary heap at horizons 16 and 1,024. The ring of
    buckets, the dedicated arm, reads 0.63 and 0.38 - the one design here whose cost does not grow with the horizon.
    Through the general arm the skew heap reads 0.96, faster than the binary heap at the short horizon, and the
    pairing heap 1.03, both 1.22 to 1.26 at the long one and each allocating 2.9 MB against the array heap's 0.5 MB,
    a node per entry; the binomial heap reads 1.34 and 2.71. The scanned list reads 0.88 at 16, where few timers are
    pending, and 7.68 at 1,024.
  - *Reproduced (run 31, §21.17).* `BinaryHeapEntries`, the general queue over the baseline's own heap, reads 1.01
    at horizon 16 and 1.03 to 1.05 at 1,024, the baseline moving within 2 percent: the composition boundary costs
    3 to 5 percent at the long horizon and is level at the short one. Net of it, the skew heap's lead at 16 (0.89 to
    0.93) is the heap's own, and the pairing heap (1.02 to 1.06) is level.

- **Bounded deques and queues given a general arm, consumers and benchmarks (2026-12-09).** `IBoundedDeque` had one
  implementation, the fixed-capacity circular buffer, and no contract suite; `IBoundedQueue` had the fixed array and the
  bounded deque restricted to it. Built:
  - *Arms.* `CappedDeque<Element, TDeque>` and `CappedQueue<Element, TQueue>`: any deque or queue with a count cap that
    refuses a push once it holds the capacity, so the circular buffer, the two stacks, the blocks, the linked list and
    the shifting list become bounded deques, and the circular queue, the linked queue and the two stacks restricted to
    a queue become bounded queues. The fixed arrays are the dedicated arms: knowing the bound, they allocate exactly
    that much once and never grow.
  - *Consumers.* `BoundedDequeReadings` (`Algorithms/Sequences/SlidingWindow/`): each window's maximum (LC 239) by the
    monotonic deque of positions, the expired position leaving before the new one enters so a deque bounded to the
    window's width suffices; `BoundedQueueReadings`: the moving average of a stream (LC 346), a full window giving up
    its oldest value first.
  - *Verification.* `BoundedDequeContractTests`, new, over six configurations - the fixed array and the five capped
    deques - against a list model under seeded scripts at both ends, refusals checked at the capacity; the existing
    `BoundedQueueContractTests` gains the three capped queues. Six mutations were each killed: the capped deque and the capped queue each admitting one more than the capacity, the capped deque's front push ignoring the cap, the window maxima popping the larger value and dropping an expired position a step late, and the moving average never giving up its oldest value.
  - *Benchmarks.* `BoundedDequeImplementationBenchmarks` (window maxima) and `BoundedQueueImplementationBenchmarks`
    (moving averages), 100,000 seeded values at windows 8 and 1,024, against the fixed arrays.
  - *Records.* Any deque or queue with a cap to the fixed array: adds the bound, so the storage is allocated once at
    exactly the capacity and the cap is the array's own length.
  - *Measured, one pass (2026-12-09, run 18).* Window maxima, ratios to the fixed array at widths 8 and 1,024: the
    capped circular buffer 1.20 and 1.21, the shifting list 1.14 and 1.20, the two stacks 1.40 and 1.24, the blocks
    1.82 and 1.57 and the linked list 1.62 and 1.58 - those two allocating 4.2 and 4.3 MB at width 8 against the
    array's 391 KB, a block or node for pushes the array writes in place. Moving averages, at windows 8 and 1,024: the
    fixed-array deque restricted to a queue 1.14 and 1.12, the capped circular queue 1.30 and 1.24, the two stacks 2.14
    and 1.74, and the linked queue 6.60 and 2.41 with five times the memory. Knowing the bound pays 12 to 30 percent
    over the cheapest capped arm, and nothing in memory against the array-backed ones: the cap's cost is the growable
    structure's indirection, not its allocation.

- **The Pareto frontier under one contract (2026-12-09).** `ParetoFrontier` answered alone and under no contract, a
  list scanned under any partial order. Built:
  - *Contract.* `IParetoFrontier` (`Capabilities/Frontiers/`): `Count`, `TryAdd` and `HasCandidate`, with the law that
    an offer enters exactly when no held candidate dominates or equals it and drops what it dominates. Removal stays
    off the contract: it restores nothing the removed candidate had dominated.
  - *Arms.* General, and problem-minimal too: `ParetoFrontier`, which states the contract, compares an arrival with
    every resident under an order it knows nothing about. Dedicated: `StaircaseFrontier`, for two minimized
    objectives - with the order fixed, the frontier sorted by X has strictly falling Y, so a binary search finds the
    one point that could dominate an arrival and the points it dominates are one run after it. `MinimizeBothOrder`,
    the order both are measured under, moves from the frontier tests into the library.
  - *Consumer.* `ParetoReadings` (`Algorithms/Associative/`): a skyline's size after each arrival of a stream.
  - *Verification.* `ParetoFrontierContractTests` over both arms against a brute-force skyline of a seeded stream with
    repeats, with equal and dominated points refused. Six mutations were each killed: the staircase admitting a point its predecessor ties in Y, keeping a stair on the arrival's own X, stopping its dropped run one stair short, and searching past an equal X; the order requiring strictness in both objectives; and the reading reporting each size before the offer.
  - *Benchmarks.* `ParetoFrontierImplementationBenchmarks`: 1,000 and 10,000 seeded points, independent and
    anti-correlated, through `ParetoReadings` against the scanned list.
  - *Records.* Scanned list under any order to the staircase: adds the knowledge that the order is the product of two
    totally ordered objectives, so a sort by one orders the frontier by the other, replacing a comparison with every
    resident by a binary search.
  - *Measured, two passes (2026-12-09, runs 19 and 20).* Ratios to the scanned list, independent points then
    anti-correlated, at 1,000 and 10,000 points. The first pass read the staircase at 0.48 and 0.69 on independent
    points and allocating an eighth of the list's memory - but the list's drop of dominated residents was a
    `RemoveAll` whose closure captured each offer, the expiring set's accident again. With the drop compacting in
    place, the second pass reads the two arms level on independent points, 0.79 and 1.03, each allocating only its
    output: a skyline of a few dozen points is as cheap to scan as to search. On anti-correlated points, where the
    skyline holds a large share of the stream, the staircase reads 0.13 and 0.05 - twenty times faster at 10,000, the
    binary search against a scan of every resident. The specialization's win is the workload's shape, not its size.

- **Ordered sets given a minimal arm, a consumer and a benchmark of their own (2026-12-09).** `IRemovableOrderedSet`
  had five search structures under one contract suite - the unbalanced tree, the AVL tree over a runtime comparer and
  over a struct comparer, the treap, the skip list, the order-statistic treap - and was measured only inside the
  caches, the expiring sets and the order statistics. Built:
  - *Arm.* Problem-minimal: `SortedArraySet`, the members in one sorted list, membership a binary search, the extremes
    its ends, an insertion or deletion a shift - no node, link or balance.
  - *Correction (2026-12-09).* The arm was first built as a second `SortedArraySet`, in `Sequences/Arrays`, beside the
    order-statistic set's contiguous arm in `Sequences/Sorted` - the same sorted list and binary search, which
    already states `IRemovableOrderedSet` through `IOrderStatisticSet` and takes any comparer. The copy, its tests
    and its waivers are removed; the suite, the consumer test, the benchmark and the allocation family use the
    existing class, and its own mutations are proved against the ordered-set suite. Run 22's sorted-array
    figures below were taken on the copy; run 26's, after them, on the existing class.
  - *Consumer.* `OrderedSetReadings` (`Algorithms/Associative/`): the spread between the least and greatest held value
    after each insertion or deletion of a stream (LC 2034's extremes).
  - *Verification.* The sorted array joins the removable ordered-set suite against its sorted-set model, and the
    existing configurations gained their summaries. Six mutations were each killed: the sorted array admitting a duplicate, inserting at the front, deleting its first member and reading its first member as the maximum; and the reading never deleting and taking the greatest value from itself.
  - *Benchmarks.* `OrderedSetImplementationBenchmarks`: 1,000 and 10,000 seeded operations, two in three insertions,
    values random and ascending (`InsertionOrder`), every removable arm through `OrderedSetReadings` against the AVL
    tree.
  - *Records.* A balanced search tree to the sorted array: drops every node and the balance, trading O(log n) changes
    for O(n) shifts over contiguous memory.
  - *Measured, one pass (2026-12-09, run 22).* Ratios to the AVL tree, random then ascending insertions, at 1,000 and
    10,000 operations. The struct comparer costs nothing: 1.01, 0.98 and 0.99 (its 0.70 at 1,000 ascending sits on a
    baseline row with a 13.5 percent error). The unbalanced tree beats the AVL tree on random values, 0.69 and 0.77 -
    no rebalancing to pay for - and becomes a list on ascending ones, 9.95 and then 86.03. The sorted array is the
    fastest arm at 1,000, 0.65 random and 0.24 ascending, holding a third of the trees' memory with no node at all,
    and at 10,000 its shifts read 2.66 and 2.79; the treap reads 1.42 random and 0.84 ascending, the skip list 1.95
    and 2.26 with 1.6 times the memory. Balance pays only against the order that defeats its absence, and the array's
    contiguity pays until the shifts outgrow it.
  - *Measured again (run 26, 2026-12-09), on the existing class; the pass overlapped a test run and several rows
    carry errors of 10 to 17 percent.* The sorted array reads 0.84 random and 0.33 ascending at 1,000 and 1.80 and
    1.42 at 10,000 - run 22's verdict, fastest at 1,000 and overtaken at 10,000, at magnitudes neither pass pins down
    alone. The rest keep run 22's order: the unbalanced tree 0.67 and 0.76 random against 12.96 and 68.28 ascending,
    the treap 0.63 to 1.20, the skip list 1.71 to 2.57.

- **Unweighted graph representations under one walk (2026-12-09).** The weighted graph had two representations measured
  under Kruskal and Prim; the unweighted graph had the node graph and nothing to compare it with under `ISuccessors`.
  Built:
  - *Arms*, each an `ISuccessors<int, TChildren>` over dense vertex ids: `NodeSuccessors` with `NeighborChildren`, the
    `AdjacencyNode` graph read through each neighbor's Id - a pointer chase per child; `AdjacencyArraySuccessors`, one
    int array per vertex; `CompressedSuccessors`, the dedicated form for a graph that will not change - every target
    end to end and each vertex's offset, a run found in two reads; `SortedEdgeSuccessors`, the problem-minimal form -
    the edge list itself sorted by source, a run found by binary search, no offset per vertex; and
    `BitMatrixSuccessors` with `BitRowChildren`, one bit per vertex pair, a vertex's successors counted and selected
    across its whole row. The array forms read the existing `OffsetChildren` slice.
  - *Consumer.* `HopDistanceReadings` (`Algorithms/Graphs/Walking/`): each vertex's distance in edges from a source, by
    breadth-first search.
  - *Verification.* `UnweightedRepresentationLawTests` over all five, built from one seeded simple graph: every
    vertex's successors are its edges' targets in any order, and the hop distances from every source agree with a
    search over the edge list itself. Six mutations were each killed: the compressed offsets never summed, the sorted edges' search running past a vertex's run, the bit row selecting by shifting rather than clearing, the matrix taking an edge's bit from its word index, the node graph reading a child's position for its Id, and the reading never advancing a distance.
  - *Benchmarks.* `GraphRepresentationBenchmarks`: a seeded simple digraph of eight edges a vertex at 1,000 and 10,000
    vertices, each representation built and walked inside the timed call, against the arrays per vertex.
  - *Records.* Arrays per vertex to compressed runs: adds that the graph is fixed, laying every run into one array.
    Compressed runs to the sorted edge list: drops the offsets for a binary search. Arrays to the bit matrix: trades
    space linear in the edges for space quadratic in the vertices and O(1) edge tests.
  - *Measured, one pass (2026-12-09, run 23).* Ratios to the arrays per vertex, each representation built and walked,
    at 1,000 and 10,000 vertices. The compressed runs read 0.49 and 0.59 and allocate a fifth of the arrays' memory
    (51 KB against 238 KB at 1,000): one array of targets and one of offsets, where the arrays keep an object per
    vertex. The node graph reads 1.14 and 1.19, a pointer per child. The bit matrix reads 1.84 at 1,000 while
    allocating less than the arrays (137 KB), and 7.37 at 10,000 with 12.4 MB - the square of the vertex count. The sorted edge list reads
    8.06 and 7.06: its build is a stable comparison sort of the edges, allocating as it goes, where the compressed
    runs count in one pass, and each vertex then pays a binary search for its run. The minimal storage is not the
    minimal work.
  - *The walk alone (2026-12-09, run 24).* `GraphWalkBenchmarks` builds each representation in setup and times only
    the walk. The compressed runs walk level with the arrays, 1.05 and 0.94: their advantage above is the build - one
    counting pass into two arrays against a list per vertex copied to an array - and the memory, not the reading. The
    node graph walks at 1.50 and 1.42, a larger share of its cost than the build-and-walk rows showed; the sorted edge
    list at 10.30 and 6.54, two binary searches a vertex against one offset read, so its cost is the walk as much as
    the sort; and the bit matrix at 10.34 and 21.20, each vertex scanning its whole row.
  - *Retained (§21.19).* Built in setup, the compressed runs hold 0.55 of the arrays' memory at both sizes (360 KB
    against 660 KB at 10,000), not the fifth allocation read; the build garbage of a list per vertex made that gap.
    The bit matrix, allocating less than the arrays at 1,000, holds twice what they hold.

- **Sliding-window limiters under one contract (2026-12-09).** `SlidingWindowLimiter`, a ring of per-moment slots, and
  `SlidingWindowLogLimiter<TLog>`, the admission moments in any bounded queue, enforce the same rule at opposite costs -
  their comments said so - but stood under no shared contract and were never measured against each other. Built:
  - *Contract.* `ISlidingWindowLimiter`: `TryAdmit`, with the law that a request is admitted exactly when fewer than
    the limit admissions lie in (now - window, now], and a backward time refused. Both limiters state it; the token
    bucket, a different rule, stays apart.
  - *Configurations.* The ring, which knows the window's length, and the log - the general arm - in the fixed-array
    queue, in the bounded deque restricted to a queue, and in the linked queue with a cap.
  - *Consumer.* `RateLimitReadings` (`Mechanisms/RateLimiters/`): each request's admission, a stream replayed.
  - *Verification.* `SlidingWindowLimiterLawTests` over the four configurations against a list model of the rule, at
    seeded limits and window lengths. Three mutations were each killed by the law suite and the reading alone: the
    ring admitting one past the limit, the log keeping a moment exactly one window old, and the reading admitting
    every request.
  - *Benchmarks.* `SlidingWindowLimiterBenchmarks`: 50,000 seeded requests, a few to a moment, at the tradeoff's two
    corners (`LimiterShape`) - a window of 16 with a limit of 1,024 and a window of 4,096 with a limit of 16 - against
    the ring.
  - *Records.* The log to the ring: replaces moments held per admission with a count held per moment, trading O(limit)
    memory and amortized O(1) decisions for O(window) of each. Measured (run 25, 2026-12-09), against the ring:
    at a window of 16 with a limit of 1,024 the fixed-array and bounded-deque logs run at 0.69 (553 and 548 us
    to 800 us), and the linked queue with a cap ties at 1.01 while allocating 1.6 MB to the others' 50 KB, a
    node per admission spending what dropping the sum saved. At a window of 4,096 with a limit of 16 the ring
    takes 95.7 ms to the logs' 93-109 us, about a thousandth: 50,000 requests each summing 4,096 slots, 0.47 ns
    a slot, the O(window) decision its comment states. There the bounded deque runs 1.18 times the fixed array,
    its two-ended indexing the whole difference. What the ring loses is the sum, not the slots: a ring that
    kept a running total, dropping each slot as its moment left the window, would decide in amortized O(1)
    and is the arm this measurement asks for next.
  - *The running total (2026-12-09).* Built as asked: `RunningTotalRingLimiter`, the ring's slots with the window's
    admissions held as a total - moving time on clears the slots of the moments that left the window, at most a
    window of them, and takes their admissions off. It joins the law suite and the benchmark; three mutations were
    each killed: a total that never expires, one that never counts, and a clearing one moment short. Measured (run 27,
    2026-12-09): at a window of 16 with a limit of 1,024 it is the fastest arm, 0.33 of the summing ring against the
    logs' 0.70 and 0.74 - the sum was most of the ring's cost even across 16 slots. At a window of 4,096 with a limit
    of 16 it takes 170 us to the summing ring's 111.6 ms, but 1.5 to 1.7 times the logs' 98 to 116 us: it still
    clears a slot for every moment time moves on, where a log of 16 admissions touches only what it holds.

- **Smallest-free allocation over any released-number container (2026-12-09).** `SmallestFreeAllocator` and
  `BoundedAllocator` both fix the library's binary heap for the numbers released below the counter, beside a flag
  array; the rule never needed that heap, only a minimum, and it was never measured against another container or
  against no container at all. Built:
  - *Contract.* `IAllocator<int>`, already stated by both: an allocation hands out the smallest number not held, from
    the first upward; a release succeeds exactly for a number issued and still held.
  - *Configurations.* The dedicated allocator; the bounded one; `QueueSmallestFreeAllocator<TQueue>`, the general
    arm over any minimum-first `IPriorityQueue<int, MinHeapOrder<int>>` - the library's binary heap, so the arm's
    boundary is measured over the dedicated allocator's own component, and the int-specialized, pairing, skew,
    binomial and leftist heaps; `OrderedSmallestFreeAllocator<TSet>`, over any `IRemovableOrderedSet<int>`, whose
    membership answers the released question so it keeps no flags - the AVL tree, treap, skip list, sorted array and
    unbalanced search tree; and `ScanSmallestFreeAllocator`, the problem-minimal arm, one held flag a number and a
    scan from the first for the lowest clear one, O(held) an allocation with no container at all.
  - *Consumer.* `AllocationReadings` (`Mechanisms/Allocation/`): LC 1845's seat manager, a script of reservations and
    releases replayed, the reserved numbers answered in order.
  - *Verification.* `SmallestFreeAllocatorLawTests` over thirteen configurations against a sorted-set model, at seeded
    first numbers with releases of held, released and never-issued numbers. Four mutations were each killed: the
    queue arm accepting a double release, the ordered arm leaving the minimum in the set, the scan's release keeping
    the hold, and the reading dropping its reservations.
  - *Benchmarks.* `SmallestFreeAllocatorBenchmarks`: a 65,536-step seeded script at 32 and 2,048 seats - every seat
    reserved, then rounds that leave every seat held between them - under two release patterns
    (`AllocationShape`): one seat released and reserved straight back, which keeps the container all but empty and
    makes the scan's walk to the hole the whole cost, and half the seats released at once, which fills it. Against
    the dedicated allocator: the bounded one, the queue arm over the same heap, the int-specialized heap and the
    pairing heap, the ordered arm over the AVL tree and the sorted array, and the scan.
  - *Records.* The queue arm over the same heap to the dedicated allocator: the boundary alone. The ordered arm:
    flags traded for membership queries. The scan: every container traded for a walk.
  - *Measured, one pass (run 26, 2026-12-09; its first half overlapped a test run).* Ratios to the dedicated
    allocator at 32 and 2,048 seats, one hole and then half released. The bounded allocator and the general arm over
    the same binary heap run level with it, 0.92 to 1.04: the queue boundary costs nothing measurable. The
    int-specialized heap is the fastest container arm everywhere, 0.64 to 0.81 - specializing the component pays
    where abstracting over it cost nothing. The pairing heap reads 1.17 to 1.59 and the AVL tree 1.55 to 2.32, both
    allocating 3.5 times the memory, a node per release; the sorted array 1.22 to 1.89 at the heaps' memory. The
    scan's cost is the walk to the lowest hole: 2.54 at 32 seats with one hole and 41.7 at 2,048, yet with half of
    32 seats released it is the fastest arm of all, 0.53 - a walk over 32 flags beats a heap's pops - and 5.25 at
    2,048.
  - *Reproduced (runs 30, 34 and 36; §21.16, §21.20, §21.22).* The queue boundary is not free after all. Over the
    dedicated allocator's own heap, the general arm is dearer in fifteen of eighteen readings from three sessions: by
    5 to 10 percent at 32 held with one hole in all six, and by about a tenth at the median at 32 half released. It
    reads level at 2,048 with one hole. The int-specialized heap stays the fastest container arm.

- **Contiguous allocation scanned, searched and replayed (2026-12-09).** `FirstFitContiguousAllocator` and
  `BestFitContiguousAllocator` share one list of free runs, scanned on every request, and were checked against a
  model but never measured. Built:
  - *Contract.* `IContiguousAllocator`, already stated by both, with its selection rule as each arm's own law.
  - *Configurations.* First-fit over the run list, and `CellScanContiguousAllocator`, its problem-minimal arm - one
    held flag per identity and one length per start, a request walking the flags for the first free stretch long
    enough, which is first-fit's own start; best-fit over the run list, and `SizeIndexedBestFitAllocator<TBySize>`,
    the general arm - each free run's length and start packed into a long in any `IOrderStatisticSet<long>`, the
    best run the member at the rank of (length, 0), with boundary tags finding a release's free neighbours in O(1) -
    over the order-statistic treap and the sorted array.
  - *Consumer.* `ContiguousReadings` (`Mechanisms/Allocation/`): LC 2502's memory allocator, requests stamped with
    an owner and frees of every run an owner holds, the starts, refusals and freed units answered.
  - *Verification.* The differential model test became `ContiguousAllocatorLawTests`, its seeds kept, over the five
    configurations at two universes, each against its own rule. Five mutations were each killed: the cell scan
    counting held cells, its release ignoring the length, the size index skipping runs of exactly the length asked,
    the merge dropping the following run, and the reading counting only an owner's last run.
  - *Benchmarks.* `ContiguousAllocatorBenchmarks`: 20,000 seeded steps, one owner per eight identities so demand
    passes capacity, at 1,024 and 16,384 identities under small runs and under small runs with one in sixteen
    large (`RunLengthShape`), against first-fit over the run list. The two rules hand out different starts, so
    `ArmAgreement` lists the class among the benchmarks whose arms answer differently by design, and its own harness
    holds the arms of each rule to one another.
  - *Records.* The cell scan to the run list: drops the runs for a walk over every cell. The size index to the run
    list: trades a scan of every run for two searches.
  - *Measured, one pass (run 27, 2026-12-09).* Against first-fit over the run list, at 1,024 and 16,384 identities,
    small runs then mixed. The cell scan reads 4.34 and 4.09, then 17.40 and 23.57: the walk over every cell grows
    with the universe where the run list grows only with its fragments. Within best-fit, whose arms answer alike, the
    size index over the sorted array is the fastest arm - 0.87 and 0.82 of the run list at 1,024, 0.56 and 0.61 at
    16,384, where it also beats first-fit at 0.61 - and over the treap 1.37 and 1.35 at 1,024, with 2.2 times the
    memory in nodes, drawing level at 16,384, 1.00 and 0.97. The contiguous array that lost to balanced trees as an
    ordered set at 10,000 members wins here, because a size index holds only the free runs, never more than half
    the identities.

- **Generational arenas under one contract (2026-12-09).** `GenerationalArena` already took its slot allocator as a
  type argument and `DenseGenerationalArena` packed its values behind one, but the two shared a surface - insert, read,
  write, remove and test by handle - under no contract, and neither had been measured. Built:
  - *Contract.* `IGenerationalArena<Element>`: a handle resolves exactly while its value is held, reads what was last
    written through it, goes stale for good at its removal even once its slot is reused, and resolves in no other
    arena. Which slot a value occupies is each arena's own choice. Both arenas state it, and share the generation
    rule through `ArenaGenerations`, which replaced the general arena's copy of it.
  - *Configurations.* The general arena over three growable slot allocators - the smallest-free allocator, its
    general arm over the int heap and the scanned flags, so the allocation family's arms become arena
    configurations - the dense arena, and `FreeListArena`, the dedicated arm: no allocator and no occupancy flags,
    one array holding the next free slot or a held marker, an insertion popping the most recently freed slot.
  - *Consumer.* `ArenaReadings` (`Mechanisms/Allocation/Arenas/`): an entity store's churn, spawns and despawns with
    one live entity read and rewritten each step, answered as a checksum every arm must agree on.
  - *Verification.* `GenerationalArenaLawTests` over the five configurations against a dictionary model of live and
    stale handles. Five mutations were each killed: the free list keeping a removed slot's generation, never reusing
    a freed slot, and resolving a handle at any generation; the generation rule wrapping to zero; and the reading
    despawning without swapping the last handle into place.
  - *Benchmarks.* `GenerationalArenaBenchmarks`: 100,000 seeded steps around a population of 64 and of 16,384,
    against the arena over the smallest-free allocator.
  - *Records.* The free list to the general arena: drops the allocator, its heap and the occupancy flags for one
    threaded array.
  - *Measured, one pass (run 28, 2026-12-09).* Ratios to the arena over the smallest-free allocator, at populations
    of 64 and 16,384. The free list is the fastest arm, 0.43 and 0.47 - dropping the allocator boundary, its heap and
    the occupancy flags halves the cost - for 9 percent more memory at 16,384, its threaded int per slot where the
    general arena keeps a flag. Over the int heap's general arm the arena reads 0.78 and 0.85, the allocation
    family's finding again: specializing the injected component pays. The scanned flags read 0.90 at 64 and 57.71 at
    16,384, and the dense arena, whose packed values a churn never iterates, 1.35 and 1.48 with 1.7 times the memory.

- **Contracts made exact, exhaustion refused and compositions checked (the review of 2026-12-09).** A review of
  27b7bafa3 found five places where a contract promised more, or less, than its arms and suites assumed. Each was
  confirmed against the code, then:
  - *Selection rules named.* `IAllocator` promises a free identity, while the smallest-free law suite,
    `AllocationReadings` and the allocation benchmark's agreement between arms rely on the least one.
    `ISmallestFreeAllocator` names that law, as `IAbelianGroup` and `IRightToLeftTree` name theirs: the four growable
    arms and `BoundedAllocator` state it, and the law suite and the replay ask for it. `IFirstFitContiguousAllocator`
    and `IBestFitContiguousAllocator` do the same for contiguous runs, and `ContiguousAllocatorLawTests` reads its
    model's rule from the contract an arm's type states, where each configuration had declared it beside the type.
  - *Exhaustion refused.* The growable smallest-free arms advanced an `int` counter, so from a first number of
    `int.MaxValue` the second allocation handed out `int.MinValue`. Their universe is now the first number, 0 or more,
    through `int.MaxValue`: the counter is a `long`, `TryAllocate` refuses once every number is held, and
    `SmallestFreeAllocator.Allocate` throws. A first number below 0 is refused, which keeps every offset within an `int`.
  - *Bounds stated.* `IGenerationalArena` said a removed handle stays stale and resolves only in its own arena; the
    generations wrap after `int.MaxValue - 1` reuses of a slot and the scope ids after 2^32 - 1 arenas. The contract
    states both bounds now; which stronger guarantee it should promise is the owner's question (IMPROVEMENT-WORKLIST,
    L12 owner queue).
  - *Compositions checked.* `QueueExpirySet` recorded a key's expiry before scheduling its life, so a bucketed queue
    whose horizon is shorter than the life threw and left a key counted alive with no life to end it; it schedules
    first now. It, `QueueSmallestFreeAllocator`, `OrderedSmallestFreeAllocator` and `SizeIndexedBestFitAllocator`
    refuse a component that is not empty. §21.14 states the rule.
  - *Costs follow the component.* `SizeIndexedBestFitAllocator` claimed O(log runs) whatever its set, where over the
    sorted array each insert shifts O(runs); it and the ordered smallest-free arm state their cost in their
    components' operations now. Since 2026-12-14 those statements are counted (below, "stated costs counted").
  - *Verification.* New laws over all thirteen smallest-free configurations: allocating past `int.MaxValue` refuses
    until a number is released, and a negative first number is refused; and over all five contiguous configurations,
    a type states exactly one selection rule. New per-class tests: a component that is not empty is refused, a refused
    deadline leaves the expiring set unchanged, and `Allocate` throws past the end. Eighteen mutations were each
    killed: the four exhaustion checks, the four negative-first checks, `Allocate` never throwing, the four emptiness
    checks, the expiring set recording before it schedules, and four arms stating the other rule or both.
  - *Not measured.* Each fresh allocation compares the counter once more, in every smallest-free arm alike; runs 26
    and 28, which measured those arms and the arenas over them, came before it, and like every figure in this log
    they are exploratory measurements (§21.14).

- **Every injected component audited for composition validity (the review of 2026-12-09, its composition program).**
  §21.14's third rule, applied beyond the allocation family: 72 types take a component instance through a type
  parameter. Most are views over an immutable universe or stateless struct witnesses - vertex universes, children
  views, state filters, fold algebras - where no starting state, ownership or refusal arises. About twenty take a
  stateful component, and each was read for what it requires and whether a refusal can leave it half-changed:
  - *Documented "empty", now checked.* `PriorityDeadlineQueue`, `OrderedExpirySet`, `RankedLfuPolicy`,
    `StampedLruPolicy`, `CappedDeque`, `CappedQueue` and the three topological-sort ready frontiers said their
    component must start empty and did not look. Each now refuses a component whose `Count` is not 0. The one with a
    wrong answer behind it was `OrderedExpirySet`: a life already in the injected set had no key, so the purge that
    reached it removed `default(TKey)` - for `int` keys, the real key 0.
  - *Required, but not checkable through the component's contract.* `PolicyCache`'s policy (IEvictionPolicy has no
    count), `IndexedDisjointSets`' map (IPropertyMap has none) and the generational arenas' slot allocator (IAllocator
    cannot say what it holds) state the requirement and leave it to the caller; the policies built over an ordered
    set check that set themselves.
  - *Owned, not required empty.* `DequeAsQueue`, `DequeAsStack`, `BoundedDequeAsBoundedQueue` and
    `PointAssignAsPointAdd` are adapters that take over their component as it is and say so.
  - *Already sound.* `SegmentPool` checks its allocator's capacity and emptiness, `SlidingWindowLogLimiter` its log's
    emptiness, `NavigationHistory` its sequence's, and the heaps over injected storage theirs; `SegmentPool` and
    `SlidingWindowLogLimiter`, whose components can refuse, let them refuse before changing anything of their own.
  - *Bounds made one rule.* The expiring-set arms disagreed about a life that would end past `int.MaxValue`: `TtlSet`
    and `QueueExpirySet` saturated, while `ExpiringSet`, `OrderedExpirySet` and `ScanExpiringSet` added in `int` and
    wrapped to a negative time, ending the life at once. `ExpiryTimes.After` is now every arm's rule, `IExpiringSet`
    states it, and a law holds every configuration to it. The limiters and deadline queues already computed in `long`.
  - *Verification.* New: the saturation law over every expiring-set configuration, a constructor test for each
    newly checked arm, per-class tests naming each ready frontier's members, and `ExpiryTimesTests`. Ten mutations
    were each killed: the saturation removed, and each of the nine emptiness checks.
  - *CI.* The workload-fingerprint test bounded its two whole-corpus passes at five minutes, and CI run 48354020328
    timed out while still progressing. One pass takes 102 s on the development machine, 49 s of it in
    `SubstringIndexBenchmarks`' four identical preparations at 100,000 letters. The bound guards a hang, not speed, so
    it is fifteen minutes now, its reason beside it.

- **Identity strategies built for the arenas (the review of 2026-12-09, its identity table).** The review asked that
  wrapping, checked and retired generations, wider generations and caller-defined scopes be investigated rather than
  one of them assumed. Built:
  - *The generation rule as a strategy.* `IGenerationRule` names a slot's first generation and its next one, or none
    when the slot's generations are spent. `WrappingGenerations` is the rule every arena had - from 1, back to 1 after
    `int.MaxValue` - and `RetiringGenerations` refuses at `int.MaxValue`, so the arena keeps the slot unoccupied and
    never releases it to the allocator: its handles stay stale for good, at the cost of one slot per `int.MaxValue - 1`
    removals from it. Over a bounded allocator, retiring is also the checked strategy: once every slot is held or
    retired, `TryInsert` refuses. `GenerationalArena` takes the rule as its third type argument; the free-list and
    dense arenas keep wrapping, which `IGenerationalArena` already states as their bound.
  - *Scopes from the caller.* Every arena takes a scope in a second constructor, in place of `ScopeIssuer`'s
    process-wide counter, so a replayed sequence of operations issues equal handles and no shared state is needed;
    scope 0, the default handle's, is refused. The default constructors keep the counter.
  - *Not built.* A wider generation needs a wider `ArenaHandle`, a different handle type, so it waits on the owner
    question below rather than becoming a fourth arm.
  - *Verification.* The retiring configuration runs the arena's law suite; a rule starting one generation short of
    `int.MaxValue` shows the retiring rule retiring a spent slot and the wrapping rule reusing it; each arena's caller
    scope stamps its handles and refuses 0, and a replay issues equal handles. Nine mutations were each killed: a spent
    slot released anyway, the retiring rule never refusing, the wrapping rule retiring, the rule's first generation
    ignored, scope 0 accepted twice, and the caller's scope ignored three times.
  - *Benchmark.* `GenerationalArenaBenchmarks` gains the baseline under the retiring rule, which differs from it by one
    compare per removal; it is measured in the reproduction pass with the arena family's other rows.
  - *Owner question.* Which guarantee `IGenerationalArena` itself promises is still open (IMPROVEMENT-WORKLIST, L12
    owner queue); the arms now exist to measure each option.

- **Rate limiting under one broad contract, and the token bucket's over-admission fixed (the review of 2026-12-09).** The
  review asked that the token bucket and GCRA be studied under a broader rate-limiting interface. Building it found a
  defect, and with it a correction to an earlier conclusion:
  - *The defect.* `TokenBucketLimiter` kept a partial token's progress when its burst capped a refill, so after an idle
    spell the next token came early: with a burst of 1 and a token per 10 units it admitted at 0, 25 and 30. Over
    20,000 random streams it broke the token-bucket bound - at most burst + floor(L / T) admissions in any span of
    length L - in 7,388, and in exactly those it disagreed with GCRA. Its differential test had not caught it, because
    the test's model kept the remainder too: agreement, not correctness (§21.5). A capped refill now drops the
    remainder.
  - *The correction.* On 2026-12-09 a trace of those same three moments was read as GCRA answering
    differently from the bucket, so the bucket was left without a second arm. Fixed, the bucket answers exactly as
    GCRA in every stream tried, which is the textbook equivalence: they are one policy, not two.
  - *Contracts.* `IRateLimiter` is the broad relation - admit or refuse an event at a moment, time never running
    backwards - with no law about which events. `ISlidingWindowLimiter` refines it with the window's law, and
    `ITokenBucketLimiter` with the bucket's: an event is admitted exactly when GCRA with interval T and tolerance
    (burst - 1) * T admits it. `RateLimitReadings` now asks only for `IRateLimiter`.
  - *Arms.* `GcraLimiter`, the bucket's second arm: one theoretical arrival time where the bucket keeps a token count,
    a remainder and the last moment.
  - *Verification.* `TokenBucketLimiterLaws` runs the bucket and GCRA against a GCRA model over five burst and interval
    pairs with idle gaps, against the burst-plus-rate bound, through the idle-spell case above, and refusing backward
    time; the bucket's own model now drops the remainder at the cap. Six mutations were each killed: the remainder kept
    through a cap, GCRA's tolerance one interval wide, its schedule taken from a stale arrival time, backward time
    accepted, and each constructor guard removed.
  - *Benchmark.* `RateLimitPolicyBenchmarks` runs bursty streams through the bucket (the baseline), GCRA and the
    sliding window with a running total at one average rate - a burst of the window's limit, one token per window /
    limit units - at limits 16 and 64 and windows 256 and 4,096. The window answers differently by design, so the class
    is on `ArmAgreement`'s list of incomparable answers, and its harness holds GCRA to the bucket and the window apart
    from it. It is measured in the reproduction pass.

- **The free list composed, to price the arena's composition boundary alone (the review of 2026-12-09).** Run 28
  read the free-list arena at about half the general arena's cost and credited "dropping the allocator boundary, its
  heap and the occupancy flags" together - three causes in one ratio. The review asked that composition boundaries
  which repeat work be found and priced (§4C) and that `IAllocator`'s own laws be stated apart from the least-free
  refinement's (§6A). This round builds the arm that separates the causes:
  - *Implementation.* `FreeListAllocator` (`Mechanisms/Allocation/`): a stack of released identities beside a held
    flag per identity issued, the identity released last handed out first and a fresh one from 0 upward otherwise,
    every step amortized O(1). It states `IAllocator` and not `ISmallestFreeAllocator`. Its fresh counter is a long, so
    it refuses past `int.MaxValue` instead of wrapping; in practice its flag array meets the runtime's array limit
    first, a ceiling it shares with every growable structure here and not part of its contract.
  - *Configuration.* `GenerationalArena<Element, FreeListAllocator, WrappingGenerations>`: the general arena over the
    free list hands out exactly the slots `FreeListArena` does, in the same order, so the pair differs by the
    composition alone - the allocator behind an interface call and the arena's occupancy kept apart from the free
    stack - and not by the selection rule or a heap.
  - *Verification.* `AllocatorLawTests`, `IAllocator`'s own laws, over the free list, a bounded pool small enough to
    refuse, the dedicated smallest-free allocator, its general arm over the int heap and the scanned flags: under
    seeded allocations and releases of held, released and never-issued numbers, a successful allocation hands out a
    number not held, a refused one changes nothing, and a release succeeds exactly for a held number.
    `GenerationalArenaLaws` gains the composed configuration, and `GenerationalArenaTests` holds it to issuing the
    fused arena's handles one for one under a shared caller scope. Five mutations were each killed: popping the first
    released number, a release accepting a released number, a release leaving its flag set, a reuse leaving its flag
    clear, and fresh numbers starting at 1. The refusal past `int.MaxValue` is unreachable in a test - reaching it
    takes 2^31 allocations - and is unproven by mutation.
  - *Benchmark.* `GenerationalArenaBenchmarks` gains `FreeListSlots`, its harness requiring the fused arena's
    checksum of it. The pair is measured in the reproduction pass (§21.5): composed against fused is the ratio run 28
    could not give.

- **Three intermediate rungs built where a ratio mixed two causes (the review of 2026-12-09, its priority 3).** The
  review asked for an audit of meaningful missing intermediate strategies, not another class per conceivable
  implementation. Read family by family (§21.15), three families compared a general arm with the baseline while
  changing two things at once:
  - *Meld.* `ArrayHeapMovingElements` changed the meld strategy and the heap together, so its 3.46 and 21.78 melded
    were credited to moving elements without separating the array heap. `PairingHeapMovingElements`,
    `QueueAsMeldable` over the baseline's own `PairingHeap`, differs from the baseline by the strategy alone and from
    the array-heap arm by the heap alone.
  - *Deadline schedules.* `DeadlineQueue` is the general queue with the binary heap fixed, but that pair was never
    measured, so the skew heap's 0.96 and the pairing heap's 1.03 at the short horizon mixed the boundary with the heap.
    `BinaryHeapEntries`, `PriorityDeadlineQueue` over `Heap<DeadlineEntry, DeadlineOrder>`, prices the boundary.
  - *Common prefixes.* The sparse table's 0.57 mixed its O(1) query with leaving the recursive segment tree; the
    lowest common ancestors read the bottom-up tree at 0.42 to 0.55 of the recursive one under the same technique.
    `SuffixArrayOverBottomUpTree` keeps the O(log n) query without the recursion.
  - *Not built.* The sliding windows' two-stack arm is credited with "compare-and-evict" against a monotonic deque that
    also carries circular-buffer storage; the same technique over `BoundedDeque` exists only as a reading in another
    class, whose ratios cannot be compared across classes. It stays a candidate until the window contract has an arm
    over bounded storage - built on 2026-12-10 as `BoundedMonotonicWindow` (below, "the sliding window's
    compare-and-evict over bounded storage").
  - *Verification.* No new code: each arm is a configuration of existing types, added to its family's contract suite
    (`MeldablePriorityQueueContracts` under both orders, `DeadlineQueueLaws`, `CommonPrefixContracts`) and to its
    benchmark's harness, which holds it to the baseline's answers. The suites already prove their laws by mutation.
  - *Benchmarks.* Each arm joins its family's class; run 31, the second reproduction pass (§21.17), measured them:
    the meld strategy, not the heap, is the cost; the deadline queue's boundary costs 3 to 5 percent at the long
    horizon; leaving the recursion is about a fifth of the sparse table's lead.

- **Use-only twins for the five classes whose records lean on construction (the review of 2026-12-09, its lifecycle
  stages).** §21.15's rule: a conclusion about use, drawn from a row that also times construction, needs a twin that
  times use alone. Each twin keeps its build-and-use class's workload and arms, builds every structure once in
  `[GlobalSetup]`, and times only the use, its arms scoped `Execution | Output`:
  - `CommonPrefixUseBenchmarks`: the queries alone, over one shared suffix array, for the suffix array under the
    segment tree, the bottom-up tree and the sparse table, the rolling hash and the direct comparison.
  - `MultiPatternUseBenchmarks`: `FindAll` alone over the automaton, the three per-pattern searches, the length
    buckets and the naive matcher - the share behind "at ten patterns comparing every one beats building the
    automaton", which run 31 corrected: the comparison beats the automaton's matching, not its build.
  - `PredecessorUseBenchmarks`: the bidirectional searches alone, the forward successors and each reverse relation
    built ahead - the share behind "the cost of a reverse relation is the cost of building one".
  - `RectangleQueryUseBenchmarks`: the block totals alone over all nine implementations - the share behind the matrix
    Fenwick tree's O(n log^2 n) build.
  - `SpatialCountUseBenchmarks`: the counts alone over counters given every point in setup. Its build-and-use class
    interleaves additions and counts, so this one answers a different question - counts over the full set - and the
    difference between them is the build and the additions together.
  - *Verification.* Each twin's harness holds its arms to its baseline, and, where the question is the same, the
    baseline to the build-and-use class's own answer; `BenchmarkArmsTests` holds every arm to exact agreement. No
    library code changes.
  - *Benchmarks.* Measured in run 31 beside their build-and-use classes, so that the two readings come
    from one machine state; §21.17 gives each claim's standing.

- **Use-only twins for the two border classes (the owner's direction, 2026-12-10).** §21.15's audit left two classes
  on the border, whose records read ratios with preparation inside every row. Each gains a twin of the same shape as
  the five above - workload and arms kept, every structure built once in `[GlobalSetup]`, arms scoped
  `Execution | Output`:
  - `LowestCommonAncestorUseBenchmarks`: `AncestryReadings` alone over all six arms, each prepared from the tour in
    setup - the share behind run 14's "the hard-wired arm is the slowest of the tour's configurations" and the climb's
    lead on the shallow tree, both read at one pair per node, where preparation (O(n) to O(n log n)) is the same order
    as the n queries. The reading's own pass over the tour for the depths is in every row of both classes. The tree
    and pairs moved into `AncestryWorkload`, which both classes build from, drawing in the same order as before.
  - `IntervalOverlapUseBenchmarks`: the overlap questions alone over all seven arms, each filled in setup with the
    calendar's accepted bookings. Asking the bookings again would answer yes every time - each overlaps itself or the
    accepted booking that refused it - so the probes are as many bookings again, drawn by `IntervalBookingWorkload`
    under another seed over the same universe. Like the spatial counts' twin it answers a different question from its
    build-and-use class, which interleaves additions and questions against a growing calendar, and the difference
    between the two is the preparation and the additions together - the share behind "the merged array paying O(n)
    shifts per insertion" and the coverage arms' counts spanning the universe.
  - *Verification.* Each harness holds every arm to its baseline; the ancestry twin's baseline also answers what the
    build-and-use class's does, and the interval twin's probes both overlap and miss. `BenchmarkArmsTests` covers
    both by construction. No library code changes.
  - *Benchmarks.* Measured in run 32 beside their build-and-use classes, so that the two readings come from one
    machine state; §21.18 gives each claim's standing.
- **The balanced-tree composition: balance and augmentation as policies (R6, 2026-12-10).** §21.15's frontier audit
  found the ordered sets and order statistics without a general end, and R5 had left the composition waiting for its
  policy boundaries; IMPROVEMENT-WORKLIST's R6 decided them and this entry records what was built.
  - *Boundaries.* `ISearchTreeBalance` owns a fresh leaf's `int` word, the repair of a node one of whose children
    changed, and the removal of a found node. Removal is the policy's: AVL splices the successor, while the treap must
    merge, since a splice keeps heap order but pairs the successor's value with a priority known to be smaller than its
    own. The rotation is the engine's: a repair asks `ISearchTreeRotator`, whose rotations rewire through
    `BinaryTreeRotations` and refresh both nodes, the demoted one first, so the refresh discipline the five trees each
    restate lives once. `ISubtreeAugmentation<TValue, TSummary> : IMonoid<TSummary>` adds `Lift`; a node's summary is
    `Combine(Combine(left, Lift(value)), right)`, a monoid because a rotation regroups the in-order sequence without
    reordering it. `ICountingAugmentation` adds `CountOf`, the one reading rank and selection need.
  - *Arms.* `ComposedSearchTree<TValue, TComparer, TBalance, TAugment, TSummary>` (`IRemovableOrderedSet`) and
    `ComposedOrderStatisticTree` over it (`IOrderStatisticSet`, `Select` and `RankOf` as descents by `CountOf`); the
    policies `NoBalance`, `HeightBalance` and `PriorityBalance`; the augmentations `NoAugmentation` (over
    `EmptySummary`) and `SubtreeSize`; one node, `SearchTreeNode`; `SuccessorSplice` shared by the two policies that
    remove by the successor. `Select` refuses when an augmentation's counts break the counting law and run the descent
    past a leaf.
  - *Rungs (§21.10).* `ComposedSearchTree` is rung 2, its order, balance and augmentation open and the node layout
    fixed. Each closed configuration the suites run is rung 4. `AvlTree<TValue, TComparer>` is rung 5: balance,
    augmentation and layout written in, the order open. `BinarySearchTree`, `Treap`, `OrderStatisticTreap` and the
    one-argument `AvlTree` are rung 5 the same way, with the order open as a comparer object. AVL with sizes, rank and
    selection in a guaranteed O(log n), has no dedicated rung.
  - *Statuses.* Verified: the six removable configurations (each balance with each augmentation) and the two
    order-statistic ones (treap and AVL with sizes). Excluded: a red-black policy (the left-leaning tree's deletion
    repairs top-down, outside a repair-on-the-way-up boundary), a weight-balanced policy (its balance would read the
    size summary, coupling the dimensions) and the interval tree (duplicate starts and a payload: no ordered set).
    Possible: a product summary such as a size with a sum. Measured: none.
  - *Equivalences.* Under `HeightBalance` the tree takes `AvlTree`'s height after every step of one script, its repair
    and successor removal being `AvlTree`'s exactly. Under `PriorityBalance` it draws one priority per value it adds, as
    `Treap` does, so one seed gives both the same priorities and the same shape; the benchmark pairs below are therefore
    like for like. The engine recurses once per level, as `AvlTree` does, so its depth is the tree's height:
    `NoBalance` on 10,000 ascending operations ran within the default stack in the Debug harness tests.
  - *Verification.* 66 test cases: the removable contract suite over the six configurations
    (`OrderedSetContracts.Composed.cs`, 12) and the order-statistic suite over the two (6); `ComposedSearchTreeTests`
    (8: each policy's invariant after every step of a seeded script - strictly increasing values, exact sizes, exact
    heights within one of each other, heap order - the height match, the treap's draws, the sorted-input bound
    `AvlTree`'s tests use, the default treap policy's refusal, the plain readings); `ComposedOrderStatisticTreeTests`
    (4); and per-type tests of the three policies, the rotator, the splice and both augmentations (36), the size's
    monoid laws among them.
  - *Mutations,* each killed and restored byte-identically. AVL's double rotation taken on the outer grandchild (ten
    tests, the contract suites among them, since the inner rotation meets a missing child); the treap's repair
    comparing priorities with `>` (three: the heap-order walk and two repair tests - the ordered-set laws hold under
    it); the rotator refreshing the promoted node before the demoted one (eight); `SubtreeSize.Lift` returning 0
    (sixteen); `RankOf` counting an equal member as below (three); the treap's merge putting the larger priority on
    top (two). One mutation survives every contract suite, as R6 requires: `HeightBalance` never repairing. Only the
    structural tests kill it - the balance walk, the height match, the sorted-input bound and two repair tests -
    because balance buys depth, not correctness.
  - *Benchmarks, harness-verified, not run.* `OrderedSetImplementationBenchmarks` gains `ComposedAvlTree`,
    `ComposedUnbalancedTree` and `ComposedTreap`, each beside the dedicated tree it configures and under that tree's
    comparer (the struct comparer for AVL, the comparer object for the other two, the treap from the same seed), so
    each pair differs only in the composition; `OrderStatisticImplementationBenchmarks` gains `ComposedTreap`, against
    the baseline the same way, and `ComposedAvl`.
  - *Records.* Composed tree to `AvlTree<TValue, TComparer>`: removes the balance and augmentation type arguments,
    the rotator's indirection and the node's summary field, keeping the order open. Composed tree to `Treap`, and the
    composed order-statistic tree to `OrderStatisticTreap`: the same, with the order a comparer object; the
    order-statistic treap keeps the size summary written in. Each pair is measurable as the benchmark rows above.
  - *Lint.* No finding on changed lines: the code fixes the cheap ones, and 14 waivers give reasons for the rest. They
    cover the out-flag recursion, kept as `AvlTree`'s so the benchmark pair differs only in the composition; the TryGet
    `default!`; the contract's `Try` names; coverage through the shared contract suites; one-experiment benchmark
    classes; member-first test names; a deliberate null; and a two-facet test.
- **Symmetry reduction as the transposition table's identity (R7, 2026-12-10).** S6 left symmetry reduction open, and
  R5 found it was more than an identity witness: the table carries a best move, and moves are numbered per position.
  IMPROVEMENT-WORKLIST's R7 specified it with the m,n,k board's dihedral group as the first game; this records what was
  built.
  - *Contract.* `IPositionSymmetry<TState>` (`Domain/Mathematics/GameTheory/`, beside `IAlternatingGame`): `Order`,
    `Apply`, `Inverse`, `MapMove(state, move, symmetry)` and `Canonicalize`, returning the canonical position with a
    symmetry reaching it. The move map takes the position because `BitboardGame` numbers move m as the m-th open
    choice, so a move's image is a different ordinal in the image position. Its laws are partly the game's - a symmetry
    maps a move's result to the image move's result and keeps the outcome - so the contract sits with the game theory,
    and the search tier reads it, rather than in the search where R7 first placed it, which would have had the boards
    in `Domain/Games` read the search.
  - *Arm.* `SymmetricTranspositionTable` over any table: canonicalize, then map the best move into the canonical frame
    on the way in and back with the inverse on the way out; depth, value and bound pass unchanged. A position fixed by
    some symmetries (its stabilizer) reaches its canonical position by more than one, so the recalled move is the
    remembered move's image under one of them - equally good, the position being the same under each.
  - *Witnesses.* `BoardSymmetries<TShape>` (free placement: eight symmetries on a square, four on a rectangle) and
    `GravityMirror<TShape>` (the vertical mirror alone), over `BoardCellPermutations`: one cell table per symmetry, the
    inverses found by composing tables, the canonical position the least image by the mover's mask and then the
    opponent's. Every board numbers its cells row by row, so one table serves both placements, and under gravity the
    choices are top-row cells the mirror keeps on the top row. Full boards only: holes keep only the symmetries they
    keep, which nothing computes.
  - *Statuses.* Verified on five boards: tic-tac-toe and three in a row on 4 by 4 (eight symmetries each), four in a
    row on 5 by 4 (four), and both under gravity (two). Possible: Reversi under the square's group, Gomoku past 64 cells,
    Go. Excluded: Hex, whose board symmetry exchanges the players' colours. Measured: none.
  - *Verification.* 33 test cases. `PositionSymmetryLawTests` runs five laws over the five boards, on positions along
    seeded random playouts: the group action, one canonical position per orbit reached by the named symmetry, move
    equivariance against the game's `Next`, and the game's invariance (move count, value when over). The laws return
    their violations, so each theory asserts that none were found. `SymmetricTranspositionTableTests`: recall at every
    image, a missing move kept missing, every image stored under one canonical position. `SymmetricTableSearchTests`:
    alpha-beta to the end finds the same value with no table, a plain table and the symmetric table - tic-tac-toe a draw
    - and stores fewer positions, all canonical, from three empty boards and from a mirrored 5 by 4 opening. From random
    openings, which have no symmetry, no two reached positions are images of each other, so the counts are equal while
    the values still agree.
  - *Mutations,* each killed and restored byte-identically. The rectangle's reflection across the horizontal line
    replaced by a transpose fails every law and four searches. `Inverse` returning its argument is caught only on the
    two squares, whose quarter turns are not involutions; it survives the rectangle and both mirrors, whose every
    symmetry is its own inverse, as R7 predicted. `Canonicalize` returning the position itself is caught by the
    canonical law, the table's own recall tests and the searches' counts, and by no value. `MapMove` keeping the move is caught by the equivariance law
    alone, on all five boards: invisible to every value and count, since the search uses a remembered move only to order
    moves. That last mutation is why the laws are tested apart from the search.
  - *Lint.* No finding on changed lines. Five waivers give their reasons: the witnesses' and the engine's coverage
    through the law suite (three), the searches' shared `Value_` prefix, and the counting table's shared dictionary,
    as `TranspositionTable`'s.

- **Retained size as its own reading (the review of 2026-12-09, its §7; 2026-12-10).** The review warned that
  BenchmarkDotNet's allocated bytes are not retained memory, and the records had read them as both - "the climb holds
  157 KB". §21.14 now reads every benchmark memory figure as allocation; this adds the other reading. Built:
  - *Reading.* `RetainedSize.ExclusiveBytes` (Benchmarks): the heap after full blocking collections, one field of a
    freshly prepared owner cleared, the heap after more, the median of five owners. What it counts is exclusive: a
    part the field shares with another field, the workload or a static counts for neither, so a use-only twin's arm
    field reads what that arm holds beyond the workload every arm shares, and a view over shared structure reads
    nothing.
  - *Verb.* `retained <class>...`, beside `workload-fingerprints`: one line per parameter combination and field with
    heap behind it, each read on instances prepared through the class's own setups (`RetainedSizeLines`). It times
    nothing, so it needs no quiet machine; two processes agree byte for byte.
  - *Verification.* `RetainedSizeTests` reads a field holding an array alone, two fields sharing one, and a struct
    field; `RetainedSizeLinesTests` holds the climb to exactly two int arrays per node - 80,080 bytes at 10,000 nodes,
    its object and the arrays' headers included - and the line count to the twin's fields and parameters. The heap
    tests run in a collection of their own, apart from the parallel ones, whose threads would allocate mid-reading.
    That was not enough for the exact figure: twice on 2026-12-10, in two sessions' full-project runs, the climb read
    outside its 128 bytes - the test host's runner still allocates between two readings - so the exact check runs the
    `retained` verb in a process of its own (`BenchmarksExecutable`, shared with the fingerprint test), and the
    in-process tests keep bounds of 16 KB.
    Three mutations were each killed: non-blocking collections, the subtraction reversed, and the field never cleared.
    Two first attempts were measured and dropped: `GetTotalMemory`'s own forced collection read the climb 600 to 936
    bytes short, and compacting as well changed no reading, so the code does neither.
  - *Readings.* §21.19, every field of the seven use-only twins and `GraphWalkBenchmarks`.
- **Peak working set as its own reading (the review of 2026-12-09, its §7; 2026-12-14).** The review named a third
  memory reading beside allocation and retained size, and §21.14 recorded it as unread. Allocation counts what a call
  allocates, garbage included, and retained size what a structure keeps once built. Neither says how high the process
  reaches while the call runs: what it builds, the garbage the collector has not yet taken back, and the code the JIT
  compiles for it. Built:
  - *Reading.* `PeakWorkingSet.Of` (Benchmarks): the harness prepared as BenchmarkDotNet prepares an invocation, its
    global setups and then the iteration setups that target the arm, the process's peak working set read, the arm called
    once, and the peak read again. The operating system keeps one high-water mark per process and never lowers it, so
    the reading is how far one call raises the mark above the prepared state. A preparation whose transient garbage
    peaked higher hides that much of the call, so the rise is a lower bound on what the call needs. It counts pages, so
    a structure of a few kilobytes reads below the noise of the code compiled for its call.
  - *Verbs.* `peak <class>...` writes a line per benchmark case: its parameters and arm, the medians of three readings
    of each mark, and the rise. Every reading is taken alone, since an earlier reading's mark would hide a later one:
    `PeakWorkingSetRun` starts the executable again with `peak-case <class> <index>`, which reads one case in that fresh
    process and writes its two marks. Both verbs enumerate a class's cases as BenchmarkDotNet does, so they agree on an
    index. Like `retained`, it times nothing and needs no quiet machine.
  - *Verification.* `PeakWorkingSetTests` reads the bit matrix at 10,000 vertices alone. Its arm builds 10,000 squared
    bits inside the call and must raise the mark by at least half their 12.5 MB, where the compressed runs over the same
    edges must raise it by less than a quarter. They read 12.8 MB against 0.5 MB. In the test host it runs every case
    of a class whose iteration setup alone builds the structure the arm reads. `PeakWorkingSetRunTests` runs `peak` over a
    two-case class under the dotnet host: a line per case, each rise the difference of its marks.
    `PeakWorkingSetCaseCommandTests` and `PeakWorkingSetCommandTests` hold the arguments. Eight mutations were each
    killed by exactly one test: the arm never called, the prepared mark read after the call, the iteration setups
    skipped, the parent asking for the next case's index, the rise reversed, the dotnet host started without the
    benchmarks assembly, the last index plus one accepted, and the two marks read back swapped.
  - *Readings.* §21.21.
- **Stated costs counted (the review of 2026-12-09, its §6E; 2026-12-14).** The review asked that a general arm's
  complexity be stated in its injected operations, and three allocators state it exactly. Mutation then showed what the
  law and contract suites cannot see: an arm that keeps every answer right while calling its component more often.
  R8's random walk let a stack triple deque move a whole side, or one element, at every split (below, "the sliding
  window's compare-and-evict over bounded storage"). A cost that is a count of injected calls is checked by counting
  them. Built, in the tests alone:
  - *Counted statements.* Over a seeded 20,000-step script of allocations and releases, each step's calls on a
    counting test double are held to the arm's own statement, and each bound is reached. `QueueSmallestFreeAllocator`:
    an allocation pops at most once and a release pushes at most once. `OrderedSmallestFreeAllocator`: an allocation
    takes the minimum and deletes it, at most once each, and a release tests membership and inserts, at most once each.
    `SizeIndexedBestFitAllocator`, over a capacity the script fills: a request costs one `RankOf`, one `Select`, one
    delete and at most one insert, and a release at most two deletes and one insert. No step makes any other call.
    `StackPairQueue`, filled 10,000 deep and then worked from both sides in turn: each element pushed at most twice.
  - *Shared parts.* `CallCounter` counts by operation name. `StepScript` holds the seeded choices, `SmallestFreeSteps`
    and `ContiguousSteps` run them, and `StepMaxima` keeps each step kind's most calls. The doubles implement their
    contracts explicitly, so only the counter is theirs.
  - *Mutations,* each killed only by a counting test and restored byte-identically; every law and contract suite passed
    under all five. The queue moving its outbox back onto an empty inbox at each enqueue. A peek before each release's
    push. A membership test guarding the allocation's delete. Best-fit finding its rank by stepping `Select` from the
    least run. A membership test guarding every free-run delete.
  - *Not counted.* `TwoStackWindow` and `TwoStackDeque` keep their stacks as private lists, so a counting component
    cannot be injected; their transfer costs stay priced by their benchmarks.
- **The remaining general ends (R8, 2026-12-10).** After R6, §21.15's frontier audit still named five families with no
  general end. R8 decided each against the strategy-surfaces rule that a general implementation is built only where it
  is a meaningful alternative.
  - *Decisions.* Rate limiting was listed in error: `SlidingWindowLogLimiter<TLog>` keeps its moments in any
    `IBoundedQueue`, the sliding-window policy's general end, and the token bucket's bucket and GCRA are one law in two
    representations, not a composition. The cursor sequence's halves need random access for `GetBeforeCursor`, so a
    general form would differ in storage alone; it waits until item M shows storage matters. Substring indexes are
    distinct algorithms over one text, and their one composition already belongs to `ICommonPrefixQueries`. Property maps
    already share their identity witness, and each storage is its map's own algorithm. Deques gained one.
  - *Arm.* `StackTripleDeque<Element, TStack>`: the two-stack deque over any three injected stacks, the queue's
    `StackPairQueue` composition one contract up, with `TwoStackDeque` its eliminating rung (two lists, split by index).
    An empty side is refilled by stack operations alone: the other side's newer half popped onto the spare, its older
    half onto the empty side, so the oldest element lands on top at the empty end, and the newer half popped back. A
    split moves about twice the side's size and leaves the halves within one of each other, which keeps every operation
    O(1) amortized. A peek at an empty side splits too, since a stack shows only its top. The constructor refuses a
    null stack, a stack holding elements and one stack passed twice.
  - *Verification.* `DequeContracts` runs the deque suite over array stacks, linked stacks and circular deques
    restricted to stacks; the queue suite runs it restricted to a queue and the stack suite restricted to a stack, the
    stack form never splitting. `StackTripleDequeTests`: the refusals, and a 20,000-step seeded script at both ends in
    which stacks counting their pushes stay within five pushes per operation. `StackTripleDequePopTests`: the same kind
    of script with no peeks, each pop held to a list. On 2026-12-14 the script was found to keep the deque too shallow to
    tell the halving split from a split of the whole side or of one element; a fill-then-drain test now does (§17.10,
    "the sliding window's compare-and-evict over bounded storage").
  - *What the contract suite could not see.* `DequeContractTests` peeks both ends after every step. This deque's peeks
    refill an empty side, so under the suite a pop never meets one, and the pop's own split went unchecked: a mutation
    making a pop at an empty front take the back's top passed every contract test. The no-peek test kills it. The suite
    is right for deques whose peeks read in place, `TwoStackDeque` among them; an arm whose reads restructure needs a
    test that leaves them out.
  - *Mutations,* each killed and restored byte-identically. The split moving the newer half, and the split leaving the
    spare's elements unrestored, are caught by the three deque configurations, the queue restriction and the no-peek
    test. The pop at an empty front taking the back's top is caught by the no-peek test alone.
  - *Benchmarks, harness-verified, not run.* `DequeImplementationBenchmarks` gains `StackTriple`, over three array
    stacks, beside the two-list `TwoStacks`, so the pair prices the composition.
  - *Lint.* No finding on changed lines. Four waivers give their reasons: the contract's `Try` names, coverage through
    the deque suite, a deliberate null, and the refusal tests' shared constructor prefix.

- **The sliding window's compare-and-evict over bounded storage (the frontier audit's open rung, 2026-12-10).** The
  audit left one candidate rung unbuilt: the window's two-stack arm beat a monotonic deque that fixes both its technique
  and its storage, so the ratio could not say which. Built:
  - *Arm.* `BoundedMonotonicWindow<Key, TOrder, TDeque>` (`Sequences/Deques/Monotonic/`): `MonotonicDeque`'s
    compare-and-evict, the (position, key) entries kept in any injected `IBoundedDeque` - the fixed array
    `BoundedDeque`, or any growable deque behind `CappedDeque`'s cap. It states `IWindowAggregate`.
  - *Composition contract, checked.* The deque starts empty, or the constructor refuses it. It must hold every entry
    a push leaves before the eviction that follows - the width plus one for a window read push-then-evict - and the
    window contract has no refusal, so a push into a full deque throws before anything changes. Evicting the keys the
    arrival dominates and only then finding no room would lose keys the window still holds: the partial update the
    review of 2026-12-09 found in `QueueExpirySet` (its §6D), here refused instead.
  - *Verification.* Three configurations join `WindowAggregateContracts` - over `BoundedDeque` and over the circular
    buffer and the linked list behind a cap. `BoundedMonotonicWindowTests` holds the composition contract: a non-empty
    deque refused, a refused push leaving the larger older key and the smaller newer one, the width plus one serving
    the reading at four widths against `MonotonicDeque`, and the width alone refused by a falling sequence. Five
    mutations were each killed: no dominance eviction, the eviction dropping the window's first position, a full
    deque not refused, a non-empty deque accepted, and the peek reading the back.
  - *Benchmarks.* `WindowAggregateImplementationBenchmarks` gains the three configurations, each held to the
    monotonic deque's answers by its harness.
  - *Measured (run 33, two passes and an A/A, §21.20).* The audit's question has its answer: no storage closes the
    two stacks' lead, so the deque loses to them on compare-and-evict itself. Where the bound lives decides what the
    bounded contract costs: derived into the circular buffer it costs nothing this machine resolves, and a wrapper
    around the same buffer costs a quarter to two-fifths.
  - *Over stacks (2026-12-14).* A fourth configuration, `CappedDeque<StackTripleDeque<Stack>>`, puts the deque built
    from three array stacks (R8) under the technique: stacks compose a deque, which composes the window. Compare-and-evict
    peeks the back before every push and the front after it, and this deque's peeks rebalance its stacks. It joins
    `WindowAggregateContracts`. `BoundedMonotonicWindowTests` runs it over 20,000 keys in three shapes at widths 7 and
    64, held to `MonotonicDeque` and to at most four pushes per key across the three stacks. The falling shape meets that
    bound exactly in its steady state. It holds the whole window, and each time the front runs out a split of n entries
    pushes 1.5n before n/2 keys drain it, each key pushing once, which reads 79,813 pushes at width 64. The rising shape
    pushes three per key, its one entry crossing to the back and then to the front at every key; the random one 3.1 at
    width 7 and 1.5 at width 64.
  - *What R8's bound could not see.* R8's push bound is a random walk of pushes and pops at both ends, which keeps the
    deque shallow. A split moving the whole side, and a split moving a single element, each passed R8's tests and the
    deque, queue and stack contract suites, 189 tests in all. `StackTripleDequeTests` now also fills the deque to 10,000
    at the back and drains it, from the front and from both ends in turn, held to R8's five pushes per operation. The
    single-element split costs 100,010,000 pushes draining from the front, and the whole-side split 50,015,000 draining
    from both ends in turn, against a bound of 100,000.
  - *Mutations,* each killed and restored byte-identically. The split moving the whole side and the split moving one
    element are caught by the window's push bound and by the drain tests, and by nothing else: the window's answers stay
    right. The split moving the newer half, and a front peek that does not refill, are caught by the contract suite and
    by the window's answers.
  - *Benchmarks.* `WindowAggregateImplementationBenchmarks` gains `MonotonicOverCappedStackTriple`, held to the
    monotonic deque's answers by its harness.
  - *Measured (run 35, two passes and an A/A, §21.21).* Stacks under compare-and-evict cost 2.3 to 3.2 times the deque
    and 1.6 to 2.4 times the capped circular buffer, though they allocate what the buffer allocates: the cost is the
    moves, three or four pushes per key, not memory. Stacks are both the fastest window and the slowest storage: as
    running totals they are the two-stack arm, and as a deque's storage they shuttle the held keys between the stacks as
    the window peeks one end and then the other.
- **Permanent handles as an arena refinement (R9, the owner's decision of 2026-12-10).** The owner asked whether the
  arena-identity options could be combined. They are layered as §21.14 layers every stronger promise.
  `IGenerationalArena` keeps its two stated bounds, which every arena meets, so the fast dedicated arenas pay for nothing
  they do not promise. `IPermanentHandleArena` refines it with the caller's `Scope` and three laws: a removed handle never
  resolves again, every handle carries the scope, and one scope with one sequence of operations issues one sequence of
  handles. Those are the identities an entity model with deterministic replay needs.
  - *Arm.* `PermanentHandleArena<Element, TSlots, TGenerations>` holds the general arena under the caller's scope - one
    engine and a second entry point, as R6's order-statistic tree holds its search tree - because C# cannot make the
    general arena state the refinement only for some type arguments. `IRetiringGenerationRule`, a law-only refinement of
    `IGenerationRule` (a slot's generations strictly increase), is its constraint, so a wrapping rule cannot be configured
    in. `RetiringGenerations` states it. `GenerationalArena.cs` is unchanged, so run 34's readings of the arena arms still
    describe the code they measured; `RetiringGenerations` gained only an interface, which changes no compiled code.
  - *Verification.* The arm runs `GenerationalArenaLawTests`, each created arena taking the next scope, since two live
    arenas sharing a scope would resolve each other's handles - the collision the refinement makes the caller's.
    `PermanentHandleArenaTests` cover every handle carrying the scope, the default scope refused, and a replay under one
    scope issuing one sequence of handles. Over a 2,000-step script whose rule spends a slot's generations in two
    removals, so slots retire throughout, no removed handle resolves again and every slot's generations rise.
  - *Mutations,* each killed and restored byte-identically. The arm taking the process counter's scope in place of
    the caller's is caught by three refinement tests. `RetiringGenerations` wrapping instead of retiring is caught by
    the rule's own tests, the general arena's retirement test and the rising-generations check. It passed the first
    permanence test: a wrap returns to generation 1, far below any spent handle's, so no script short of 2^31 reuses
    watches an old handle match again. The check now holds the cause, not the symptom.
  - *Lint.* No finding on changed lines. Three waivers give their reasons: the contract's `Remove` and `Contains`, its
    `Try` names, and coverage through the arena law suite.
- **Configurations declared once (phase 5's P5.1, the owner's format of 2026-12-10).** A family's configurations
  were one fact written in several places: its law file, its benchmark class, and `ArmAgreement`'s list of answers
  that differ by design. The owner asked for the form that extends and maintains best over the project's goals.
  `DSAExperimentation.Experiments`, a new assembly over the library alone, declares them. One class per family
  carries `[Family]`: the contract its configurations state, its law suite and its benchmark class. Each
  configuration is a static factory method carrying `[Configuration]`; its return type is the closed type and its
  body the construction, so the compiler checks both. The attribute holds only what code cannot say: the name,
  §21.10's rung, the role, the status, and whether the benchmark runs it, takes it as baseline and compares its
  answers. `FamilyDeclarations` reads them by reflection, outside every timed arm; P5.2's generator will read the
  same attributes from source. No library type, construction or arm changed.
  - *Declared.* Eight families, 59 configurations: the smallest-free allocator (14), the allocator (5), the
    contiguous allocator (5), the generational arena (8), the deadline queue (7), the expiring set (9), and the LRU
    (6) and LFU (5) caches. A configuration is Verified where a law suite of its family runs it, and Admitted where
    only the family's benchmark does, with the reason. One is Admitted: `BoundedAllocator` states
    `ISmallestFreeAllocator`, but that family's law suite configures each configuration with the first number it
    hands out and runs it past any capacity, and a bounded allocator has neither; `AllocatorLawTests` verifies it.
    Measured is P5.4's to claim, naming its run. A configuration not built (possible, compatible or excluded) has
    no factory method to carry a declaration; how a family declares those is P5.4's, with the export that shows
    them.
  - *Checked.* `FamilyDeclarationsTests` hold each family to its law suite. Every configuration implements the
    contract under a unique name. The configurations declared Verified are exactly the closed types the suite's
    concrete configurations derive it with. Every declared configuration is run by a suite of its family, and a
    reason is given exactly when no law suite runs it. `FamilyDeclarationsBenchmarkTests` hold each family to its
    benchmark class. The configurations declared benchmarked are exactly the types the arms construct, read from
    each arm's IL (`newobj`), because an arm's configuration is a local that reflection cannot see. The declared
    baseline is the baseline arm's, and the configurations declared incomparable are exactly the classes
    `ArmAgreement` lists.
  - *Mutations,* six, each killed by exactly its intended test and restored byte-identically: a declaration
    downgraded to Possible, `Benchmarked` dropped, the baseline moved, `Comparable` flipped, the admitted
    configuration's reason dropped, and that configuration declared Implemented.
  - *Lint.* No finding on changed lines. Two waivers on the declaration classes give their reasons. Coverage: the
    declaration tests hold every factory to the suites, and P5.2 and P5.3 will call them. Responsibility
    extraction: a declaration class is its list of configurations, so its factories share the prefixes their arms
    share.
  - *Toolchain.* Built and checked under SDK 10.0.405, installed for it: `global.json` asks for 10.0.400 or a later
    patch, and the machine had none.
- **Law configurations generated from the declarations (phase 5's P5.2).** The eight families' law files listed
  their configurations by hand: a nested class each, deriving the family's law suite, its `Create` a construction
  the declaration already states. `DSAExperimentation.Experiments.Generators`, a source generator, now writes them.
  A test project marks a static partial class `[LawConfigurations(typeof(<family>))]`, and the generator writes into
  it one nested class per configuration the family declares Verified. Each is named as declared, derives the law
  suite the family names closed over the factory's return type, and gets a `Create` that calls the factory.
  - *Binding.* A factory parameter the suite's `Create` also takes is passed through by name. Any other is the
    value of a member of the same name, capitalized, declared by the marked class or by a hand-written part of the
    configuration's class. What a test chooses stays in the test: the seeds (41 and 43, 7, 61, 77, 78), the bounded
    pool's capacity of 16, the first number 0 the allocator laws hand out, and the scope each permanent-handle arena
    takes, which stays an instance counter in `GenerationalArenaLaws.Permanent.cs`. What the configuration is stays
    in its declaration. The randomized factories' streams are named for what they draw, `priorities` for a treap
    and `towers` for a skip list, which their documentation already said. Before generation, each hand-written
    `Create` was compared with its factory: they differed only in those supplied values, so every law configuration
    constructs exactly what it did.
  - *Unchanged, checked.* The eight holders' tests, run from P5.1's build and from the generated one, are 178
    results under the same fully qualified names and theory cases, 58 configurations with the same count each:
    the 59 declared, less `BoundedAllocator`, which the smallest-free family admits and its law suite cannot run.
    The P5.1 tests still hold the declared Verified sets equal to the suites' configurations.
  - *Mutations,* each restored byte-identically. Two in library arms fail exactly the configurations over the arm:
    `OrderedSmallestFreeAllocator` keeping the number it hands out fails the five `OrderedIn` configurations, and
    `StampedLruPolicy` keeping a forgotten stamp fails the three `StampsIn` configurations. Two in the generator:
    writing every status, not only Verified, and binding no parameter through. Each stops the test project's
    build, since a configuration's factory then needs a member no holder declares, and each fails the generator's
    own tests: the first one, the second three.
  - *The generator's tests.* `LawGeneratorProbe` compiles a family of three counters (two Verified, one Admitted)
    into an assembly of its own, read from metadata as the real family is, and a test assembly with the suite and
    a marked class. Ten tests over it name what they hold: the generator writes one configuration per
    Verified factory (`LawConfigurationGeneratorTests`); the writer derives the suite the family names and refuses
    a family whose suite is missing (`LawConfigurationWriterTests`); the suite is found only as a generic abstract
    class declaring an abstract `Create`, and parameters bind as stated (`LawSuiteShapeTests`); and the text's
    hint name, refusal, holder part and configuration (`LawTextTests`).
  - *Refusal.* A family whose law suite the generator cannot find, or whose suite declares no abstract `Create`,
    becomes an `#error` naming the marked class, so the build stops at the declaration that is wrong.
  - *Lint.* No finding on changed lines. The generator is three parts, as the benchmark generator is: the writer
    reads the declarations, `LawSuiteShape` holds the suite and the binding, and `LawText` holds the templates.
    One provisional waiver: Nomos counts a `///` comment as a type member, so `LawGeneratorConstants`, which
    holds nothing but constants, is told to move them to a type of their own (IMPROVEMENT-WORKLIST, Nomos tooling
    issues, N9, recorded with its reproduction).
- **Benchmark arms generated from the declarations (phase 5's P5.3).** Seven strategy-swap classes - the smallest-free
  allocator, contiguous allocator, generational arena, deadline queue, expiring set, LRU and LFU caches - listed
  their 46 arms by hand, one `[Benchmark]` method per configuration. `DSAExperimentation.Experiments.Generators` now
  writes them. A benchmark class becomes partial, carries `[ArmConfigurations(typeof(<family>))]` and marks one
  generic method `[ArmTemplate]` - the family's consumer call, written once over its configuration - and the
  generator writes into it one `[Benchmark]` arm per configuration the family declares Benchmarked: named as
  declared, the template's body with the configuration's closed type and its factory's call in place, the template's
  other attributes copied as written, and the declared baseline marked `Baseline = true`.
  - *Binding.* A factory parameter binds to the marked class's member of that name, capitalized - a property or
    constant read, anything else called - through the same rule P5.2's law configurations use, now extracted with
    the declaration reader into `MemberBinding` and `DeclarationReader`. The benchmark classes state only what the
    workload and the run choose: `First = 0`, `Capacity` and `Capacity => Held`, the same seeds, and the same
    `Priorities()` and `Towers()` streams as their hand-written arms. Because the arm's body is the template's
    expression with the configuration substituted, it calls the consumer with the concrete closed type just as the
    hand-written arm did.
  - *Comparability.* `FamilyAttribute` gains `Incomparable`, the reason some configurations' answers differ from the
    baseline's by design; `ContiguousAllocatorConfigurations` states its first-fit/best-fit reason there, and
    `ArmAgreement` retires its hand-listed `ContiguousAllocatorBenchmarks` entry, building the incomparable set from
    the list and the declarations. `FamilyDeclarationsTests` holds the reason and the flags consistent.
  - *Unchanged, checked.* BenchmarkDotNet's flat case list for the seven classes is the same 46 arms under the same
    names, and `workload-fingerprints` over them is identical before and after (seven classes, 46 lines each);
    parameters, scope and baseline are unchanged. `FamilyDeclarationsBenchmarkTests` and the generator's probe tests
    read the arm names and baseline from the generated assembly.
  - *Pending measurement.* The A/A between the hand-written and generated builds over these classes is the phase's
    measurement pass (IMPROVEMENT-WORKLIST, "L12 phase 5") and has not been run; the case-list and fingerprint checks
    establish that the cases and workloads are identical without it.
  - *Mutations,* each restored byte-identically. Writing arms for every configuration rather than the benchmarked
    ones stops the build; never marking the baseline fails three tests (the writer's, the text's and the family
    declaration's baseline check); dropping the template's attributes fails the scope test and the text test;
    omitting the factory call's substitution stops the build; and writing arms for Verified configurations too
    stops the build.
  - *The generator's tests.* `ExperimentsGeneratorProbe` compiles the probe family into an assembly of its own and a
    consuming assembly holding the suite, the consumer and a marked benchmark class with an `[ArmTemplate]` method.
    Eighteen new tests over it name what they hold: one arm per benchmarked configuration
    (`ArmConfigurationGeneratorTests`); the baseline mark and the refusal of a class with no template
    (`ArmConfigurationWriterTests`); which method is the template and how its type parameter and parameter substitute
    (`ArmTemplateTests`); the copied usings and attributes, the baseline mark and the arm's text (`ArmTextTests`);
    and the declarations and member binding the two generators share (`DeclarationReaderTests`,
    `MemberBindingTests`).
  - *Refusal.* A benchmark class with no `[ArmTemplate]` method of one type parameter and one parameter whose body is
    one expression becomes an `#error` naming the class, so the build stops at the class that is wrong.
  - *Lint.* No finding on changed lines and no new waiver. `ArmConfigurationGenerator` registers the mark,
    `ArmConfigurationWriter` reads the family's declarations, `ArmTemplate` substitutes the template's syntax and
    carries its usings and attributes, `ArmText` holds the generated text, and `DeclarationReader` and
    `MemberBinding` are shared with P5.2's law generator.
- **Status and coverage exported from the declarations (phase 5's P5.4).** The Learning project now reads
  `DSAExperimentation.Experiments`'s declarations: every configuration's status, rung and role are written into
  `Generated/relationships.tsv` as `configuration status`, `configuration rung` and `configuration role` rows
  (with `configuration measured run` and `configuration measurement standing` rows for a Measured claim, which
  is refused unless both are named), and `Generated/Coverage/README.md` states each family's coverage over the
  review's seven levels - family, contract, dimension, frontier, composition, experimental and discovery - beside
  a table of its configurations, closed types, roles, rungs, statuses and measurement evidence.
  `ConfigurationAttribute` gains `MeasuredRun` and `MeasuredStanding`; no configuration currently claims
  Measured, and the declaration tests hold the rule that a Measured claim names both. The overview table in
  §21.15 remains the explanation of the levels; the generated per-family page is the per-family export.
- **Configurations not built, declared with their reasons (phase 5's P5.4, completed 2026-12-23).**
  `UnbuiltConfigurationAttribute` sits on a family's class, since a configuration not built has no factory method, and
  gives its name, rung, role, status (possible, compatible or excluded) and reason. `DeclaredFamily.Unbuilt` reads it;
  the index writes its status, rung and role, and a `configuration unbuilt reason` row; the coverage page lists it in a
  table of its own, outside every count of built configurations. The generators read only factory methods, so it gets
  no law configuration and no arm. Six are declared, each already recorded in the worklist: the arena's 64-bit
  generation, and the red-black, weight-balanced and interval forms of the composed search tree, all excluded; and the
  composed order-statistic tree's size-and-sum summary and the cursor sequence over any random-access store, both
  possible. None is compatible today.
- **The registration law proved on a fixture configuration (phase 5's P5.5).** `RegistrationLawTests` compiles
  `ExperimentsProbeConstants`' fixture family twice against the same suite, marked law holder and marked benchmark
  holder, once as declared and once with one more `[Configuration]` factory in the family's declaration class alone.
  Both generators run over each build; the consumer is emitted and loaded, and the added configuration appears as a
  generated law class inheriting the suite's `[Fact]`, whose invocation runs its factory, and as an arm in
  BenchmarkDotNet's own case list, with the baseline unchanged and the arm invoking its factory. The holders have no
  entry for the added configuration. Every generated law configuration class and arm method now carries
  `GeneratedCodeAttribute` naming its generator, and `FamilyDeclarationsTests` and
  `FamilyDeclarationsBenchmarkTests` require that marker on the real families' law configurations and arms, so a
  configuration needing a hand-written test or arm cannot pass as admitted. No library, declaration or arm behavior
  changed; test names and benchmark cases are unchanged.
- **Core DSA families declared (the review's priority 1; phase 5 extension).** The eight mechanism families'
  declarations were extended to sixty-nine core DSA families, taking the declared set to 77 families and 456
  configurations. Twenty-seven generated law configurations and benchmark arms:
  `WindowAggregateConfigurations` (8 configurations, `WindowAggregateImplementationBenchmarks`),
  `OrderStatisticSetConfigurations` (5, `OrderStatisticImplementationBenchmarks`), `RangeAddRangeQueryConfigurations`
  (7, `RangeAddImplementationBenchmarks`), `CommonPrefixConfigurations` (5,
  `CommonPrefixImplementationBenchmarks`), `ParetoFrontierConfigurations` (2,
  `ParetoFrontierImplementationBenchmarks`), `PropertyMapConfigurations` (6,
  `PropertyMapImplementationBenchmarks`), `MultiPatternMatcherConfigurations` (6,
  `MultiPatternImplementationBenchmarks`), `LowestCommonAncestorConfigurations` (6,
  `LowestCommonAncestorBenchmarks`), `IntervalOverlapConfigurations` (8,
  `IntervalOverlapImplementationBenchmarks`), `PointRectangleCountsConfigurations` (8,
  `SpatialCountImplementationBenchmarks`), `UnweightedRepresentationConfigurations` (5,
  `GraphRepresentationBenchmarks`), `DequeConfigurations` (8, `DequeImplementationBenchmarks`),
  `BoundedDequeConfigurations` (6, `BoundedDequeImplementationBenchmarks`),
  `BoundedQueueConfigurations` (5, `BoundedQueueImplementationBenchmarks`),
  `CursorSequenceConfigurations` (3, `CursorSequenceImplementationBenchmarks`),
  `MaxXorSetConfigurations` (4, `MaxXorSetInsertBenchmarks`), `XorMultisetConfigurations` (4,
  `XorMultisetBenchmarks`), `PrefixMapConfigurations` (6, `PrefixMapImplementationBenchmarks`),
  `RectangleQueryConfigurations` (10, `RectangleQueryImplementationBenchmarks`, the accumulating sum segment tree
  rows law only), `OrderedSetConfigurations`
  (14, `OrderedSetImplementationBenchmarks`, the law suite's red-black, order-statistic treap and sized composed
  configurations law only), `PredecessorsConfigurations` (4, `PredecessorImplementationBenchmarks`),
  `DisjointSetsConfigurations` (10, `DisjointSetsBenchmarks`, the admitted outside-the-contract direct baseline and
  the nine contract arms, with `Dedicated` generating the historical `ThroughTheContract` arm name),
  `KeyedDisjointSetsConfigurations` (10, `KeyedDisjointSetsBenchmarks`, seven law configurations plus three admitted
  benchmark combinations among them, with `IndexedHashQuickFind` generating the `IndexedQuickFind` arm name),
  `RateLimitPolicyConfigurations` (3, `RateLimitPolicyBenchmarks`, the bucket and GCRA verified and the sliding
  window admitted as incomparable by declaration) and `SlidingWindowLimiterConfigurations` (5,
  `SlidingWindowLimiterBenchmarks`), `QueueConfigurations` (11, `QueueImplementationBenchmarks`, adding the
  direct-over-Queue baseline and the
  two-stack, block and shifting deque compositions) and `StackConfigurations` (10, `StackImplementationBenchmarks`,
  adding the direct-over-Stack baseline and the two-stack, block and shifting deque compositions). Twenty-nine
  benchmark-only experiments generate benchmark arms, their configurations admitted with the reason that they have
  no generic law suite and their harness tests hold the arms to one another: `ReduceOrderConfigurations` (2,
  `ReduceOrderBenchmarks`), `TreeFoldEvaluationConfigurations` (2, `BalancedTreeFoldBenchmarks` and its
  `SecondBenchmark`, `SkewedTreeFoldBenchmarks`), `FoldTierConfigurations` (3, `FoldTierBenchmarks` and its
  `SecondBenchmark`, `SkewedFoldTierBenchmarks`, whose tree, DAG and graph tiers are static strategies on the
  configuration types), `VisitGuardConfigurations` (2, `VisitGuardBenchmarks`, whose unguarded and tracked reduce
  tiers are static strategies), `ArrayTreeWalkConfigurations` (2, `ArrayTreeWalkBenchmarks`, whose class-node and
  array-index walks are static strategies), `BinaryTreeRepresentationConfigurations` (12,
  `BinaryTreeRepresentationBenchmarks`, whose matrix cells are static strategies over the form and dedicated tree,
  the graph tier's tree form twice — dense guard and tracked guard — so guard storage is a one-factor comparison),
  `WeightedRepresentationConfigurations` (4, `WeightedRepresentationBenchmarks`, whose Kruskal and Prim cells
  over the two weighted representations are static strategies), `BinaryTreeFoldFormConfigurations` (6,
  `BinaryTreeFoldFormBenchmarks`, whose fold forms are static strategies over the dedicated tree, with the fold
  forms moved into the declarations assembly), `DecreaseKeyFrontierConfigurations` (5,
  `DecreaseKeyFrontierBenchmarks`, whose frontier strategies wrap Dijkstra around the indexed heaps and scanned
  queue), `HeapSiftConfigurations` (6, `HeapSiftBenchmarks`, whose hand-written and general-walk strategies
  and four composed maintenance strategies carry the push-pop checksum workload), `MeldImplementationConfigurations` (8,
  `MeldImplementationBenchmarks`, whose queue strategies run the meld tournament over the seeded runs) and
  `ConnectedComponentsOrderConfigurations` (2, `ConnectedComponentsOrderBenchmarks`, whose depth-first and
  breadth-first order strategies count the grid's islands through ConnectedComponents' multi-root entry) and
  `ShortestPathHeuristicConfigurations` (2, `ShortestPathHeuristicBenchmarks`, whose Dijkstra and A* strategies
  run over the open weighted grid), `GridShortestPathConfigurations` (2, `GridShortestPathBenchmarks`, whose
  reference-node and value-vertex witnesses search the same board) and `MergeSortSequenceConfigurations` (5,
  `MergeSortSequenceBenchmarks`, whose dedicated-array and sequence sort strategies copy, sort and report the
  largest element), `HammingValueDistanceConfigurations` (2, `HammingValueDistanceBenchmarks`, whose reference-node
  and value-vertex witnesses search the Hamming graph) and `HammingMutationSearchConfigurations` (2,
  `HammingMutationSearchBenchmarks`, whose reference-search and value-vertex witnesses search the mutation space)
  and `PointAddRangeQueryConfigurations` (7, `PointAddImplementationBenchmarks`, whose Fenwick, segment tree,
  square-root-block and plain-array structures run the point-add script), `RetrogradeAnalysisConfigurations` (2,
  `RetrogradeAnalysisBenchmarks`, whose hand-laid and reversed-successors strategies solve the take-away game),
  `StateSpaceWalkConfigurations` (4, `StateSpaceWalkBenchmarks`, whose reference and value strategies serve the
  map and search templates) and `PointAddRectangleQueryConfigurations` (7,
  `PointAddRectangleQueryBenchmarks`, the dynamic structure cells whose law coverage lives in
  `RectangleQueryConfigurations`) and `ConnectFourSearchConfigurations` (4, `ConnectFourSearchBenchmarks`,
  whose plain negamax, alpha-beta and deepening strategies value the position), `GomokuSearchConfigurations` (2,
  `GomokuSearchBenchmarks`, whose alpha-beta and continuous-fours strategies judge the forced win) and
  `BitboardGameConfigurations` (2, `BitboardGameBenchmarks`, whose mask-template and line-shifting strategies value
  the board), `KruskalPartitionConfigurations` (6, `KruskalPartitionBenchmarks`, whose partition strategies run
  inside Kruskal), `BufferCapacityConfigurations` (2, `BufferCapacityBenchmarks`, whose unbounded and bounded
  churn strategies run the circular buffer) and `SubstringIndexBenchmarkConfigurations` (4,
  `SubstringIndexBenchmarks`, whose prepared strategies hold each concrete index; law coverage lives in
  `SubstringIndexConfigurations`) and `RightToLeftBinaryTreeConstructionConfigurations` (6,
  `RightToLeftBinaryTreeConstructionBenchmarks`, whose dedicated, bounded, positional and slot-tree strategies build
  the representation and answer its root) and `RightToLeftBinaryTreeReadingsConfigurations` (7,
  `RightToLeftBinaryTreeRightSideBenchmarks` and its `SecondBenchmark`, `RightToLeftBinaryTreeReverseInOrderBenchmarks`,
  whose prepared strategies read the right side and reverse in-order, with the array-view helpers moved into the
  declarations assembly). Thirteen gained generated law configurations only: `SubstringIndexConfigurations` (4),
  `PriorityQueueConfigurations` (25), `CompleteTreeHeapConfigurations` (14),
  `MeldablePriorityQueueConfigurations` (16), `IndexedPriorityQueueConfigurations` (8),
  `WeightedSuccessorsConfigurations` (2), `MutableSequenceConfigurations` (4),
  `TrieKeyConfigurations` (6), `RightToLeftBinaryTreeContractsConfigurations` (6, whose hook types build each
  random tree and read its labels, referenced as extra suite arguments), `BinaryTreeOrderContractsConfigurations`
  (2, whose hook types supply the search tree's source, root, count and values),
  `TreeSuccessorContractsConfigurations` (11, whose hook types supply the tree witness and roots over a fixture),
  `DagSuccessorContractsConfigurations` (3, whose hook types supply the DAG witness and roots over a fixture) and
  `BitboardGameContractsConfigurations` (2, whose hook types build the game over a board); their benchmark
  experiments, where present, are declared in the benchmark-only families above.
  - *Model.* `ConfigurationAttribute` gains `LawSuiteArguments`, the generic arguments a multi-parameter law suite
    takes after the factory's return type; `LawSuiteShape` closes a suite of any arity from those arguments, accepts
    an abstract `Create` or `Build` method as the generated override's target, and `LawConfigurationWriter` refuses
    a configuration that supplies the wrong number; a suite with no abstract creation method (the bitwise sets'
    static-abstract `Empty`) generates a closed configuration class alone; a configuration may name a refined `LawSuite`
    of its own, and an abstract `Create` or `Build` is found through the suite's bases. `DeclaredFamily.States` matches an open generic contract
    definition against every closed instantiation a configuration implements, so families whose configurations vary
    in order or children (`ISuccessors<,>`, `IWeightedSuccessors<,,>`, `IPriorityQueue<,>`, `ICompleteTreeHeap<,,>`,
    `IMeldablePriorityQueue<,,>`, `IIndexedPriorityQueue<,,>`, `IMaxXorSet<>`, `IXorMultiset<>`) declare one
    contract. `ArmTemplate` now takes type
    parameters after the configuration's own and substitutes them from those same extra arguments, so
    `UnweightedRepresentationConfigurations` generate `GraphRepresentationBenchmarks`'s
    `[Benchmark]` methods over `<TSuccessors, TChildren>`. `FamilyAttribute` gains `SecondBenchmark` for a
    second benchmark class sharing the same configurations under another workload, and `ConfigurationAttribute`
    gains `Template` to select a named `[ArmTemplate]` on a class with several — including a non-generic template
    such as the direct-over-Queue and direct-over-Stack baselines — with the declaration benchmark tests holding
    every named class to the declarations. `ArmTemplate(Prepared = true)` instead has the generated part declare a
    field per configuration and a `PrepareDeclaredConfigurations` method that builds them once, each arm reading its
    field, and `FamilyAttribute.Preparation` names the holder method (such as `Filled`) wrapped around each
    constructed configuration before storage; the seven use-only twins, `MaxXorSetQueryBenchmarks` and
    `GraphWalkBenchmarks` use it as their family's `SecondBenchmark`, so their setup stays outside the timed call
    while the arms are generated.
    `TrieContractTests` now closes over the configuration's trie, key, letter and a hooks type implementing
    `TrieKeyConfigurations.ITrieKeyHooks<TTrie, TKey, TLetter>`, its key drawing and operations delegating to the
    hooks' static methods; the generated configurations override only `Create`, and the trie-key family's contract
    is `object` because the word and bit tries expose no common library interface. `RightToLeftBinaryTreeContractTests`
    likewise closes over a hooks type implementing
    `RightToLeftBinaryTreeContractsConfigurations.IRightToLeftHooks<TTree, TVertex, TChildren, TSlots>`, whose
    `Build` and `LabelOf` build each random tree; its generated configurations are empty closed classes over the
    declared tree types. `BinaryTreeOrderContractTests` closes over
    `BinaryTreeOrderContractsConfigurations.IBinaryTreeOrderHooks<TSource, TVertex, TSlots>` supplying the search
    tree's source, root, node count and vertex values. `DagSuccessorsContractTests` and its tree refinement close over
    hooks types supplying the witness and roots (`IDagSuccessorsHooks` and `ITreeSuccessorsHooks`), with generated
    configurations empty over the closed witness types. `BitboardGameContractTests` closes over
    `BitboardGameContractsConfigurations.IBitboardGameHooks<TGame, TState, TShape>` supplying the game over a board.
    `ConfigurationAttribute` gains
    `ArmName` for a benchmark arm whose historical name differs from its configuration's name (the disjoint set's
    `Dedicated` configuration generating `ThroughTheContract`); the disjoint-sets benchmark now also generates its
    outside-the-contract `DirectOverDisjointSet` baseline as an admitted configuration and all contract arms.
    `PriorityQueueContractTests` and
    `IndexedPriorityQueueContractTests` close over `<TQueue, TOrder>` so the configuration's closed type is the
    first generic argument, and the indexed stamped-map configuration uses the library's public
    `DenseRangeVertices` in place of the tests project's internal `ArrayVertices` fixture (same 0..keys-1 dense
    universe) so the declarations assembly can name it.
  - *Generators and tests.* All 280 core benchmark configurations generate arms across the fifty-six benchmark
    declarations and their twelve second benchmark classes through arm templates (normal, named or prepared); all 277
    new law configurations are generated from declarations. The new generator probes cover the suite arguments and
    refusal; `FamilyDeclarationsTests` and `FamilyDeclarationsBenchmarkTests` cover all 77 families and both
    benchmark classes of each family that names one, with `ArmConstructions` counting each distinct configuration
    type once per arm. Core tests pass; Learning tests pass 302; the fixed and migrated benchmark harnesses and
    generator probes pass. The learning index and coverage page are regenerated (456 configuration rows each). No
    timed benchmark run was performed for this extension; P5.3's A/A remains the phase measurement pass. No
    priority-1 experiment area from the review remains open.

- **Program T: sequences as rooted functional graphs (the owner's review of 2026-12-21).** The
  review asked whether the separation of sequences and graphs is fundamental and whether the
  DataStructures/Algorithms split is a noun/verb metaphor, taking a linked list as the structure that
  should satisfy both contracts. Five points were settled. A sequence is a derived concept, not a
  sibling of a graph: a rooted functional graph with a unary partial successor relation and a
  distinguished start. Unary arity is a capability, `ITrySuccessor<TVertex>`, not a topology tier;
  acyclicity remains orthogonal and the Fenwick parent steps need both promises. No single
  `ISequence` contract is added, since indexed and linked sequences share no operation. The
  DataStructures/Algorithms split is a tier rule — capabilities and witnesses against generic
  engines — and the reframe is recorded in §2, §13.5 and §13.6. Partial functional relations (the
  linked forward link and the Fenwick parent step) are kept apart from the total `Permutation.Apply`;
  only the partial pair shares `ITrySuccessor`, with `IParentStep` as its tree-tier acyclicity
  refinement. The adapter never becomes the hot path: `LinkedSuccessors.TryNext` reads the node's
  `Next` field directly, and the A/B must show it costs nothing within A/A variability or the adapter
  reverts to the field path. Program T's items carry the implementation; T1 records the reframe, T2
  introduces the contract and witnesses, T3 generalizes the parent-chain and cycle walks, T4 records
  the linked identity in the concept index without moving folders, and T5 verifies and measures.

- **The computation beneath the games, and the facts nothing held (L2, L3, L7 and L12's rows, 2026-12-24).**
  The owner asked for the plan's remaining gaps. L3's direction decided how: no game was added, and each
  search takes what a game can promise.
  - *Search.* `MonteCarloTreeSearch` needs only the rules of a game, so it plays what no evaluation
    describes. `CandidateGame` is a game with fewer moves, so pruning composes with every search and none
    changed. `IForcedWin` proves wins: at once, by threats (`ContinuousThreats`, any threat over any proof
    of winning) or by Hex's virtual connections; `ProvedGame` ends a line where one is found. Passing is a
    capability of its own (`IPassing`), since only some games have a null move. Evaluations are in units of
    the game's own score (`ScaledGame`), so a won game outweighs any estimate. Pentago needed no evaluation: the
    open lines of its board serve. Code-breaking rules are one family, an objective over how a guess splits
    the candidates; Knuth's minimax is one of four, each held to its published total.
  - *Permutation puzzles.* `GeneratorWords` writes any element of a permutation group as a product of its
    generators (Minkwitz), which solves a cube of any side with nothing said about cubes, in many moves. Few
    moves take distance tables over two orbits at a time and iterative deepening (`FewestMoves`), as
    Kociemba's two phases do for the 3x3x3.
  - *Tetris.* A rotation system is a witness: turning about a corner, or the Guideline's five offsets per
    orientation, from which its published kick tables follow. A player ranks the places a piece can come to
    rest, those reached only by a kick among them.
  - *Winning rows.* `LatticeLines` builds them on a box of Z^n, flat or with its edges joined. `MnkGame` keeps
    its own generator, whose static shape folds.
  - *Bytes.* A float format is two widths, and one engine decodes and rounds; `Binary64` became a preset of it
    and keeps its constants. An encoding reads one character or says how many bytes the ill-formed start
    takes, so replacing them is the codec's choice and agrees with Unicode's recommended practice.
  - *Language.* Inflection is spelling rules over a word's last letters and closed lists of exceptions.
    Stress decides a doubled consonant and spelling does not show it, so longer words that double are listed.
  - *Lattices.* The fourteen Bravais lattices are data. `LatticeIsometries` finds the maps between two lattices
    from their Gram matrices, so a test counts each one's symmetries and shows that the other fourteen pairs of
    cell and centering are listed lattices or less symmetric.
  - *Caches.* `WeighedCache` composes eviction, admission and weight. It is no `ICache`, whose `Set` promises to
    store. Several victims in a row is a promise MRU does not keep, so it is a contract of its own
    (`IVictimSequence`) that the cache asks for. `PolicyCache` stays: it is the case of unit weights and no
    admission rule, without their cost. TinyLFU and the other algorithms W11 names were left to the owner.
  - *Proof.* Expected values come from outside: published totals and kick tables, .NET's encodings and float
    types, exhaustive search on small games, group orders. Twenty-four mistakes planted one to a file each failed
    a test. No benchmark was run, by the owner's directive of 2026-12-04, so no speed is claimed.

- **Eviction that remembers, and arithmetic that rounds (W11's eviction half and W12, 2026-12-24).** The
  owner opened both. W11's other half, lock-free structures, stays closed.
  - *Eviction.* A policy that learns from the keys it gave up has to know which key is coming, so
    `IEvictionPolicy.SelectVictim` is told the newcomer. ARC, 2Q, S3-FIFO and segmented LRU are rules over
    one structure, `KeyedSegments`: ordered lists that together hold each key once. W-TinyLFU takes its main
    part as a type argument, which has to show its next victim before giving it up (`IVictimPreview`). LIRS
    remembers a bounded number of names where its paper lets the stack grow. CLOCK-Pro's hot hand pushes the
    other hands along, which the paper leaves open.
  - *What a policy is held to.* A slow model of its paper, step by step on the same traces, and Belady's
    choice, which knows the future: `CacheReadings.MostHits` counts the most hits any policy could have. Over
    200 entries and 200,000 requests that follow a Zipf law, that is 61.2 percent; LRU gets 39.9, LFU 50.0
    and the six from 48.3 to 51.2. On a loop of 260 keys LRU, LFU and ARC get none, and LIRS 76.1 of a
    possible 76.7. When the favorites change, LFU falls to 9.9 while the six hold 47.2 to 49.0. These are
    counts, not times.
  - *Where the numerical engines went.* By what they compute on, as everything else is placed: matrices, real
    functions, vector fields, complex functions, sequences. There is no folder for the subject. A choice that
    has alternatives is a type argument: the preconditioner, the tableau, the splitting, the quadrature rule,
    the slope rule, the window, the kernel. A linear map is what `Apply` does (`ILinearMap`), so conjugate
    gradients, GMRES, Arnoldi and the implicit time steps take a dense matrix, a sparse one and a grid's
    Laplacian alike.
  - *What gave way.* `SymmetricSpectrum` returned only eigenvalues; `SymmetricEigenbasis` finds the axes too, and
    the graph, quantum and semidefinite code reads it. Least squares by the normal equations lost twice the
    digits; `SecondMomentEstimators` now fits by QR, and its first principal component takes any number of
    columns. The fast Fourier transform multiplied its way round the roots of unity and drifted; it reads a
    table. `LimitTheorems` and `MetropolisHastings` divided a random word by its largest value, so a fraction
    could be 1; `Pcg32.NextFraction` cannot.
  - *What stayed.* `MatrixRank`, `LinearSystem`, `PolynomialRoots` and `LeastSquares.FitLine` answer other
    questions (a rank under complete pivoting, whether a system can be solved, every root at once, a line in
    closed form), so they are not second copies of an engine.
  - *Proof.* What a test of rounded arithmetic may claim is §18.6. The outside values include NIST's certified
    regression on Longley's data, Rosser's matrix, Arenstorf's orbit, Robertson's stiff reaction, Harris's
    table of windows and Padé's table. Some seventy planted mistakes each fail a test, except two that change
    no answer. No benchmark was run.
- **A law has a strength (Program Y's proof E, its laws, 2026-12-24).** `Addition<double>` and
  `PlusTimes<double>` claimed in their types that a sum of doubles is associative, and took it back in a
  comment. Every structure over a monoid accepted them, a Fenwick tree too, which subtracts.
  - *What was wrong already.* `AlgebraicPathClosure` over doubles, on 60 vertices with no negative cycle and
    no distance above 10, was off by more than 1e10: its cells feed on rounded cells. `BellmanFord` and
    `SemiringRelaxation` reported a negative cycle in 20 graphs of 20 that have none, with distances good to
    4e-14. The closure now refuses an edge that improves a path where extending rounds, the relaxation can
    answer `Undecided`, and the others take integers only.
  - *Three rungs.* The operation alone, its laws up to a stated error, its laws exactly (§11.4). The exact
    contracts derive from the rounded ones and answer 0 for the error. A rounding witness has no default to
    fall back on, so one that leaves its error out does not compile.
  - *One error for each operation, and a size for each.* Min-plus chooses exactly and extends with rounding,
    and a complex product is off by up to √5 units of roundoff where a sum is off by one, so one number for
    a whole semiring would be wrong for one of its operations. The error is measured against the sizes that
    went in, not against the result, which can be far smaller.
  - *What asks for what.* Only a fold in one fixed order needs no law. The trees, the scans, a Markov chain and
    a weighted automaton regroup, and take the laws up to rounding. Subtracting a prefix, and comparing two
    results to decide something, need the exact ones. `WeightedTransducer` is of the second kind: its
    constructor asks whether a sum has stopped changing.
  - *Integers by constraint.* `IBinaryInteger` stands for "nothing rounds" where a type has no operation to
    pass in. Every caller of the ones that now have it used `int` or `long`; ten calls of the ordinary sum
    and product over `double` changed to `FloatingPlusTimes` and nothing else.
  - *An exact law can still be the wrong law.* `LexicographicProduct` said in a comment that its first
    semiring must be cancellative and asked only for an exact one, so it accepted max-min: widths 3 and 2 are
    both 1 after a step of width 1, and a tie-break by length could keep the longer path. A review of these
    commits found it. `ICancellativeSemiring` is that law, and `ExtendedMinPlus` lacks it as well, because
    minus infinity absorbs every distance.
  - *What stays false.* `ComplexField`, `QubitVectorSpace`, `ComplexNumbersCStar` and `ComplexPairCStar` claim
    exact laws over doubles. A field and a C*-algebra have no rounded form in the library yet, and no
    structure that relies on an exact law takes them. `ExactLawClaimTests` lists them and refuses a fifth.
  - *What the move found.* Six files each listed which folders are the library, and five were older than
    `Relations/`: the knowledge model had no fact about any type there, and moving the laws would have dropped
    193 more. The model now asks the assembly, and the architecture tests share the list that `LayeringTests`
    enforces. A family nobody has judged counts as code a baseline must write for itself.

Deferred by the owner: generalizing beyond what is exact, such as geometry on surfaces of varying
curvature. This waits until the architecture is stable, and then happens only if it helps.

Open items:

- **LC 773 reads 1 to 3% slower** since its graph became a `StateGraph` (7408f14b). A variant
  with the problem's own non-generic topology recovered part of the gap. What remains is no larger
  than the spread on identical code, and its cause is not settled.

## 17.13 Enrollment history

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1713-the-catalog-harness-generated-benchmarks-and-one-test-not-a-class-per-problem).

The enrollment record below moved from ARCHITECTURE.md §17.13 on 2026-12-19; the active
catalog-harness rules stay there.

**Enrolled.** Every solution, 1,105 (2026-11-06): the 3 of the pilot, 593 of the 619 that every case passes
in under 250 ms each, and 509 more:

- 14 were found once the importer's first two fixes landed or their folder was matched to its slug
  by hand (`3sum`, `01-matrix`, `132-pattern`, ...).
- 5 were found once examples stopped being paired with inputs their statement never shows, among
  them Check if There is a Valid Path in a Grid, whose strategies had been right all along.
- Minimum Operations to Equalize Subarrays and Number of Possible Sets of Closing Branches took
  their inputs in another order than LeetCode's. Their parameters now follow LeetCode's order.
- Car Fleet had a public helper named like a strategy, which the harness ran as one, and a generated
  case with a car already at the target. The helper is `ArrivalTimesNearestTargetFirst` now, and
  `CarFleetPromise` states the promise that case breaks.
- The 27 whose strategies rewrite their input, once the generator copied inputs for them.
- GCD Sort of an Array, whose recorded outputs had been prose until the importer stopped recording
  those. The first probe ran before that fix, and a second probe of every unenrolled solution, on
  2026-11-04, found it passing.
- All Elements in Two Binary Search Trees, whose collect-and-sort strategy parted from the catalog on
  46 generated cases holding trees that are no binary search trees. Its promise drops them.
- 20 whose failing cases each broke a constraint the statement states in prose, now stated by a
  promise type each: an even count (Array Partition), no zero-sized asteroid, only `+`, `-` and
  balanced parentheses (Basic Calculator), letters only (Camelcase Matching), a string as long as the
  tree (Check if DFS Strings Are Palindromes), a search tree (Closest Nodes Queries) or a search
  tree's preorder, at most 30 bits, circles inside the first quadrant, heights up to 100, unique
  ratings, a rotated increasing array, one repeated value from 1 to n, edges to nodes of the graph,
  a bit inside the string, k up to the value count, a square image, no self-loop or repeated edge
  (Count the Number of Complete Components), one valid postfix expression, and numbers without
  leading zeros (Add Two Numbers). Every promise keeps judged cases, at least 14 of them. Basic
  Calculator's two strategies had parted on expressions with a parenthesis left open, where the
  catalog records one strategy's answer. Flipping an Image flips in place, as LeetCode lets it, so
  it also carries `[RewritesInput]`.
- 35 more on the same footing, among them a self-loop (Longest Cycle in a Graph, Maximum Employees to
  Be Invited to a Meeting), repeated points (Max Points on a Line, Minimum Area Rectangle), piles not
  in threes, an unreachable end (Jump Game II), unsorted arrays (Median of Two Sorted Arrays) and
  inconsistent observations (Loud and Rich). K Closest Points to Origin answers in any order, and
  its promise rules out a tie at the kth distance. Three promises read the constant their solution
  already states (Maximum Number of Coins' `GroupSize`, Minimum Moves to Spread Stones' `GridSize`,
  Perfect Rectangle's corner indices) rather than state it again.
- Longest Substring with At Least K Repeating Characters, once its brute force stopped answering 0
  for k = 1. A character's first occurrence put it below k and its kth lifted it out, in an
  `else if`, so with k = 1, where the two are one occurrence, only the first happened. The catalog's
  16 cases with k = 1 found it, where the published examples have none.
- Split Linked List in Parts, once a missing part was written `[]` as LeetCode writes it. It rewires
  its list in place, so it carries `[RewritesInput]`.
- 30 more promises, among them search trees of unique values (Range Sum of BST, Search in a Binary
  Search Tree), square grids, balanced parentheses, a special binary string, unique answers (Top K
  Frequent Elements, in any order; Two Sum II, counting pairs in one pass), and answers that fit 32
  bits, checked with exact arithmetic (Product of Array Except Self, Unique Paths). Remove
  Duplicates from Sorted List II relinks its list, so it also carries `[RewritesInput]`.
- 5 whose statements accept an answer within 10^-5, once the judge honoured that: Angles of a
  Triangle, Calculate Amount Paid in Taxes, Minimum Area Rectangle II, Statistics from a Large Sample
  and Car Fleet II. Car Fleet II's promise also drops a case listing its cars backwards.
- 3 whose answers free an inner order too, once the judge had rules for that: Group Anagrams and
  Critical Connections in a Network (`AnyOrderThroughout`), and Find Critical and Pseudo-Critical
  Edges in Minimum Spanning Tree (`EachInAnyOrder`). The last two promise a connected network, which
  the generated cases did not always keep.
- Accounts Merge, whose generated cases gave one email to accounts of different names. The statement
  makes one person of accounts that share an email, and its promise drops the rest.
- Print Words Vertically, once its recorded example kept the spaces of `"   T"` (§17.12).
- 5 whose failing cases each recorded an answer past 32 bits, once the importer dropped those
  (§17.12): Coin Change II, Combination Sum IV, Decode Ways, Baseball Game and Replace Non-Coprime
  Numbers in Array.
- 14 more promises, among them an acyclic graph (All Ancestors of a Node in a Directed Acyclic
  Graph, checked by the library's topological sort), no move after a win (Find Winner on a Tic Tac
  Toe Game, on Domain's tic-tac-toe rules), a rooted tree with one edge added (Redundant Connection
  II), roads that never cross (Shortest Distance After Road Addition Queries II), a search tree (Find
  Mode in Binary Search Tree, in any order), unique positions (Erect the Fence, in any order), and a
  whole x where there is one (Solve the Equation, read term by term rather than through the
  strategies' parse). Gas Station and 3Sum Closest promise a unique answer, which generated cases
  broke with several stations that could start or two sums tied for closest.
- 12 whose statements accept any of several answers, once an answer check could judge them: Longest
  Palindromic Substring, Longest Duplicate Substring, Sort Characters By Frequency, Subarray With
  Elements Greater Than Varying Threshold, Convert Sorted Array (and Sorted List) to Binary Search
  Tree, Cracking the Safe, Create Grid with Exactly K Paths I, Build a Matrix With Conditions, Valid
  Arrangement of Pairs, Smallest Sufficient Team, and Maximum Nesting Depth of Two Valid Parentheses
  Strings. The last two also promise what their generated cases broke: a valid parentheses string,
  and pairs that make one path.
- 3 whose strategies call a static local function, once neither the harness nor the generator took
  the compiled function for a strategy. It is an internal method of the class named for the strategy
  around it (`<CountByLoop>g__Step|0_0`), so it carries that strategy's `By`; read from the solutions
  assembly's metadata, as the generator reads it, no code can name it. Combination Sum (in any
  order), Convert BST to Greater Tree (which rewrites its tree, so `[RewritesInput]`) and
  Maximum Sum BST in Binary Tree.
- 24 whose strategies take a role type for one LeetCode input, such as Find the Index of the First
  Occurrence in a String's `Haystack` and `Needle`, once the notation reader and the generator read
  one as the value it holds. Four also promise what generated cases broke: a lock mask as long as its
  string (Check if a Parentheses String Can Be Valid), one index per query character (Longest
  Substring of One Repeating Character), exactly one `*` (Substring Matching Pattern) and unique words
  (Word Ladder). Stamping the Sequence's answer check takes any stamp sequence that spells the target.
- Number of 1 Bits and Reverse Bits, once the reader and the generator read a `uint`. A rectangular
  array would have let four grid solutions in too, but Number of Possible Sets of Closing Branches
  hoists a `long[,]` overload beside its LeetCode-shaped one, which the generator could not then tell
  apart (§17.4), so grids stayed unread. It reads each question's signature now, but the four grid
  solutions' baselines are unmemoized recursions that would need a case limit first.
- 12 with a hoisted overload the notation reads too, once the harness and the generator bind the one
  LeetCode's signature shapes: Linked List in Binary Tree, Minimize Manhattan Distances,
  Non-overlapping Intervals, Partition Equal Subset Sum, Path Existence Queries in a Graph II, Queue
  Reconstruction by Height, Russian Doll Envelopes, Sliding Puzzle, Sorting the Sentence, Step-By-Step
  Directions From a Binary Tree Node to Another, Two City Scheduling and Valid Square. Three also
  promise what generated cases broke: a queue that can be reconstructed, words numbered from 1, and
  two different values of a tree whose values are unique.
- Collect Coins in a Tree, once its strategies took `(coins, edges)` in LeetCode's order and promised
  a tree of one node per coin; Words Within Two Edits of Dictionary, once the trie work beside it
  landed, with a promise that every word has one length; Power Grid Maintenance, once its grouping
  helper stopped being named like a strategy (`ConnectedGridsOf`, as Car Fleet's was renamed); and
  Increasing Order Search Tree, which relinks its tree, so `[RewritesInput]`.
- 7 whose strategies take several of LeetCode's inputs as one tuple or record, once consecutive inputs
  could be read into one: Cheapest Flights Within K Stops, Minimum Time to Reach Target with Limited
  Power, Minimum Moves to Capture the Queen, Minimum Weighted Subgraph With the Required Paths, Maximum
  Total Beauty of the Gardens, Path with Maximum Probability (within 10^-5, promising edges and
  endpoints that are nodes of the graph) and Find Substring With Given Hash Value (promising lowercase
  letters and a window that has the hash, which generated cases broke). Rectangle Area and Circle and
  Rectangle Overlapping read now too, but their unit-grid arms take seconds over the catalog.
- 10 answered in place, once the attribute could say so: Move Zeroes, Sort Colors, Rotate Image, Set
  Matrix Zeroes, Game of Life, Surrounded Regions, Flatten Binary Tree to Linked List, Recover Binary
  Search Tree, Reorder List and Wiggle Sort II, which also takes any valid wiggle through an answer
  check. The dataset records no changed input for such a question, so each is judged on its 2 or 3
  examples; every generated case is still timed, and holds the arms to one another.
- 72 design questions, once call scripts could be replayed (2026-11-05). 61 bind as they are, their
  instances answering every call by its name. 11 state a `Calls` type: LRU Cache and LFU Cache (get's -1),
  Implement Queue using Stacks (`IsEmpty`), Implement Trie (`IPrefixSet`'s `Add`, `HasKey`,
  `HasPrefix`), Design SQL (ins, rmv, sel, exp), Subrectangle Queries and Detect Squares (corners and
  points as LeetCode lists them), Design Bitset (`ToBitString`), Walking Robot Simulation II, Design
  Memory Allocator and Design Graph With Shortest Path Calculator. Longest Uploaded Prefix and Seat
  Reservation Manager each have a strategy that needs no count, whose factory takes LeetCode's count
  all the same. 37 of the 72 first gained factories, their strategies having been nested classes
  only.
- Complete Binary Tree Inserter, whose constructor takes the tree its insert calls grow, once a design
  class could copy its inputs (`[RewritesInput]`, as for a function question). The tests replay
  each script from inputs read fresh, but a benchmark that read its columns once would start every
  iteration after the first from the tree the last one grew. Its class fixes an iteration at 16 calls,
  and an `[IterationSetup]` per arm lays the scripts out 16 times, untimed, so each call spends a copy
  of the constructor's and the calls' arguments of its own. Its `Calls` type answers get_root with the
  inserter's `Root`.
- Minimum Number of Moves to Make Palindrome, promising a string that can become a palindrome: at most
  one letter appears an odd number of times. Both strategies nudge an unmatched letter inward and
  retry, so on the 38 generated cases that break it they never finished.
- 2 whose strategies leave out an input LeetCode lists, once each gained LeetCode's shape beside its own
  (§17.4): Longest Common Subpath (the city count) and Delivering Boxes from Storage to Ports (the port
  count, with a promise that every box goes to a port and fits one trip, which a generated case broke).
- 92 whose slowest strategy runs past the time a question's cases are allowed, once a reach could leave
  out the cases it cannot finish (2026-11-05). Every strategy ran every catalog case, smallest inputs
  first, each on a thread of its own with a 1.5 s deadline (Release build, 1 MB stacks as a test host
  gives). A question's reach is the bound - on one input's measure, a length, a nested array's element
  count or a value, or on two together for 9 of them - that keeps the most cases while every kept case
  finished in every strategy and each strategy's kept cases add up to 250 ms. A generator wrote each
  `<Problem>Reach`, its tests and the attribute from that bound; the order rule and a tolerance it read
  from the statement, as for the rest. The median question keeps 49% of its cases: from 3 of Manhattan
  Distances of All Arrangements of Pieces' 89 and 2 of Cat and Mouse II's 57 to all of Count Almost
  Equal Pairs II's and Permutation Sequence's; 34 keep under a third and 13 over nine in ten. Coin
  Change, Super Egg Drop and Nim Game, whose recursions overflowed the stack, reach amounts up to 6,
  150 floors and 1,000 stones.

  The reached cases showed what the slow ones had hidden. Permutation Sequence (a rank past n!),
  Probability of a Two Boxes Having The Same Number of Distinct Balls (an odd number of balls) and
  Count Increasing Quadruplets (a value outside the permutation) gained promises; Beautiful Array an
  answer check, since any beautiful array stands; and Select Cells in Grid With Maximum Score's helper
  stopped being named like a strategy (`RowsHoldingEachValue`). Best Time to Buy and Sell Stock IV
  gained LeetCode's shape, the budget k before the prices, beside its own.

  Pow(x, n) took its reach by hand, since its cost follows |n| and a bound on n itself would keep the
  most negative powers, the slowest of all: |n| up to 1,000,001 keeps 72 of its 78 cases. Its promise,
  that xⁿ lies within 10^4 and is defined, leaves out the generated cases that run to 10^72, where two
  correct strategies part in their fourteenth digit; within it, answers stand within 10^-5, the five
  decimals LeetCode prints.

  20 more followed the same day, from a second probe of the unenrolled solutions. 17 took the reach the
  generator states, Number of Valid Move Combinations On Chessboard among them once the chess rework
  beside it landed. 3 slow down with their numbers' size, not their count, so a bound on length kept
  few of their cases, and their reach is written by hand on a measure the generator cannot state:
  Check If It Is a Good Array's element sum up to 1,937,500,000 (113 of its 122 cases, against 11 by
  length), Matchsticks to Square's sticks summing to at most 114 (48 of 74, against 16), and Minimum
  Operations to Make Array Equal to Target's elements each within 999,999 of their target (97 of 105,
  against 1). The sums are measured cuts over the catalog's cases rather than the arms' costs: two
  numbers far apart in size cost a subtraction gcd more than their sum says.

  The reached cases cost the tests time: in a Debug build the solutions' tests went from 20 s to 38 s
  and the benchmarks' from a minute and a half to three, most of it brute-force arms whose kept cases
  `BenchmarkArmsTests` runs again for its repeat-call checks. A smaller budget than 250 ms would trade
  cases for that time.

  L12's P0.1 replaced that question-level reach with one per strategy (2026-12-02, IMPROVEMENT-WORKLIST-HISTORY.md):
  the question's reach type moved onto each strategy the probe measured over budget in the Debug tests,
  while a strategy that finishes the excluded cases lost it, and a question no strategy needed it for
  keeps the same cases as a comparison reach in `CatalogComparisons.cs`. The sets above still name the
  comparison each question times.
- 9 from the same second probe whose answers parted from the catalog's for a reason their statement
  gives (2026-11-05). Different Ways to Add Parentheses and Frequencies of Shortest Supersequences say
  any order stands, the second with a reach of up to 15 words. Course Schedule II, Sort Items by Groups
  Respecting Dependencies and Matrix Cells in Distance Order let any valid order stand, so each gained
  an answer check: every course after its prerequisites, every group in one stretch, the distance never
  falling. Four promise what generated cases broke: lowercase words (Check If a Word Occurs As a Prefix
  of Any Word in a Sentence, whose trie arm threw on "c++ c#"), a position within the row (K-th Symbol
  in Grammar, which also takes a reach of rows up to 22, its row expansion doubling each row), and a
  legal expression, checked by grammar without evaluating: Parse Lisp Expression (15 generated cases
  leave a parenthesis open, 8 put an expression where a variable must stand) and Parsing A Boolean
  Expression (22 give `!` several operands, read by the generator as the negated conjunction).
- 3 grid questions, once the reader and the generator read a rectangular array (2026-11-05): Cherry
  Pickup with a reach of grids up to 6 rows (60 of its 77 cases; an 8-row grid takes its unmemoized arm
  452 ms), Longest Increasing Path in a Matrix up to 50 cells (80 of 84), and Number of Increasing Paths
  in a Grid, every case of which its naive arm finishes. A `T[,]` is read from LeetCode's rows when they
  are of one length; rows of different lengths fill no rectangle and stop `[GlobalSetup]`, as any value
  that does not fit its type does. A grid parameter never matches a declared `integer[][]`, so a solution
  that hoists one beside its LeetCode-shaped overload, as Number of Possible Sets of Closing Branches does
  a `long[,]`, still binds the jagged one. The generator writes an array of a grid as `int[][,]`, since C#
  reads rank specifiers outermost first and `int[,][]` is a grid of arrays.
- 3 whose reach the first scan could not find, once a scan could take the cases in an order the caller
  chooses (2026-11-05): ordered by input length, three abandoned cases ended it before the cheap ones
  were timed. Find the Number of Possible Ways for an Event reaches 1,000,000 stage assignments,
  stageCount^n (20 of its 91 cases; 5^10 takes its brute force 546 ms). Kth Smallest Instructions
  promises a rank among its C(row + column, row) instructions, which 5 generated cases pass, and reaches
  6,435 of them (50 of the 85 the promise keeps), the count its enumerate-and-sort arm builds. Find the
  Shortest Superstring takes an answer check, any string as long as the recorded one that holds every
  word, and reaches 9 words (57 of 88), its permutation arm trying every order.
- Minimum Cost to Convert String I and II (2026-11-05), whose strategies take the three rule arrays as one
  tuple, beside an overload taking the distance table built from them. Once a rectangular array was read,
  that table's `long[,]` made a second overload a case could feed, and narrowing compared parameter
  counts, three each, with LeetCode's five. An overload now takes the declared count when its parameters
  take one input each, or when their widths add up to it, a tuple or record spread over as many
  consecutive inputs as `CatalogColumns` reads into it; the harness and the generator count alike. Each
  also promises what generated cases broke, 17 of I's and 20 of II's: a target as long as its source, a
  cost for every rule, lowercase letters, and in II each rule's change as long as its original.
- 3 whose unit-grid arms count every cell of the shapes' box, once the scan, ordered by that box's area
  and reading inputs spread over records, timed them (2026-11-05): no case is beyond them, only their
  sum. Rectangle Area reaches boxes of 4,000,000 cells (70 of 76 cases; the next three add 522 ms) and
  Circle and Rectangle Overlapping rectangles of 36,000,000 (111 of 114). Rectangle Overlap's scan has
  no reach: its 9,000,000-cell budget left out six of its 99 cases, and all six are refused by its
  declared domain (a box of at most int.MaxValue unit cells with positive sides), so P1.8-W2 removed
  the reach and the domain reports those six not applicable. Rectangle Overlap also promises rectangles
  of non-zero area, which one generated case breaks with a rectangle of no width, where its grid arm
  finds no overlap and the closed form one.
- Check If There Is a Valid Parentheses String Path, once it took LeetCode's `char[][]` beside its own
  `char[,]` (§17.4) and promised a rectangle of parentheses: 15 generated grids have rows of different
  lengths, which no `char[,]` holds. Every case it keeps finishes in 7.8 ms, unmemoized arm included.
- Modify Graph Edge Weights (2026-11-05), once its query tuple was read spread over LeetCode's inputs
  and an answer check took any valid assignment: each -1 edge from 1 to 2 * 10^9, every other edge as it
  was, the edges in any order, and the destination exactly target away. The check found the half-distance
  arm wrong. It priced each -1 edge by the input's order of its ends, source to the first and the second
  to destination, so on 5 generated cycle graphs, whose shortest path crossed an edge the other way, it
  gave up on assignments that exist. It prices the shorter crossing now. Over 20,000 random graphs of up
  to 7 nodes the old pricing answered 3,799 wrongly and the new none, judged by the check and by the rule
  that an assignment exists exactly when the all-floor distance is at most target and the distance
  without the -1 edges at least target.
- Minimum Time to Transport All Individuals, once each strategy took LeetCode's shape beside its own
  (§17.4): its counts n, k and m as one tuple read spread over LeetCode's first three inputs, of which
  the strategies need only the boat's capacity k, since n and m are the lengths of time and mul. It
  stands within 10^-5, the five decimals LeetCode prints, as Pow(x, n) does, and is judged on LeetCode's
  three examples, the catalog holding no generated case for it.
- 3 whose signature lists an input only LeetCode's judge reads, once each strategy took LeetCode's shape
  beside its own (§17.4), the judge's part done by `LeetCodeWireFormat`: Linked List Cycle, whose judge
  links the tail back to node `pos` (`WithCycleAt`; the cycle is built into the list read for the case,
  so `[RewritesInput]` hands each call a list of its own); Lowest Common Ancestor of a Binary Search
  Tree, whose judge names p and q by value (`NodeWithValue`) and prints the ancestor's value; and Delete
  Node in a Linked List, whose judge names the node by value and reads the whole list back from its head
  (`AnswersInPlace = true`). Each is judged on LeetCode's examples, the dataset holding none.
- Insert into a Binary Search Tree and Delete Node in a BST, whose strategies took the values a tree is
  built from, or the library's `BinarySearchTree<int>`, where LeetCode passes the tree. Each strategy took
  LeetCode's shape beside its own (§17.4): the tree's values in level order, which inserted one by one
  build the same search tree again. LeetCode lets any search tree of the right values stand, so an answer
  check reads an answer through `LeetCodeSearchTrees.InOrderValues` and accepts it when its values in
  order are exactly the old ones with the new value, or without the key, rising; and a promise drops the
  generated trees that are no search tree of unique values, which rebuilt from their values come back
  another tree.
- Clone Graph and Copy List with Random Pointer, whose strategies copy nodes of a type the notation does
  not read, once each took LeetCode's shape beside its own (§17.4): the graph as its adjacency list
  (`CloneGraphAdjacency`, in its folder, since its node is that question's own) and the list as
  `[value, random index]` pairs (`LeetCodeRandomLists`), built into nodes, copied, and read back the same
  way. Their judges refuse a copy that shares a node with what it copies, so a copy that does reads back
  as no graph or no list. The pairs' null index needed a value that may be absent: the reader reads a
  `T?` as null for LeetCode's null and as a `T` otherwise, and the generator writes it as `int?`. Both
  are judged on LeetCode's examples.
- Flatten a Multilevel Doubly Linked List, the same way: its judge writes the list level by level, a
  null ending each level and one more null for each node the next level does not hang from
  (`MultilevelListNotation`, in its folder), and reads the flattened list back as its values; a node
  that still has a child, or does not point back at the one before it, reads back as no list.
- Construct Quad Tree and Logical OR of Two Binary Grids Represented as Quad-Trees, once the reader and
  the answer writer took LeetCode's quad tree (`LeetCodeQuadTrees`): in level order, each node as
  `[isLeaf, val]`, and after the root every node's four children in turn, null where there is none, as
  a leaf's four always are. Construct Quad Tree could not take LeetCode's shape beside its own, both
  being its grid, so the harness reads and writes `QuadTreeNode` itself, as it does a binary tree.
  Logical OR's two materializing arms took LeetCode's two trees beside their own, which add the grid's
  side: a tree d levels deep stands for a side of 2^d, and a coarser leaf covers whole blocks of it. Its
  judge accepts either val on an inner node, so an answer check compares trees with the inner nodes'
  values set aside (`IsSameTree`); the catalog records them false, and the arms keep the true an
  input's inner node carried.
- Word Search II, Majority Element II, Expression Add Operators, Concatenated Words, Palindrome Pairs
  and Word Ladder II, whose statements leave the order of an answer's elements unsaid, as `AnyOrder`:
  LeetCode's judge is known to take each answer in any order, though no reordered answer was submitted
  to confirm it, LeetCode's session not being at hand (O11 in IMPROVEMENT-WORKLIST.md). Every strategy
  of the six answers every case in some order. Concatenated Words and Palindrome Pairs promise unique
  words, which generated cases with a repeated word break (`ConcatenatedWordsPromise`,
  `PalindromePairsPromise`), and Expression Add Operators reaches digit strings of up to 8 digits, a
  9-digit case running its depth-first arm past 250 ms.
- Shortest Matching Substring, Maximum Product of the Length of Two Palindromic Substrings and Lowest
  Common Ancestor of a Binary Tree, once the catalog could correct an output it imports. A correction
  is kept by hand in `Snapshot/Corrections/<slug>.json`, which the sync never writes: it names a case
  by its inputs, the output the case should record, and why, with what was run to know it, and
  `LeetCodeCatalog.Cases` records that output in place of the source's (`CorrectionFiles`). A test
  fails on a correction whose case no source holds any longer. Each correction was computed by a brute
  force over the case's whole space: the dataset records -1 where "xyz" holds a 3-letter match for
  "*x*z"; 25, 117 and 81 where every pair of non-overlapping odd palindromes gives 27, 117 and 81 (the
  dataset's own reference was wrong on 3 cases); and `[]` on every generated case of Lowest Common
  Ancestor of a Binary Tree, its reference having printed no node, where the deepest node on both root
  paths holds the value. That question took the shape Lowest Common Ancestor of a Binary Search Tree
  took - LeetCode names p and q by value and prints the ancestor's - and a promise of unique values,
  without which a value names no one node, drops its 2 generated cases with a repeated value. Shortest
  Matching Substring's strategies each take the pattern two ways, as LeetCode's string and as its
  three parts, and both overloads matched LeetCode's declared types alike. The narrowing now breaks
  such a tie by counting a one-value role type as that value's type, but only after the first match:
  counted there, it would tie Burst Balloons, whose role-typed overload would match as well as its
  plain one.
- 22 design questions, once an answer check could judge a whole script and C's array lengths stopped
  counting among a constructor's parameters. The harness reads a design script's arguments and answers
  as written (`JsonNode`), and an answer check `IsAccepted(string[] calls, JsonArray arguments,
  JsonArray answer, JsonArray recorded)` replays the script, reading `numsSize`, `matrixRowSize` and
  `matrixColSize` nowhere (`LengthCompanions`).
  - Twelve answer at random or let several answers stand, so each has an answer check, and each
    strategy draws from a seeded `Random` its object owns, so a replay draws the same values: All O`one
    Data Structure (getMaxKey and getMinKey name any key at the largest or smallest count), Insert
    Delete GetRandom O(1) and its Duplicates Allowed form (insert and remove answer as a replayed set or
    multiset does, getRandom a value held), Linked List Random Node, Random Pick Index, Random Pick with
    Weight (the index of a positive weight), Random Pick with Blacklist, Random Flip Matrix (a cell not
    flipped since the last reset), Shuffle an Array (any permutation of nums, and nums as given on
    reset), Generate Random Point in a Circle (within the radius, to 10^-5), Random Point in
    Non-overlapping Rectangles (a point on some rectangle) and Implement Rand10() Using Rand7(), a
    function question whose judge passes n and takes any n values from 1 to 10. With the checks
    stripped, 5 of the first four questions' 8 arms failed, the recorded draws differing.
  - Ten were not shaped as an instance and its calls. Each strategy gained a factory taking LeetCode's
    constructor and returning the object its calls go to (`IStockSpanner`, `IWordFilter`,
    `ITreeAncestor`, ...). Fancy Sequence's segment tree now doubles when full, LeetCode's constructor
    giving no capacity. Number of Recent Calls', Online Election's and Kth Ancestor of a Tree Node's
    batch functions are gone, their benchmarks replaying the calls instead. Prefix and Suffix Search
    maps `f` onto `Search` (`PrefixAndSuffixSearchCalls`). Kth Largest Element in a Stream and the two
    Range Sum Queries bound as they were once the lengths dropped.

  Where a hand-written benchmark times a strategy's one-shot algorithm (Shuffle an Array, Random Point
  in Non-overlapping Rectangles, Linked List Random Node, Online Stock Span, Prefix and Suffix Search,
  Range Frequency Queries, Range Sum Query - Immutable), that algorithm lives in a nested class named
  for the strategy (`FisherYatesDynamicArray.Shuffle`, `BackwardScan.Spans`, ...), which the
  benchmark and the strategy's object both call, and the strategy itself is its `CreateBy` factory,
  as in every other design question: every public `By` method group is a strategy and holds exactly
  one factory. None of the twelve has a dataset case, so each is judged on LeetCode's examples alone.
- 12 more, once corrections could record what a source lacks, a signature correction could fix
  LeetCode's metaData, and a JsonNode could take an input the notation reads into no type of this
  repository's own:
  - Evaluate Division, taking LeetCode's equations, values and every query at once beside its own one
    query (§17.4), to within 10^-5, with a promise that no two paths between variables multiply out to
    different ratios ("there is no contradiction"), which 15 of its 53 generated cases break: a cycle
    a/b = 2, b/c = 3, c/d = 0.5, d/a = 0.333, where each strategy answers with whichever path its walk
    meets first (`EvaluateDivisionPromise`).
  - Intersection of Two Linked Lists, whose judge joins listB into listA's tail from intersectVal,
    skipA and skipB (`IntersectionJudge`, the skips read together into one pair) and prints the node
    returned, read as its value, 0 for none; Populating Next Right Pointers in Each Node and its II,
    whose strategies already answered the judge's readout along the next pointers, '#' written as
    null; and Kth Smallest Path XOR Sum, which passed as it was. Each had examples whose outputs the
    statement states but the scrape could not read, so a correction records each one, from the
    statement and checked by a brute force run outside the repository.
  - Guess the Word, whose judge plays the hidden Master itself and prints a sentence, "You guessed the
    secret word correctly.", which each strategy's LeetCode shape returns from a `SecretWordMaster`
    built as the judge builds it, and a correction records; and Find Positive Integer Solution for a
    Given Equation, whose judge hands over one of nine hidden functions by id, of which the statement
    states two, x + y and x * y (`StatedCustomFunctions`), with a promise keeping the cases naming
    those, and its pairs in any order.
  - Serialize and Deserialize Binary Tree, Serialize and Deserialize BST and Encode and Decode TinyURL,
    once each strategy became one round trip, as the judge runs it: encode, then decode what was
    written, the result printed. The halves moved into a codec per strategy (`QueueCodec.Serialize`,
    ...), out of the `By` naming that marks a strategy, where the tests and benchmarks still reach them.
    A round trip that returned its input untouched would pass every case, where LeetCode's judge
    passes only the string between the halves, so each question's tests check the halves themselves.
  - Peeking Iterator, whose metaData lists a function of nums and commands though its examples are call
    scripts on a class: a signature correction (`Snapshot/Corrections/Signatures/<slug>.json`, with its
    reason) names the class, its constructor and its three methods, and the sync writes it into the
    question's file in place of the metaData's, so the harness and the generator both see a design
    question (`CorrectionFiles.WithCorrectedSignature`). A test fails when a question's file no longer
    holds its corrected signature.
  - Flatten Nested List Iterator, whose judge drains the iterator into a list: each strategy took that
    shape beside its own, reading LeetCode's nested list as a `JsonArray` (`NestedInteger.ListOf`). The
    narrowing now counts a JsonNode as the declared type when the notation reads that type into none of
    this repository's own, LeetCode's NestedInteger being the one, in the harness and the generator
    alike. Its factories took the name `FlattenBy`, beside their LeetCode shape.
- Sudoku Solver, once an in-place strategy could be a Try method: it returns whether it solved the
  board, which LeetCode's judge never reads, and leaves its answer in the board, in the harness and the
  generator alike. Of the dataset's 19 generated boards, 11 have no solution and four more than one, so
  a promise keeps the boards with exactly one, as LeetCode guarantees, counting each board's solutions
  to two with the library's backtracking engine over Sudoku's rule, branching on the most constrained
  cell (`SudokuSolverPromise`). The dataset records no board for the four it keeps, its reference
  printing nothing for a function answered in place, so a correction records each one's solution, from
  a brute force run outside the repository. The slow arm measured before no longer shows: both
  strategies answer all 20 cases in 25 ms.
- Maximum Number of Moves to Kill All Pawns, on a reach of two pawns, which keeps 4 of its 96 cases,
  two of them LeetCode's examples, as Cat and Mouse II keeps 2 of its 57. Its composed arm runs one
  BreadthFirstDistances search over the whole 50 x 50 board for the knight and for each pawn, so even
  a case of one pawn costs it 6 to 45 ms, and the catalog's cases 2.9 s in all; the brute-force arm,
  a BFS per point over an array, takes 1.3 s, most of it on the 15-pawn cases' memo of 2^15 masks.
  Up to three pawns, 17 cases, the composed arm takes 712 ms (measured 2026-11-06, Release, on the
  slower cores while another session's benchmark ran).
- Linked List Cycle II, the last, as Intersection of Two Linked Lists was: its judge links the tail back
  to the node at index pos and prints the node returned by its index, "tail connects to node index 1",
  or "no cycle", which each strategy's LeetCode shape returns, -1 for none; its three examples state
  their outputs in prose, so corrections record them.

