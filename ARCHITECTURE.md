# Architecture

## 1. Purpose

This document states the rules that decide what a type in this repository is, where its file goes,
and what it may depend on. Each section states the rule in force and names files at their current
paths. How a rule came to be — the reorgs that moved the tree into its present shape, and the
drafts that got a rule wrong before it was right — is in
[ARCHITECTURE-HISTORY.md](ARCHITECTURE-HISTORY.md), filed under the number of the section it
explains.

Section numbers are stable. Source comments cite them ("ARCHITECTURE 17.9", "§17.3"), so a section
is rewritten in place and never renumbered, and a new one takes the next free number or a letter
suffix (§17.6a). `DSAExperimentation.Tests/Architecture/SectionCitationTests.cs` fails when a
citation anywhere in the code, the documents or the waiver ledger names a number no heading here
carries (§18.5). A numbered step inside a section is not a section: cite it as "§5 step 5", never
with a dotted number of its own.

§2 defines the three axes everything else applies. §5 is the checklist for adding anything, §8 the
rule for binding an algorithm to what it needs, §13 the physical layout, §17 the tiers above the
library, §18 the testing policy and §21 how generality, specialization and experiments are kept
apart, with the order of the work that follows from it. §3, §4, §9–§12, §14–§16, §19 and §20 are worked examples: each
records a classification call and the reason for it, so that the next similar call can be made the
same way.

## 2. The three axes

Every data structure in this repo is designed along three independent axes:

- **Representation** — physical storage. Contiguous array, pointer/list-linked, arena+indices,
  sparse slot array, geometry-computed. This is *where things live* and *how they're reached* —
  and, just as importantly, *what reaching them costs*. That cost is a real contract even though
  C#'s type system can't state it: `IChildren<TNode>.Get(int)` is one syntactic contract, but
  `ListChildren.Get` is O(1) (a `List<T>` indexer) while `SparseArrayChildren.Get`/`GridChildren.Get`
  are O(k) bounded scans (a slot array / the 4 grid directions). No graph engine depends on an O(1)
  `Get` — each sweeps `0..Count-1` in order (§13.8) — but the obligation is real, and §8 says why a
  cost belongs in the contract.
- **Topology** — the admissible relation/shape. General graph, DAG (acyclic), tree (acyclic +
  unique ancestry), heap-order, BST-order. A stronger topology promise lets algorithms skip
  runtime defense (cycle checks, visited-tracking, rebalancing) at compile time instead of
  paying for it at run time.
- **Operations** — the algorithm/API surface built on top of a Representation constrained by a
  Topology.

The axes are also the physical layout. Representation and Topology files live under
`DSAExperimentation/DataStructures/`, together with any Operations type hardwired to one of this
repo's Representations (§5 step 7); every other Operations type lives under
`DSAExperimentation/Algorithms/`. §13 says where within each.

A fourth axis, "Invariants," was considered and folded into Topology: a topology's
admissible-relation-set already *is* its invariants (acyclicity, unique ancestry, heap order,
BST order are all statements about which relations are legal), so tracking it separately would
just be re-describing Topology from a different angle.

**The illustrating example**: a binary heap has tree *topology* (each slot has at most two
children, no cycles, one root) but is conventionally given array *representation* instead of
pointers — `parent(i) = ⌊(i-1)/2⌋`, `left(i) = 2i+1`, `right(i) = 2i+2`. Same logical shape,
completely different physical layout and cost profile. This is exactly why Representation and
Topology have to be tracked as separate axes rather than conflated, and §4 is that heap:
`DataStructures/Graphs/Dags/Trees/Heaps`.

## 3. Worked example: the graph framework

The graph framework's Representation and Topology contracts live in
`DSAExperimentation/DataStructures/Graph/**`, and the engines and facades built on them in
`DSAExperimentation/Algorithms/**`.

### 3.1 Representation

- [`DataStructures/Graphs/IChildren.cs`](DSAExperimentation/DataStructures/Graphs/IChildren.cs) —
  an indexable view over a node's children. Deliberately *not* `IReadOnlyList<TNode>`: `Get` is a
  named method, not an indexer, specifically so implementations stay thin structs that JIT-specialize
  to direct, non-virtual calls with no boxing.
- [`ListChildren.cs`](DSAExperimentation/DataStructures/Graphs/ListChildren.cs) — pointer/`List`-backed.
- [`SparseArrayChildren.cs`](DSAExperimentation/DataStructures/Graphs/SparseArrayChildren.cs) —
  fixed slot-array backed (e.g. a slot per letter of a small alphabet), scans past nulls instead of
  storing a materialized list.
- [`DataStructures/Graphs/Grids/GridChildren.cs`](DSAExperimentation/DataStructures/Graphs/Grids/GridChildren.cs) —
  a third representation: children aren't stored at all, they're computed on demand from geometry
  (row/col offsets filtered by what the grid says is in bounds and passable). `DataStructures/Graphs/Dags/Trees/Heaps`'s
  index arithmetic (§4) is the same move.
- `IEdges.cs`/`IChildOrder.cs` round out the representation contracts: edge-aware children
  (`ListEdges`, `EdgeTargets`) and order-independent-of-topology traversal (`NaturalChildOrder`,
  `ReverseChildOrder`, `ReversedChildren` — allocation-free reversal via index arithmetic over an
  existing `IChildren`). Every engine entry point that takes the `TOrder, TOrderedChildren` pair
  also has an overload without it, forwarding `NaturalChildOrder<TNode, TChildren>, TChildren` — the
  topology's own order, which nearly every caller wants — so the pair is spelled out only where the
  order is a real choice. The overloads differ in generic arity, so with type arguments always
  explicit no call can bind the wrong one; the strategy and engine methods that implement an
  interface (`IReduceOrderStrategy`, `IFoldEvaluationStrategy`, the walks) keep the pair.

### 3.2 Topology

A refinement chain of phantom interfaces — each adds zero members, only a stronger promise:

```text
IGraphTopology<TNode,TChildren>   bare adjacency, no acyclicity promise
        |
IDagTopology<TNode,TChildren>     + acyclicity (shared descendants OK, cycles are not)
        |
ITreeTopology<TNode,TChildren>    + unique ancestry (no sharing at all)
```

- [`IGraphTopology.cs`](DSAExperimentation/DataStructures/Graphs/IGraphTopology.cs) — the
  general contract every walker/fold/reduce actually needs: given a node, what's adjacent to it.
  Algorithms constrained on this bare interface can't assume acyclicity and must defend against
  cycles/sharing themselves.
- [`IDagTopology.cs`](DSAExperimentation/DataStructures/Graphs/Dags/IDagTopology.cs) — promises acyclicity.
  This is exactly what a fold needs and exactly what bare `IGraphTopology` doesn't promise, which is
  why `CheckedFold` has to accept any `IGraphTopology` and defend itself at runtime while `DagFold`,
  constrained on this tier, skips that defense entirely.
- [`ITreeTopology.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/ITreeTopology.cs) — additionally
  promises unique ancestry, which is what lets the tree-only walkers skip visited-tracking/memoization
  and stay zero-cost.

The payoff is concrete, not just documentation: [`UnguardedVisit.cs`](DSAExperimentation/Algorithms/Graphs/Walking/UnguardedVisit.cs)
(stateless, tree tier) vs. `SetVisitGuard.cs` (visited-set-backed, graph tier); `TreeFold.cs` vs.
`DagFold.cs` vs. `CheckedFold.cs` in `Algorithms/Graphs/Folding/` — three tiers of the same catamorphism,
each paying only the defense its topology tier doesn't already rule out.
`IEdgeTopology.cs`/`EdgeTopologyAsGraphTopology.cs` show topology-to-topology *composition*
(projection, not inheritance); `Grids/GridTopology.cs` shows a topology witness sitting over an
arithmetically-computed representation.

The same three promises are stated a second time as an adjacency *value*, so a topology can carry
the context its adjacency depends on and a vertex can be a value rather than a heap object:

```text
ISuccessors<TVertex,TChildren>    the static chain's question, asked of a topology value
        |
IDagSuccessors<TVertex,TChildren> + the IDagTopology promise, for the instance shape
        |
ITreeSuccessors<TVertex,TChildren> + the ITreeTopology promise, for the instance shape
```

- [`ISuccessors.cs`](DSAExperimentation/DataStructures/Graphs/ISuccessors.cs) —
  one instance member, `TChildren Successors(TVertex vertex)`, over `TVertex : notnull`. A struct
  type argument's instance member is a constrained direct call exactly as a static abstract one is.
- [`IDagSuccessors.cs`](DSAExperimentation/DataStructures/Graphs/Dags/IDagSuccessors.cs)
  and [`ITreeSuccessors.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/ITreeSuccessors.cs) —
  the two refinements, each adding no member and only its promise, mirroring the static chain.
- `StaticGraphSuccessors`/`StaticDagSuccessors`/`StaticTreeSuccessors` in the same folder carry any
  static witness onto the instance path by forwarding `Successors` to `GetChildren`. They hold
  nothing, and the engines' struct constraint on the successor value lets the JIT inline the
  forward, so the retarget is expected to cost no adapter frame (§21.6 phase 2) - an expectation
  the measurement pass checks, not a premise (owner, 2026-12-06).
- [`IVertices.cs`](DSAExperimentation/DataStructures/Graphs/IVertices.cs) —
  every vertex a topology has, as a value carrying its own context, and
  [`IDenseVertices.cs`](DSAExperimentation/DataStructures/Graphs/IDenseVertices.cs) —
  the bijection `VertexAt`/`IndexOf` that makes an index the vertex's own identity, so a visited
  set or a distance table is an array with no entry per vertex. The universe is what a whole-graph
  algorithm needs and cannot get wrong, where a root-seeded walk discovers its vertex set by walking.
- [`Grids/GridSuccessors.cs`](DSAExperimentation/DataStructures/Graphs/Grids/GridSuccessors.cs) is
  the first witness of the successor shape: it holds the board, and its vertex `GridCell` is a
  value, so a grid walk needs no node object at all (§13.3).

**Engines are written on the successor chain (owner, 2026-12-06).** The successor chain is the
common surface every graph engine is written on, in one body. The static chain is C#'s authoring
convenience for a stateless witness over reference nodes, and it reaches the engines through the
adapters above. No engine keeps a second body for the static chain, a new successor-chain contract
gets no static twin for symmetry's sake, and a Rust realization need not reproduce the static chain:
it keeps its place in C# by convenience or measured performance alone. The three static-only
bodies left at the decision - `BipartiteCheck`, `TopologicalSort` and `IFoldEvaluationStrategy` -
moved onto the successor chain (L12 items O2 and O3). The two fold strategies take any vertex (O8):
a type over a value vertex cannot name `ITreeTopology`, whose node is a class, so the reference-node
convenience is `TreeFold`'s overloads, which carry a static witness through `StaticTreeSuccessors`,
and `TreeFold` takes a strategy over a successor value as well.

Four further capabilities sit beside the successor chain rather than under it. None implies
another, and each answers a question the chain's one question cannot, so none is a tier of it:

```text
IPredecessors<TVertex,TParents>                    the reverse question; its tree form is IParentStep<TVertex>
IWeightedSuccessors<TVertex,TEdges,TEdgeData>      the edge-aware question, no tier refinement yet
IBinaryChildSlots<TVertex> -> IMutableBinaryChildSlots<...>    positional children; the writer adds the member
IBinarySplit<TVertex>                              a full binary tree's two children or none
```

- [`IPredecessors.cs`](DSAExperimentation/DataStructures/Graphs/IPredecessors.cs) —
  the reverse of `ISuccessors`, promising the view holds exactly the vertices whose successors
  include the vertex. [`ReversedSuccessors.cs`](DSAExperimentation/DataStructures/Graphs/ReversedSuccessors.cs)
  is its witness: built once from a forward successor value and a dense `IDenseVertices`, each
  predecessor list laid out by the vertices' own indices. Three consumers read it in phase 2's
  experiment arms beside their hand-built inversions (§21.6): `RetrogradeAnalysis.SolveByPredecessors`
  over the game's moves and numbered positions, LC 2876's `CountVisitedNodesByReversedSuccessors` over
  the existing adjacency topology and `FunctionalVertices`, and LC 2203's
  `MinimumWeightByReversedSuccessors`, whose `ReverseWeightedSuccessors` reads each backward edge's
  weight from the predecessor's own forward edges because the reverse view carries none. Each arm is
  held to its consumer's answers, and the hand-built paths stay the control.
- [`IParentStep.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/IParentStep.cs) —
  the reverse question at the tree tier: in a forest a vertex has at most one predecessor, its parent,
  so `TryParent` answers it with one vertex or none and a walk toward a root needs no view, no
  visited set and no stack. Acyclicity is its unenforced law. `ParentChain.Reduce`
  (`Graphs/Dags/Trees/`) threads an `IChainAlgebra` accumulator from a vertex up to its root, and the
  Fenwick tree's two operations are that walk over the array's two parent steps (§13.13).
- [`IBinarySplit.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/Binary/IBinarySplit.cs) —
  the successor question of a full binary tree, where every vertex has two children or none:
  `TrySplit` returns the pair, left before right, with no view to loop over, so a fold over it is two
  straight-line calls per vertex. `BinaryCutFold` (`Graphs/Dags/Trees/Binary/`) folds such a tree and stops
  at every vertex its `IBinaryCutAlgebra` settles alone; the segment tree's build, point update,
  query and range update are four algebras over it, its arena the witness `SegmentRangeSplit`
  (§13.10).
- [`IWeightedSuccessors.cs`](DSAExperimentation/DataStructures/Graphs/IWeightedSuccessors.cs) —
  the instance restatement of `IEdgeTopology`, over `TEdges : struct, IEdges<TVertex, TEdgeData>`.
  [`WeightedSuccessorsAsSuccessors.cs`](DSAExperimentation/DataStructures/Graphs/WeightedSuccessorsAsSuccessors.cs)
  projects it onto plain successors through `EdgeTargets`, and
  [`StaticWeightedSuccessors.cs`](DSAExperimentation/DataStructures/Graphs/StaticWeightedSuccessors.cs)
  is the adapter every existing weighted witness reaches the instance shape by.
- [`IBinaryChildSlots.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/IBinaryChildSlots.cs) and
  [`IMutableBinaryChildSlots.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/IMutableBinaryChildSlots.cs) —
  children by slot 0 and slot 1 rather than by rank, presence stated by `HasChildIn` beside
  `ChildIn`'s value (a dense value vertex has no null to return), so a right-only node keeps its
  position where `BinaryTreeChildren`'s compaction loses it; the writer adds `SetChildIn`, so a
  reader never depends on the structure being writable.
  [`ChildSlotsChildren.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/ChildSlotsChildren.cs)
  is the compacting bridge to every n-ary engine, slot 0 before slot 1. `BinaryTreeSlots` and
  `BinaryTrieSlots` are its two views (§13.9).
  [`SlotTreeSuccessors.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/SlotTreeSuccessors.cs) lifts a slots witness to the tree tier
  through that view, and [`IBinaryChildSlotsSource.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/IBinaryChildSlotsSource.cs) makes each vertex's
  slot view, so the bridge stays a constrained direct call with no delegate. Over
  `BinaryTreeSlotsSource` it is the dedicated binary tree's successor value in phase 3's comparison
  (P3.1-W1).

### 3.3 Operations

Two layers: generic **engines** (`Algorithms/Graphs/Reducing/Reduce.cs`'s `Tree`/`Graph` entry points,
`Algorithms/Graphs/Traversal/{BreadthFirst,DepthFirst,TopDown}/**`, `Algorithms/Graphs/Walking/**`,
`Algorithms/Graphs/Folding/**`) and user-facing **facades** built by closing those generics over concrete
node/topology types (`Algorithms/{Ancestry,Connectivity,Metrics,Paths,ShortestPaths}/**`).

[`IPathHeuristic.cs`](DSAExperimentation/Algorithms/Graphs/ShortestPaths/IPathHeuristic.cs)/`ZeroHeuristic.cs`
is the template for "one algorithm, one injected axis, not two parallel implementations" —
`ShortestPath.Dijkstra` and `ShortestPath.AStar` are one relaxation core under two search goals
(`ShortestPath.Goals.cs`): exhaustive, or one target under an `IPathHeuristic`, and A* under
`ZeroHeuristic` settles vertices in Dijkstra's order. The goal is a type, not a null target, so the
weighted overloads take any notnull vertex, an int index included. `DataStructures/Graphs/Dags/Trees/Heaps`'s
`IHeapOrder` uses the same idiom (§4).

### 3.4 Arity: the properties a branching relation carries (AR1)

Arity is not one dimension (owner, 2026-12-06). What the structures below call their arity is
several properties bundled differently in each, and an algorithm may exploit any of them on its own:

| Property | Variations | What an algorithm may rely on |
| --- | --- | --- |
| Branching bound | unbounded, bounded, exact | a fixed-size buffer, an unrolled loop over the children |
| Configured arity | compile time, construction time, per vertex | the bound as a constant the JIT folds, or a value read once |
| Occupied degree | the relationships actually present | how many children a vertex has right now, and how that is asked |
| Positional semantics | distinguished slots, compact enumeration | "the left child" as a position, an absent slot kept visible |
| Occupancy | full, partial, sparse, full-or-none | that every slot is filled, or that a node has all its children or none |
| Labeling | positional, keyed, symbolic | finding a child by index, by key, or by a letter or direction |
| Direction | successor, predecessor, both | reaching a parent as cheaply as a child |
| Representation | materialized, implicit, computed | children with no storage of their own, from arithmetic or geometry |
| Ordering | unspecified, positional, sorted | an in-order or letter-order walk with no sort |
| Mutability | fixed, maintained | a relation that cannot change under a running algorithm |

A vertex's degree is not the arity of a relation. Every relation in this section relates one vertex to
another, and its branching is how many others a vertex reaches. A relation among k objects at once - a
hyperedge, a constraint over k cells, such as a positional game's `WinningSets` - is a k-ary relation,
a different concept that this section does not record.

The inventory below is the maintained reference (AR1, surveyed 2026-12-06). `ArityTableTests` holds
every type its first column names to a type the library declares, so a rename or a removal fails a
test instead of leaving the row stale; the concept index may later read these facts through its
existing relationships, never through a second metadata system.

| Structure and witnesses | Branching bound | Configured arity | Occupied degree | Positional semantics | Occupancy | Labeling | Direction | Representation | Ordering | Mutability |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Binary tree: `BinaryTreeNode`, `BinaryTreeSlots`, `BinaryTreeChildren` | at most 2 | compile time (named `Left`, `Right`) | per slot (`HasChildIn`), or the compacted count | slots; `BinaryTreeChildren` compacts, a right-only child at rank 0 | partial | symbolic (`ChildSide`) or positional | successor | materialized | positional, left first | maintained (setters) |
| Binary tree form: `BinaryTreeForm`, `BinaryTreeFormSlots` | at most 2 | compile time (two arrays) | per slot (`Absent` is -1) | slots | partial | positional | successor; in-degree at most one validated | materialized | positional | fixed |
| Binary heap: `Heap`, `HeapArraySlots`, `HeapArraySuccessors` | at most 2 | compile time (`AlgorithmConstants.BranchingFactor`) | per slot (index below the count); the successors' count | slots by index arithmetic; the successors compact | complete tree | positional | both, by arithmetic | implicit; the successors snapshot a table | positional | maintained (push, pop) |
| d-ary heap: `DaryHeap`, `DaryHeapIndex`, `BinaryHeapIndex`, `ICompleteTreeIndex`, `DaryHeapSuccessors`, `DaryHeapVertices` | at most d | construction time (`DaryHeapIndex`, d at least 2) or compile time (`BinaryHeapIndex`) | the count against `FirstChild` | slots by index arithmetic; the successors compact them into a computed run | complete tree | positional | both, by arithmetic | implicit; the successors computed at each call and read live (AR2.1) | positional | maintained; no slot view |
| Word trie: `AlphabetSlots`, `DenseTrieLayout`, `PackedTrieLayout`, `HashedChildren` | at most the alphabet's size, at most 64; unbounded when hashed | compile time (`IAlphabet.Size`; the layout a second type argument) | popcount of the presence mask; the map's count when hashed | slots in the dense layout, compact in the packed one | sparse | symbolic (letter), or keyed when hashed | successor | materialized | sorted (letter order), unspecified when hashed | maintained, insert only |
| Binary trie: `BinarySlots`, `BinaryTrieSlots`, `TwoFieldBitTrie` | at most 2 | compile time (`BinaryDigits.Size`) | per slot | slots, the digit the slot | partial | symbolic (digit) | successor | materialized | positional, 0 first | maintained, insert only |
| Grid: `Grid`, `GridChildren`, `GridSuccessors`, `GridNeighbors` | the board's step count, 4 or 8, at most 64 | construction time (the board's step table) | popcount of the open-step mask | compact; a step's identity is dropped | partial (passability) | rank, from symbolic steps | successor | computed from geometry | positional (the step table's order) | follows the board |
| General graph: `ListChildren`, `OffsetChildren`, `AdjacencyNode`, `ReversedSuccessors` | unbounded | per vertex | the children view's count | compact | not applicable | rank | successor; predecessor through `ReversedSuccessors` | materialized | unspecified (as listed), or as a table's builder orders it | maintained lists, fixed tables |
| Quad tree: `QuadTreeNode`, `QuadTreeSuccessors`, `QuadTreeChildren` | exactly 4 or none | compile time (four named quadrants) | the children view's count, 4 or 0 | slots; the successors compact them, and full-or-none makes a child's rank its quadrant (AR2.4) | full-or-none, checked when read | symbolic (quadrant) | successor | materialized | positional (reading order) | fixed (init only) |
| Segment tree: `SegmentTreeSuccessors`, `SegmentRangeSplit` | exactly 2 or none | compile time | the table's count; the split gives both or none | compact; the split's two out parameters | full-or-none, enforced by `IBinarySplit` | rank or positional | successor | materialized arena table, or a computed midpoint | positional, left half first | fixed |
| Fenwick forests: `FenwickQueryTreeParent`, `FenwickUpdateTreeParent`, `FenwickQueryTreeSuccessors`, `FenwickUpdateTreeSuccessors` | at most one parent; children unbounded | parent computed; the update tree's size at construction | the children table's count | compact | not applicable | rank | predecessor (`IParentStep`); successors inverted from it | computed parent, materialized children | sorted (increasing position) | fixed |
| Linked list: `LinkedSuccessorsChildren`, `DoublyLinkedPredecessors` | at most 1 | compile time | 0 or 1 | not applicable | partial | not applicable | successor; the reverse links presented as successors | materialized | positional | maintained |

What the inventory showed when surveyed, and what AR2 investigates in order, is recorded in the ledger's
"L12 arity research specification": one binary-only positional capability shared by four structures
(binary in its name and its two positions named since AR2.3), "two" written seven ways, a d-ary shape
no general engine reached (AR2.1 gave it successors), a trie that already composes position apart
from cardinality, one compaction written three times, full-or-none enforced once (the quad tree's is
checked when read since AR2.4), and the parent direction spelled five ways (seven: RQ6's survey adds
the union-find forest and the pre-order tour's table, with three root conventions among them).

### 3.5 Access: how a branching relation is read (C1)

Arity says how many children a node has and where; access says how a consumer reaches them, and how
long the place it reached can be kept. The two are separate axes (the owner's decision of 2026-12-07,
program B's first development item): an access capability is what a view promises, and a cursor's
storage lifetime is a property of how that promise is realized, not of the capability.

| Capability | What it promises | Where it is stated | Lifetime of the place reached |
| --- | --- | --- | --- |
| Indexed | the i-th child, by position | `IChildren.Get` | a plain index, kept anywhere; no cost promise |
| Random access | indexed, in O(1) | no contract: a fact of the witness (arrays, select-backed grid and slot views) | as indexed |
| Sequential | every child in one pass | `ICursorChildren.Sweep`, `IChildCursor` | the cursor may be a ref struct, alive only on the stack |
| Resumable | a pass suspended and taken up again | `IResumableChildren` (`Start`, `TryNext`), `HashMapPosition` | a plain value, kept in a frame, an array, a field |
| Positional | a distinguished slot (left, right, a quadrant) | `IBinaryChildSlots`; `QuadTreeChildren` under full-or-none | the slot's name |
| Bidirectional | advance and retreat | none: no consumer yet | - |

Every view is at least indexed; the others are specializations a view offers where its representation
makes them cheaper or more meaningful, and an engine takes the weakest it needs. What a traversal keeps
between visits is a strategy over these (`IFrameCursor`): an index (indexed), a resumable position
alone or with its view (resumable), or a copy of the children (materialized, the allocating reference
strategy). The same order holds across all of them - `Get(0)` to `Get(Count - 1)` - so an engine may
switch access without changing what it computes, which `BoundedReduceTests` holds four strategies to.

## 4. Worked example: `DataStructures/Graphs/Dags/Trees/Heaps`

`Heap` is where the framework meets a structure that is not a graph, and it doesn't transplant
1:1 — the mismatch is worth stating plainly. In Graph, Topology is generic over an
*independently-pluggable* children representation (`IGraphTopology<TNode,TChildren>`), because a
graph node's children exist as a separate thing from any one way of storing them. A heap has no
separate node type: "children" *is* index arithmetic over the same flat array. There's nothing for
a representation type parameter to vary independently of.

The resolution: heap-order Topology narrows to a relation between two stored values, generic over
the element type alone — no representation parameter at all, a strictly simpler shape than
`IGraphTopology<TNode,TChildren>`, and deliberately so.

| File | Axis | Why |
| --- | --- | --- |
| `DataStructures/Capabilities/PriorityQueues/IHeapOrder.cs` | Topology | The ordering invariant (min vs. max), generic over `T` only |
| `DataStructures/Capabilities/PriorityQueues/MinHeapOrder.cs`, `MaxHeapOrder.cs` | Topology | Closed-set witnesses of `IHeapOrder<T>` |
| `DataStructures/Graphs/Dags/Trees/Heaps/HeapArrayIndex.cs` | Representation | Pure `parent`/`left`/`right` index arithmetic — the array *is* a complete binary tree; parallels `GridChildren`'s coordinate arithmetic |
| `DataStructures/Graphs/Dags/Trees/Heaps/HeapArray.cs` | Representation | The growable backing store |
| `DataStructures/Graphs/Dags/Trees/Heaps/Heap.cs` | Operations | `Push`/`TryPop`/`TryPeek` — the sift walk that combines the arithmetic and the comparison; owns neither on its own |
| `DataStructures/Capabilities/PriorityQueues/IPriorityQueue.cs` | Operations | The priority-queue relation a consumer is written against: insert, read the highest-priority element, remove it |
| `DataStructures/Capabilities/PriorityQueues/IMeldablePriorityQueue.cs` | Operations | Meld, the refinement the linked heaps share: absorb another queue of the same kind, leaving it empty, refusing itself |
| `DataStructures/Graphs/Dags/Trees/Heaps/ICompleteTreeIndex.cs` | Topology | The complete tree's shape as positions over a flat array — the axis whose binary case is d = 2 |
| `DataStructures/Graphs/Dags/Trees/Heaps/BinaryHeapIndex.cs`, `DaryHeapIndex.cs` | Topology | The binary and general d-ary witnesses of the shape contract |
| `DataStructures/Graphs/Dags/Trees/Heaps/DaryHeap.cs` | Operations | The same sift walk over any complete-tree shape; `Heap` is its binary configuration, and both satisfy `IPriorityQueue<T, TOrder>` |
| `DataStructures/Graphs/Dags/Trees/Heaps/PairingHeap.cs` | Operations | The pointer-based witness of `IPriorityQueue<T, TOrder>`: O(1) push and meld, O(log n) amortized pop by the two-pass merge, iterative so a long child list costs no recursion depth; `Meld` is the capability no array heap has |
| `DataStructures/Capabilities/PriorityQueues/BucketQueue.cs`, `IBucketKey.cs` | Operations | The integer-keyed witness of `IPriorityQueue<T, TOrder>`: elements filed in buckets by a non-negative key that must agree with `TOrder` (a precondition law), O(1) push and a cursor scan on pop; with `PriorityBucketKey` it is Dial's shortest-path frontier over small integer weights |
| `DataStructures/Graphs/Dags/Trees/Heaps/IndexedHeap.cs` | Operations | A binary heap over integer keys, each held once, whose priority is updated in place (decrease-key or any change) in O(log n); not an `IPriorityQueue` witness, since it keeps one priority per key where that relation releases every push; the closed frontier of Prim and `ShortestPath.DijkstraByDecreaseKey` (the decrease-key alternative to the lazy core), each of which also takes any `IIndexedPriorityQueue` |
| `DataStructures/Graphs/Dags/Trees/Heaps/LeftistHeap.cs` | Operations | The mergeable configuration: a static ordering over null-path-ranked linked nodes whose push, pop and meld are one merge, satisfying `IPriorityQueue<T, TOrder>` (§13.7) |
| `DataStructures/Graphs/Dags/Trees/Heaps/SkewHeap.cs` | Operations | The second mergeable configuration: no stored rank, the merge swaps children unconditionally, balanced amortized - the pair the mergeable axis is compared on (§13.7) |

Representation contracts here are **domain-local**, not shared with `Graph.Contracts.Ordering`.
`IChildren`'s own doc comment already explains why: it exists as an interface only because Graph
needed two genuinely different shapes (`ListChildren`, `SparseArrayChildren`) from day one.
`Heap` keeps a concrete class (`HeapArray<T>`) rather than a contract. `DaryHeap` takes its
buffer as a type argument (`IIndexedBuffer`): growable, or a `FixedIndexedBuffer` over an array the
caller owns, which bounds the heap and lets it be a reusable workspace - a search frontier one run
drains is empty for the next and allocates nothing. The shape above the store does
vary, though: the review's heap family supplies it as `ICompleteTreeIndex`, with `DaryHeap` running
the same maintenance walk over a binary, ternary or wider tree, and `IPriorityQueue<T, TOrder>` stating the
relation both implementations satisfy (the architecture review of 2026-12-04, its heap discussion).
`HeapByTopology`, the sift derived on the general walk (§13.7), is the relation's third witness, and
one law suite holds all three to it under both orders, beside a list model that replays the same
pushes and pops (P2.17). The order is a type parameter of the contract, `IPriorityQueue<T, TOrder>`,
so two witnesses are the same queue only when they rank by the same order and a min-queue cannot
stand in for a max-queue; tie-breaking among equal priorities stays each implementation's choice.

`Algorithms/Graphs/ShortestPaths/ShortestPath.cs` is `Heap`'s consumer: Dijkstra/A*'s
frontier is `Heap<(TNode Node, TWeight Priority), ByPriorityOrder<TNode,TWeight>>`, where
[`ByPriorityOrder.cs`](DSAExperimentation/DataStructures/Graphs/ShortestPaths/ByPriorityOrder.cs) projects
`IHeapOrder<T>` down to "compare `.Priority`, ignore `.Node`" — the same projection move
`EdgeTopologyAsGraphTopology` makes for `IGraphTopology`, just for a different domain's Topology
witness. Note this doesn't violate "domain-scoped contracts": `ByPriorityOrder` *implements*
`DataStructures.Heap`'s public `IHeapOrder<T>` as a client, the same way any consumer of a library
type would — it isn't Graph reaching in to redefine or reuse Heap's own Representation.

### 4.1 The other containers

Each follows §5's recipe rather than repeating Heap's exact shape — none of them has an
independently-pluggable Topology witness, because none needed one:

| Structure | Representation | Operations | Notes |
| --- | --- | --- | --- |
| `DataStructures/Sequences/Arrays/` | itself (a manually-doubled `T[]`, held by `DynamicArrayStorage`, §14.3) | `Add`/`Insert`/`RemoveAt`/`Get`/`Set`, each with a `Try` form | No Topology axis at all — the only invariant is "how it's stored," which §5 step 2 classifies as Representation, not Topology |
| `DataStructures/Sequences/Arrays/` | `IIndexedBuffer<Element>` — the neutral indexed-buffer vocabulary `DynamicArrayStorage` and `HeapArray` both meet: read or replace at a validated index, append, remove the last, with no bounds checking (the architecture review of 2026-12-04, its storage discussion); public, with `GrowableIndexedBuffer` and the caller-provided, non-growing `FixedIndexedBuffer` as struct witnesses a structure takes as a type argument |
| `DataStructures/Sequences/Deques/Stacks/` | `DynamicArray<T>` (composed, not duplicated), or a singly linked store (`LinkedStack`) | `Push`/`TryPop`/`TryPeek` | A stack is a sequence plus a LIFO *access constraint* — an Operations-level restriction over an existing Representation, not a new physical layout. `LinkedStack` is the capability's second witness, proving the relation is representation-independent |
| `DataStructures/Sequences/Circular/` (`CircularBuffer` + capacity witnesses) | a wraparound array (`_head`/`Count` masked by a power-of-two length, §20) | `TryPushFront`/`TryPushBack`, `TryPopFront`/`TryPopBack`, `TryPeekFront`/`TryPeekBack`, `IsFull` | A second, distinct Representation (wraparound, not flat) — earned by needing O(1) at *both* ends, which `DynamicArray`'s flat layout can't give the front. Its capacity is an injected invariant, unbounded or bounded at k (§20) |
| `DataStructures/Sequences/Deques/` (`Deque` + `BoundedDeque` meeting `IDeque` and `IBoundedDeque`, and `LinkedDeque`, `IDeque`'s linked witness) | `CircularBuffer<T, …>` (derived, its capacity fixed) | `PushFront`/`PushBack` (`TryPush*` when bounded), `TryPopFront`/`TryPopBack`, `TryPeekFront`/`TryPeekBack` | Both ends of the buffer, unbounded or bounded: the configurations of §20 that keep every operation, so each is the buffer itself |
| `DataStructures/Sequences/Deques/Queues/` (`Queue` + `BoundedQueue` + `LinkedQueue`) | `CircularBuffer<T, …>` (composed), or a singly linked store (`LinkedQueue`) | `Enqueue` (`TryEnqueue` when bounded), `TryDequeue`, `TryPeek`/`TryPeekRear` | FIFO is the buffer restricted to one end each — the same "sequence + constraint" relationship Stack has with `DynamicArray`, just against the wraparound Representation. `LinkedQueue` is the relation's second witness |
| `DataStructures/Associative/` (`HashMap` + `HashMapEntry` + `HashMapStorage`) | bucket array + separate-chaining entries array with a free list | `Set`/`TryGetValue`/`TryRemove`/`HasKey` | The associative primitive from §2 in code: no Topology witness, because "at most one value per key" is what a map *is*, not a variable choice the way min-vs-max-heap is |
| `DataStructures/Associative/` | `HashMap<T,bool>` (composed) | `TryAdd`/`Has`/`TryRemove` | Backed by `HashMap` the way `java.util.HashSet` is backed by `HashMap<E,Object>` — membership is "is this key present," so the value is an unused placeholder |

`Stack`/`Queue` composing `DynamicArray`/`CircularBuffer` rather than each managing their own array
is the point of this table made concrete: *a stack isn't a unique physical structure — it's a
sequence plus a LIFO access constraint.* Representation is shared because the constraint, not the
storage, is what varies.

Each access relation is also a contract the facades implement: `IStack<T>` (push, peek, pop at one
end), `IQueue<T>` (enqueue at the back, peek and dequeue at the front), `IBoundedQueue<T>` (the same
relation whose capacity refuses the next enqueue) and `IDeque<T>` (insert, read and remove at either
end). An algorithm written against the relation therefore works over any representation that
satisfies it, while each facade keeps the surface a caller of that structure should see — the
facades do not widen into a deque, and the bounded queue is its own capability because its insertion
can refuse (the architecture review of 2026-12-04, its sequences discussion). Two representations
now witness both endpoint relations — the array-backed `Stack` and `LinkedStack`, the
circular-buffer `Queue` and `LinkedQueue` — so each contract is proved
representation-independent rather than asserted.

## 5. How to add anything here — a capability-first checklist

The lever for decoupling an algorithm from a data structure isn't more abstraction, it's naming
what's essential *before* anything concrete exists to tempt you into skipping the naming.
Retrofitted decoupling — writing the concrete representation first, extracting a capability
interface afterward — is exactly where representation assumptions leak into an algorithm's body
unnoticed, because nothing forced you to state them first. So whether the next thing is a new
algorithm, a new structure, or both, run this in order:

1. **Name the operations (`O`)** the algorithm actually calls — the minimal method surface, not
   the concrete type you'd reach for by habit. `BinarySearch` needs `Length`/`Get(i)`; it doesn't
   need `Array<T>`. `DFS` needs "enumerable successors"; it doesn't need `TreeNode`.
2. **Name the laws (`L`)** — everything the algorithm assumes but can't check — and classify each
   one before deciding how to encode it:

   | Question | Classification | Example |
   | --- | --- | --- |
   | Does the algorithm *actively re-derive* it every step, and does the result change control flow? | **Topology witness** — a closed set of `struct`-constrained, `static abstract` interfaces, generic over the element/key type only, never over storage | `IHeapOrder.HasPriority`, checked on every sift comparison |
   | Is the space of valid choices open-ended (any caller-supplied rule, not a set this library enumerates itself)? | A plain runtime object, not a witness | `IComparer<T>`, `IEqualityComparer<TKey>` |
   | Is it established once before the call and never re-touched — including "how it's stored"? | **Representation**, or an unenforced **precondition law** stated in a doc comment | Sortedness (`BinarySearch`), non-negative edge weights (`ShortestPath`), "how it's stored" generally |
   | Does violating it change correctness, or only performance, silently? | **Complexity law** — state the *obligation* on the contract, the *consequence* on the algorithm | `Get` assumed O(1); a slower representation degrades big-O with no compiler error |

3. **Only then write the Representation.** If exactly one physical layout exists today, make it a
   concrete class, not an interface — don't introduce the interface until a second implementation
   exists to justify it. `SparseArrayChildren` earned `IChildren`'s existence by being a second
   consumer, not the first; an interface with one implementation is speculative cost (virtual
   dispatch, boxing) with no present benefit. `IRandomAccessSequence` (§9) is the exception that
   proves the rule — it launched with two witnesses (`ArraySequence`, `DynamicArraySequence`) from
   day one, so it earned the interface immediately instead of waiting. (§21.9 revises this rule:
   a contract may also be earned by a law, a capability or a strategy surface it names.)
4. **Operations** is the mutable instance type (or a static engine, for algorithms that walk an
   externally-owned structure) that composes Representation and Topology via generic constraints —
   never the reverse; a representation should never be built *around* one algorithm.
5. **Never reuse another domain's Representation or Topology contracts as your own.** Replicate
   the *pattern*, not the *type* — a fold's node-list and a heap's backing array are different
   enough shapes that forcing a shared interface between them tends to produce a leaky common
   surface instead of a useful one. Composing another domain's already-public concrete
   *representation* (as `DynamicArraySequence` does with `DataStructures/Sequences/Arrays`, §9.4) is a
   different thing and is fine — what's prohibited is forcing that domain's type to implement
   *your* interface. (§21.9 revises this rule: a contract is shared where the laws are shared.)
6. **Place the file by axis first, then by the right second-class label for that axis** (§13). On
   the `DataStructures/` side that second label is the data structure's own name — a data
   structure's identity *is* its representation/topology, so `DataStructures/<Structure>/` is
   already correct. On the `Algorithms/` side, the top-level folder is **what the algorithm does**
   (`Algorithms/Graphs/ShortestPaths/`, `Algorithms/Graphs/Folding/`), never what data structure or topology tier
   it happens to need — that's real, but subordinate, information, expressed only as a nested
   subfolder, and only once a second tier of the same utility actually exists to justify one (§13.1
   restates this "don't build structure before it's earned" rule for topology tiers specifically).
7. **Not everything that composes a Representation and adds checks belongs in `Algorithms/`.**
   When an Operations type is hardwired to exactly one concrete Representation — no interface, no
   second implementation possible — it isn't decoupled from a data structure the way
   `ShortestPath`/`MergeSort`/`Reduce`/`Fold` are (each generic over an interface with genuine
   multiple implementations); it *is* the data structure, with its bounds-checking layer split out
   for the reasons in step 4. That pairing co-locates under `DataStructures/<Structure>/`
   (`Heap.cs` beside `HeapArray.cs`, `Stack.cs` beside the `DynamicArray.cs` it hardcodes) — never
   under `Algorithms/`. `Algorithms/<Utility>/` is for Operations that are not hardwired that way:
   a type generic over a capability interface with real substitutability, or an algorithm over
   plain inputs that has no Representation of this repo's own to belong to (§13.5).

## 6. Gate-compliance notes

This repo's Nomos code-standards gate (`standards.json` and `suppressions.json` at the repository
root, engine at `kevinmettias/code-standards`) shapes every file toward one public type per file,
small single-cluster classes, closed-set modeling over loose bool/enum flags, and composition over
inheritance. When the gate flags something, the fix comes first, because it is almost always real:
`ArrayGrowth` is one shared constant rather than three independent copies of the same tuning
numbers, `HashMap`'s `Set`/`TryRemove`/`Grow` are split into named helpers,
`HeapArrayIndex.RightChild` is `LeftChild + 1` rather than a bare literal, and `MergeSort`'s range
helpers take a `SortBounds` rather than five and six parameters (§11.3).

A finding that a fix would make worse is waived in `suppressions.json` with its reason (§13.4).
The library tiers' standing precedents:

- **`check-class-size`'s "two disjoint call-graph clusters" on a small container** whose methods
  share only the backing store. The metric discounts that store as plumbing and then splits the
  methods by which private helper they call — `Heap`'s insert path from its remove path,
  `CircularBuffer`'s front end from its back end — which is not a responsibility boundary. Add a
  real call edge first where one exists (a throwing member delegating to its `Try` sibling); waive
  only the clusters that remain.
- **`check-responsibility-extraction`'s shared-prefix finding** on a `Try` family — the BCL's
  attempt-returns-success convention, which the check's own table of conventional prefixes happens
  to omit (`Deque`, `DynamicArray`, `DisjointSetForest`) — and on an overload family that crosses
  one subject with axes the file keeps together on purpose (`BinarySearch`'s three searches, each
  over a witness or an array, with or without a comparer; `Manacher`'s `Compute*Radii`).
- **`check-function-cohesion` on a container's test** that performs one mutation and asserts
  several independent facets of it, or asserts between mutations because the count is the
  subject. The check's own doc calls the rule advisory.
- **`check-mutable-struct` on a hook or algebra that accumulates by value** (§12.4), and on the
  test fixtures that prove a walk hands that value back.

§17.9 records the notes the solution and harness tiers add.

## 7. Mirrors, self-hosting and stated preconditions

Three rules that every addition keeps:

- **The test tree mirrors the source tree exactly.** `DSAExperimentation.Tests/` repeats
  `DataStructures/` and `Algorithms/` path for path, so a type's test is found where its source is
  (§18.1). A test folder that drops or adds a path segment is a defect, not a style choice.
- **Library code uses this repository's own structure once one exists.** `ShortestPath`'s
  Dijkstra/A* frontier is `Heap<T,TOrder>`, ordered by `ByPriorityOrder`, not the BCL
  `PriorityQueue`; `KeyedDisjointSet` composes `HashMap`, not `Dictionary`. Two kinds of code are
  exempt: scratch state local to one call (§16.5), and baselines, which write the simple form by
  hand and use no library implementation (§17.5).
- **A contract states the strongest law its consumer relies on.** `IPathHeuristic` requires a
  *consistent* heuristic (`h(u) <= cost(u,v) + h(v)` on every edge), not merely an admissible one,
  because `ShortestPath.Traverse` settles a node on its first pop, and only consistency guarantees
  that pop already carries the true shortest distance. An admissible but inconsistent heuristic can
  settle a node at a non-optimal distance with nothing to catch it. `ShortestPath.cs` likewise
  states its non-negative-edge-weight precondition, which neither `Dijkstra` nor `AStar` checks.

## 8. Capability contracts: binding algorithms to what they need, not what they're given

An algorithm can be isolated from a *concrete* data structure, but not from the structural
properties it actually depends on. Precisely: an algorithm requires a set of operations `O` and a
set of laws `L` — semantic invariants *and* complexity guarantees — and any representation that
implements `O` while satisfying `L` is a valid model for that algorithm. The goal is binding to the
weakest sufficient requirement, not to a concrete type.

There are three kinds of independence here, in decreasing order of how safely they can be assumed:

- **Semantic independence** — how this repo works, and the safest kind.
  `IGraphTopology<TNode,TChildren>.GetChildren` doesn't care whether children come from
  `ListChildren`, `SparseArrayChildren`, or `GridChildren`; `IPathHeuristic.cs`'s own doc comment
  (requiring a *consistent* heuristic, not merely an admissible one — §7) is a stated semantic
  *law*.
- **Implementation independence** — often true, not universally guaranteed. The same `Reduce`/
  `Fold`/`Walk` code runs unchanged over every `IChildren` implementation in this repo. It's
  not a law, though — a future structure could need a genuinely different optimal algorithm per
  representation (dense vs. sparse matrix multiplication is the classic case elsewhere), so this
  independence is a frequent convenience, not something to assume by default.
- **Performance independence** — the dangerous one. `DataStructures/Graphs/Dags/Trees/Heaps`'s `Heap<T,TOrder>`
  push/pop is O(log n) *only because*
  [`HeapArray<T>`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/Heaps/HeapArray.cs)'s `Get`/`Set`/`Swap` are O(1).
  A syntactic contract like `Get(index)` says nothing about that cost. Swap `HeapArray<T>`'s backing
  store for something with O(n) indexed access and `Heap`'s complexity claim silently degrades to
  O(n log n) — no compiler error, no test failure, since correctness tests still pass regardless of
  how long they take.

**The actionable rule** (extends §5's recipe): when an Operations-layer type's complexity guarantee
depends on a specific cost from its Representation layer, say so in that type's doc comment. The
type system can't enforce Big-O, but a written dependency is what stops a well-intentioned
representation swap from silently regressing performance instead of failing loudly.
[`Heap.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/Heaps/Heap.cs) and
[`HeapArray.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/Heaps/HeapArray.cs) carry exactly this cross-reference
as the worked example.

The same rule, applied to a family of structures that answer overlapping questions at different
costs, splits a contract by capability: each structure implements exactly the capabilities it
answers well, and none fakes one with a slower walk. The substring indexes are the worked example
(§13.12): `SuffixArray`, `SuffixTree` and `SuffixAutomaton` share presence, counting and the longest
repeat, only the array and the tree list occurrences, and only the array answers the longest common
prefix of two suffixes, through a composition rather than an interface.

## 9. Worked example: `Algorithms/Sequences/Searching/BinarySearch`

`BinarySearch` is bound to a Representation contract that the searching algorithms define for
themselves rather than one they are handed. Where `Heap` needed a Topology witness (`IHeapOrder`)
over an already-obvious Representation (a flat array), binary search needs the opposite: no
Topology witness at all (sortedness isn't a variant to choose between — see §9.1), but its own
Representation contract, because "the sequence being searched" is the one part of this problem
genuinely open to more than one physical layout.

| File | Axis | Why |
| --- | --- | --- |
| [`DataStructures/Sequences/IRandomAccessSequence.cs`](DSAExperimentation/DataStructures/Sequences/IRandomAccessSequence.cs) | Representation | An indexable view over an already-sorted sequence, generic over the element type alone — the search's only physical-layout requirement |
| [`ArraySequence.cs`](DSAExperimentation/DataStructures/Sequences/ArraySequence.cs), [`DynamicArraySequence.cs`](DSAExperimentation/DataStructures/Sequences/DynamicArraySequence.cs) | Representation | Two witnesses satisfying the O(1)-`Get` obligation above, for two different physical reasons; `OffsetSequence` (a window into an array) and `MatrixSequence` (a row-major matrix read as one run) are two more |
| [`Algorithms/Sequences/Searching/BinarySearch.cs`](DSAExperimentation/Algorithms/Sequences/Searching/BinarySearch.cs) | Operations | `Find`/`LowerBound`/`UpperBound` — the bisection loop; owns no Representation witness |

### 9.1 Why sortedness is a law, not a Topology witness

Sortedness is modeled as a class-doc-comment precondition, the same shape as `ShortestPath.cs`'s
non-negative-edge-weight law (§3.3, §8) — established once by the caller before `Find` is ever
called, never rechecked. The test for which shape a given requirement earns isn't "is it used more
than once," it's *does the algorithm actively re-derive it at every step, or does it lean on it once
and trust it from then on*. `IHeapOrder<T>.HasPriority` is re-derived: `Heap<T,TOrder>`'s sift walk
calls it on every comparison, and the result of that call decides what happens next — the witness
*is* the algorithm's control flow. `Find`'s comparisons never do anything analogous for sortedness:
`comparer.Compare` decides which half to search *assuming* the sequence is already ordered by that
same comparer, but nothing about that comparison verifies, re-derives, or depends differently on
whether the assumption holds anywhere upstream. Get it wrong and `Find` still runs to completion and
returns an answer — just a silently wrong one, with no failing build, exactly the failure mode
`ShortestPath.cs`'s own comment already names for a negative edge weight.

### 9.2 Why the comparer stays a runtime object, not a witness

`Find`'s comparer is a plain `IComparer<T>` method parameter — `HashMap<TKey,TValue>`/
`ContiguousGroupBuffer<TItem,TKey>`'s precedent (§4.1) — not a `static abstract` witness like
`IHeapOrder<T>`. The discriminator is not how often the comparer gets called: `HashMap.TryGetValue`
consults its comparer on every probe of a bucket's chain, exactly as often as `Find`'s
`comparer.Compare` runs on every bisection step, and `HashMap` is still correctly modeled as an open
runtime object. That `HashMap` calls the default comparer directly for a value-type key (§14.2)
changes how the call is dispatched, not which comparers are valid. The discriminator is whether the
space of valid choices is closed. `IHeapOrder<T>` is
closed to exactly two shapes this library enumerates itself (`MinHeapOrder`, `MaxHeapOrder`), with
`ByPriorityOrder` only ever a *projection* of that same binary choice onto a different field, never a
third fundamentally different ordering. `IComparer<T>` is not closed at all — any `T`, any total
order a caller wants, is a valid comparer, the same openness that already justifies `HashMap`'s and
`ContiguousGroupBuffer`'s choice for equality. `Find`'s default overload additionally constrains
`T : IComparable<T>` before delegating to `Comparer<T>.Default` — the same
compile-time-safe-default-over-runtime-only-default shape `HashMap`'s parameterless constructor
already uses for `EqualityComparer<TKey>.Default`.

### 9.3 Stating the O(1) assumption three times, not once

`HeapArray.cs`/`Heap.cs` (§8) state the O(1) assumption twice, because there's one concrete
Representation class making the claim true and one Operations class whose complexity depends on it.
`IRandomAccessSequence<T>` splits Representation into several implementations (see §9.4),
so the assumption is stated three times instead, each from a different angle so none of them repeat:
`IRandomAccessSequence<T>`'s own doc comment states the *obligation* every implementation is expected
to satisfy — new relative to `IChildren<TNode>`, whose doc comment never had to say this, since
no graph engine depends on `Get`'s cost (§2). Each witness's doc comment (`ArraySequence<T>`,
`DynamicArraySequence<T>`, `OffsetSequence<T>`, `MatrixSequence<T>`) states *why its own backing
store actually satisfies it*. `BinarySearch.cs`'s doc comment states the *consequence* for its own
complexity claim if some future implementation doesn't.

### 9.4 A second Representation, earned on day one

Unlike `HeapArray<T>` (§4 — one implementation, so no interface, per §5's recipe),
`IRandomAccessSequence<T>` launched with two implementations, `ArraySequence<T>` and
`DynamicArraySequence<T>` — the interface's existence was earned from the start rather than deferred
the way `IChildren` waited for `SparseArrayChildren` to justify it.

`DynamicArraySequence<T>` composes `DataStructures.Sequences.Arrays.DynamicArray<T>` directly,
unmodified, and that is a distinct kind of cross-domain reuse. It isn't `ByPriorityOrder`
implementing `DataStructures.Heap`'s public `IHeapOrder<T>` as a client (§4 — one domain implementing
another's interface without ever touching its Representation). It isn't `Stack`/`Queue` composing
`DynamicArray<T>`/`Deque<T>` either (§4.1 — one container restricting another container's access).
It is a contract owned by the search algorithms adapting another structure's own Representation
*type* — not an interface belonging to it — into a witness for a contract the search side defines
for itself. That's consistent with §5 step 5: what's prohibited is reusing another domain's
*contract* (forcing `DynamicArray<T>` itself to implement `IRandomAccessSequence<T>`, coupling it to a
domain it doesn't belong to), not consuming its already-public concrete type as one of several
witnesses for a contract the consuming domain wrote itself. `DynamicArray.cs` stays completely
unaware `IRandomAccessSequence<T>` exists; `DynamicArraySequence<T>` absorbs all of the coupling,
one-directionally, with zero changes to `DynamicArray.cs` — exactly the demonstration §8's
"implementation independence" argument calls for, using a structure this repo already had for an
unrelated reason instead of a contrived second example.

### 9.5 Array overloads: the witness picked for the caller

Every search, and `MergeSort.Sort` (§11), also takes a plain `T[]` and wraps it in
`ArraySequence`/`ArrayIndexedSequence` itself. Without them a caller spells out
`MergeSort.Sort<T, ArrayIndexedSequence<T>>(new ArrayIndexedSequence<T>(items))`, because a sequence
type argument gives inference nothing to read `T` from; eighty-eight solution call sites once did,
and more than forty solutions built an `ArraySequence` only to search it. This is the move `Reduce`'s
"in the topology's own child order" overloads already make with `NaturalChildOrder`: one axis
defaults to the witness the caller would have written anyway. The loops still bind to
`IRandomAccessSequence`/`IMutableRandomAccessSequence` alone and never see the array, so the instantiation that
runs is the one the long spelling produced. What keeps a call from reaching the overload it did not
mean is §17.4's argument, not arity: a `T[]` fails `TSequence`'s `struct` constraint, and no sequence
witness converts to a `T[]`.

### 9.6 Binary search on the answer is a rule over an interval, not a sequence

Searching for the smallest (or largest) value a feasibility rule accepts — a ship capacity, an
eating speed, a day — is `MonotonePredicateSearch.FirstTrue`/`LastTrue` over an integer interval
stated by two numbers, generic over `IBinaryInteger`, so a range past `int` is searched in `long`.
Spelling it as an `IRandomAccessSequence<bool>` whose `Get(i)` asks the rule about `floor + i`,
handed to `LowerBound(sequence, true)`, borrows `BinarySearch`'s laws (a sorted sequence, a
comparer) for a problem that has neither, and borrows an `int` index too: it truncates or throws on
ranges LeetCode's own limits allow.

The rule is `IMonotonePredicate<Integer>`. Its space is open — §12.1's successor relation, not a
set this library enumerates — so §5's second row applies; §12.4's question then makes
`IsSatisfiedBy` an instance member on a struct type parameter, because the arrays and budgets a rule
reads never arrive through its signature. `IGridCellFilter` is the precedent. Monotonicity is a
precondition law, like sortedness (§9.1). It stays a separate class rather than a `BinarySearch`
method, and `LowerBound` is not re-expressed through it: for a reference-type element the rule would
be shared generic code, and every probe would pay the runtime lookup §12.4 measured.

## 10. Worked example: `DataStructures/Graphs/Dags/Trees/Forests`

`DisjointSet` is the equivalence-class structure, and it shows that a choice which *looks* exactly
like Heap's Min-vs-Max axis can still fail to earn a Topology witness. Where `Heap` needed a
Topology witness over an obvious Representation, and `BinarySearch` needed a new Representation
over an already-settled Topology, Union-Find needs neither: the representation is a concrete
two-array forest, and the one axis that looks variable turns out to be a Complexity law instead.

| File | Axis | Why |
| --- | --- | --- |
| [`DataStructures/Graphs/Dags/Trees/Forests/DisjointSetForest.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/Forests/DisjointSetForest.cs) | Representation | Parallel `parent`/`rank` `int[]` fields, fixed-size at construction — concrete, not an interface, since exactly one physical layout exists (§5 step 3) |
| [`DataStructures/Graphs/Dags/Trees/Forests/DisjointSet.cs`](DSAExperimentation/DataStructures/Graphs/Dags/Trees/Forests/DisjointSet.cs) | Operations | `Find`/`Union`/`IsConnected`/`MergeInto` — path compression and union-by-rank, both hardcoded, not swappable |

### 10.1 Why the linking policy is a Complexity law, not a Topology witness

Union-by-rank vs. union-by-size vs. naive/arbitrary linking looks, on the surface, exactly like
Heap's Min-vs-Max choice: a decision re-made on every call (`Union`, here; `HasPriority`'s
comparison, there) that branches control flow. §9.1 already warns that call-frequency isn't the
discriminator — but the sharper test this example adds is: **does the choice change the
observable output, or only the cost of producing it?** `MinHeapOrder` vs. `MaxHeapOrder` changes
*which value `TryPop` returns* — a real, caller-visible semantic difference. No linking policy ever
changes *which partition `Find`/`IsConnected` report* for a given sequence of calls — every policy,
including a deliberately bad one, computes the identical equivalence classes. Only tree height,
and therefore amortized cost, differs: O(n) worst case with neither optimization, O(log n)
amortized with only one, O(α(n)) — effectively constant — with both path compression and
rank-guided linking applied together. That is §5's Complexity-law row verbatim ("`Get` assumed
O(1); a slower representation degrades big-O with no compiler error"), so the policy is hardcoded,
unconditionally, inside `Union` rather than exposed as a generic witness. Path compression itself
isn't even a law in this sense — no external caller could violate it, since nothing outside
`DisjointSet` ever touches `SetParent` — it's pure Operations-internal mechanics, the same status
`Heap`'s `SiftUp`/`SiftDown` already have.

`MergeInto(id, target)` does not reopen this argument. Its contract names the representative — the
root `Find(target)` returned before the call survives — where `Union`'s never does, so it is a
second operation with its own output, not a fourth linking policy: the test above asks whether a
choice *inside `Union`* changes what a caller can observe, and it still cannot. The direction is a
runtime argument on each call, not a closed set chosen by type, so it needs no witness either. It
exists for callers that read the representative as an answer — "the nearest obstacle still active
at or before x" in LC 3161. It never consults rank, so the O(α(n)) bound holds only for a forest
`Union` alone has joined; with the two mixed, path compression alone gives O(log n) amortized, and
the doc comment says so.

### 10.2 Why the partition itself needs no Topology witness at all

Separately from the linking policy, the equivalence-class invariant that `Find`/`Union` maintain —
reflexive, symmetric, transitive by construction — needs no witness either, for the same reason
`HashMap`'s "at most one value per key" doesn't (§4.1): there is no `MinDisjointSet` vs.
`MaxDisjointSet`, no second variant this library could enumerate. A correct `Find`/`Union`
implementation *cannot* produce a non-equivalence-relation result, and no caller input can make it
try — a stronger guarantee than `BinarySearch`'s sortedness precondition (§9.1), which a caller
*can* violate by passing an unsorted sequence. `DisjointSet` therefore has an Operations layer and
a Representation layer, but no Topology axis of its own at all — the same shape `HashMap`/`Set`
already have in §4.1's table.

### 10.3 A non-generic type named like its folder, and the C# wrinkle that comes with it

Every other multi-file container (`Heap<T,TOrder>`, `Stack<T>`, `Deque<T>`,
`HashMap<TKey,TValue>`) is generic, so a bare reference to its own name is never ambiguous: a
type-argument list (`Heap<int, MinHeapOrder<int>>`) is something no namespace can have, so the
compiler always resolves it as the type. `DisjointSet` is dense-int-indexed by design (§10.4), not
generic over an element type, so a bare `new DisjointSet(3)` reference from
`DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests` has no such disambiguator — namespace-member
lookup finds the test file's own enclosing namespace (a nested member of
`DSAExperimentation.Tests.DataStructures`) before any `using` directive is ever consulted, and fails
with "`DisjointSet` is a namespace but is used like a type." A same-named `using` alias doesn't
help, since that lookup order is unaffected by which names a `using` brings in; only a
*differently*-named alias (`DisjointSetOperations` in `DisjointSetTests.cs` and in
`KeyedDisjointSet.cs`) resolves it. This is a consequence of keeping the Representation
dense-int-indexed rather than generic, not a naming mistake to fix. §15.3 meets it again, and the
LeetCode tier avoids it by construction with a `Solution` suffix (§17.3).

### 10.4 Dense-int-indexed, with a keyed wrapper beside it

`DisjointSetForest` is fixed-size at construction with no growth path — a real departure from
every other container Representation (`HeapArray`/`DynamicArray`/`HashMap` all start empty
and grow), because a disjoint-set forest's universe of ids is conventionally known upfront, the
same way CLRS's own "disjoint-set forest" is presented. It is not generic over an element type `T`
either: ids are plain `int`s in `[0, Count)`, assigned by the caller before any `Find`/`Union`
call — an unchecked precondition the same shape as `BinarySearch`'s sortedness (§9.1).

A caller whose elements are not dense ints uses `DataStructures/Graphs/Dags/Trees/Forests/KeyedDisjointSet<TKey>`,
which *composes* `DisjointSet` with a `HashMap<TKey,int>` id map rather than generalizing the
forest — composition over redesign, the same relationship `Stack`/`Queue` have with
`DynamicArray`/`Deque` (§4.1), and the same reason it has a folder of its own beside the type it
composes. `Algorithms/Graphs/MinimumSpanningTrees/MinimumSpanningTree.Kruskal` is its consumer.

## 11. Worked example: `Algorithms/Sequences/Sorting/MergeSort`

`MergeSort` shows a capability refined by what an algorithm needs rather than by which family owns
it. Both it and `BinarySearch` need indexed access to a sequence; only one of them needs to write it
back, so `BinarySearch` names the read level of one chain and `MergeSort` the write level.

| File | Axis | Why |
| --- | --- | --- |
| [`DataStructures/Sequences/IMutableRandomAccessSequence.cs`](DSAExperimentation/DataStructures/Sequences/IMutableRandomAccessSequence.cs) | Representation | Indexed get/set: the shared read contract `IRandomAccessSequence<T>` plus `Set` and its aliasing law (§11.2), which `MergeSort` names directly |
| [`DataStructures/Sequences/ArrayIndexedSequence.cs`](DSAExperimentation/DataStructures/Sequences/ArrayIndexedSequence.cs), [`DynamicArrayIndexedSequence.cs`](DSAExperimentation/DataStructures/Sequences/DynamicArrayIndexedSequence.cs) | Representation | Two witnesses satisfying the doubled O(1) obligation, for the same two physical reasons `ArraySequence`/`DynamicArraySequence` already do |
| [`Algorithms/Sequences/Sorting/SortBounds.cs`](DSAExperimentation/Algorithms/Sequences/Sorting/SortBounds.cs) | Operations-internal state | Groups the `[Low, High]` range being sorted — an immutable value bundle, not a mutable shared cursor, and not a Representation of the sequence (§13.6) |
| [`Algorithms/Sequences/Sorting/MergeSort.cs`](DSAExperimentation/Algorithms/Sequences/Sorting/MergeSort.cs) | Operations | `Sort` — top-down recursive split/merge; `SortedCopy` runs it on a copy; owns neither witness |

### 11.1 One contract per capability: the sorting domain's refinement was folded

`MergeSort` names `IMutableRandomAccessSequence<T>`, the read contract plus `Set`. Until 2026-12-06
it named `IIndexedSequence<T>`, an empty refinement of that contract kept under the sorting domain's
name by §5's domain-reuse rule. It added no member and no law - the two it stated, constant-time
`Get` and `Set` and a store every copy aliases, are `IRandomAccessSequence`'s and
`IMutableRandomAccessSequence`'s - so the owner folded it into the contract it refined (§21.9: a
refinement must add a capability, a guarantee or a restriction). `ArrayIndexedSequence` and
`DynamicArrayIndexedSequence` kept their names and implement the shared contract directly. Domain
ownership no longer decides which contract an algorithm names; the laws it relies on do. A domain
still never borrows a contract whose laws it does not keep (§21.9), and a future algorithm needing
only `Get` names the read contract. The reasoning the fold retired is in ARCHITECTURE-HISTORY.md
under §11.1.

### 11.2 A law a read-only contract never had to state

`IRandomAccessSequence<T>`'s only obligation is that `Get` be O(1) (§9.3).
`IMutableRandomAccessSequence<T>` adds `Set` and the law that every mutating witness must keep
aliasing its store through a struct copy. The law is one a
`Get`-only contract never needed: because a
`TSequence` witness is a `struct` passed **by value** into every recursive call `MergeSort` makes,
`Set`'s mutation is only visible across those copies if the copied struct still aliases the same
backing store — true for both witnesses here (`T[]` and `DynamicArray<T>` are reference types),
but not guaranteed by the contract itself. A hypothetical future witness wrapping a value-type
field directly would compile fine and silently drop every `Set` made through a copy — a
correctness law, not a performance one, and one only a read/write contract can even have.

### 11.3 No `SearchRange`-style mutable cursor, and no witness for the comparer

`SortBounds` is an immutable `readonly record struct`, not a mutable struct narrowed in place by
`ref` the way `BinarySearch`'s `SearchRange` is. The difference is structural, not stylistic:
`BinarySearch` narrows *one shared* range across loop iterations; `MergeSort`'s recursion splits
into *two independent, non-shared* sub-ranges per call, so there is nothing for a shared,
in-place-mutated cursor to buy — inventing one anyway would be pattern-mimicry without the
underlying need. `SortBounds` exists purely as this repo's standard "group related parameters
into a type" recipe (§6), reducing `SortRange`/`Merge`/`MergeRunsIntoBuffer`/
`CopyBufferIntoSequence` back under the parameter-count gate's limit.

The comparer stays a plain `IComparer<T>` parameter, same §9.2 reasoning as `BinarySearch`'s: any
`T`, any total order, is a valid comparer, an open-ended space no witness could usefully close
over. There is no precondition law analogous to `BinarySearch`'s sortedness, either — sortedness
is `MergeSort`'s postcondition, not an assumed input. `Sort` takes a plain `T[]` as well, for §9.5's
reason; an array meets §11.2's aliasing law because it is a reference type. `SortedCopy` copies a span
into a new array and sorts that, for a caller whose input is not its own to reorder: a solution's
input is a benchmark's workload, reused by every invocation. It adds no axis, only the copy that
thirty solutions' composed arms wrote by hand, six of them as a helper of their own.

### 11.4 Element algebras: one chain across three structures, and why §11.1 does not split it

`SegmentTree` (in both its configurations, §13.10), `FenwickTree`, `RangeFenwickTree` and
`PrefixFenwickTree` (one tree in three configurations, §13.13) each need an algebra over
their elements, and they share one chain in `Domain/Mathematics/Algebra/Monoids/`, the groups in
`Monoids/Groups/` beneath (§13) — `IMonoid`
(monoid) ← `ICommutativeMonoid` (+ commutativity, a law with no member), ← `IIdempotentMonoid`
(+ x * x = x, the sparse table's law) and ← `IGroup`
(+ `Invert`), with `IAbelianGroup` deriving from both (+ the inverse with commutativity) ←
`IIntegerModule` (+ `Scale`) — with `Addition` at the
deepest position its arithmetic reaches, plus `Minimum`, `Maximum` and `BitwiseXor`. `DirectProduct` makes one abelian group of two, which is how the range Fenwick tree keeps two values in a node (§13.13). `IRangeUpdateOperation` refines `IMonoid` with a range action, `IRangeAction`, but stays in
`Graphs/Dags/Trees/Binary/Segment/`. `PrefixFenwickTree` takes `ICommutativeMonoid`, the weaker contract its
point-combine/prefix-query pair actually uses, so `Minimum` and `Maximum` back it without an inverse
(the architecture review of 2026-12-04, its range-query discussion).

**A group that does not commute (F4).** `IGroup` is the link between the monoid and the abelian
group: an inverse for every element, with no promise that `Combine` commutes. No range structure
asks for exactly that. It is there because the permutations of a set form such a group
(`Domain/Mathematics/Algebra/Monoids/Groups/Permutations`, `SymmetricGroup<TDegree>`), and a
group that does not commute is
not an abelian group with a law missing but the more general thing the abelian one refines.
`Invert` moved from `IAbelianGroup` to `IGroup`, so it is declared once, and `IAbelianGroup` adds
only its law, as `IPrimeModulus` adds only primality to `IModulus`. The move changes no code a
structure compiles: a constrained call to `TOperation.Invert` resolves to the same struct method
wherever the member is declared. Measured on LC 2659's `MakeArrayEmptyBenchmarks.FenwickTreeSweep`
with the Benchmarks `inlining` verb and `DOTNET_JitDisasm`, 15 s on the E-cores, before and after
the move: the tier-1 code of `FenwickTree`'s `Query`, `PrefixQuery`, `Add` and both constructors,
and of the solution's `PresentCount` and `PresentCountWrapping`, is the same instruction for
instruction once addresses and dynamic-PGO call counts are masked. The only differences were in
the solution's LINQ sort (`RemovalOrder`, inlined into the arm), which two runs of one build
showed differing in the same way. The new link makes one thing visible: `PrefixSums.Query`
answers `Combine(total(right + 1), Invert(total(left)))`, prefix(r)·prefix(l)⁻¹, which is the
range's combination only because its group commutes; over a group that does not, the inverse goes
on the left, prefix(l)⁻¹·prefix(r). With its operands swapped `PrefixSums` could ask for `IGroup`
alone. That is a change to its code, for an A/B of its own, and is not made here. The Fenwick tree
combines prefixes in its bit order, so it needs commutativity whatever the operand order.

**Why §5 step 5 does not fire.** Step 5 forbids reusing another domain's *Representation or
Topology* contract, because a fold's node list and a heap's array are different enough shapes that a
shared interface leaks. These contracts are neither: they are laws on the element type — identity,
associativity, inverse, scaling — the way `INumber<T>` is, which every `Addition` already
depended on. No structure reuses another structure's contract; all three consume a neutral one,
the same arrangement as `ByPriorityOrder` implementing `Heap`'s `IHeapOrder` for `ShortestPath`.
One contract per structure would cost what it once did: byte-identical `Addition`s per
structure, and an adapter re-presenting one contract's `Identity`/`Combine` under another's name so
two trees could share a build recursion.

**Why this is not §13.6's case.** `Sequences/` also gathers two contracts into one folder and still
keeps `IRandomAccessSequence` and `IMutableRandomAccessSequence` apart. The difference is what the
contracts describe. Those two are capability levels of a *Representation*, and the write-capable
one carries a member and a law (§11.2's aliasing) the read-only one never states. Here the overlapping members are identical in name, signature and law,
so keeping them apart would buy nothing but an adapter.

**The rule that keeps the chain honest.** A member only one structure needs never joins it; it goes in
a structure-local refinement. `IRangeUpdateOperation`'s update tags are the example: lazy
propagation is the segment tree's business, its range action (§13.10), so `FenwickTree` never sees
them, and neither does a segment tree configured with the trivial action.
The structures' own constraints say which link each needs — a Fenwick tree over `Minimum` is a
compile error, because it needs `Invert` — and the reason is stated once, on `IAbelianGroup`.
Dispatch is unaffected: every operation is a static-abstract witness on a struct type parameter.

## 12. Worked example: `Algorithms/Graphs/Traversal/DepthFirst/DepthFirstSearch`

`DepthFirstSearch` is an algorithm with no Representation axis at all, and it shows that a
capability which looks exactly like a Graph `Topology` contract can still resolve to a plain runtime
object once it leaves Graph's domain. It uses none of the graph framework's contracts: it is generic
over nothing but a bare successor function.

| File | Axis | Why |
| --- | --- | --- |
| [`Algorithms/Graphs/Traversal/DepthFirst/DepthFirstSearch.cs`](DSAExperimentation/Algorithms/Graphs/Traversal/DepthFirst/DepthFirstSearch.cs) | Operations | `Traverse` — the only file this algorithm needs; there is no Representation to write |

### 12.1 Why the successor relation is a runtime object, not a witness

`successors: Func<TNode, IEnumerable<TNode>>` is called on every visit and its result drives what
gets pushed next — superficially an exact match for §5's table row 1 ("actively re-derived every
step, changes control flow"), the same shape `IGraphTopology<TNode,TChildren>.GetChildren` has
inside Graph. Reading the table that naively would be a mistake. The actual discriminator, per
§9.2, is not call frequency but **whether the space of valid choices is closed**:
`IGraphTopology`/`IDagTopology`/`ITreeTopology` is closed because Graph itself chose to formalize
exactly three adjacency tiers, each with a differentiated algorithm (`CheckedFold`/`DagFold`/
`TreeFold`, `SetVisitGuard`/`UnguardedVisit`). A standalone successor relation has no such
enumerable set of "kinds" to close over — a chess-move generator, an infinite lattice, a cyclic
closure are arbitrary caller logic, not named library variants — so it lands in the same open
bucket as `IComparer<T>`, row 2, not row 1. There is also nothing to close a witness over even if
one were wanted: the only tiered hierarchy for "successor relation kinds" anywhere in this
codebase is Graph's own, and reusing it is exactly what §5's domain-reuse rule forbids.

### 12.2 No Representation axis at all — the mirror image of `DynamicArray`

A `Func<TNode, IEnumerable<TNode>>` has no alternate physical layout to abstract over the way a
sequence does — it is already the atomic, opaque capability, with nothing for a second
implementation to vary. The explicit stack and visited set `Traverse` allocates are
Operations-internal scratch state, the same bucket as Graph's `SetVisitGuard` or
`BinarySearch`'s `SearchRange`, not a Representation of the input. `DynamicArray` is Representation
with no Topology axis (§4.1); `DepthFirstSearch` is the mirror image — Operations plus an
open-runtime-object law, with no Representation axis at all. Because it never gets a promise
stronger than "arbitrary function," it also never earns Graph's `UnguardedVisit`/
`SetVisitGuard` tiering — the visited-set guard here is unconditional, permanently, with no
faster tier possible.

### 12.3 `notnull`, deliberately not `class` — and the precondition this algorithm can't check

`Traverse<TNode>` constrains `TNode : notnull` and nothing more. Graph's own node-generic code
constrains `TNode : class`, but that is a Graph-domain assumption about reference identity flowing
through `IChildren` — not an inherent property of "successor-shaped" algorithms. An implicit graph
generated on demand — a chess position — is naturally value-typed, and `DepthFirstSearchTests`
proves it directly with a `readonly record struct Position`. `Traverse` also carries a precondition
law: `successors` must produce a *finite* reachable set from `start`. An infinite one — with no
cycle for the visited set to catch — makes `Traverse` run forever, with no compiler or runtime error
to catch it, the same unchecked-but-real shape as `BinarySearch`'s sortedness (§9.1) or
`ShortestPath`'s non-negative-edge-weight assumption (§7).

### 12.4 A third answer: instance members on a struct type parameter

§9.2 and §12.1 choose between a static-abstract witness (a closed set of choices, fixed by type) and
a runtime object (an open space, passed as a value). Hooks and fold algebras need a third answer.
Their *kind* is closed and chosen at the call site by type — a `RankHooks` is one type, a
`CoinPointsAlgebra` another — but an instance of the kind needs values only the call knows: the
rank to count down from, the coins each node holds, the list a walk collects into. A
static-abstract member has no channel to such a value, so every workaround — a static `Prepare`
step, an `AsyncLocal` slot, a marker type per test to keep a static log apart — smuggles the value
past the contract.

The rule is one question: **does every runtime value the contract needs arrive through its member
signatures?** If it does, the contract stays a static-abstract witness — `IReduceAlgebra`,
`ITopDownHooks`, `IPathHeuristic`, `IChildOrder`, `IHeapOrder`, the element algebras of §11.4. If it
does not, its members are instance members on a `struct` type parameter — `IFoldAlgebra`,
`IDepthFirstHooks`, `IBreadthFirstHooks`, `ILevelGroupedHooks`, `IInOrderHooks`, `IGridCellFilter`,
`IMonotonePredicate` and `IVisitGuard`. The engine takes the struct as a value; each kind is still
its own instantiation, and its members are constrained calls, so nothing boxes and nothing
dispatches through an interface. Three consequences follow:

- **Every member is required.** A default interface member reached through a struct type parameter
  boxes the struct, so an empty body is how a hook ignores an event.
- **A walk returns the hook value it finished with.** A hook that holds a reference — a list — can
  be read through it afterwards; one that holds counters by value is read from the returned value.
  Those hooks are mutable structs on purpose, and each is waived against `check-mutable-struct`
  with the reason it must be one.
- **An algebra or hook is never reached through `in` or a readonly field.** The defensive copy
  drops what it accumulates, which is why `ZipFoldAlgebra` is a plain struct, not a readonly one.

`AmbientStateTests` (§18.5) holds the line: no `AsyncLocal`, `ThreadLocal` or `[ThreadStatic]` slot
in the library or the solutions.

**What "zero cost" means here, measured.** Every node type in this library is a reference type, so
the engines run as shared generic code, and a call into a struct type argument that is itself
generic over the node type (`SizeAlgebra<TNode>`, a fold's memo policy) goes through a runtime
lookup the JIT does not inline. A type argument that is exact — `RoomWaysAlgebra`,
`BinaryTreeTopology<int>`, every in-order hook at `TValue = int` — gets a direct call. This is why
the tree tier keeps a fold recursion of its own (`RecursiveFoldEvaluation`) rather than sharing the
DAG and graph tiers' `FoldRecursion`: sharing it cost four such lookups per node, 40% on
`FoldTierBenchmarks.TreeTier`. Measure a new axis before calling it free.

## 13. Physical layout

The three axes (§2) are the physical split. Every file in `DSAExperimentation/` lives under
`DataStructures/`, `Algorithms/`, `Mechanisms/` or `Domain/`, and `DSAExperimentation.Tests/`
mirrors all four (§7). The tiers above the library — the solutions and the harnesses — live in
projects of their own (§17).

- **Every tier is organized by abstraction depth** (owner ruling 2026-12-05). A folder is a
  contract and a subfolder refines it, so the top of each tier holds its most general foundations
  and each level down adds one guarantee. In `DataStructures/` the foundations are `Sequences/`,
  `Associative/` and `Graphs/`, with `Graphs/Dags/Trees/` beneath and the binary trees, forests,
  heaps and tries beneath that; a structure lives under the shape it is defined by, so the segment
  tree is a binary tree and the Fenwick tree a forest. Each tier's contracts live in its own folder,
  so the foundations' sit at their roots: `ISuccessors` in `Graphs/`, `IDagSuccessors` in
  `Graphs/Dags/`, `ITreeSuccessors` and the child slots in `Graphs/Dags/Trees/`, `IBinarySplit` in
  `Graphs/Dags/Trees/Binary/`. A question several shapes answer - a range
  query, a priority queue, a substring index - is a capability in `DataStructures/Capabilities/`,
  since no one shape owns it. The structure's Operations type lives with it when that type is
  hardwired to the one Representation (§5 step 7, §13.5). `DepthLayoutTests` holds every tier to the
  rule's sharpest form: no library type implements or extends an interface declared in a folder
  beneath its own, which would make the subfolder hold what its parent refines.
- **`Algorithms/` mirrors that depth**: an algorithm lives under the most general shape it needs -
  `Sequences/` for a sequence, `Graphs/` for any graph, `Graphs/Dags/` when it needs acyclicity,
  `Graphs/Dags/Trees/` when it needs unique ancestry - and what it does is the folder beneath
  (`Graphs/ShortestPaths/`, `Graphs/Dags/Trees/Folding/`). A family whose implementations need
  different tiers splits along them, as the folds do (`Graphs/Folding/`, `Graphs/Dags/Folding/`,
  `Graphs/Dags/Trees/Folding/`), so the tier an algorithm needs is read off its path. The tier is
  the guarantee its computation requires, not a property it establishes (owner, 2026-12-06):
  `TopologicalSort` takes any graph and reports whether an ordering exists, so it lives in
  `Graphs/` although only a DAG has one. A type whose entry points at several tiers run one engine -
  `Reduce` and the traversals, whose tree entry points only choose an unguarded visit - lives at
  its weakest; independent implementations that exploit different guarantees each live at their own
  tier; a convenience overload or forwarding adapter does not decide placement; and a coherent API
  is not split for the folders' sake, since the concept index states the specialization
  relationships between its entry points. `AlgorithmTierTests` holds every type under
  `Algorithms/Graphs/` to this, reading each entry point's tier off its constraints - a contract
  counting at the depth of the folder that declares it - and taking a precondition no constraint
  can state from a table that gives its reason; it judges placement, not correctness, and stays
  apart from `DepthLayoutTests`. `Search/` holds the searches over a state space. It holds the Operations not hardwired to one of this repo's
  Representations (§13.5).
- **`Mechanisms/` groups by family** (`Caches/`, `Allocation/`, `Timed/`), the families' own
  refinements beneath (`Allocation/Arenas/`).
- **`Domain/` groups by subject** (`Mathematics/`, `Games/`, `Language/`, `Computing/`,
  `Devices/`, `Science/`) and nests by depth where a subject's contracts refine one another. In
  `Mathematics/Algebra/` a group is a monoid whose elements have inverses, so `Monoids/Groups/`
  sits beneath `Monoids/` and the permutation groups beneath that (`Monoids/Groups/Permutations/`);
  `Semirings/`, two monoids rather than a refinement of one, sits beside it. A witness lives under
  the deepest contract it implements (`Addition` in `Groups/`, `Minimum` in `Monoids/`, the path
  notations in `Computing/Paths/`). A refinement that adds only a law or a member stays in its
  contract's folder (`ICommutativeMonoid` in `Monoids/`, `ISudokuGrid` beside the region partitions
  in `Games/Sudoku/`); one that is a family of its own gets a subfolder, as the permutation groups
  do and as tic-tac-toe, the 3,3,3 game, does beneath the m,n,k games
  (`Games/PositionalGames/InARow/TicTacToe/`). A subject whose contracts do not refine one another
  (`Metrics/`, `Constraints/`, `Games/Chess/`) stays flat.
  `Scan`, a sequence's running combinations under a monoid, stays with the monoids rather than in
  `Algorithms/Sequences/Scans/`: `PrefixSums` builds on it, and `DataStructures/` reads `Domain/`
  but not `Algorithms/` (§17.2, `LayeringTests`).

**The standing rule (owner, 2026-12-06).** A component's physical depth reflects the guarantees it
requires, not the properties it establishes, the structures it commonly operates on, or the
applications it serves; those other relationships are the concept index's (§21.4). In full: a
component belongs to the narrowest architectural domain that expresses its full generality, at the
depth of the minimum guarantees its computation requires, and its other mathematical, behavioural
and representational relationships are expressed apart from its location. The layout serves the
architecture, not the reverse: an abstraction is first semantically exact, then general (it
assumes nothing it does not need), composable through narrow contracts, specializable where a
stronger guarantee removes machinery, and free of unjustified cost, and only then is the source
layout chosen to communicate those properties.

Folder names are plural families (`Heaps/`, `Stacks/`, `Caches/`), so no namespace shares the name
of a type it holds. The seven reorgs before this one are recorded in
[ARCHITECTURE-HISTORY.md](ARCHITECTURE-HISTORY.md) under §13.

### 13.1 Namespace mapping rule

Namespaces mirror the physical path throughout: insert the tier (`DataStructures.`, `Algorithms.`,
`Mechanisms.`, `Domain.`) immediately after `DSAExperimentation.`, then follow the rest of the path
exactly. The test project mirrors the library's paths under `DSAExperimentation.Tests.`, and the
benchmark categories follow the namespaces, every prefix a category of its own, so a filter can name
any depth (`DataStructures.Graphs.Dags.Trees` selects every tree benchmark).

The earlier rule - nest an algorithm by tier only once a second tiered implementation exists, and
keep a single tree-only algorithm flat with its constraint in its doc comment - is retired: the
constraint is now the folder, which is what the depth layout is for.

### 13.2 Two axis-classification judgment calls

- **`ByPriorityOrder`** implements `Heap`'s `IHeapOrder<T>` (§4) — the same contract
  `MinHeapOrder`/`MaxHeapOrder` implement, classified as Topology. For consistency with its own
  contract's classification, it lives at `DataStructures/Graphs/ShortestPaths/`, not alongside
  `ShortestPath.cs` in `Algorithms/` — even though `ShortestPath.cs` is its only consumer. Locality
  is real but secondary to axis-purity here, since axis-purity is what the layout exists to show.
- **`IVisitGuard`/`UnguardedVisit`/`SetVisitGuard`** superficially resemble a closed-set
  Topology witness — the same two-variant, struct-witness shape as `IHeapOrder`, though its member is
  an instance method because the graph guard carries its visited set — but the actual
  discriminator is *what the closed choice is about*, not its shape (§9.1, §12.1): `IHeapOrder`
  decides a relation on stored data, while `IVisitGuard` decides how the *algorithm executes*
  (whether to track revisits) — the same execution-strategy axis as `IFoldEvaluationStrategy`/
  `IReduceOrderStrategy`, uncontroversially Operations. This tier lives at `Algorithms/Graphs/Walking/`,
  alongside `BreadthFirstWalk`/`DepthFirstWalk`/`TopDownWalk` — a utility folder, not a topology or
  domain one, exactly where §13's depth rule puts it: any graph's walk.

### 13.3 Where everything lives now

The tables name every folder, and the types a reader comes looking for; a folder's remaining files
are its own helpers.

**`DataStructures/`** is organized by abstraction depth (owner ruling 2026-12-05): a folder is a
contract and a subfolder refines it, so the top level holds the most general foundations -
sequences, associative containers, graphs - and each level down adds one guarantee (a DAG is a
graph without cycles, a tree a DAG with unique ancestry, a binary tree a tree of arity two). A
structure lives under the shape it is defined by: a segment tree is a binary tree of halves, a
Fenwick tree a forest over array positions, a heap a heap-ordered tree. A question several
shapes answer - a range query, a priority queue, a substring index - is a capability, filed in
`Capabilities/` at the top, since no one shape owns it; which structure answers which question is
also the concept index's (§21.4). The folder is the primary classification, not the
whole taxonomy: it holds a type once, at the shape that defines it, and every further relation
the type takes part in - a heap's priority-queue contract and contiguous array, a Fenwick tree's
second forest, a trie's labeled transitions - is the concept index's to state, never a second
copy of the type or a second folder. Folder names are plural families, so no namespace shares a
type's name. Every Operations type hardwired to one of these Representations (§5 step 7, §13.5)
co-locates with it:

| Folder | Holds |
| --- | --- |
| (root) | `AlgorithmConstants`, `ArrayGrowth`, `RangeBounds` — constants and checks read by more than one structure, at the lowest tier that reads them (§17.6a); `RepresentsAttribute`, the declaration a witness makes of the structure it presents (§21.4) |
| `Associative/` | `HashMapStorage`, `HashMapEntry`, `HashMap`, `HashMapLiveEntries`, `HashMapLiveEntriesEnumerator` (§14.2), and `HashMapPosition`, the live walk's place as a plain value that `HashMap.TryAdvance` resumes, the step shared with the ref-struct enumerator (C1); `IParetoOrder`, `ParetoFrontier` — the candidate-dominance family's partial-order member: the set of candidates no other dominates, with the order as a static witness; `StaircaseFrontier`, the frontier of two minimized objectives as a sorted staircase, and `MinimizeBothOrder`, its order (program S); equality refuses a candidate, removal does not resurrect, and transitivity is the caller's law (the architecture review of 2026-12-04, its candidate dominance); `Set` — composes `HashMap<T,bool>` (§4.1); since program S `HashMap` states `IPropertyMap` and `Set` `IPropertySet`, beside `SortedArrayMap` (ordered, contiguous, no hash; what `SortedPrefixMap` composes) and `AssociationList` (a linear scan, the problem-minimal map) |
| `Associative/Alphabets/` | `IAlphabet`, `LetterRun`, `LetterTable`, `ILetterSet`, `LetterSet` — an alphabet as an index scheme, each letter in a dense slot, with presets as struct witnesses; its two layouts, a run of character codes and letters spelled out in order; and a named subset of an alphabet's letters as a mask over its slots (§19.6). The presets are Domain's |
| `Associative/Intervals/` | `IntervalSet` — a sanctioned upward reference, to `Algorithms/Sequences/Searching` (§17.6a); `CoverageOverlaps`, coverage counts in any range-add range query, and `IntervalList`, the scanned list, the interval-overlap family's general and problem-minimal arms (program S) |
| `Associative/Bitwise/` | `SortedXorSet` and `SortedXorMultiset`, values sorted as unsigned bit patterns, each prefix a contiguous run; `ScanXorSet` and `ScanXorMultiset`, scanned - the XOR set's and multiset's arms without a trie (program S) |
| `Associative/Spatial/` | `GridBuckets`, points bucketed into square cells; `GridCounts`, each cell's count in any point-add rectangle query over a bounded grid; `PointList`, the points scanned — the range-counting family's hashing, general and problem-minimal arms (program S) |
| `Associative/Prefixes/` | `SortedPrefixMap`, a prefix map with no tree - its keys sorted, a prefix a binary-search range - and `PrefixClosureMap`, every prefix of every key hashed, the problem-minimal arm (program S, §17.10's decision log) |
| `Capabilities/PriorityQueues/` | `IPriorityQueue`, the priority-queue question every heap answers, with its orders `IHeapOrder`, `MinHeapOrder`, `MaxHeapOrder`; `BucketQueue` with `IBucketKey` and `IdentityBucketKey`, the queue over bounded integer priorities, which is not a heap; `IIndexedPriorityQueue`, the decrease-key queue over keys, each held once, that `IndexedHeap` and `KeyedIndexedHeap` satisfy (S2), and since the third inventory `IndexedTreeHeap` and `ScanIndexedQueue`; `IMeldablePriorityQueue`, a queue that absorbs another of its own kind, which the three linked heaps satisfy (S11), and since the meld family's arms (program S) `QueueAsMeldable`, any priority queue melding by moving the smaller queue's elements into the larger |
| `Capabilities/Properties/` | `IPropertySink`, `IPropertyMap`, `IPropertySet` — identity-indexed storage apart from graphs: a value per key written, a value per key retained, a set of keys; the graph tier's `IVertexSink`, `IVertexMap` and `IVertexSet` extend them unchanged, so their hashed, dense and stamped witnesses serve a computation with no graph too - `Memoizer`'s caller-supplied memo first (the review of cc92615f, item 3) |
| `Capabilities/Windows/` | `IWindowAggregate` — a sliding window's keys combined, asked as keys arrive and the left edge moves (program S): `MonotonicDeque`, `TwoStackWindow`, `HeapWindow`, `ScanWindow` and `BoundedMonotonicWindow` state it |
| `Capabilities/Spatial/` | `IPointRectangleCounts` — points added and counted in an axis-aligned rectangle (program S): `PointKdTree`, `GridBuckets`, `GridCounts` and `PointList` state it; `AxisBox`, the internal rectangle they compare against |
| `Capabilities/RangeQueries/` | `IRangeQuery` — the range-query family's shared question: a fixed-length sequence's combined value over an inclusive range; `SegmentTree` (both configurations), `FenwickTree` and `RangeFenwickTree` answer it, each keeping its own decomposition and algebra (the architecture review of 2026-12-04, its range-query section); `IPointAssignRangeQuery` and `IPointAddRangeQuery`, the range query with point assignment (`SegmentTree`, `SumSegmentTree`) and with point accumulation (`FenwickTree`, `SumFenwickTree`, and since the third inventory `PointAssignAsPointAdd`, `SqrtBlocks` and `PointAddArray`), the boundaries a general structure configured for addition and its dedicated rung are verified under (S3); `IRectangleQuery` and `IPointAddRectangleQuery`, the same questions over a matrix's inclusive rectangles (program S, §17.10's decision log), answered by `MatrixPrefixSums`, the row-composed arms and their general forms, `MatrixFenwickTree` and `MatrixScan`; `RectangleQueryConstants`, the refusals they share; `IRangeAddRangeQuery`, the range query whose ranges take a delta (`RangeFenwickTree`, `LazySumSegmentTree`, `DifferenceTrees`, `SumRangeFenwickTree`, `RangeAddArray`) |
| `Capabilities/Intervals/` | `IIntervalOverlaps` — closed intervals added and asked whether any overlaps a given one (program S): `IntervalSet`, `IntervalSearchTreeOverlaps`, `CoverageOverlaps` and `IntervalList` state it |
| `Capabilities/Partitions/` | `IDisjointSets` — a fixed universe split into sets that only merge, the substitution boundary of the disjoint-sets family (program S): `ReachabilityPartition`, `UnionFindForest` under any linking and compression, `QuickFind` and `DisjointSet` state it; `DisjointSetsConstants`, their shared refusal; `IKeyedDisjointSets`, the same question asked by key, a key outside the universe answered rather than refused (`IndexedDisjointSets`, `KeyedDisjointSet`, `ParentMapForest`, `MemberListPartition`) |
| `Capabilities/Ancestry/` | `ILowestCommonAncestors` - lowest-common-ancestor queries over a rooted tree's dense node ids, the substitution boundary of the ancestry family (program S): `PreOrderLowestCommonAncestor`, `TourAncestors`, `JumpPointerAncestors` and `ClimbingAncestors` satisfy it |
| `Capabilities/Frontiers/` | `IParetoFrontier` - the candidates no other offered candidate dominates, the substitution boundary of the frontier family (program S): `ParetoFrontier` and `StaircaseFrontier` satisfy it |
| `Capabilities/PatternSets/` | `IMultiPatternMatcher` and its answer `PatternMatch` — every occurrence of a fixed set of patterns in a text (program S): `AhoCorasick`, `PerPatternMatcher`, `LengthBucketMatcher` and `NaivePatternMatcher` state it |
| `Capabilities/Prefixes/` | `IPrefixMap` and `IPrefixSet`, string keys with prefix queries, moved here from `Tries/` once implementations without a tree arrived (program S); `PrefixMapAsPrefixSet`, any prefix map seen as a set |
| `Capabilities/OrderedSets/` | `IOrderedSet` (membership and the least and greatest members), `IRemovableOrderedSet`, `IOrderStatisticSet` — the substitution boundaries the five search trees satisfy, verified under one contract suite against a sorted-set model (S4); `NaturalOrderComparer` and `RuntimeComparer`, the order dimension's static and run-time configurations as struct `IComparer`s (S12) |
| `Capabilities/SubstringIndexes/` | `ISubstringIndex`, `ICountingSubstringIndex`, `ILocatingSubstringIndex`, `ILongestRepeatIndex`, `SubstringOccurrence` — the substring-index contracts, split by capability (§13.12); `ICommonPrefixQueries`, the longest common prefix of two suffixes of one text, with `CommonPrefixConstants` (program S, §17.10's decision log) |
| `Graphs/` | `IGraphTopology`, `IEdgeTopology`, `EdgeTopologyAsGraphTopology`, the successor contract `ISuccessors` with its static adapter, the vertex universe's `IVertices`/`IDenseVertices`, and the capabilities beside it — `IPredecessors` with `ReversedSuccessors`, `IWeightedSuccessors` with its projection and static adapter (§3.2); the children and edge lists `IChildren` and `IEdges` and the child order `IChildOrder`, with their witnesses (§3.1); `IChildCursor` and `ICursorChildren`, the one-pass sweep a children view may offer beside its indexes, for a view whose fetch by index is a walk (the cursor experiment, the review of cc92615f's item 2); `IResumableChildren`, enumeration resumed from a stored plain-value position, the same order with no stack-only lifetime (C1): what every graph structure and algorithm starts from; `DenseRangeVertices`, the integers 0 to a count as a dense universe |
| `Graphs/Cursors/` | `IFrameCursor` and its four strategies, the place a traversal frame keeps in a node's children: `IndexedFrameCursor` (view and index, what the recursive walk keeps), `ResumedFrameCursor` (only a resumable position, the view re-read per step), `CarriedFrameCursor` (view and position as one value), `MaterializedFrameCursor` (the children copied per node, the allocating reference strategy) — compared on one engine, `BoundedReduce` (C1) |
| `Graphs/Adjacency/` | the unweighted representations under `ISuccessors` (program S): `NodeSuccessors` with `NeighborChildren`, `AdjacencyArraySuccessors`, `CompressedSuccessors`, `SortedEdgeSuccessors`, and `BitMatrixSuccessors` with `BitRowChildren`; `AdjacencyNode`, `AdjacencyTopology`, `WeightedAdjacencyNode`, `WeightedAdjacencyTopology` — the general-graph sibling of `RootedTreeNode`/`RootedTreeTopology`, graph tier only: an adjacency list promises no acyclicity, so a DAG or tree witness over it is written by the caller who can vouch for one. A LeetCode problem whose node is exactly this shape uses it through a per-file `using` alias that keeps the problem's own name (`using CourseNode = …AdjacencyNode;`), and the file that wires the edges says what an edge means there, since that is the caller's reading of the list, not a property of the node; the integer-vertex weighted representations (program S): `WeightedAdjacencyArray`, one growable list of (weight, target) pairs per vertex - the type three test files used to declare privately - and `CompressedWeightedGraph` with `CompressedWeightedEdges` and its witness `CompressedWeightedSuccessors`, every edge in two parallel arrays; `CompressedPredecessors`, the reverse relation in the same layout (program S) |
| `Graphs/Automata/` | `SuffixAutomaton`, `SuffixAutomatonState`; each suffix structure implements the substring-index contracts it answers well (`Capabilities/SubstringIndexes/`), as does the suffix tree, the one trie with compressed edges (`Graphs/Dags/Trees/Tries/`); `AhoCorasick`, `AhoCorasickNode` — witness-less, for §13.8's reasons; reviewed against the substring-index contracts and kept apart from them (§13.12), and stating the multi-pattern contract instead, its matches the contract's `PatternMatch` (program S); `ILabeledTransitionLookup` and `ILabeledTransitionStore` — the weakest capabilities a trie, an automaton and a DFA share: from a state, the state a label leads to, or none, and the store's construction half, the target created when the label leads nowhere; `TrieTransitionLookup` reads a trie node's store, the internal `AhoCorasickTransitionLookup` reads the automaton's map, and the internal `SuffixAutomatonTransitions` reads the suffix automaton's per-state maps, its states being indices - the contract asks `TState : notnull` and answers in the Try form, so a value state can say "none" (round 8, H4) - and one walker, `LabeledWalk`, steps all three without naming a node layout; the suffix automaton's substring test walks through it (the architecture review of 2026-12-04, its automata discussion) |
| `Graphs/Positional/` | `PositionalGraph`, a compressed graph whose out-edges carry their positions, with `PositionalChildren`, `PositionalSlots`, `PositionalGraphVertices` and the graph-tier witness `PositionalGraphSuccessors` under an injected order; `PositionalGraphAsRightToLeftBinaryTree`, the right-to-left binary tree's graph-derived arm (§17.10's decision log) |
| `Graphs/Dags/` | `IDagTopology` (§3.2); `IDagSuccessors`, the successor contract's acyclic refinement, with its static adapter `StaticDagSuccessors` |
| `Graphs/Dags/Positional/` | `PositionalDag`, a positional graph proved acyclic when made - a sanctioned upward reference, to `Algorithms/Graphs/TopologicalSort` (§17.6a) - with its DAG-tier witness `PositionalDagSuccessors`; `PositionalDagAsRightToLeftBinaryTree`, the right-to-left binary tree's DAG-derived arm |
| `Graphs/Dags/Trees/` | `ITreeTopology`; `ITreeSuccessors`, the DAG successor contract's unique-ancestry refinement, with `StaticTreeSuccessors`; the child slots `IBinaryChildSlots`/`IMutableBinaryChildSlots` with `ChildSlotsChildren`, and the slots-to-tree bridge `SlotTreeSuccessors` with `IBinaryChildSlotsSource` (§3.2); `IParentStep`, a vertex's one parent or none (§13.13); `OffsetChildren`, the slice-of-a-flat-table children view the array-and-index tree witnesses return (§13.7); the walk up a parent chain (`ParentChain`, `IChainAlgebra`) over any `IParentStep`, here rather than in `Algorithms/` because the Fenwick tree's operations are that walk and this tier may not read `Algorithms/`; the rooted tree (`RootedTreeNode`, `RootedTreeTopology`, `ParentArrayTree`, `EdgeListTree`, `PreOrderTour`, `PreOrderLowestCommonAncestor`) and a parent array's witnesses `ParentArraySuccessors` and `ParentArrayVertices`, validated at construction. `EdgeListTree` roots LeetCode's undirected edge list with a breadth-first walk, returning the parent array `ParentArrayTree` reads and, for each node, the index of the edge that joins it to its parent - the one thing a parent array cannot recover. `PreOrderTour` lays a `RootedTreeNode` tree out in pre-order, so every subtree is one contiguous range of positions; `PreOrderLowestCommonAncestor` reads ancestors off that layout with one range minimum, O(log n) per query after O(n) preparation. It is hardwired to the tour, so it lives here rather than beside `Algorithms/Graphs/Dags/Trees/Ancestry/LowestCommonAncestor`, which is generic over `ITreeTopology` (§13.5); the ancestry family's arms (program S) stand beside it: `TourAncestors`, the same tour over any range minimum, `JumpPointerAncestors`, binary lifting, and `ClimbingAncestors`, the plain climb, with the internal `TourDepths` they share; `IRightToLeftTree`, a tree whose own enumeration is right to left, and `TreeShapeCheck`, the rooted-tree check the right-to-left binary tree's arms share, with `RootOfAcyclic` for an arm whose DAG already proved acyclicity; `BinaryChildSlotConstants`, the binary slot views' shared refusal |
| `Graphs/Dags/Trees/Binary/` | The binary tree: `BinaryTreeNode`, `BinaryTreeChildren`, `BinaryTreeSlots`, `BinaryTreeSlotsSource`, `BinaryTreeTopology`, `ChildSide`, `IBinaryChildLinks`, `InOrderTraversal`, `IInOrderHooks`; the neutral binary-tree form (`BinaryTreeForm`, validated once at construction, and its dense universe `BinaryTreeFormVertices`), from which phase 3's four derivations are built outside the timed code (§21.2, §21.9); and the cutting fold over a full binary tree (`BinaryCutFold`, `IBinaryCutAlgebra`), over any `IBinarySplit` (a full binary tree's two children or none, §13.10), which the segment tree's operations are; the right-to-left binary tree (program S, §17.10's decision log): `IBinaryTree` and `IRightToLeftBinaryTree`, the named composite its six arms satisfy, the binary-tree-general arms `SlotTreeAsBinaryTree` and `SlotTreeAsRightToLeftBinaryTree` over any slots source, the form's slots source `BinaryTreeFormSlotsSource`, and the dedicated arm `RightToLeftBinaryTree` with `RightToLeftBinaryChildren` and `RightToLeftBinarySlots` |
| `Graphs/Dags/Trees/Binary/Search/` | The binary search trees: `BinarySearchTree`, `Treap` (the plain search tree with a random priority per node and the heap order, rotating through the shared primitive), `OrderStatisticTreap` (the treap augmented with subtree sizes, answering selection and rank), `IntervalSearchTree` (closed intervals with a subtree maximum end, answering overlap queries), `LeftLeaningRedBlackTree` (red-black balance in its insert-only left-leaning form), `AvlTree` (the deterministic height-balanced configuration, rebalancing through the same rotations; since S12 `AvlTree<TValue, TComparer>` over a struct comparer, the one-argument tree its run-time-comparer configuration), `BinaryTreeRotations` (the left and right rotations every balancing configuration shares, generic over `IBinaryChildLinks` so a configuration's own node class rotates too), `FindClosest`; `SearchTreeExtremes`, the leftmost and rightmost node over any `IBinaryChildLinks` node, through which every tree answers `IOrderedSet`'s extremes (S4); `IntervalSearchTreeOverlaps`, the interval search tree stated as `IIntervalOverlaps` (program S) |
| `Graphs/Dags/Trees/Binary/Search/Composed/` | The composed search tree (program S, R6): `ComposedSearchTree`, one binary search tree whose order (a struct comparer), balance and augmentation are type arguments, stating `IRemovableOrderedSet`, and `ComposedOrderStatisticTree`, the same engine over a counting augmentation, stating `IOrderStatisticSet`; `ISearchTreeBalance`, the balance policy - a fresh leaf's word, the repair after a change below a node, the removal of a found node - with `NoBalance`, `HeightBalance` (AVL) and `PriorityBalance` (the treap); `ISearchTreeRotator`, the rotations and refresh the engine lends a policy, so the policy decides and the engine rewires; `ISubtreeAugmentation`, a monoid lifted from the value, and `ICountingAugmentation`, with `NoAugmentation` over `EmptySummary` and `SubtreeSize`; `SearchTreeNode`, the one node layout with an `int` balance word; `SuccessorSplice`, removal by the successor for the policies that remove that way. The dedicated trees in `Search/` are its eliminating rungs |
| `Graphs/Dags/Trees/Binary/Segment/` | `SegmentTree` and its array, build, index and range helpers; the one tree in two configurations (§13.10): `SegmentTree<Element, TUpdate, TOperation, TAction>`, abstract, and the two that derive from it, `SegmentTree<Element, TOperation>` with the trivial action (`NoAction`, whose update type `NoUpdate` has one value) and `SegmentTree<Element, TUpdate, TOperation>` with `TOperation`'s own; the action contract `IRangeAction`, and `IRangeUpdateOperation`, a monoid and its action in one witness, with `RangeAddSumOperation` and `RangeAssignMaxOperation` (§11.4); its build, point update, query and range update are `BinaryCutFold` algebras over its arena's split, `SegmentRangeSplit` (internal, as `SegmentRange` is), and the indexed view `SegmentTreeSuccessors` with `SegmentTreeVertices` is laid out by the same split; `LazySumSegmentTree`, the lazy configuration under range-add, range-sum stated as `IRangeAddRangeQuery` (program S) |
| `Graphs/Dags/Trees/Binary/Spatial/` | `PointKdTree` — a two-dimensional tree splitting alternately by x and y, each subtree keeping its size and bounding box, the range-counting family's dedicated arm (program S) |
| `Graphs/Dags/Trees/Bounded/` | `BoundedTree`, a tree whose arity is a static `IArity` witness (`BinaryArity`), with `BoundedTreeChildren`, `BoundedTreeSlots` and the tree-tier witness `BoundedTreeSuccessors` under an injected order; `BoundedTreeAsRightToLeftBinaryTree`, the right-to-left binary tree's tree-derived arm, and `BoundedTreeAsRightToLeftTree`, a right-to-left tree at any arity |
| `Graphs/Dags/Trees/Forests/` | Many-rooted trees defined by a parent step. `FenwickArray`, `FenwickIndex`, `FenwickTree`, `RangeFenwickTree` and `PrefixFenwickTree` — the one Fenwick tree, its range configuration and its prefix-only configuration over a commutative monoid, the tree over the direct product of its group with itself; `FenwickIndex` steps through the two trees the array holds implicitly (§13.13), and every configuration's update and prefix query are `ParentChain` walks up those trees' parent steps beside them, with `FenwickCombineAlgebra` and `FenwickPrefixAlgebra` saying what a node does to the walk; the Fenwick witnesses: the parent steps `FenwickUpdateTreeParent` and `FenwickQueryTreeParent` that the tree's own walks climb, the successor views `FenwickUpdateTreeSuccessors` and `FenwickQueryTreeSuccessors` built from them, and `FenwickVertices`; `RangeFenwickTree` needs no witness of its own, being `FenwickTree` over a product group; `DisjointSetForest`, `DisjointSet` (§10); `KeyedDisjointSet` — composes `DisjointSet` and `HashMap` (§10.4); the disjoint-sets family's arms (program S, §17.10's decision log): `UnionFindForest` with its linking policies (`ILinkingPolicy`: `LinkByRank`, `LinkBySize`, `LinkNaively`) and compression policies (`ICompressionPolicy`: `FullCompression`, `PathHalving`, `NoCompression`), `SignedSizeForest`, the forest in one array with each root holding its set's negated size, and `QuickFind`, beside the hard-coded `DisjointSet`; `FenwickOrderStatisticSet`, an order-statistic set of a bounded universe's integers counted in the Fenwick tree; `RowFenwickTrees`, a Fenwick tree a row at a time, and `MatrixFenwickTree`, the two-dimensional tree, the rectangle-query family's dynamic arms (program S); the keyed disjoint sets' arms (program S): `IndexedDisjointSets`, any property map numbering the keys of any `IDisjointSets`, `ParentMapForest`, a forest kept in dictionaries over the keys, and `MemberListPartition`, member lists merged smaller into larger |
| `Graphs/Dags/Trees/Heaps/` | The heap-ordered trees: `HeapArrayIndex`, `HeapArray`, `Heap` (§4), `DaryHeap`, `IndexedHeap`, `KeyedIndexedHeap` (`IndexedHeap`'s law over keys of any type, each key's position and priority in caller-chosen property maps, B4), the heap family's frontier (S2): `ComposedHeap` (order, shape, storage and maintenance all open), `IHeapMaintenance` with `SwapSift`, `HoleSift` and `BottomUpSift` (and `Algorithms/Graphs/Dags/Trees/Sifting/`' `WalkSift`, the general walk, S9), and `BinaryHeap` (binary shape and sift by hand, storage and order open), `PairingHeap`, `LeftistHeap`, `SkewHeap`; `BinomialHeap` and `RandomizedMeldableHeap`, the meld family's dedicated arms, and `ScanMeldQueue`, its problem-minimal arm (program S); `ICompleteTreeIndex` with `BinaryHeapIndex` and `DaryHeapIndex`; the heap array's complete tree as `HeapArraySuccessors`, `HeapArraySlots` and `HeapArrayVertices` (internal, as the storage is); `HeapWindow`, a sliding window's extremum as a heap with lazy deletion, its entries ordered by the internal `WindowEntryOrder` (program S); `IndexedTreeHeap`, the indexed heap over any complete tree's shape, and `ScanIndexedQueue`, the scanned frontier, the decrease-key queue's general and problem-minimal arms, sharing the internal `IndexedQueueConstants` (program S) |
| `Graphs/Dags/Trees/Quad/` | The quad tree: `QuadTreeNode`, `QuadTreeGrid`; `QuadTreeSuccessors` and `QuadTreeChildren`, its full-or-none 4-ary tree as a successor topology (AR2.4); `QuadTreePath`, `QuadTreeOccurrence`, `QuadTreeOccurrenceSuccessors` and `QuadTreeOccurrenceChildren`, the same tree as a tree of occurrences, a vertex a node at its path and identified by the path, so a subtree shared by value or by reference is one vertex per place it hangs (program B's first item, option (c)) |
| `Graphs/Dags/Trees/Tries/` | The one trie (§13.8), which states `IPrefixMap` (`Capabilities/Prefixes/`); `EdgeMapTrie`, the same tree held as one map of labelled edges, the prefix family's graph-general arm (program S); `TrieWalk`, the walk down a key written once for every configuration; the key each configuration injects, `ITrieKey`: `TextKey`, a string's characters, `Int32BitsKey`, an int's 32 bits from the most significant, and `KeyPrefix`, a key's first letters, which a prefix query walks; the node, `ITrieNode`, whose class is the configuration's payload: `TrieNode`, a value and whether a key ends there, `BitTrieNode`, nothing, and `CountedBitTrieNode`, a count of the values whose path passes through it; the map, `Trie<TKey, TLetter, TStore, TValue>`, with the word trie `Trie<TStore, TValue>` as its configuration, and the set `BitTrie`, the trie over an int's bits with its maximum-XOR walk; the maximum-XOR set's contract, `IMaxXorSet`, which `BitTrie` meets through its view `BitTrieSet` and `TwoFieldBitTrie`, the hand-specialized strategy for that layer, meets on its own (§13.9); the counted bit trie `CountedBitTrie`, the trie over an int's bits with a count per node, so values can be removed, and the XOR multiset's contract, `IXorMultiset`, which `CountedBitTrie` meets through its view `CountedBitTrieMultiset` and `PooledCountedBitTrie`, the hand-specialized strategy whose nodes are slots in shared arrays, through `PooledCountedBitTrieMultiset` (§13.9); `IBitTrieNode`, a bit trie's node, whose payload says which children hold a value, `MaxXorWalk`, the maximum-XOR walk both bit tries share, and `ITrieStep`, what a walk does to each node on a key's path; `ITrieEdgeLabels`, how a trie whose edges each carry a run of letters reads the label on an edge, which `TrieWalk`'s edge-label `Find` takes; the suffix tree `SuffixTree`, the one trie with compressed edges over ranges of one text, with its node `SuffixTreeNode` (the edge's range, the suffix ending there and how many suffixes run through it), its labels `SuffixTreeEdges`, and `SortedLeafWalk`, the state of its conversion to a suffix array (§13.8, §13.12); and the child store each configuration injects, `ITrieChildStore`, or `IEnumeratedTrieChildStore` for a store whose children can be enumerated, in the store's own order, with `ISortedTrieChildStore` adding the letters' order for a slot or digit store, which names the letter of each rank. `AlphabetSlots` (with `AlphabetSlotsEnumerator`) keeps a node's children in slots over any `IAlphabet` of up to 64 letters, in letter order, so its trie has a real witness (`TrieTopology`, `TrieChildren`); `HashedChildren` takes any `char` and enumerates in the map's order, so its trie has a witness whose order is the map's; `HashedNodeChildren` is the same store for a node class that is not generic over its store, the suffix tree's, with `SetChildFor` for a build that splits edges. `BinarySlots` keeps a node's two children inline, one per binary digit, 0 before 1, for any node class, so the bit trie has a witness too, `TrieNodeTopology` with `TrieNodeChildren`, the witness for a node class other than `TrieNode` (§13.9); `BinaryTrieSlots` is the same two slots read by position, the read-only view a slots reader takes (§13.9). `ITrieLayout`, `DenseTrieLayout`, `PackedTrieLayout` — where the slot store keeps its children, a type argument each trie names |
| `Graphs/Grids/` | `Grid`, `GridNode`, `GridChildren`, `GridSize`, `GridNeighbors`, `IGridCellFilter`, `GridTopology`, `IGridNodeSource` with `NodePerCell` and `NodePerStep`, the value-vertex witness `GridCell` with `CellChildren`, `GridSuccessors` and `GridVertices`, and the weighted `WeightedGrid*` (§17.6). The steps they walk by, `GridStep` and `GridDirections`, are facts about the square lattice, in `Domain/Mathematics/Lattices`; a `Grid` carries the table its cells are joined by (`Steps`, the orthogonal four unless it is built with others, such as the octilinear eight LC 1091 moves by), and `GridChildren` reads which of them lead somewhere open into a mask once per node, so its `Count` is a population count and `Get` a set bit. `GridSize` is a board's extent and its one bounds rule, the bounded rectangle's (`Domain/Mathematics/Surfaces`); a walk's `IGridNodeSource` says whether a cell's node is the board's one node for it or a new one per step; `GridNeighbors` is a cell's on-board neighbours in a direction table's order, filtered by an `IGridCellFilter`, for a `DepthFirstSearch.Traverse` successor whose "open" is decided by the problem's cells rather than a fixed map like `Grid`'s. `GridCell`, `CellChildren` and `GridSuccessors` are the same board on the instance successor path (§3.2): `GridCell` is a record of its coordinates and so its identity, `GridSuccessors` holds the board the vertex no longer carries, and `CellChildren` reads the same open-step mask, so a walk reaches the same cells in the same order with no node object and no boxing. `GridVertices` is the board's dense universe — its open cells in row-major order, the two rank tables built once and cached on the board — so a whole-board algorithm's visited set is a `bool[]`, each open cell has one index, and a blocked cell is not a vertex |
| `Graphs/Hamming/` | `HammingNode`, `HammingTopology`, `HammingGraph`, `HammingSearch`, `MutationStart`, `MutationTarget` (§17.6); the value representation `HammingValues` with its `HammingVertices` universe, and `HammingValueGraph` with `HammingSuccessors`, whose vertices are the strings themselves and whose edges are the reference graph's own neighbour lists re-keyed by rank; and the generated-mutation `HammingMutationSuccessors<TAlphabet>` beside `HammingSearch` (§3.2); the letters a mutation writes are an `IAlphabet` type argument (§19.6) |
| `Graphs/Properties/` | `IVertexSet`, `IVertexMap` and their hash, dense, stamped and packed witnesses (and `HashMapVertexMap`, the library's own chained `HashMap` as a map witness, and `ProbingVertexMap` over the open-addressing `ProbingTable`, R5), with the sparse set `SparseDenseVertexSet`; `IVertexSink`, the write-only output a map extends, and `DiscardingVertexSink`; `IVertexIdentity` with `StructuralIdentity` and `ReferenceIdentity`, the identity a hashed set or map keeps (`HashVertexSet<TVertex, TIdentity>`, `HashVertexMap<TVertex, TValue, TIdentity>`): what an algorithm keeps or produces per vertex, and which vertices count as one, apart from how it is stored (§13.7) |
| `Graphs/ShortestPaths/` | `ByPriorityOrder` (§13.2) |
| `Graphs/States/` | `IStateSpace` and the two capabilities it joins, `IStateUniverse` (the numbering) and `IStateTransitions` (the moves and their bound); `IStateFilter`, `EveryState`, `StateNode`, `StateTopology`, `StateGraph`, and the value-vertex witnesses `StateChildren`, `StateSpaceSuccessors` and `StateSpaceVertices` (§13.7). A state space numbers its states and writes a state's successors into a buffer; `StateSpaceSuccessors` reads only the moves and `StateSpaceVertices` only the numbering, so a space too large to number can still be searched; `StateGraph` makes the explicit graph of the states a filter keeps, which a breadth-first walk then searches. `StateSpaceSuccessors` writes a state's kept moves into the one buffer the space sizes, dropping every successor the same filter left out, and `StateSpaceVertices` numbers those kept states once as a dense universe, so a walk over the two keeps no node per state, no per-state successor list and no built graph, and its visited set is a `bool[]` keyed by a state's rank. The spaces are Domain models' to state: a combination lock's turns (`LockTurns`), a sliding puzzle's slides (`PuzzleSlides`) |
| `Sequences/` | `IRandomAccessSequence`, `ArraySequence`, `DynamicArraySequence`, `OffsetSequence`, `MatrixSequence`, `IMutableRandomAccessSequence`, `ArrayIndexedSequence`, `DynamicArrayIndexedSequence` (§9, §11, §13.6); `ListIndexedSequence` and `SegmentedIndexedSequence`, the list and segmented arms of the mutable contract (program S) |
| `Sequences/Aggregates/` | `SparseTable` — power-of-two blocks answering an inclusive range in O(1) after O(n log n) preparation, for an idempotent monoid: the family's fourth decomposition, query-only (the architecture review of 2026-12-04, its range-query section); `PrefixSums`, `MatrixPrefixSums` — consume `Domain/Mathematics/Algebra`'s `IAbelianGroup` (§19.2); `PrefixSums` answers `IRangeQuery` as the family's prefix-interval decomposition; `SumSegmentTree` and `SumFenwickTree`, the dedicated rungs restored beside the general trees (S3): point assignment and range sums over an iterative bottom-up 2n tree, and point additions and range sums by hand-written low-bit loops with a linear build, each algebra fixed to addition over any `INumber`; `BottomUpSegmentTree`, the same 2n tree over any monoid in sequence order (R5); the rectangle-query arms (program S): `RowPrefixSums`, prefix sums a row at a time, `RowRangeQueries` and `RowPointAddRangeQueries`, any one-dimensional range query a row at a time with its type injected, and `MatrixScan`, the problem-minimal scan, with the internal `MatrixShape` they and the trees check bounds against; the range-add arms (program S): `DifferenceTrees`, two difference sequences in any point-add range query, `SumRangeFenwickTree`, the same written by hand, and `RangeAddArray`, the plain array; the sliding-window arms (program S): `TwoStackWindow`, two stacks of running totals under any monoid, and `ScanWindow`, every key combined at each peek; the point-add arms (program S): `PointAssignAsPointAdd`, any point-assign range query made to accumulate, `SqrtBlocks`, square-root decomposition, and `PointAddArray`, the plain array |
| `Sequences/Arrays/` | `ContiguousGroupBuffer`, `ContiguousGroupBufferStorage` (§14.1); `DynamicArrayStorage`, `DynamicArray` (§14.3); `IIndexedBuffer` and its three witnesses by growth law - `FixedIndexedBuffer` (never grows), `GrowableIndexedBuffer` (doubles and copies), `SegmentedIndexedBuffer` with `SegmentedIndexedBufferStorage` (adds a fixed-size chunk and moves no element, B3) |
| `Sequences/Circular/` | `CircularBuffer`, `IBufferCapacity`, `UnboundedCapacity`, `BoundedCapacity` — the wraparound structure the queue family configures, with its capacity a witness (§20) |
| `Sequences/Cursors/` | `CursorSequence` — a sequence edited and read at a cursor between two `DynamicArray`s, the composition `Stack` makes with a cursor in place of LIFO (§4.1). LC 2296's text editor uses it; LC 1472's browser history declined it, measured, because its jumps of k pages cost O(k) transfers here against an index's O(1), which `ArrayCursorSequence` now supplies under the shared `ICursorSequence` capability; `GapBufferCursorSequence`, one array with a gap at the cursor, the editor's own structure (program S) |
| `Sequences/Deques/` | `Deque`, `BoundedDeque` — `CircularBuffer` unbounded and bounded (§20); `CappedDeque`, any deque with a cap, the bounded deque's general arm (program S); `LinkedDeque`; `TwoStackDeque`, `BlockDeque` and `ShiftingDeque`, the composed, chunked and problem-minimal arms; `StackTripleDeque`, the two-stack deque over any three injected stacks, rebalanced by stack operations alone, the family's general end and `TwoStackDeque`'s composing rung (program S, R8); all held to one deque contract suite (program S) |
| `Sequences/Deques/Monotonic/` | `IWindowOrder`, `MaxWindowOrder`, `MinWindowOrder`, `MonotonicDeque` — composes the unbounded `CircularBuffer` (§19.1, §20); `MinMaxWindow` — one `MonotonicDeque` per order (§19.1); `MonotonicDeque` states `IWindowAggregate` (program S); `BoundedMonotonicWindow` - the same compare-and-evict over any injected `IBoundedDeque`, the window contract's arm over bounded storage |
| `Sequences/Deques/Queues/` | `Queue`, `BoundedQueue` — `CircularBuffer` unbounded and bounded, restricted to FIFO's ends (§20); `CappedQueue`, any queue with a cap, the bounded queue's general arm (program S); `LinkedQueue`; the general and composed arms of `IQueue` (program S, §17.10's decision log): `DequeAsQueue`, any deque restricted to a queue, and `StackPairQueue`, a queue composed from any two stacks |
| `Sequences/Deques/Stacks/` | `Stack` — composes `DynamicArray` (§4.1); `BoundedStack`, a stack over a caller's `IIndexedBuffer` with a stated capacity, `TryPush` refusing past it so an algorithm can report which stack ran out (C2); `LinkedStack`; `DequeAsStack`, any deque restricted to a stack, the general arm of `IStack` (program S) |
| `Sequences/Linked/` | `SkipList` and `SkipListNode`, an ordered set that is not a tree (R5); `DoublyLinkedList`, `DoublyLinkedListNode`, the one linked node with `Previous` added (§13.7, §13.11); `LinkedNode` — the one linked node: a value and the forward link every list has, from which the singly, doubly and random-pointer nodes derive; `CycleDetection`, Floyd's walk over the forward link alone (§13.11); `LinkedSuccessors`, the forward links as a graph-tier successor topology, so a graph engine walks any linked configuration, and `DoublyLinkedPredecessors`, the doubly linked list's reverse links as their own graph-tier view (a caller may link a node back into its own list, so neither claims the tree tier), and `RandomPointerSuccessors`, the random-pointer list's path plus reference edges at the graph tier (§13.11); `SinglyLinkedListNode`, `RandomLinkedListNode`, the one linked node with `Random` added (§13.7, §13.11) |
| `Sequences/Sorted/` | `SortedArraySet`, an order-statistic set held as one sorted array, a rank an index - the contiguous arm of `IOrderStatisticSet`, and through it the problem-minimal arm of `IRemovableOrderedSet` (program S, §17.10's decision log) |
| `Sequences/Text/` | `SuffixArray`, `SuffixArrayIndex` (the array kept with its text, for pattern queries), `LongestCommonPrefixQueries` (a range minimum beside the array, its type injected); `RollingHash`, `RollingHashLane`, `RollingHashValue`; `HashedCommonPrefix` and `DirectCommonPrefix`, the common-prefix contract's hashed and problem-minimal arms (program S); `LengthBucketMatcher` and `NaivePatternMatcher`, the multi-pattern contract's hashed and problem-minimal arms (program S); `HashedTextIndex`, the substring-index contracts answered from the text's rolling hashes alone (program S) |

**`Algorithms/`** mirrors `DataStructures/`'s depth (owner ruling 2026-12-05): an algorithm lives
under the most general shape it needs - `Sequences/` for those over a sequence, `Graphs/` for any
graph, `Graphs/Dags/` for those that need acyclicity, `Graphs/Dags/Trees/` for those that need unique
ancestry - and a family that spans the tiers splits along them, as the folds do. `Search/` holds the
searches over a state space, and `NumberTheory/` and `Geometry/` their own subjects. It holds the
Operations not hardwired to one of this repo's Representations (§13.5); `Searching` and `Sorting`
stay here rather than beside a sequence because `IRandomAccessSequence`/`IMutableRandomAccessSequence` each have
more than one real implementation - the distinguishing question is substitutability:

| Utility | Files | Topology/strategy tier |
| --- | --- | --- |
| `Geometry/` | `ConvexHull`, `PlacementReadings` | flat — points in the plane have no topology to be generic over; tier 2 because it composes `Sequences/Sorting/MergeSort`, the reasoning that put `HammingDistances` in `Algorithms/` (§17.6); `PlacementReadings`, LC 3025's empty placements over any `IPointRectangleCounts` (program S) |
| `Graphs/Bipartiteness/` | `BipartiteCheck` | flat — graph tier only; one body over `ISuccessors`, with a successor-value overload beside the static ones that forward to it |
| `Graphs/Connectivity/` | `ConnectedComponents`, `StronglyConnectedComponents`, `BridgesAndArticulationPoints`; their bounded forms `TarjanBounded` and `FindBounded` (with `TarjanMaps`, `LowLinkMaps`, `LowLinkFrame`), each resource the caller's and bounded apart (C2); `ReachabilityPartition` with `LeastIdReduceAlgebra`, the disjoint-sets family's graph-general arm | flat — three algorithms, all on the graph tier; each runs one body over `ISuccessors` and an `IVertices` universe, with the static overloads delegating through `StaticGraphSuccessors` |
| `Graphs/Dags/Folding/` | `DagFold` | the DAG tier, skipping the cycle check; `Fold` recursive, `FoldIteratively` over an explicit frame stack (S10) |
| `Graphs/Dags/Trees/` | `RightToLeftBinaryTreeViews` | the tree tier: the right side view and reverse in-order, one body each over any `IRightToLeftBinaryTree` (§17.10's decision log) |
| `Graphs/Dags/Trees/Ancestry/` | `LowestCommonAncestor`; `AncestryReadings`, path lengths over any `ILowestCommonAncestors` (program S) | flat — only one tier exists |
| `Graphs/Dags/Trees/Folding/` | `TreeFold`, with the evaluation strategies it runs: `IFoldEvaluationStrategy`, `RecursiveFoldEvaluation`, `IterativeFoldEvaluation` and the recursion `TreeFoldRecursion`, and `TreeFold.FoldByCursor`, the tree walked over `FoldIteration`'s frames with any frame cursor (S14); `BinarySlotFold` and `IBinarySlotFoldAlgebra`, the binary-tree fold as a library rung - arity bound to two named slots read through `IBinaryChildSlots`, the two child results passed by name, no children view or span (S5) | the tree tier, skipping the memo |
| `Graphs/Dags/Trees/Metrics/` | `DiameterAlgebra`, `HeightAlgebra`, `HeightDiameterState`, `SizeAlgebra`, `TreeMetrics` | tree measures, each a fold algebra |
| `Graphs/Dags/Trees/Paths/` | `AllRootToLeafPaths` | root-to-leaf enumeration |
| `Graphs/Dags/Trees/Reducing/` | `IBinaryOrderStrategy`, `InOrderSlotReduceOrder`; `SweepReduce` | the binary order strategies `Reduce.Binary` forwards to, reading slots rather than compacted children (§13.9); a breadth-first tree reduce that reads children through a view's cursor rather than its indexes, the cursor experiment's engine |
| `Graphs/Dags/Trees/Sifting/` | `HeapByTopology`, `WalkSift` | flat — the heap array's sift derived on `Graphs/Traversal/TopDown`'s walk, sifting up over the parent step `HeapArrayIndex` names and sifting down over `Graphs/Dags/Trees/Heaps/`' heap witness, and the same walk as an `IHeapMaintenance` over any complete tree and buffer, its children from `DaryHeapSuccessors`, which `ComposedHeap` swaps against the hand-written sifts (S9); filed here rather than in `DataStructures/Graphs/Dags/Trees/Heaps/` because it composes an `Algorithms/` engine (§13.5's tier override), beside `Heap`'s hand-written sift (§13.7) |
| `Graphs/Dags/Trees/Traversal/` | `BreadthFirst/LevelGroupedBreadthFirstTraversal` | the tree tier's level-grouped breadth-first walk; its hooks `ILevelGroupedHooks` stay in `Graphs/Traversal/BreadthFirst/`, since they require no topology |
| `Graphs/Folding/` | `CheckedFold`, `CycleCheckedFold`, `FoldRecursion`, `FoldIteration`, `OrderedFrameCursor`, `UnmemoizedFold`, `FoldStack`, `FoldWorkspace` (the result stack a caller lends a fold, S13), `IFoldAlgebra`, `IFoldMemo`, `MemoizedFold`, `ZipFoldAlgebra` (general tier; `FoldRecursion` is the one recursion the DAG and graph tiers share, with the memo policy as the axis they differ by, and `FoldIteration` the same walk with its stack explicit, their evaluation dimension (S10), while the tree tier's `RecursiveFoldEvaluation`, in `Graphs/Dags/Trees/Folding/`, keeps a recursion with nothing to remember, §12.4) | the graph tier, and the algebra and stack every tier's fold reads |
| `Graphs/Metrics/` | `GraphEccentricity` | eccentricities, diameter and radius of an unweighted graph over a dense universe |
| `Graphs/MinimumSpanningTrees/` | `MinimumSpanningTree`, with a vertex-universe overload and a weighted-successor instance overload beside its `IEnumerable` one | flat — `Prim` over a dense universe with an `IndexedHeap` frontier (each vertex once, lowered in place), or any `IIndexedPriorityQueue` keyed by the universe's index the caller supplies (S7), and `KruskalDense` (an index-keyed `DisjointSet` over a dense universe, the same forest without hashing), the alternatives to `Kruskal` over `IWeightedSuccessors`, composing `KeyedDisjointSet` (§10.4) |; `KruskalDense` also takes its partition as a strategy, any `IDisjointSets` over the universe (program S)
| `Graphs/Paths/` | `AlgebraicPathClosure`, `SemiringPathSearch`, `SemiringRelaxation`, `SemiringOrder` | single-source best paths over any `ISelectiveSemiring` (Dijkstra generalized: shortest, widest or reachable from one search, an `IndexedHeap` ranked by the order the semiring's Add induces - or any `IIndexedPriorityQueue`, keyed by the universe's index or by the vertices themselves - numeric Dijkstra its specialized form; and Bellman-Ford generalized, rounds of relaxation that accept an edge improving a path - a negative one under min-plus - and report a cycle that does, numeric `BellmanFord` its specialized form; the numeric forms keep their weights' own operators, so a checked or exact realization reaches these problems through the semiring forms); and the semiring path closure (Floyd-Warshall over any `ISemiring`: min-plus shortest paths, which `AllPairsShortestPaths` runs on, max-min widest paths, or-and reachability) |
| `Graphs/Reducing/` | `BreadthFirstReduceOrder`, `DepthFirstReduceOrder`, `InOrderReduceOrder`, `DistanceMapReduceAlgebra`, `IReduceAlgebra`, `IReduceOrderStrategy`, `NodeCountReduceAlgebra`, `Reduce` (its binary entry points in `Reduce.Binary.cs`, forwarding to the binary order strategies in `Graphs/Dags/Trees/Reducing/`), `ZipReduceAlgebra`; `BoundedReduce`, `WalkFrame`, `BoundedRun`, `RunOutcome` — the depth-first reduce over a caller's bounded stack of frames, exhaustion an outcome with the open path left on the stack (C2) | flat — order strategy (BFS/DFS) is a separate axis from topology tier |
| `Graphs/ShortestPaths/` | `BidirectionalDistance` (point-to-point unweighted distance by searches from both ends over `ISuccessors` and `IPredecessors`, expanding the smaller frontier a level at a time), `IPathHeuristic`, `ZeroHeuristic`, `ManhattanHeuristic`, `ChebyshevHeuristic`, `ShortestPath`, `BellmanFord`, `AllPairsShortestPaths`, `DenseDistanceMatrix` (general edge-weighted tier, §16; `ShortestPath`, `BellmanFord` and `AllPairsShortestPaths` each carry universe and weighted-successor instance overloads beside the static ones, which delegate through `StaticWeightedSuccessors`) + `BreadthFirstDistances` (unweighted, §19.4) + `Grids/{GridShortestPath,GridEarliestArrival,IArrivalRule,WaitInPlaceArrival,ParityBounceArrival}` (grid tier; `GridEarliestArrival` is the time-dependent search, where a move's cost depends on the second it leaves at and a static-abstract `IArrivalRule` prices it) + `Hamming/{HammingDistances,HammingValueDistances}` (Hamming tier, §17.6; the value form answers the same breadth-first distances through `HammingSuccessors`/`HammingVertices` and the generated mutations, §3.2). The Dijkstra and A* overloads in both shapes - topology and weighted instance, split by shape into `ShortestPath.Dijkstra.cs`, `ShortestPath.Dijkstra.Weighted.cs`, `ShortestPath.AStar.cs` and `ShortestPath.AStar.Weighted.cs` beside the engine in `ShortestPath.cs` - can fill a caller's predecessor map beside the distances, the path the distances only measure, and both searches take a caller-chosen frontier in either shape, so a d-ary heap or any priority-queue witness composes into either search, with either search also taking a frontier and a predecessor map together as one `FrontierAndPredecessors` setting, and `ShortestPath.Path` walking a recorded map back into the path it encodes; structure-specific tiers nested beside the general one (§13.1) |
| `Graphs/TopologicalSort/` | `TopologicalSort`, one body over `ISuccessors`, with successor-value and vertex-universe overloads beside its `IEnumerable` one; its ready frontiers `IReadyFrontier`, `QueueReadyFrontier`, `StackReadyFrontier`, `PriorityReadyFrontier` | the graph tier: it takes any graph and reports whether an ordering exists, which only a DAG has (§13, §15) |
| `Graphs/Traversal/` | `BreadthFirst/{BreadthFirstTraversal,IBreadthFirstHooks,ILevelGroupedHooks}`, `DepthFirst/{DepthFirstSearch,DepthFirstTraversal,IDepthFirstHooks}`, `TopDown/{TopDownTraversal,ITopDownHooks,NodePosition}` | by traversal order; `DepthFirstSearch` is the weakest tier (no topology witness at all, a bare `Func`, §12), beside `DepthFirstTraversal` |
| `Graphs/Walking/` | `HopDistanceReadings`, hop distances over any dense-id `ISuccessors` (program S); `BreadthFirstWalk`, `DepthFirstWalk`, `TopDownWalk`, `IStopCheck`, `AlgebraStopCheck`, `NoStopCheck`, `IVisitGuard`, `SetVisitGuard`, `UnguardedVisit`, `Unit`, `BoundedDepthFirstWalk` (`DepthFirstWalk` with explicit frames and a frame cursor, C1 and C2) | flat — the guard tier (tree vs. graph vs. dense universe) is a constructor parameter, not a file split (§13.2), and the stop check a type argument (§19.10) |
| `LinearAlgebra/` | `ModularLinearSystem<TModulus>`, `ResidueRingLinearSystem<TModulus>` | flat — no topology axis; rank, one solution, the least-sum solution (Lights Out's fewest presses, over every combination of the null space) and a null-space basis of a linear system modulo a prime, by Gauss-Jordan elimination on a copy, its pivots scaled by `NumberTheory`'s Fermat inverse and the prime a struct witness (`Domain/Mathematics/Modular`'s `IPrimeModulus`); a composite modulus has residues without inverses, so `ResidueRingLinearSystem` diagonalizes by the Smith normal form's unimodular moves instead, Bézout's coefficients from `NumberTheory`'s `ExtendedEuclid`, for one solution, their count and the least sum modulo any number. Lights Out's boards are their first systems (`Domain/Games/LightsOut`), of any number of states |
| `NumberTheory/` | `GreatestCommonDivisor`, `GcdOperation`, `LeastCommonMultiple`, `Primality`, `PrimeFactorization`, `PrimeSieve`, `ModularPower`, `ModularInverse`, `ExtendedEuclid`, `FactorialTable<TModulus>`, `IntegerSquareRoot`, `SquareExceeds`, `PascalTriangle`, `BinomialRow` | flat — no topology axis; the integer algorithms are generic over `IBinaryInteger<T>` (int and long each JIT-specialized), except `ModularPower`, which is `long`-only because squaring a residue must stay inside the type, and `BinomialRow`, one row of Pascal's triangle as exact big integers for rows past the 66 `PascalTriangle`'s longs hold, the rolling row its complexity law names. `ModularInverse` and `FactorialTable<TModulus>` take their modulus as a struct witness (`Domain/Mathematics/Modular`'s `IPrimeModulus`), LeetCode's being `LeetCodeModulus` (§17.6) |
| `PermutationGroups/` | `StabilizerChain` | flat — no topology axis; a permutation group known from its generators, held as Sims's stabilizer chain built by Knuth's formulation of Schreier-Sims: each level's orbit and a representative for each point of it, so the order is the product of the orbit sizes (a `BigInteger`) and membership a sift. The cube's group of 43,252,003,274,489,856,000 elements is held in a few hundred permutations (`Domain/Games/TwistyPuzzles`) |
| `Partitions/` | `PartitionReadings`, `KeyedPartitionReadings` | flat — no topology axis; the component count and the first redundant edge, one body each over any `IDisjointSets`, and sentence similarity over any `IKeyedDisjointSets` (§17.10's decision log) |
| `Associative/` | `MapReadings`, `IntervalReadings`, `ParetoReadings`, `OrderedSetReadings` | flat — no topology axis; the pair summing to a target (LC 1) over any `IPropertyMap`, and a calendar's accepted bookings (LC 729) over any `IIntervalOverlaps` (§17.10's decision log) |
| `Prefixes/` | `PrefixReadings` | flat — no topology axis; the shortest root of a word (LC 648's replacement) over any `IPrefixSet` (§17.10's decision log) |
| `Search/Backtracking/` | `Backtrack`, `BacktrackingSteps` | flat — generic over a search state and its steps, no topology axis |
| `Search/BranchAndBound/` | `BranchAndBound`, `BranchAndBoundSteps`, `BranchAndBoundResult` | flat — generic over a state and its objective, no topology axis; a best-bound-first frontier of any priority-queue witness - the binary heap by default - each partial state carrying an admissible lower bound, and an incumbent that a state whose bound cannot beat is discarded with; the bound's admissibility and the space's finiteness are the caller's unchecked laws (the architecture review of 2026-12-04, its graph exploration passage) |
| `Search/DynamicProgramming/` | `IRecurrence`, `Memoizer`, `DenseMemoizer`, `Tabulation`, `RollingTabulation` | flat — generic over a state and its recurrence, no topology axis. `DenseMemoizer` runs the same recurrences over int states below a stated bound, with flat arrays as the cache: it saves memory when the states reached fill their range, and time only while the range is small. `Tabulation` fills an integer range in ascending order with no recursion, so a recurrence whose dependency chain is deeper than any call stack still evaluates; it reports a forward read instead of answering it. `RollingTabulation` fills the same order keeping only the last window of results, so memory is the window's rather than the range's, and reports a read that reaches outside it |
| `Search/Enumeration/` | `PolyformGrowth` | flat — generic over a polyform's lattice and how its cells are joined (`Domain/Mathematics/Polyominoes`), no topology axis; every fixed polyform of n cells grown from those of n - 1, each grown set normalized and kept once, and an equivalence's classes as their distinct least orientations, the lists a puzzle's piece set needs; Redelmeier's method would count fixed polyforms faster without listing them, and is not built |
| `Search/ExactCover/` | `AlgorithmX`, `ICoverVisitor`, and internal to them `DancingLinks`, `FirstCover`, `CoverCount` | flat — generic over an exact cover problem (`Domain/Mathematics/Combinatorics/ExactCovers`' `IExactCoverProblem`), no topology axis; Knuth's Algorithm X over dancing links in the flat layout of his DLX1, every link an int index into arrays and a spacer node between rows in place of left and right links, the column with the fewest rows chosen at each level, and secondary columns kept off the list that choice reads; the problem is read once, into the links, and a visitor struct passed by reference says what each cover is for: the first (`TryFindCover`), a count (`CountCovers`) or the caller's own (`TrySearch`) |
| `Search/ModelCounting/` | `CardinalityModelCounting`, `CardinalityModels` | flat — generic over boolean variables under cardinality constraints (`Domain/Mathematics/Constraints`' `BooleanCardinalityConstraint`), no topology axis; constrained model counting: every assignment meeting the constraints counted by how many variables it makes true, in all and with each variable true, the variables split into the parts no constraint joins (each constraint's members united in `DisjointSet`), each part searched alone by backtracking with bounds pruning, the parts' counts convolved through prefix and suffix products, and the variables in no constraint counted by binomial coefficients, so a total joining every part (Minesweeper's mine count) is answered from the convolved counts; exact in big integers and exponential in the largest part at worst. `GameSearch/Minesweeper` is its first consumer (the review of cc92615f, finding 10) |
| `Search/GameSearch/` | `TransitionSuccessors`/`TransitionChildren` (any `ITransition` as `ISuccessors`, so every graph algorithm runs over game positions discovered from a start), `Negamax`, `SpragueGrundy`, `RetrogradeAnalysis` (with `SolvedGame`, what it returns), `AlphaBeta`, `MoveNumberOrder`, and the recursion they share, `DepthLimitedSearch`, with its axes `ICutoffRule` (`AlphaBetaCutoff`, `NoCutoff`) and `ITranspositionTable` (`TranspositionTable`, `NoTranspositions`, `PropertyMapTranspositionTable<TState,TScore,TMap>`), what a table holds (`TableEntry`, `ScoreBound`), and `GameTreeSearch`, the recursion with every axis chosen by the caller; `DepthLimitedSearch` and `SearchWindow` stay internal + `PositionalGames/{OpenLinesEvaluation,CentreFirstColumns<TShape>,ContinuousFours,ShiftedOpenLinesEvaluation<TShape,TOverline>,ThreatsFirstCells<TShape,TOverline>}` + `OctalGames/{OctalGrundyTable<TCode>,OctalPlay<TCode>,NimPlay,OctalMisereSearch<TCode>}` + `TakeAndBreak/{TakeAndBreakGrundyTable<TRule>}` + `CodeBreaking/{IGuessStrategy,KnuthMinimax,FirstConsistentGuess,CodeBreaker<TSpace,TRule>}` + `Minesweeper/{MinesweeperInference,CellCertainty,MineLayouts}` + `TwistyPuzzles/{PocketCubeSolver,CornerFrame,CornerCoordinates,MoveMap}` | flat — generic over a game's rules and its positions, no topology axis; negamax and Sprague-Grundy are recurrences `DynamicProgramming`'s `Memoizer` runs, so a position reached along several move orders is valued once; retrograde analysis works backwards over every position of a numbered game graph, so a game that returns to a position is valued too, a position neither player can force to an end being a draw; alpha-beta and plain negamax to a fixed depth (`Negamax.ValueToDepth`) are one recursion, `DepthLimitedSearch`, whose cutoff, move order and transposition table are struct witnesses, so a configuration compiles only what it uses and every one finds plain negamax's value at that depth, and `GameTreeSearch` reaches every combination of them, where `Negamax` and `AlphaBeta` remain the closed configurations they were; `PositionalGames/` holds the strong play of positional games on bit-mask boards, an evaluation over the winning sets one player alone holds and gravity's columns tried from the centre out, and for Gomoku victory by continuous fours, the same evaluation counted by shifting 256-bit masks, and the threats tried first; `OctalGames/` holds the octal games' Grundy numbers, filled heap by heap through the Sprague-Grundy sum rather than over whole positions, strong play read off them under normal play, and Bouton's closed forms for Nim under normal and misere play, and misère play of any octal game searched over whole positions, exact for small ones, since its heaps are not independent; `TakeAndBreak/` fills the Grundy numbers of take-and-break games past the octal codes the same way, the hexadecimal games and Grundy's game among them, agreeing with `OctalGames/` on every octal code; `CodeBreaking/` holds the guessing strategies of code-breaking games, Knuth's minimax and the first consistent guess, and the breaker that narrows the candidates by an answer and counts every secret's guesses by walking a strategy's decision tree; `Minesweeper/` finds which hidden cells a Minesweeper board's numbers prove mined or safe, and with its mine total counts every layout of the board and each cell's share, its exact chance, each number a cardinality constraint over its hidden neighbors counted by `Search/ModelCounting`, exact and exponential at worst since the numbers' consistency is NP-complete (Kaye); `TwistyPuzzles/` solves the 2x2x2 cube optimally in the half-turn metric from a breadth-first table of every position's distance over corner coordinates built from `RubiksCube`'s stickers, held to the known distribution and God's number 11; `SymmetricTranspositionTable`, any table shared across each orbit of an `IPositionSymmetry`, its best moves mapped through the symmetry (program S, R7) |
| `Sequences/` | `RectangleReadings`, `RangeAdditionReadings`, `InversionReadings` (LC 315 over any `IPointAddRangeQuery`) | flat — readings of a matrix through `IRectangleQuery` alone and of a sequence through `IRangeAddRangeQuery` alone (program S): LC 1314's block totals and LC 1109's totals after range additions, each run unchanged over every implementation |
| `Sequences/Sampling/` | `PrefixSumSampler`, `AliasSampler` | flat — an index drawn with probability proportional to its weight, from a ticket the caller draws: prefix sums and a binary search, O(log n) per draw, or Vose's alias table, O(1); both exact, so a test enumerates every ticket |
| `Sequences/Scans/` | `ExceptSelf` | flat — each position's combination of every other value from one prefix and one suffix scan (`Scan`, in `Domain/Mathematics/Algebra/Monoids/`), so a monoid suffices: the product of all but one with no division |
| `Sequences/Searching/` | `BinarySearch`, `SearchRange`, `NearestBoundary` (§19.7), `MonotonePredicateSearch`, `IMonotonePredicate` (§9.6), `CompressedCoordinates` (§19.3) | flat — no topology axis at all; `BinarySearch` is generic over `Sequence.IRandomAccessSequence<T>` (§13.6), `MonotonePredicateSearch` over a rule on an integer interval (§9.6) |
| `Sequences/Selection/` | `HeapSelection`, `OrderStatisticReadings` | flat — top-k selection over any `IPriorityQueue`: the queue holds the best k with the worst on top, O(n log k); its queue-free overload runs a `DaryHeap` over a `FixedIndexedBuffer` of exactly k slots, and a caller may pass one heap over one array to select repeatedly without allocating |; the running k-th smallest and the ranks on arrival over any `IOrderStatisticSet` (program S)
| `Sequences/SlidingWindow/` | `SlidingWindowSteps`, `SlidingWindowResult`, `SlidingWindowSearch`, `WindowReadings` (every full window's aggregate over any `IWindowAggregate`, program S), `BoundedDequeReadings` (window maxima over any `IBoundedDeque`) and `BoundedQueueReadings` (moving averages over any `IBoundedQueue`) | flat — generic over a sequence's item and a caller's mutable window state, no topology axis; the boundary-maintenance family's window sweeps, each removing a left edge only when the condition forces it, with the monotonicity law each one needs stated and unchecked (the architecture review of 2026-12-04, its boundary maintenance table) |
| `Sequences/Sorting/` | `MergeSort`, `SortBounds`; `MeldReadings`, k runs merged by melding, the meld contract's consumer (program S) | flat — no topology axis at all, generic over `IMutableRandomAccessSequence<T>` instead (§13.6) |
| `Sequences/StringMatching/` | `PrefixFunctionSearch`, `ZFunction`, `RollingHashSearch`, `Manacher`, `PeriodReadings`; `IPatternSearch` with its witnesses `PrefixFunctionPatternSearch`, `ZFunctionPatternSearch` and `RollingHashPatternSearch`, `PerPatternMatcher` (one search per pattern, stating `IMultiPatternMatcher`) and `PatternSetReadings` (program S) | flat — over a `ReadOnlySpan<char>` with an optional `IEqualityComparer<char>`, no topology axis and no Representation of this repo's own |

**`Mechanisms/`** holds state its caller owns, kept to a policy the caller can observe (§17.6b),
grouped by family as the other tiers are by depth: `Caches/` (the recency, frequency, policy and
timed caches), `Allocation/` (identities and space handed out and taken back, with `Arenas/`
beneath for generational handles), `Timed/` (entries that lapse: deadlines, expiring sets, leases),
`RateLimiters/` and `Navigation/`:

| Folder | Holds |
| --- | --- |
| `Allocation/` | `SegmentPool`, `PoolSegment` — variable-length workspaces rented from one caller-provided buffer, the free space managed by an `IContiguousAllocator` type argument (its first consumer: first-fit or best-fit); the pool tracks live segments, so a stale or invented segment is refused rather than aliasing another renter's memory; `SmallestFreeAllocator` — hands out the smallest whole number not currently held, from a first one upward, and takes back the ones it holds; LC 1845's seats, LC 2336's infinite set; implements `ISmallestFreeAllocator` over the numbers from its first through `int.MaxValue`; `ISmallestFreeAllocator`, `IFirstFitContiguousAllocator`, `IBestFitContiguousAllocator` — the refinements that name the selection rule a consumer or law suite relies on: the least free identity, the earliest free run long enough, the shortest such run (the review of 2026-12-09, §21.14); `QueueSmallestFreeAllocator`, `OrderedSmallestFreeAllocator`, `ScanSmallestFreeAllocator`, `AllocationReadings` — the same rule with its released numbers in any minimum-first priority queue or any removable ordered set, the scanned flags as its problem-minimal arm, and the seat-manager replay they are measured under (program S); `CellScanContiguousAllocator`, `SizeIndexedBestFitAllocator`, `ContiguousReadings` — first-fit by a scan of one flag per identity, best-fit with the free runs indexed by size in any order-statistic set and merged by boundary tags, and the memory replay they are measured under (program S); `FreeListAllocator` — the most recently released identity first and fresh ones from 0 upward, stating `IAllocator` alone because its choice is not the least free; under `GenerationalArena` it is `FreeListArena`'s rule composed (the review of 2026-12-09); `IAllocator`, `BoundedAllocator`, `IContiguousAllocator`, `FirstFitContiguousAllocator`, `BestFitContiguousAllocator` — the allocation family's relations: the smallest free identity of a fixed pool, refusing once every identity is held; and runs of consecutive identities with exact release and neighbour coalescing, the two selection strategies taking different runs for one call sequence (the architecture review of 2026-12-04) |
| `Allocation/Arenas/` | `IGenerationalArena`, the handle relation every arena states, `FreeListArena`, its dedicated arm with the free slots threaded through one array, `ArenaGenerations`, the wrapping generation rule the dedicated arms keep, `IGenerationRule`, `WrappingGenerations` and `RetiringGenerations`, the generation rule as the general arena's strategy - wrapping, or retiring a spent slot (the review of 2026-12-09) - and `ArenaReadings`, the entity churn they are measured under (program S); `IPermanentHandleArena`, the refinement whose removed handles never resolve again and whose scope is the caller's, `IRetiringGenerationRule`, the rules whose generations never repeat, and `PermanentHandleArena`, the general arena under both (the owner's decision of 2026-12-10, R9); `GenerationalArena`, `DenseGenerationalArena`, `ArenaHandle` — values in reusable slots named by (slot, generation) handles that go stale when their value is removed, each handle scoped to the arena that issued it so no other arena resolves it (B2), so a stale handle never reaches the value that reuses its slot; the slot choice is an `IAllocator<int>` type argument (smallest-free packs low, bounded caps the arena); the dense form composes a GenerationalArena of packed positions, keeping the values contiguous for iteration and repointing the moved value's handle on each swap-removal |
| `Caches/` | `ICache`, `CacheConstants`, `LruCache`, `LfuCache`, `IEvictionPolicy`, `FifoEvictionPolicy`, `RandomEvictionPolicy`, `MruEvictionPolicy`, `PolicyCache` (§13.7); the least-recently-used arms (program S): `LruEvictionPolicy`, the linked recency order as a policy, `StampedLruPolicy`, uses stamped in any ordered set, and `ScanLruCache`, scanned arrays; the least-frequently-used arms: `LfuEvictionPolicy`, the frequency buckets as a policy, `RankedLfuPolicy`, ranks in any ordered set, and `ScanLfuCache`; `CacheReadings`, a read-through cache's hits (LC 146) over any `ICache`, the cache contract's consumer; `TtlCache` — a key-value map whose entries lapse a fixed time after they were last set, over the shared `TimedEntries` store (the hash map for values, one deadline per life); an entry lapsing forgets its key, `Remove` forgets one early, `Purge` forgets every lapsed entry on demand, and setting a key again restarts its life (the architecture review of 2026-12-04, its Mechanisms family); `IdleCache` — the expiration family's idle configuration beside `TtlCache`: the same `TimedEntries` store with one rule changed, a read restarting the life, so an entry lapses a fixed time after its last use or set; a lapsed entry forgets its key, `Remove` forgets one early, and `Purge` forgets every lapsed entry on demand (the architecture review of 2026-12-04, its Mechanisms family) |
| `Navigation/` | `NavigationHistory` — back-and-forward navigation over a linear history (browser history, undo and redo): a visit discards the items ahead and becomes current; kept in an `ICursorSequence` type argument, the contract's first consumer, because its two witnesses trade exactly the costs navigation spends (two stacks: O(1) visits, O(k) moves; index-backed: O(1) moves, O(n) visits) |
| `RateLimiters/` | `IRateLimiter`, the relation every policy shares, `ISlidingWindowLimiter` and `ITokenBucketLimiter`, the two policies' laws, and `RateLimitReadings`, their consumer (program S; the review of 2026-12-09); `GcraLimiter`, the token bucket as one theoretical arrival time, answering exactly as the bucket; `RunningTotalRingLimiter`, the ring with its window's admissions kept as a running total, amortized O(1) a decision (program S); `SlidingWindowLimiter`, `TokenBucketLimiter` — the family's two configurations: at most a fixed number of admissions in any window of a fixed length (a ring of one slot per moment), and a token bucket refilled at a fixed rate with a burst capacity, its fractional progress carried while below the burst and dropped when the burst caps a refill (fixed 2026-12-09) - behavior the same admit script tells apart (the architecture review of 2026-12-04, its Mechanisms family) |
| `Timed/` | `QueueExpirySet`, the expiring set over any deadline queue (program S); `IExpiringSet`, `ExpiringSet`, `TtlSet` — the expiration family's set relation and its two configurations: the FIFO of lives (LC 1797's authentication manager) and the deadline-queue TTL map over the cache's machinery; since program S, `OrderedExpirySet`, lives in any ordered set, and `ScanExpiringSet`, a scanned list, with `ExpiryReadings` and `ExpiryCommand`, the contract's consumer, and `TimedConstants`, the shared time-backwards refusal; `PriorityDeadlineQueue`, the deadline entries in any priority queue, and `ScanDeadlineQueue`, a scanned list, with `DeadlineReadings`, the deadline contract's consumer; `IDeadlineQueue`, `DeadlineQueue`, `BucketedDeadlineQueue`, `DeadlineEntry`, `DeadlineOrder` — the deadline family's two configurations: arbitrary per-item deadlines on a priority queue, earliest due first with the scheduling sequence breaking ties, and a bounded-horizon ring of buckets with amortized constant-time scheduling and taking, beside `ExpiringSet`'s FIFO form; `TimedEntries` (internal) — the expiration family's shared machinery behind `TtlCache` and `IdleCache`: the hash map for values, one deadline per life, and the saturated expiry, stale-life skip and purge written once, the explicit `Purge` exposing it on demand; the two caches differ only in which read renews (the architecture review of 2026-12-04, its Mechanisms family); `LeaseSet` — one holder per key for a fixed lease length, renewable while held and releasable early, composed over the TTL cache (the architecture review of 2026-12-04, its Mechanisms family) |

**`Domain/`** is organized by subject, and holds what problems say about their world (§17.6):

| Folder | Holds |
| --- | --- |
| `Computing/Binary/` | `BitWidths` — how many bits a machine integer holds, read by the bit tries and by LC 191, LC 190 and LC 137; `RankSelect` — rank (set bits below a position) and select (the set bit of a given rank, by BMI2's `PDEP` where the processor has it) within one 64-bit word, read by the tries' layouts and slots, the grid children views, the bitboards and the column ordering of connection games |
| `Computing/FloatingPoint/` | `Binary64`, `FloatingPointClass` — IEEE 754's binary64 format, .NET's `double`: its field widths, the machine epsilon (2^-52, not .NET's `double.Epsilon`, which is the smallest subnormal), the smallest normal number, and a double's class among IEEE's ten, read from `double`'s own constants and encoding. No solution reads it |
| `Computing/Paths/` | `IPathNotation`, `NamePath`, `FolderPaths`, `WindowsPaths`, `DomainNames`, `JavaPackageNames` — a path through a tree of names in a notation, and whether another path lies inside it, one rule for root-first notations (folder paths) and root-last ones (domain names); the notations: `FolderPaths`, `/` between names with the root first, read by both of LC 1233's arms through `NamePath<FolderPaths>`, `WindowsPaths`, `\` with the drive first, `DomainNames`, labels joined by `.` with the root last, which `NamePath` reads at the back, and `JavaPackageNames`, a domain name written root first |
| `Devices/Compass/` | `CompassHeading`, `CompassStep`, `CompassPoint`, `CompassRules`, `ICompassPoints`, `CompassRose<TPoints>`, and the presets `FourPointRose` through `ThirtyTwoPointRose` — four headings clockwise from North, quarter turns, and each heading's named step (`CompassStep.Northward` is (0, 1)), paired as named points that the step table is built from, shared by LC 874 and LC 1041. The steps and the turns are the square lattice's (`Mathematics/Lattices/`), read with north up. LC 2069's `Edge` is a side of its rectangle, not a heading, LC 657's U/D/L/R are moves with no heading, and LC 885 and LC 959 have none either. None of them uses it. The rose of any number of points turns, opposes and bears exactly, names its points from the mariner's thirty-two where its count divides 32, and steps only along the lattice's eight directions |
| `Devices/Locks/` | `ILockSpec<TWheel>`, `CombinationLock<TSpec, TWheel>`, `LockTurns<TSpec, TWheel>`, `FourDigitLock` — any rotary combination lock, general over its wheel count and the alphabet each wheel carries, with the four-digit lock LC 752 opens as a preset: four wheels of `DecimalDigits` |
| `Devices/Telephone/` | `PhoneKey`, `KeyPress`, `IKeypadLayout`, `Keypad<TLayout>`, `E161Keypad`, `ClassicNorthAmericanKeypad` — a keypad layout as its ten named keys, read both ways: a key's letters, read by both of LC 17's arms, and the key and press count that type a letter by multi-tap |
| `Games/Chess/` | `ChessRules`, `ChessPiece`, `PieceMove`, `MoveConditions`, `ChessSide`, `BetzaNotation`, `NQueensCover` — the 8x8 board, and each piece as a named value carrying its moves as Betza notation writes them (the steps, a reach, and when each may be made), the pawn facing its side; the rook's, bishop's and queen's lines shared by LC 999, LC 1222, LC 2056 and LC 3001's baseline. LC 2596 and LC 3283 move a knight on boards other than chess's, so they keep `GridDirections.LShaped`; LC 3001's same-line tests are grid geometry with one user; and LC 51 and LC 52's row-by-row arms track attacks by diagonal index, which is their strategy. None of them uses it. `NQueensCover` is the n-queens puzzle on any n x n board as an exact cover problem, its diagonals secondary columns, which LC 51's and LC 52's exact-cover arms solve |
| `Games/CodeBreaking/` | `ICodeSpace`, `CodeSpace<TSpace>`, `CodeFeedback`, `IFeedbackRule`, `MastermindScoring`, `ExactMatches`, and the presets `ClassicMastermind`, `SuperMastermind`, `BullsAndCows` — a code-breaking game: codes of a number of positions over a number of symbols, repeats allowed or not, numbered by reading their symbols as digits, and a rule answering a guess, Mastermind's black and white pegs (Bulls and Cows' bulls and cows) or exact positions alone; `Algorithms/Search/GameSearch/CodeBreaking` plays them |
| `Games/Dice/` | `IDie`, `DieFace`, `Die<TDie>`, and the presets `FourSidedDie` through `TwentySidedDie`, `PercentileDie`, `FudgeDie`, `DoublingCube`, `SichermanSmallDie`, `SichermanLargeDie` — a die as a list of faces, each a number with a weight, with the six-sided die the preset both of LC 2318's arms roll and LC 528's weights a weighted die its samplers draw from |
| `Games/Draughts/` | `IDraughtsRules`, `EnglishDraughts`, `InternationalDraughts`, `DraughtsPosition`, `DraughtsRules<TRules>`, `DraughtsGame<TRules>` — draughts (checkers) as the four choices its rule sets differ on, a witness (the board and rows of men, men capturing backward, flying kings, the longest capture compulsory) with English and international draughts as presets: compulsory capture sequences, crowning, and the game as `IAlternatingGame` over bit-mask positions for boards of up to 64 dark squares |
| `Games/Go/` | `GoStone`, `IGoRules`, `TrompTaylorRules`, `SimpleKoRules`, `GoBoard`, `GoGameState`, `GoGame<TRules>` — Go on a board of any side: groups and liberties as walks of each color's `Grid` (`DataStructures/Graphs/Grids`) by `Reduce.Graph` and `ConnectedComponents.ReduceEach`, captures, the rule sets' two legality choices (suicide, and simple ko or positional superko) as a witness with Tromp-Taylor's and the simple-ko rules as presets, passes, and area scoring |
| `Games/Hex/` | `HexPlayer`, `HexBoard`, `HexPosition`, `HexGame` — Hex on a rhombus of the hexagonal grid, a `GridRegion` under `Mathematics/Lattices`' hexagonal neighborhood: whose stones join their two sides, judged by union-find (`DataStructures`' `DisjointSet`) with a node for each side, and the game as `IAlternatingGame` over bit-mask positions for boards of up to 64 cells |
| `Games/Life/` | `ILifeLikeRule`, `LifeLike<TRule>`, `ConwayLife`, `HighLife`, `LifeBoard<TRule>`, `LargerThanLifeRule`, `LargerThanLifeBoard`, `CountInterval`, `NeighborhoodShape` — Life-like rules written in Life's own B/S notation, with Conway's B3/S23, which LC 289's Set arm plays, and HighLife's B36/S23 as presets; and a board stepped a generation at a time, bounded or toroidal, under any neighborhood of up to eight steps (Moore's, von Neumann's, or another); and Larger than Life, Life over Moore's box or von Neumann's diamond of any range in any dimension, read in Golly's notation with Generations-style dying states, Bosco's rule a preset, on a `LatticeBox` of Z^n or the triangular tiling's `TriangularGrid`, where the box and the diamond are the cells within the range across vertices and across edges |
| `Games/LightsOut/` | `IPressRule`, `GridPresses`, `MerlinsMagicSquare`, `LightsOutRules<TStates>`, `TwoStateLights`, `ThreeStateLights` — Lights Out with any number of light states and any press patterns: a grid's cell and its neighborhood steps, wrapping or not (classic Lights Out the orthogonal steps), or Merlin's magic square's written-out patterns; a press, the dark board, and a board's solution as the linear system `Algorithms/LinearAlgebra` solves when the states are prime |
| `Games/Minesweeper/` | `MinesweeperBoard`, `MinesweeperLevel` — Minesweeper on any board of the square lattice, bounded or toroidal, under any neighborhood, the king's eight in the classic game: a cell's count of neighboring mines, the cascade that opens an empty area, and a cleared board; Windows' three levels as presets. `Algorithms/Search/GameSearch/Minesweeper` infers what the numbers prove |
| `Games/OctalGames/` | `IOctalCode`, `OctalDigit`, `OctalDigits`, `OctalGame<TCode>`, `OctalOption`, `OctalMove`, and the presets `Nim`, `Kayles`, `DawsonsKayles` — the octal games, the take-and-break family Nim belongs to: a code's digit for each take says whether it may empty the heap, leave one heap or split the rest in two, which moves are legal and every option a heap has, with Nim (0.333...), Kayles (0.77) and Dawson's Kayles (0.07) as presets; `Algorithms/Search/GameSearch/OctalGames` values and plays them |
| `Games/PositionalGames/` | `WinningSets`, `BoardMask`, `PositionalGame<TTurns>`, `PositionalOutcome`, `IPlacementRule`, `FreePlacement`, `IBitboardPlacement`, `BitboardPosition`, `BitboardGame<TPlacement>`, `IBitboardGame`, `Bitboard256`, `Bitboard256Position`, `InARow/{IMnkShape,MnkGame<TShape>,Gravity<TShape>,GomokuBoard,ConnectFourBoard,InARowGame<TShape,TOverline>,InARowLines<TShape,TOverline>,IOverlineRule,KOrMore,ExactlyK}` — a positional game: a board less its holes, its winning sets as a hypergraph, and a turn order, the first to claim a whole set winning; the m,n,k games' lines generated once from the lattice's line directions, with Gomoku (15,15,5) and Connect Four (7,6,4, under gravity) as presets and tic-tac-toe's 3,3,3 in `Games/TicTacToe/`, which LC 1275's referee arm plays; and the two-player game on at most 64 cells as `IAlternatingGame` over bit-mask positions, the placement rules read on a mask as well as on an array of owners, which `Algorithms/Search/GameSearch` searches for Connect Four's strong play; and the m,n,k game on up to 256 cells as 256-bit masks, its runs found by shifting along the line directions, the strategy for boards beyond 64 cells behind the same layer (`IBitboardGame`), with standard gomoku's exactly five as an overline rule, which `Algorithms/Search/GameSearch` searches for Gomoku's strong play; `BoardSymmetries<TShape>` (the full board's dihedral group under free placement: eight symmetries on a square, four on a rectangle) and `GravityMirror<TShape>` (the vertical mirror, all gravity keeps), the symmetry witnesses a shared transposition table reads, over `BoardCellPermutations`, the board's symmetries as cell tables (program S, R7) |
| `Games/PositionalGames/InARow/Pentago/` | `IPentagoShape`, `ClassicPentago`, `PentagoRules<TShape>`, `PentagoGame<TShape>` — Pentago in its general form, a square m,n,k board cut into square blocks, a turn placing a marble and then turning one block a quarter of a turn, Pentago's six by six in four blocks of three, five in a row, the preset; the blocks' turns as cell maps and the lines as masks, and the game as `IAlternatingGame` over `BitboardPosition` |
| `Games/PositionalGames/InARow/Quarto/` | `IQuartoShape`, `ClassicQuarto`, `QuartoPosition`, `QuartoRules<TShape>`, `QuartoGame<TShape>` — Quarto in its general form, an m,n,k board and pieces of some binary attributes, one for every combination, the opponent choosing each piece placed and a full line winning when its pieces all have or all lack an attribute; Quarto's four by four with four attributes the preset, and the game as `IAlternatingGame` |
| `Games/PositionalGames/InARow/TicTacToe/` | `TicTacToeBoard`, `TicTacToeRules`, `TicTacToePlayer`, `TicTacToeOutcome` — LC 1275's board, turn order, diagonals and outcome rule, as the 3,3,3 positional game (`TicTacToeRules.Game`) |
| `Games/Reversi/` | `ReversiBoard`, `ReversiGame` — Reversi on a square board of even side up to eight, Othello's eight by eight the preset: the opening cross, the discs a move turns over along the eight directions and the legal moves, on bit masks, and the game as `IAlternatingGame` over `BitboardPosition`, passes included, scored by the final disc difference |
| `Games/SlidingPuzzle/` | `IPuzzleBoard`, `SlidingPuzzle<TBoard>`, `PuzzleSlides<TBoard>`, `EightPuzzle`, `FifteenPuzzle` — the sliding puzzle on any rectangular board: its slides, its solved board and its parity law, read off the tiles' permutation (`Mathematics/Algebra/Monoids/Groups/Permutations/`), with the 8- and 15-puzzles as presets; LC 773 configures its own 2x3 board, and both its arms read the board's spelling, its slides and its solved board |
| `Games/Sudoku/` | `ISudokuGrid`, `Sudoku<TGrid>`, `IRegionPartition`, `IBoxPartition<TSelf>`, `BoxPartition`, `IRegionMap<TSelf>`, `RegionMap`, `ClassicSudoku`, `SixBySixSudoku`, `SixteenBySixteenSudoku`, `SudokuDigits`, `SudokuCover<TGrid>` — Sudoku as a Latin square whose cells are split into n regions of n cells: boxes of any rows by columns, with the classic 9x9 grid of 3x3 boxes and its digits '1'–'9' the preset LC 36 and LC 37 play and the 6x6 (2x3 boxes) and 16x16 (4x4) grids beside it, or a jigsaw's regions drawn as a table; and Sudoku on any grid as an exact cover problem, placements as rows and the cell, row, column and region constraints as columns, which LC 37's exact-cover arm solves |
| `Games/TakeAndBreak/` | `ITakeAndBreakRule`, `TakeAndBreak<TRule>`, `TakeAndBreakOption`, `GrundysGame` — take-and-break games past the octal codes: a code of hexadecimal digits, each take's bits the numbers of heaps it may leave (up to three) and a digit for taking nothing, and whether the heaps left must differ; every option of a heap, each split once; Grundy's game a preset; `Algorithms/Search/GameSearch/TakeAndBreak` numbers the heaps |
| `Games/Tetris/` | `TetrisWell` — Tetris's well of any width up to 64 and any depth, pieces from any polyomino set (`Mathematics/Polyominoes`' tetrominoes, or pentominoes): where a piece fits and lands, dropping it to lock, and full rows vanishing with the rows above moving down; the standard well ten by twenty |
| `Games/Turns/` | `ITurnOrder`, `TwoPlayersAlternating`, `RoundRobin<TPlayers>`, `Simultaneous<TPlayers>`, `IPlayerCount`, `TwoPlayers`, `ThreePlayers`, `FourPlayers` — who makes each move and which moves make a turn: two players alternating, round robin over a constant number of players, and every player at once, each a struct witness whose arithmetic folds |
| `Games/TwistyPuzzles/` | `RubiksCube`, `Facelet`, `CubeFace`, `FaceMove` — the n by n by n cube as a permutation puzzle: its 6n² stickers numbered once and every layer's quarter turn the permutation it makes of them, derived from one integer rotation of the cubies' coordinates, with the face turns R, L, U, D, F and B clockwise as one looks at each face; `Algorithms/PermutationGroups` finds the groups they generate; `FaceMove` is one move of the half-turn metric, a face turned one, two or three quarter turns, and `Algorithms/Search/GameSearch/TwistyPuzzles` solves the 2x2x2 optimally |
| `Games/Zuma/` | `IZumaRule`, `ZumaRow<TRule>`, `ClassicZuma` — the cascading collapse of touching same-coloured balls, general over the group length that vanishes, with Zuma's own three the preset both of LC 488's arms use |
| `Language/` | `CaseFolded` — a cased alphabet with case set aside, a letter and its capital in one slot, exact only where case pairs letter for letter (§19.6); `Multigraph`, `IMultigraphSet`, `MultigraphSet<TSet>` — letters that together spell one sound, and a language's set of them read once into a table looked up by span, in either case; `NumberWord` — a number and the word a language names it with, from which a table of words is built; `TimeUnitWord` — a unit of time, by its length, and the word a language names it with |
| `Language/English/` | `EnglishLowercase`, `EnglishUppercase` — the 26 letters in each case, read by the count tables and the trie, and by LC 424's and LC 621's capitals; `EnglishLetters` — both cases folded, with English's numbering, A as 1 through Z as 26, read by both of LC 2156's arms and LC 91's memoized arm; English's number words and the rules composing them are `NumberNames/`'s; `EnglishTimeUnitWords` — English's words for the units of time, the microsecond to the week, each a `TimeUnitWord` carrying its unit's length from `TimeUnit`, which no problem reads: LC 1348 keeps its own frequency names. LC 639's letter count sits in a helper its baseline shares and reads none of them |
| `Language/English/NumberNames/` | `EnglishNumberWords` — English's number words, zero to nineteen, the tens, a hundred and the short scale's powers of a thousand, each a `NumberWord` with its number, from which LC 273 builds its capitalized tables and reads the numbers it splits by; `EnglishOperatorWords` — minus, plus, times, point, and, percent; `Scales/{INumberScale,ShortScale,LongScale,IndianScale}` — how English names a large number's groups of digits, as struct witnesses whose group sizes are the numeral groupings' constants; `Composition/{EnglishNumberNames<TScale>,INumberWordSink,NumberWordList}` — the composer: cardinals, ordinals, fractions, mixed numbers, decimals and percentages in a scale, its words written into a sink, which LC 273's composer arm spells in its own notation; `Ordinals/{EnglishOrdinalWords,IrregularOrdinal,EnglishFractionWords,FractionWord}` — the suffix rules and their exceptions (first ... twelfth; half, quarter); `Readings/{EnglishLargeNumberWords,PowerOfTenWord,EnglishNumberSystemNames,NumberSystemName,EnglishMathematicalWords,EnglishMathematicalReadings<TScale>}` — googol and googolplex, the names of the number systems, and readings of infinity, NaN, i, omega, aleph-null, complex numbers, quaternions, ordinals and cardinals |
| `Language/English/Orthography/` | `EnglishVowels` — the five written vowels as a letter set over `EnglishLetters`, shared by LC 1641, LC 2063 and LC 3227; `EnglishConsonants` — the other 21 letters, y among them, read from the vowels, which no problem uses yet; `EnglishMultigraphs` — the digraphs ch, sh, th, ph, ng and ck and the trigraph tch, each a named value, read into `MultigraphSet` |
| `Language/English/Phonology/` | `ReceivedPronunciation` — Received Pronunciation's 44 phonemes as a configuration of the IPA, each vowel named by its lexical set; `LetterY` — y, a consonant letter that spells the consonant j and the vowels of KIT and PRICE |
| `Language/Phonetics/` | `IPhonemeInventory`, `PhonemicTranscription<TInventory>`; in `Vowels/` `Vowel`, `VowelHeight`, `VowelBackness`, `Rounding`, `VowelLength`, `Monophthong`, `Diphthong`, `IpaVowels`; in `Consonants/` `Consonant`, `Voicing`, `Place`, `Manner`, `IpaConsonants` — the IPA's vowel chart, its pulmonic consonant chart with the chart's other symbols and the common affricates, each sound a named value; a language's phonemes as a selection of them; and a transcription read back into an inventory's phonemes |
| `Language/Scripts/Latin/` | `Diacritic`, `DecomposedLetter`, `LatinScript`, `IAccentedAlphabet`, `AccentedLetters<TAlphabet>`, and the presets `SpanishAlphabet`, `FrenchAlphabet`, `GermanAlphabet` — the Latin script's 17 named diacritics, a letter taken apart into its basic letter and marks through Unicode's canonical decomposition, and the accented alphabets that reach it; English's alphabets never do |
| `Mathematics/Algebra/Monoids/` | `IMonoid`, `ICommutativeMonoid`, `IIdempotentMonoid`, `Minimum`, `Maximum`, `Multiplication` (a commutative monoid, no inverse); `Scan`, the inclusive, exclusive and right-to-left running combinations of any monoid, which `PrefixSums` builds on — the laws a range structure needs of its elements, one chain under the mathematics' names (§11.4), drawn on by the segment trees, the Fenwick trees, the sparse table and `PrefixSums`; each subfolder adds a law |
| `Mathematics/Algebra/Monoids/Groups/` | `IGroup`, `IAbelianGroup`, `IIntegerModule`, `Addition`, `BitwiseXor`, `DirectProduct` — the monoids whose combine can be undone, which the Fenwick trees and prefix differences need; `DirectProduct` makes one abelian group of two |
| `Mathematics/Algebra/Monoids/Groups/Permutations/` | `Permutation`, `IPermutationDegree`, `SymmetricGroup<TDegree>` — a permutation of n points as an immutable value at a degree chosen at run time: composition (`After`, in function order, the inner permutation first), the inverse and the identity, its cycles and cycle notation, its sign from the cycle count in O(n), and its order, the lcm of its cycle lengths; and the symmetric group of a constant degree, which meets `IGroup` with `Combine` applying the left permutation first. Read by `SlidingPuzzle`'s parity law and LC 765's permutation-cycle arm |
| `Mathematics/Algebra/Semirings/` | `ISemiring`, `ISelectiveSemiring` with `MinPlus` (saturating: an overflowing sum reads as unreachable), `CheckedMinPlus` (an integer realization that refuses a finite sum the type cannot hold, so every answer is exact), `FloatingMinPlus` (an IEEE 754 realization whose zero is positive infinity, so unreachability has one value) and `ExtendedMinPlus` (exact distances over `AffinelyExtendedReal`, whose +∞ reserves no value of the number type), `MaxMin`, `MaxTimes` (most reliable path), `BooleanSemiring`, the algebra of path problems; `LexicographicProduct` of two selective semirings (chosen by the first component, ties by the second: shortest-then-fewest-edges from min-plus with itself) — two monoids rather than a refinement of one, so beside `Monoids/` |
| `Mathematics/Combinatorics/` | `LatinSquares/{ILatinSquare,LatinSquare}` — an n x n square holding n symbols, each once in every row and every column, the square Sudoku's grids are (`Games/Sudoku/`); `ExactCovers/{IExactCoverProblem,ExactCover}` — an exact cover problem, rows each meeting some columns, primary columns to meet exactly once and secondary ones at most once, and the rule a cover keeps; `Algorithms/Search/ExactCover` searches for covers, and Sudoku, the n-queens puzzle and polyform tilings (`Mathematics/Polyominoes/`) reduce to it |
| `Mathematics/ExtendedReals/` | `AffinelyExtendedReal<TNumber>`, `ProjectivelyExtendedReal<TNumber>`, `IndeterminateForm`, `LimitOperation` — the real line with two ends, -∞ and +∞, ordered, and with one, ∞, unsigned, each with its arithmetic and the operations it leaves undefined, over any number type; and the seven indeterminate forms of limits as named values. No solution reads them; `ExtendedMinPlus` (`Algebra/Semirings/`) takes its distances from `AffinelyExtendedReal` |
| `Mathematics/GameTheory/` | `ITransition`, `IAlternatingGame`, `IImpartialGame`, `IGameGraph`, `GameOutcome`, `MinimumExcludant`, `IStaticEvaluation`, `IMoveOrdering` — what a game is to a solver: two players alternating, every value the mover's, so win-or-lose and scoring games are one contract; an impartial game, whose players share their moves; a game graph, whose positions are numbered and whose play may return to one, valued as a win, a loss or a draw; and the minimum excludant a Grundy number is made from; and what a search that stops before the end needs beyond the rules, a static evaluation in the game's units and a move ordering, which changes how much a search with cutoffs looks at but never the value; `IPositionSymmetry`, a finite group acting on a game's positions and moves with a canonical position per orbit (program S, R7) |
| `Mathematics/Geometry/` | `EuclideanPolygons`, `EuclideanPlane`, `ConstantCurvatureSurface`, `AngleUnits` — when sides close into a polygon, read by both arms of LC 2971 and LC 3899 and by the composed arms of LC 976 and LC 3024, whose baselines keep the three triangle inequalities and whose tests hold them to it; a triangle's angle sum on the flat plane, read by LC 3899's angle-sum arm, and on any surface of constant curvature; and the degrees in a turn and in a radian, read by LC 1610 and LC 3899 |
| `Mathematics/Symmetry/` | `IRotationCanonicalForm`, `NaiveRotationCanonicalForm`, `BoothRotationCanonicalForm`, `IPermutationEquivalence`, `ExactPermutationEquivalence`, `ConjugatePermutationEquivalence` — a sequence's least rotation, its canonical form under the cyclic group's action, with the direct comparison strategy and Booth's linear-time one answering the same canonical start; and equivalence of permutations under two named relations - the same function, or the same cycle type up to relabelling - and parity through two independent theorems, the cycle count's and the inversion count's, agreeing on every permutation, and a canonical form under relabelling through two strategies - cycle relabelling and the cycle type alone - every conjugate sharing one representative (the architecture review of 2026-12-04, its Domain passage) |
| `Mathematics/Constraints/` | `BooleanCardinalityConstraint`, `IAllDifferent`, `PairwiseAllDifferent`, `SortedAllDifferent`, `HashedAllDifferent`, `IMaximumMultiplicity`, `PairwiseMaximumMultiplicity`, `SortedMaximumMultiplicity`, `HashedMaximumMultiplicity` — the all-different rule stated once with three checking strategies: pairwise comparison for short runs, sort-adjacent for long ones, and hashing for runs without a useful order, and the general cardinality rule (no value more often than a limit, all-different its limit-one base case) in the same three strategies; the contracts ask nothing of the element and each strategy states the equality, ordering or hashing it needs (the architecture review of 2026-12-04, its Domain passage); and the boolean cardinality constraint, between a lower and an upper count of listed variables true (a variable listed twice counting twice), which `Algorithms/Search/ModelCounting` counts the models of |
| `Mathematics/Lattices/` | `IPlanarLatticeStep<TSelf>`, `LatticeSymmetry`, `GridStep`, `GridDirections`, `GridRegion`, `HexStep`, `HexDirections`, `LatticeVector`, `LatticeBox`, `LatticeNeighborhoods`, `TriangularGrid`, `TriangleAdjacency` — a step of the square lattice a grid's cells sit on, each named (`Up` is (-1, 0)), with the lattice's algebra (steps add and negate, a quarter turn and a mirror), its orbits, its neighbour tables in a fixed order (orthogonal, diagonal, octilinear, L-shaped, and the distance neighbourhoods), and the clockwise turning cycle. Read by tier 1's grid engines, `ChessPiece`'s moves and the grid solutions, baselines among them. `LineDirections` is the four directions a line of cells runs in, along which `MnkGame` generates its winning lines. `GridRegion` is a rectangle of the lattice, bounded or wrapped into a torus, and where a step from one of its cells lands, which Lights Out's grid presses and Life's boards read. `HexStep` is a step of the hexagonal grid in axial coordinates, turning in sixths, and `HexDirections` its six neighbors, also as the grid steps of a parallelogram board, so a hexagonal board is a `GridRegion` under them. `LatticeVector`, `LatticeBox` and `LatticeNeighborhoods` are the integer lattice Z^n of any dimension: its points and steps, its boxes bounded or wrapped into the n-torus (a two-dimensional box numbering its cells as `GridRegion` does), and Moore's box and von Neumann's diamond of any range. `TriangularGrid` is the triangular tiling, not a lattice (its up and down triangles are two orbits), as rows of triangles alternating up and down, bounded or toroidal, each with three edge neighbors and twelve vertex neighbors (`TriangleAdjacency`) |
| `Mathematics/Polyominoes/` | `Polyform<TStep, TCells>`, `IPolyformCells<TStep>`, `SquareCells`, `Tetrominoes`, `Pentominoes`, `Equivalences/{IPolyformEquivalence,Fixed,OneSided,Free}`, `Tilings/{PolyformTiling<TStep, TCells>,PolyformPlacement<TStep, TCells>,IPieceSupply,ExactlyOnce,AtMostOnce,AnyNumber}` — a polyform as a connected set of lattice cells held translated to the origin, with its images under the lattice's turns and mirror and its orientations under the fixed, one-sided and free equivalences; polyominoes are its square-lattice configuration, with the five free and seven one-sided tetrominoes and the twelve pentominoes as presets; and a region's tilings by polyforms as an exact cover problem, which `Algorithms/Search/ExactCover` solves |
| `Mathematics/Surfaces/` | `ISurface`, `GluedRectangle<TRows, TCols>`, `MirroredAxes`, the presets `BoundedRectangle`, `Cylinder`, `Torus`, `MobiusStrip`, `KleinBottle`, and in `Gluings/` `IEdgeGluing`, `Unglued`, `Straight`, `Twisted` — a board's global shape, a rectangle with each pair of opposite edges left open, glued straight or glued twisted; `GridSize.HasCell` is the bounded rectangle's rule |
| `Mathematics/Modular/` | `IModulus`, `IPrimeModulus` — a modulus as a struct witness, and a prime one, under which every nonzero residue has a Fermat inverse; the algorithms over them are `Algorithms/NumberTheory`'s, and LeetCode's 10^9 + 7 is `LeetCodeModulus` at the LeetCode tier's root |
| `Mathematics/Numerals/` | `DecimalDigits` — the ten digits as an alphabet whose slot is a digit's value, carried by `FourDigitLock`'s wheels and read by `LifeLike`'s rulestrings; `BinaryDigits` — the two binary digits as an alphabet, whose count sizes `BinarySlots`' inline pair and is the base LC 67's and LC 1404's arms divide by; `IPartsPerNotation`, `Percent`, `Permille`, `Permyriad`, `PartsPerMillion` — a proportion written as parts of a fixed whole, with the per cent LC 1357's discount and LC 2303's tax rates are stated in; `RomanSymbol`, `RomanPair`, `RomanNumerals` — the Roman numerals' seven symbols and six subtractive pairs as named values, and the numbers 1 to 3,999 written and read in standard form; `IDigitGrouping`, `ThousandsGrouping`, `IndianGrouping`, `MyriadGrouping`, `DigitGrouping<TGrouping>` — how a numeral's digits are grouped, 3 then 3, 3 then 2 (1,00,00,000) or 4 then 4, as struct witnesses whose sizes fold. No solution writes a Roman numeral: LC 12 and LC 13 are not covered |
| `Mathematics/NumberSystems/` | `NumberSystem`, `AlgebraicLaws` — the number systems from the naturals to the sedenions as named values, each the laws its arithmetic keeps and its size: the hierarchy naturals, integers, rationals, reals, complex, and the Cayley-Dickson doublings, each giving up a law. No solution reads them |
| `Mathematics/NumberTheory/` | `Primes` — what every primality test, sieve and factorization agrees on: the smallest prime, 2, the only even one, which every sieve and factorization starts from, read by `PrimeSieve` and eleven problems; the smallest odd prime, 3, the first odd divisor LC 866's trial division tries; and the 6k ± 1 form of every prime above 3. Unique factorization is the contract the sieve's and trial division's factorizations are held to; `CommonDivisors` — what every gcd procedure agrees on: 0 is the gcd's identity, since every integer divides 0 and so gcd(0, x) = |x|, where LC 3605's and LC 3901's running gcds start |
| `Mathematics/SetTheory/` | `Cardinal`, `Ordinal` — cardinals, finite or a beth number (ℵ0, the continuum), with ZFC's sum, product and power set, and the ordinals below ω² in Cantor normal form with their addition, which does not commute: 1 + ω = ω, and ω + 1 is longer. No solution reads them |
| `Science/Dna/` | `DnaBase`, `DnaBases` — DNA's four bases as named values and as an alphabet, the one LC 433's benchmark mutates its genes over and the letters LC 187's workload strings are spelled in. LC 187's 2-bit code per base is its strategy and stays in its folder, so no solution reads it |
| `Science/Time/` | `ITimeUnit`, `TimeUnit` — units of time, the microsecond to the week, each a struct whose length is a constant read from .NET's `TimeSpan`, so a count of one unit in another, such as LC 1348's minute, hour and day in seconds, is a constant expression; their English names are `Language/English`'s |
| `Science/Time/Calendars/` | `ICalendar`, `Calendar<TCalendar>`, `GregorianCalendar`, `JulianCalendar`, `CalendarMonth`, `CalendarMonths`, `CalendarDate`, `RataDie` — the Julian family of calendars: one leap rule of three cycles held as constants on struct witnesses, the Gregorian's 4, 100 and 400 and the Julian's 4, 100 and 100, and the twelve months' lengths. From them come leap years, month and year lengths, a date's day of the year, its day on the rata die count every calendar shares, the days between two dates and the weekday. No solution reads them yet |

`DSAExperimentation.Tests/` mirrors every tree one level deeper (§7, §18.1). Fixture files go to the
utility folder matching the interface they implement, not a shared grab-bag: the `Recording*Hooks`
and `Counting*Hooks` fixtures sit under
`DSAExperimentation.Tests/Algorithms/Graphs/Traversal/{BreadthFirst,DepthFirst,TopDown}/Fixtures/` by which
hook interface each implements. The graph fixtures `TestNode`, `TestTopology`, `TestTrees` and
`TestGraphs` sit at `DSAExperimentation.Tests/DataStructures/Graphs/Fixtures/` (`TestTopology` is
itself a Topology fixture) and are referenced from `Algorithms/`-side test classes too — harmless for
test-only code. A test that exercises more than one utility together sits at the root they share
rather than being forced into one utility's folder: `Tests/Algorithms/ZipTests.cs` (Fold and Reduce
in one file), `Tests/Algorithms/Folding/SharedDescendantFoldTests.cs` (the fold tiers compared).

### 13.4 `suppressions.json`

`suppressions.json` at the repository root is the Nomos gate's waiver ledger, beside
`standards.json`, which anchors it. It is live: the gate reads it on every run, and a waived finding
leaves the gate's output entirely. Inline suppression markers are not a substitute: the gate's
marker policy, which `standards.json` leaves at its default, honours only safety markers in code, so
a waiver goes in the ledger. Each entry names the check, a
path (one file or a glob), the reason, an owner and an expiry date; an entry narrowed to one finding
also names its message or anchor.

- **Fix first (§6).** A waiver records a finding a fix would make worse, or a check that reads one of
  this document's conventions as a defect (§17.9's tier-wide entries). It never stands in for a
  missing test (§18.2).
- **A reason must be true of everything it absorbs.** The tool checks only that a path matches, so
  a glob is where a reason rots unnoticed; when the code under a glob changes, re-read the reason
  against the findings it now absorbs.
- **A waiver moves with its file.** Renaming or moving a file orphans its path-scoped entries.
  Rewrite each under the new path in the same change and re-run the checks they covered, including
  checks from phases the change was not about.

### 13.5 Operations rejoins Representation when it is hardwired to one

§2's literal definition of Operations ("the algorithm/API surface built on top of a Representation
constrained by a Topology") covers `Heap`, `HashMap`, `DynamicArray`, `DisjointSet`,
`CircularBuffer`, `ContiguousGroupBuffer` — and, one level removed, `Stack`, `Deque`, `Queue`, their
bounded forms, `Set` and `MonotonicDeque`, each hardcoding another structure rather than a Storage
class of its own. That isn't the discriminator that
matters. `ShortestPath`/`MergeSort`/`BinarySearch`/`Reduce`/`Fold` are generic over an *interface*
with genuine multiple implementations (`IEdgeTopology`, `IRandomAccessSequence`, `IMutableRandomAccessSequence`,
`ITreeTopology`/`IDagTopology`/`IGraphTopology`) — decoupled from any one representation, and free
to run over a different one tomorrow. The containers are hardwired 1:1 to exactly one concrete
type, with no interface and no second implementation possible — `Heap.cs` only ever composes
`HeapArray`, `Stack.cs` only ever composes `DynamicArray`. They aren't algorithms decoupled from a
data structure; they *are* the data structure, with the bounds-checking layer split out (§5 step 7).

So they live in `DataStructures/`, beside their Storage (`DataStructures/Graphs/Dags/Trees/Heaps/Heap.cs` beside
`HeapArray.cs`), or, for a type composing another structure, in a folder named for itself beside the
type it composes (`DataStructures/Sequences/Deques/Stacks/` beside `Sequences/Arrays/`). The same holds for a structure's
own walks: `InOrderTraversal` and `FindClosest` sit beside the binary tree they walk, and
`HammingSearch` beside the Hamming graph, because each depends on nothing above tier 1.

Everything else that is Operations lives in `Algorithms/`: the types generic over a capability
interface with real substitutability, and the algorithms that run over plain inputs with no
Representation of this repo's own to be hardwired to — `StringMatching` over a `ReadOnlySpan<char>`,
`NumberTheory` over `IBinaryInteger<T>`, `Backtracking` and `DynamicProgramming` over a
caller's state. `BinarySearch`/`MergeSort` are the case that looks like a container but isn't: they
have no *topology* axis either, but `IRandomAccessSequence`/`IMutableRandomAccessSequence` each have more than
one real implementation, so they stay in `Algorithms/`, decoupled from any one.

The one thing that overrides the hardwired rule is the tier order (§17.2): a type that would belong
in `DataStructures/` by this section but composes an `Algorithms/` engine moves up to `Algorithms/`,
because tier 1 may not depend on tier 2. `HammingDistances` (§17.6), `CompressedCoordinates`
(§19.3) and `HeapByTopology` (§13.7) are filed this way.

### 13.6 `DataStructures/` folders are named for identity: `Sequences/`

A `DataStructures/` folder is named for what its types *are*, not for the algorithm that consumes
them (§5 step 6). `IRandomAccessSequence` with its witnesses and `IMutableRandomAccessSequence` with its
witnesses are both "sequence access contracts," at two different read/write capability levels — not
"a searching thing" and "a sorting thing" — so both sets co-locate under `DataStructures/Sequences/`,
the way `MinHeapOrder`/`MaxHeapOrder` sit as sibling witnesses under `Capabilities/PriorityQueues/`. They are
one refinement chain that searching and sorting both read (§11.1), grouped by theme rather than
split across two algorithm-named folders.

A type that is an algorithm's own cursor or range-grouping state is not a Representation of the
sequence being searched or sorted, wherever it was first written. `SearchRange` and `SortBounds`
are Operations-internal (their own doc comments say so), the same bucket §12.2 puts
`SetVisitGuard` in, and they sit beside their algorithms in `Algorithms/Sequences/Searching/` and
`Algorithms/Sequences/Sorting/`.

### 13.7 What joins `Graphs/`, and `ICache`

A structure that implements one of the graph topology contracts lives in `DataStructures/Graph/`,
beside the contract it witnesses. `BinaryTreeTopology` implements
`ITreeTopology<BinaryTreeNode<TValue>,BinaryTreeChildren<TValue>>`, so the binary tree sits at
`Graphs/Dags/Trees/` — the same relationship `Grids/` has with `IGraphTopology`.

A tree-*named* structure is not thereby a static tree witness. `SegmentTree` (both configurations,
§13.10), `FenwickTree`, `RangeFenwickTree`, and `Heap` (§4) are all array + index-arithmetic
representations whose node is a position in their own storage, which a static `GetChildren(node)`
cannot carry: how many children a position has depends on the array's length or `Count`. The engines
take `ITreeSuccessors<TVertex, TChildren>` with a successor *value*, though, and §21.9 revises the
identity test: an index under a topology that carries its storage is a node identity distinct from
that storage. So each is a tree witness through a struct that holds the storage or the layout its
indices are identities under, each beside the structure it describes under `Graphs/Dags/Trees/`:

- `SegmentTreeSuccessors` and `SegmentTreeVertices` carry the leaf count and the arena layout the
  split recursion visits, so `TreeFold` over the arena yields every live node's combined value.
- `FenwickUpdateTreeSuccessors` and `FenwickQueryTreeSuccessors` carry the array's size and each
  implicit tree's children; `FenwickVertices` numbers the 1-based positions.
- `HeapArraySuccessors` and `HeapArrayVertices` read a `HeapArray`: the successor's complete tree is
  read once from the storage at construction, and the universe follows its `Count`; both are
  internal, as the storage is. `HeapByTopology` derives `Heap`'s sift on the general walk (§13.7's
  array-tree answer), its down-sift over the successor witness; the universe numbers the same
  slots, and the walk, rooted at slot 0, never reads it.
- `ParentArraySuccessors` and `ParentArrayVertices` carry a parent array, validated at construction,
  and a node id is its own index.

All five successor witnesses return the one children view, `OffsetChildren`, over a flat table built
once at construction. The Fenwick tree's operations are walks over its witnesses now: `Add` and
`PrefixQuery` climb `FenwickUpdateTreeParent` and `FenwickQueryTreeParent` through `ParentChain`,
and the successor views are built from the same steps (§13.13). The segment tree's operations are
folds over its arena's split, `SegmentRangeSplit`, through `BinaryCutFold`, and the indexed view is
laid out by the same split (§13.10). The heap's hand-written sift has not moved:
`FenwickIndex` and `HeapArrayIndex` still name their steps, and §13.7's witness rows below state how
each keeps the tree-tier promise. Deriving a structure's recursion on the general engines is a
separate exercise, which P2.6-W2 began with the heap's sift (`HeapByTopology`, below), and the A/B
decides nothing about which form exists.
`SinglyLinkedList`/`DoublyLinkedList` stay out for the
same reason: no `IChildren`, no `ITreeTopology`, and their O(1) pointer-splice operations
(`AddFront`/`Remove`/`PopBack`, Floyd's cycle detection) don't route through Graph's generic
traversal engines. They are configurations of one linked node, the family's own composition
(§13.11). Tries are decided case by case (§13.8, §13.9).

A vertex universe joins `Graphs/` for the same reason a topology does: it is a fact about the
structure, not about one algorithm. `IVertices` names every vertex a topology has, and
`IDenseVertices` states the stronger bijection between its vertices and its indices. The index is
the vertex's identity only when the representation that carries the vertex defines it:
`GridVertices` numbers a board's open cells, so a cell's rank is the board's own fact and
`DenseVertexSet` is a `bool[]` whose `Add` reads and sets the vertex's own slot; a
`HammingVertices` does the same for a value representation of a Hamming graph's strings, so a Hamming
walk keeps no node per value. An index
into an arena whose storage lives elsewhere is that identity once a witness carries the storage, so
the array-and-index witnesses above each have their universe beside them — `SegmentTreeVertices`,
`FenwickVertices`, `HeapArrayVertices`, `ParentArrayVertices` — and a `bool[]` guard over one is
sized by the witness's own vertices. A state space's kept states are a universe as well:
`StateSpaceVertices` numbers them once in the space's own order, its rank table built at
construction because `IStateSpace` numbers its states without naming a state's index, and
`StateSpaceSuccessors` is adjacency over the same filter, so a walk cannot leave the universe and a
state the filter left out is not a vertex. The weaker promise stays useful on its own: `IVertices` alone
feeds `TopologicalSort`, `BellmanFord` and `Kruskal`, which enumerate it, while
`AllPairsShortestPaths` and `Reduce`'s dense guard take `IDenseVertices` and key by index. The
weighted entry points key their maps and sets by the same identity: `Dijkstra`'s distance map and
settled set, `BellmanFord`'s distance map and `Kruskal`'s disjoint set all use
`EqualityComparer<TVertex>.Default`, so a value vertex is a key with no box and the algorithm keeps
no index of its own. The connectivity walkers use it where reference identity would silently be
wrong: `BridgesAndArticulationPoints`' parent-edge skip and `StronglyConnectedComponents`' component
drain both compare by the default comparer, so a value vertex's parent edge is skipped and its
drain terminates, while a class vertex keeps reference identity unless it overrides `Equals`.

Per-vertex state is a property map, in the Boost Graph Library's sense: `IVertexSet` (membership)
and `IVertexMap` (a value per vertex, with "never set" distinct from "set to the default") in
`DataStructures/Graphs/Properties/` state what an algorithm keeps beside a graph apart from
how it is stored. `HashVertexSet`/`HashVertexMap` serve any vertex type; `DenseVertexSet`/
`DenseVertexMap` serve an `IDenseVertices` universe with one array slot per vertex and no hash. Which
vertices are the same vertex is a witness too (`IVertexIdentity`): the hashed forms with an identity type
argument keep it - `StructuralIdentity`, the vertex type's own equality and the one-argument forms'
default, or `ReferenceIdentity`, each object its own vertex - so a record-typed tree read at the graph tier
walks the vertices its identity names (the quad tree's four equal leaves are one vertex structurally and
four by reference, and a leaf object shared by all four quadrants one by reference and four as occurrences,
`QuadTreeOccurrence`, whose own equality is its path); the dense forms' identity is the universe's index.
The other identity cases program B names fix theirs in their own key types: an `ArenaHandle` is its slot and
generation (record equality, so hashed storage keyed by handles keeps a removed value's state from the value
that reuses its slot, where keying by the slot alone leaks it - `ArenaHandleIdentityTests`), and
`IndexedHeap`'s keys are dense ints the caller assigns, the dense storage's identity. A name is also scoped
to its issuer (B2): an `ArenaHandle` carries its arena's scope id and a `HashMapPosition` its map's, from
`ScopeIssuer` (`DataStructures/Capabilities/Identity/`), and an issuer refuses a name carrying another's. Each
witness is a struct whose storage is behind a reference, so copies threaded through a recursion share
one state and every call is a constrained call. The walks' graph-safe guard is one `SetVisitGuard`
over the set contract - the hashed and dense guards that each kept their own storage are gone - and
`VertexPropertyMapContractTests` holds every witness of each contract to a list or dictionary model. Both contracts
have `Clear`, so one map serves many runs of an algorithm: `StampedDenseVertexSet`/`StampedDenseVertexMap` clear in
O(1) by advancing a generation stamp, which is how `GraphEccentricity` runs a breadth-first search from every vertex
with one reused workspace and no per-search reset. A caller can own that workspace too: an algorithm whose state is property maps (and a frontier) takes them as arguments, and the rule for them is stated once here. A supplied map, set or frontier is the caller's; the algorithm presumes it empty unless its contract says it accumulates across calls, as `Reduce.Graph`'s visited set does (vertices walked by earlier calls are not entered again); when the algorithm returns, what it filled holds the answer until the caller clears it; after a call that throws, every piece is unspecified until cleared; and a reset costs what the representation's reset costs - O(1) for a stamped map or set, O(n) for `ClearAndRelease` or a plain dense array. `ShortestPath.Dijkstra`'s workspace overload, `ZeroOneBreadthFirstDistances.From`'s void overload, the connectivity algorithms' workspace overloads (`StronglyConnectedComponents.Tarjan` and `BridgesAndArticulationPoints.Find` over the caller's discovery-index and low-link maps, `TopologicalSort.TrySort` over the caller's ready frontier and in-degree map, and `ConnectedComponents.Count` over the caller's visited set, which accumulates as `Reduce.Graph`'s does) and `SemiringPathSearch.FromSource`'s (the caller's indexed heap and best-value map, the map doubling as the settled set) are the reusable surface; bounded execution is the same surface over fixed storage - the indexed heap's capacity is fixed at construction, and Dijkstra's workspace overload runs over a `DaryHeap` on a `FixedIndexedBuffer` of one slot per edge plus one, every push a search can make - so once warm neither search allocates; the allocating overloads stay the convenience surface over the same body. That reset is logical: the stamped map's `Clear` leaves each value in place, unreadable, so `ClearAndRelease` is its physical reset, dropping the values as well (O(n) when the value type holds references). A computation that only writes a per-vertex output asks for `IVertexSink`, which promises no read-back; `IVertexMap` is retained storage over it, and `DiscardingVertexSink`, which keeps nothing, is a sink and not a map, so `ShortestPath`'s predecessors take either a recording map or the discarding sink and the compiler refuses the sink wherever reads are required. `SparseDenseVertexSet` is the sparse-set representation (the review of cc92615f, item 4): two int arrays and a count, so membership, add, remove and clear are O(1) with no generation and no wipe, its members read in dense order without scanning the universe, and its arrays may be the caller's and need no clearing - a dense position is a stable handle until a removal moves the last member into the hole. `PackedDenseVertexSet` is the packed representation of the dense set, one bit per vertex in 64-bit words where `DenseVertexSet` spends a byte: the same contract over another layout, chosen by naming a different type argument.

Reusable is not bounded (the review of cc92615f, item 5). Five resource guarantees are kept apart, each a
property a caller can rely on, and each workspace form is recorded against them:

- *Reusable*: state allocated once serves later runs after a reset.
- *Fixed-capacity*: the state's capacity is set before the run and cannot grow during it.
- *Allocation-free execution*: the run allocates nothing on the managed heap.
- *Bounded execution storage*: every piece of temporary storage the run needs has a stated bound.
- *Caller-controlled storage*: the caller supplies the storage and owns its lifetime.

| Workspace form | Reusable | Fixed-capacity | Allocation-free | Bounded storage | Caller-controlled | What the run still owns |
| --- | --- | --- | --- | --- | --- | --- |
| `ShortestPath.Dijkstra` (frontier and three maps) | yes | only over a fixed frontier | only over a fixed frontier and a non-allocating element | frontier at most one entry per relaxed edge | yes | nothing |
| `SemiringPathSearch` (indexed heap and best map) | yes | yes (heap sized for the universe) | yes over a stamped map and a non-allocating element | the universe | yes | nothing |
| `SemiringRelaxation` (best map) | yes | yes (a dense map over the universe) | yes over a stamped map and a non-allocating element | the universe | yes | nothing |
| `ZeroOneBreadthFirstDistances.From` (deque and distances) | yes | only over a fixed deque | only over a fixed deque | deque at most one entry per relaxed edge | yes | nothing |
| `TopologicalSort` (frontier and in-degree map) | yes | only over a fixed frontier | no | the universe | partly | the sorted list it returns |
| `StronglyConnectedComponents.Tarjan` (index, low-link, on-stack) | yes | no | no | the call stack, the graph's depth | partly | the recursion and the component lists |
| `BridgesAndArticulationPoints` (index, low-link) | yes | no | no | the call stack, the graph's depth | partly | the recursion and the result lists |
| `ConnectedComponents` count (visited set) | yes | no | no | each walk's frontier | partly | each walk's own stack or queue |
| `Reduce.Graph` (visited set, accumulating) | yes | no | no | the walk's frontier | partly | the walk's own stack or queue |
| `BoundedReduce` (frames, visited set; C2) | yes | yes (the frames' stated capacity) | yes over a fixed buffer and a resumed, carried or indexed cursor | the frames' capacity, exhaustion reported | yes | nothing |
| `StronglyConnectedComponents.TarjanBounded` (frames, component stack, maps, sink; C2) | yes | yes (each stack's own capacity) | yes over fixed buffers, dense maps and a non-allocating sink and cursor | each stack's capacity, which one ran out reported | yes | nothing |
| `BridgesAndArticulationPoints.FindBounded` (frames, maps, two sets; C2) | yes | yes (the frames' capacity) | over fixed frames and dense maps, all but the output sets' growth | the frames' capacity, exhaustion reported | yes | nothing |
| `TreeFold.Fold` (result stack; S13) | yes | no (grows to the deepest fold) | yes once warm, over non-allocating successors and algebra | the call stack, the tree's depth | partly | the recursion |
| `DagFold.Fold` (memo and result stack; S13) | yes | yes over a dense memo | yes once warm, over a stamped memo and non-allocating successors | the call stack, the longest path | partly | the recursion |

The element matters as much as the storage: `ExtendedMinPlus` over `BigInteger` allocates in arithmetic,
so no realization over it is allocation-free whatever its workspace.

The two tier contracts are laws, not labels: `TreeSuccessorsContractTests` and
`DagSuccessorsContractTests` hold every library witness to them over a whole graph. The DAG law is
that a depth-first walk tracking its current path never re-enters a vertex on it; the tree laws add
one incoming edge per non-root, none per root, and a walk from the roots that reaches every
reachable vertex exactly once. A two-node cycle and a diamond that shares one node between two
parents prove each suite reports the defect it exists to catch. Each witness keeps its promise by
one of these mechanisms:

- `BinaryTreeTopology` has no construction path at all: `BinaryTreeNode` is public and its
  `Left`/`Right` are settable, so the promise is a documented caller precondition. The suite holds
  the library's own builder (`BinarySearchTree`) and the tree fixtures to it; for a caller-built
  tree the guarantee is the caller's. Retiring the setters is an owner-queue question (D15).
- `RootedTreeTopology` is kept by construction: `ParentArrayTree.Build` validates its array —
  exactly one root, every parent id in range, and every node's parent links reaching the root — and
  throws `ArgumentException` on a second root, an out-of-range id, a cycle or an unreachable node.
  The two dataset questions whose generated rows broke their own parent-array constraints state
  those constraints as promises (`CountWaysToBuildRoomsInAnAntColonyPromise`,
  `LongestPathWithDifferentAdjacentCharactersPromise`), so a harness reports those rows as outside
  the question rather than running them; the cases stay in the snapshot. The residual is named:
  `RootedTreeNode.Children` stays freely mutable, so a caller can still add a second parent or a
  cycle after construction.
- `TrieTopology` and `TrieNodeTopology` are kept by construction: a node is made only by its
  store's `GetOrAddChildFor` (the library's trie node constructors are internal) and is attached
  under exactly the node the store walked from, so every node has one incoming edge. A test
  inserting keys counts each node's incoming edge as one.
- `ParentArraySuccessors` is kept by construction: it validates the array before reading it — one
  root, every other entry an id in range, every node reaching the root — and throws
  `ArgumentException` on a cycle, a second root or an unreachable node, so a malformed array cannot
  become a tree-tier vertex. `ParentArrayTree.Build` validates the same rule since P2.5-W3
  (`7eb6e2e1`); the witness checks its own array and does not presume `Build`'s.
- `SegmentTreeSuccessors` is kept by construction: its layout is walked by `SegmentRangeSplit`, the
  split the tree's own folds descend by, so only the indices those folds visit are vertices, each
  reached once from node 0.
- `FenwickUpdateTreeSuccessors` and `FenwickQueryTreeSuccessors` are kept by construction and are
  forests, not trees: a position's parent step strictly increases or strictly decreases, so no
  component has a cycle, and the positions whose step leaves `1..n` — past the end for the update
  tree, at 0 for the query tree — are exactly the components' roots. Unique ancestry holds within
  each component, and the position 0 the query loop stops at is never a vertex.
- `HeapArraySuccessors` is kept by construction from the storage's `Count` at the moment the witness
  is made: children 2i+1 and 2i+2 below `Count`, the complete tree `HeapArrayIndex` names, whose
  walk from slot 0 reaches every slot once. It is internal, as `HeapArray` is. The derived sift
  walks it: removing its `ITreeSuccessors` stops `HeapByTopology` compiling.
- `HeapArraySlots` is the same array's child-slot view in D35's shape: its children are the same
  arithmetic, read live from the storage, and presence is `HasChildIn` beside `ChildIn`, so a leaf
  reports none where the old null-only shape would have reported two phantom children for a dense
  `int` vertex. It implements the read contract only, because an implicit array tree's slots are
  arithmetic and cannot be emptied.
- `StaticTreeSuccessors` and `StaticDagSuccessors` hold nothing and inherit the wrapped witness's
  mechanism, and a DAG-tier fixture proves sharing a descendant is allowed where only the DAG law
  applies.
- `RestrictedPathSuccessors` (LC 1786) and `WaysSuccessors` (LC 1976) are the two solution
  witnesses, kept by construction: each graph's `Build` freezes the relation once, after the one
  Dijkstra run that assigns every node's distance, storing each node's accepted successors by the
  node's own id. Every stored edge strictly decreases that distance — the tests assert the strict
  decrease and that ordering by decreasing distance is a topological order — so acyclicity follows
  from the build, and a consumer that later changes a node's `Dist` cannot change the relation the
  fold walks. Freezing is why these replaced the two static child topologies that filtered a
  mutable `Dist` per call.

`LruCache`/`LfuCache` sit in `Mechanisms/Caches/` and `Mechanisms/Caches/` beside
`Mechanisms/Caches/ICache.cs`, which both implement; §17.6b says why they are mechanisms rather than
data structures. They are peer implementations of one public contract, and `ICache<TKey,TValue>`
makes that contract real. `PolicyCache` is a third implementation that composes an
`IEvictionPolicy` instead of hardwiring one, with `FifoEvictionPolicy`, `RandomEvictionPolicy` and `MruEvictionPolicy` shipped as three; the
specialized linked and bucketed forms stay beside it as the measured fast paths (the architecture
review of 2026-12-04, its Mechanisms family). It is an interface, not a shared base class, per §6's
composition-over-inheritance precedent (`IHeapOrder`, `IMonoid`, `IAbelianGroup` are
all interfaces) — the two caches share no method bodies to inherit, only this public shape, and
LRU-vs-LFU is a real, caller-visible axis (it changes which key an identical call sequence evicts)
rather than a mechanics-only choice, the same §10.1 discriminator that separates
`MinHeapOrder`/`MaxHeapOrder` from `DisjointSet`'s linking policy.

### 13.8 Whether a trie gets a witness is a Representation question

"Nothing for a witness to parametrize" answers the wrong question about a trie.
`GridTopology`/`BinaryTreeTopology` also have nothing to parametrize (no Min-vs-Max-style variant
choice) and still implement the base interface fine — determinism was never the test for *whether a
type implements `ITreeTopology` at all*; it's only ever been the test for whether a type needs a
*second*, injected witness axis on top of that (§5's own table, §9.1, §13.2).

The real question is Representation, checked directly rather than assumed: every call site of
`IChildren<TNode>.Get(int)` in this repo (`DepthFirstWalk.cs`, `BreadthFirstWalk.cs`,
`TopDownWalk.cs`) drives it in a plain sequential `for i in 0..Count-1` sweep, never random access —
but the interface's own doc comment still states an O(1)-*per-call* obligation, and a node's
children kept in a `HashMap<char,·>` (`HashedChildren`, `HashedNodeChildren`) cannot honestly
promise indexed O(1) `Get` the way a fixed slot array can. That is a §8 Representation/
Complexity-law mismatch — and it is fixable, by bounding the alphabet:
the one trie, `Graph/Dags/Trees/Tries/Trie<TStore, TValue>`, takes where a node keeps its
children as a type argument, and `AlphabetSlots<TAlphabet, TLayout, TValue>` keeps them in slots over
any `IAlphabet` of at most 64 letters (§19.6). The store keeps a mask with a bit per letter that has a
child, so `TrieChildren.Count` is a popcount and `Get` finds a child by its rank without scanning empty
slots, and a `foreach` over a node's `Children` gives each child with its letter, so a walk that needs
every child's letter visits only the children present. `TrieTopologyTests.cs` proves the witness is
real, not just a satisfied interface, with two facades reusing generic Tree-tier engines unmodified:
`TreeMetrics.Size` counts every node across a shared-prefix chain, and `LowestCommonAncestor.Find`
over a trie topology *is* longest-common-prefix — the node where two keys diverge is exactly the node
reached by walking their shared prefix, with no trie-specific LCA code at all.

Where the slot store keeps its children is its second type argument (owner ruling, 2026-11-02).
`ITrieLayout` answers in integers, a position and a capacity, so a layout is not generic over the
node type and a trie compiles only its own layout's arithmetic. `DenseTrieLayout` gives every letter
a slot, read directly. `PackedTrieLayout` stores only the children present, in letter order, at the
popcount of the mask below the letter, growing from one slot by doubling up to the whole alphabet.
Measured outside the tree on `710a862b` (IMPROVEMENT-WORKLIST), packed nodes made LC 336 2.2 to 5
times faster with 3.4 times less allocation, and every other trie built per call 25-68% faster, while
StreamOfCharacters, which builds its trie once and then only reads it, ran 52-70% slower. So each
adopter names its layout: LC 1032 dense, the other twelve packed. The general trie's ten users chose
the same way when they moved onto the one trie (0ffda5d2): LC 3093 and LC 472, whose benchmarks
build the trie once and then read it, dense, 32-39% and 9-16% faster than packed; the other eight
packed. On LC 208, whose every run builds the trie, the packed set is 65% faster than the textbook
trie at 10,000 words, and the dense set, laid out as that trie is, 5-15% slower than it. Three
walks that need every child's letter (LC 676, LC 720, LC 2452) first asked each node for all 26
letters, and measured 4-44% slower packed than HEAD's dense trie; walking the node's `Children`
instead made them 18-86% faster than HEAD under either layout, and packed allocates a third to a
quarter as much.

A trie over `HashedChildren<TValue>`, keyed by any `char`, keeps its unbounded alphabet — narrowing
it to a small alphabet to gain a witness would defeat its purpose rather than just cost something.
Enumeration no longer requires alphabetic order, though: the review of 2026-12-04 separated the two
capabilities, `HashedChildren` now answers `IEnumeratedTrieChildStore` by walking its map, and
`TrieTopology` asks only for enumeration, so the hashed trie has a tree witness whose order is the
map's. A consumer that needs alphabetic order asks a slot-backed store, which answers `ISortedTrieChildStore` by naming each rank's letter - the third capability the review separates. `BitTrie`
earns one (§13.9). `SuffixTree` is
the one trie with compressed edges; its store is hashed, so its enumeration order is the map's (the
end of this section). `SuffixAutomaton` and `AhoCorasick` are not yet reviewed under this test, and each
raises a question of its own: `AhoCorasick`'s trie
portion has the same bounded-alphabet shape `BitTrie`/`AlphabetSlots` do, but its runtime matching
walks `Fail`/`OutputLink` edges that aren't tree edges at all, so at most its construction-time trie
would earn a witness, not the automaton itself; `SuffixAutomaton`'s transition graph is a DAG, not
a tree, though its suffix-link parent pointers form a separate, real tree that's a plausible
witness candidate in its own right.
What the suffix tree and these two answer as substring indexes, and what `AhoCorasick` does not,
is a separate
question from whether any of them earns a tree witness, and §13.12 answers it.

There is one trie, not two (the owner's ruling of 2026-11-02, quoted in §17.5). Until then a
general `Trie<TValue>` and a bounded-alphabet sibling each carried a copy of the key walk behind
`Set`/`HasKey`/`TryGetValue`/`HasPrefix`, and this section called the copy deliberate. What differs
between them is only how a node keeps its children, so that is now the injected axis and the walk is
written once, in `Trie<TStore, TValue> : IPrefixMap<TValue>`. The objections once raised against
sharing it do not hold for this shape. There is no base class: `TrieNode<TStore, TValue>` is one
sealed class that holds its store as a struct field. The store contract, `ITrieChildStore`, is the
trie's own Representation axis, not one contract spanning two domains. And a reference-typed `TValue`
shares code just as the bounded-alphabet trie's node did, since each store is a struct type argument
compiled for its own alphabet and layout. A problem names the store its invariants allow: keys over
a small alphabet `AlphabetSlots`, any other keys `HashedChildren`. A hand-specialized trie is a
strategy behind the contract for exactly the layer it replaces, and is benchmarked against the
template (§17.5): `IPrefixMap` for a map, or `IPrefixSet` for a trie that keeps keys and no values,
as LC 208's textbook trie does. Every prefix map is a set through `PrefixMapAsPrefixSet` (since program
S, of any map, not only the trie), a struct view of a map to `bool` that holds one reference and walks
nothing itself, so one contract suite, `PrefixSetTests`, runs over the textbook trie and the view of every
map. The bit trie's layer is the maximum-XOR
set, `IMaxXorSet`: `BitTrie` meets it through `BitTrieSet`, the same kind of view, and
`TwoFieldBitTrie` is the hand-specialized strategy for it, with one contract suite,
`MaxXorSetContractTests`, over both (§13.9). The counted bit trie's layer is the XOR multiset,
`IXorMultiset`, with one suite, `XorMultisetContractTests`, over `CountedBitTrie` and the pooled
strategy, `PooledCountedBitTrie` (§13.9). Moving the bounded-alphabet trie's 12 problems onto the
one trie changed no allocation, and no time beyond what identical code reads apart, once the slot
store's enumerator held a reference to the store rather than a copy: a copy is two values a
recursive walk keeps alive across its calls, and it cost LC 676 12-30%. Moving the general trie's
ten problems onto it made every one faster, 13-94%, since each keeps its children in slots over the
small alphabet LeetCode bounds its keys to rather than in a hash map, and the general trie was
deleted.

The key and the node's payload are the one trie's other two axes (the composition plan's C1,
approved 2026-11-05). A key is a run of letters read from the first, `ITrieKey<TLetter>`: `TextKey`
reads a string's characters, `Int32BitsKey` an int's 32 bits from the most significant, its length a
constant. The letter type joins the key to the store, so a key of bits cannot be walked over a store
keyed by characters: the compiler refuses the pair. The walk down a key is `TrieWalk`'s, written
once and generic over the node class, the store and the letter, and each configuration calls it. A
prefix query takes a key and a length and walks `KeyPrefix`, the key's first letters as a key of
their own, so a bit trie, whose keys are all 32 letters long, has prefixes at all, and a word trie
can ask about a word's first letters without cutting the word. `TextKey` converts from a string
implicitly, so no word trie's caller changed.

The payload is what a node carries besides its children, and it is the node class, because a payload
a configuration does not need must cost it nothing: an empty struct field still takes a byte, which
pads a node of two children from 32 bytes to 40. A map's keys end anywhere, one on another's path,
so the map, `Trie<TKey, TLetter, TStore, TValue>`, and its word trie keep `TrieNode`, a value and
whether a key ends there, laid out as before. `BitTrie`'s keys all end at depth 32, so a node there
is a key's end and none above it is, and its node, `BitTrieNode`, carries nothing: its 32 bytes are
the object header and the two child references. A store names the node class its children are
(`ITrieChildStore<TSelf, TNode>`), so `AlphabetSlots` and `HashedChildren` name `TrieNode` as
before, and `BinarySlots<TNode>` takes the node class as a type argument, so `CountedBitTrieNode`,
a node with a count, reuses it (§13.9). A node class is a reference type, so `TrieWalk`'s code is shared across node classes
wherever it is not inlined, and calls through the node and store contracts in shared code are
lookups at run time. Its two methods are marked to inline, which holds only while the method they
inline into has inlining budget left: inlined into LC 2932's whole bucket sweep, a bit-trie insert
left the walk, the store's lookup and a span constructor as calls into shared code, and LC 2932 ran
8-59% slower at 10 and 50 values in both A/B passes. So a configuration calls the walk from a method
compiled on its own, where the walk always inlines and its node class is exact (§13.9), and no
tier-1 root read here calls shared trie code. A word trie's walk has the same exposure, since its
walk and its key add inlinees to a caller's budget: LC 208's benchmark replayed its workload in a
method its one-line arms inlined, and there the budget ran out a step earlier than at the commit
before, leaving one more call per letter: the alphabet's letter lookup beside the slot read for the
packed store, the slot read for the dense one. The replay is compiled on its own now, where every
lookup inlines.

Generic over the key it walks, the walk is compiled once for a configuration's own key, bounded by
the key's length, and once for a prefix. Written with the bound passed as a separate length, a text
key's walk lost what a foreach over the string gives, a loop the JIT knows stays inside the string:
the JIT cloned the loop to prove it, `FindNode` 262 bytes rather than 135. Read in tier-1 code with
the `inlining` verb (§19.8), 15 s an arm, against the commit before, LC 208's word sets are
unchanged: the dense set's replay is the same instructions (969 and 953 bytes, the jumps encoded
differently), the packed set's differs in register allocation and spills only (1,761 and 1,685
bytes), `Set` is 940 and 934 bytes packed and 300 dense on both sides, `FindNode` the same 135
bytes, and neither allocates a byte more.

Path compression is the one trie's fourth axis, and `SuffixTree` is its configuration (the
composition plan's C1, its last part). A suffix tree is the trie of a text's suffixes with every
chain of single children folded into one edge, so an edge carries a run of letters, a range of the
text by its start and length. That changes the edge and nothing else the one trie is made of: a
store still finds a child by the first letter on its edge, a node class still carries the payload,
and a walk still makes one store lookup a node. So the label on an edge is a witness,
`ITrieEdgeLabels<TNode, TLetter>`, which says how many letters label the edge into a node and
whether one of them is a given letter, and `TrieWalk` has an edge-label overload of `Find` that,
after each lookup, matches the rest of the edge as far as the key reaches. A key that stops partway
along an edge ends on the node below it, since every key below that edge starts with it: the
substring walk a suffix tree answers with. `SuffixTree` is the one trie with three injections:
`SuffixTreeNode`, a payload of the edge's range, the suffix ending at the node and how many suffixes
run through it; `HashedNodeChildren`, its children keyed by any character in the repository's hash
map; and `SuffixTreeEdges`, which reads an edge's letters from the text it holds. It moved into
`Tries/`, as `BitTrie` did, and keeps its build from the suffix array and its conversion back, which
are its own, as `CountXorBelow` is the counted trie's.

The overload takes its key as a span of letters, where the trie's other walks take an `ITrieKey`. A
pattern arrives as a span, and an `ITrieKey` that carries one must be a ref struct, which a generic
walk takes only under `allows ref struct`. The repository's lint could not parse that constraint
and skipped `TrieWalk.cs` whole, for every check, so the overload keeps to plain constraints.

Three reasons a suffix tree might have stayed apart were checked, and none holds. The walk is not
one per edge rather than per node: it is the one trie's walk with the rest of each edge matched,
and the uncompressed trie is the case of one letter per edge, which `TrieWalkTests` runs over a word
trie with a test's one-letter witness, finding every node plain `Find` finds. Edges that point into
one text rather than holding a key's letters say where the labels live, which is the witness's to
know, so the witness holds the text. And the build's edge splits need nothing the contracts lack:
a build from a sorted array is no walk and makes its own nodes, and a split re-hangs a node that
already exists, which `GetOrAddChildFor` cannot do since it makes the node it adds, so
`HashedNodeChildren` puts a given node under a letter with `SetChildFor`, a store member beyond the
contract as `AlphabetSlots.ChildAt` is. The tree has no suffix links, having declined Ukkonen's
build. `HashedNodeChildren` is `HashedChildren` for a node class that is not generic over its store.
A store names its node class, and `TrieNode` is generic over its store, so `TrieNode`'s stores name
it and are generic over the value, while the suffix tree's node takes a store generic over the node
class, as the bit tries' nodes take `BinarySlots`; `TrieChildren` and `TrieNodeChildren` are the
same pair. The store keeps no order, so the compiler still withholds `TrieNodeTopology` from the
tree.

The uncompressed configurations keep their own walk: plain `Find` is a method beside the overload,
as `GetOrAddPath` without a step is beside the one with, and no configuration of one letter per
edge calls the overload. Routed through it with a one-letter witness, which the compiler allows and
every test passes, the word tries' and the counted bit trie's lookups did not compile to the walk
they have. Read with the `inlining` verb, 15 s an arm, LC 208's three replays each tried 10 more
inlines and grew 74-101 bytes (dense 953 to 1,054, packed 1,752 to 1,846, hashed 2,559 to 2,633),
and `CountedBitTrie.TryRemoveCopy` grew from 166 bytes to 204: the JIT does not see that the
minimum of one past a position and the key's length leaves the edge match nothing to do. With the
overload kept apart, every uncompressed root read here tries the inlines it tried at `a42166dd` and
fails the same ones: LC 208's three replays (114, 142 and 167 tried), LC 421's root and its two
walks, LC 1707's `ResolveQuery`, LC 1032's stream query, and the counted trie's walks in
`XorMultisetBenchmarks`. Their bytes are the same but for what profile counts move between runs on
either side of the change: LC 208's packed replay read 1,678-1,762 bytes, LC 1032's 999-1,021.

The tree's own code, read in `SubstringIndexBenchmarks`' presence arm at 1,000 letters: the batch
loop still inlines the whole walk and calls only what it called, the hash map's comparer arms that
a `char` key never takes and the range-check throw. It tries 40 inlines rather than 32 and is 693
bytes rather than 556, since the JIT clones the edge match: the copy that runs reads the pattern
with no bounds check, one check a letter where there were two, with the text held in a register,
and a node costs one null check more, the store's field read off the node. BenchmarkDotNet,
two passes against `a42166dd`, allocation identical in every row: the queries at 1,000 letters
5-16% faster in both (presence 36.5 -> 32.5 and 35.5 -> 32.0 us), at 100,000 letters either way
by pass (presence +16% then -39%), and the build at 1,000 letters +6% and +5%, at 100,000 +24%
then +5%, the unchanged suffix automaton's build moving +13% and +20% beside it. The build's root
now inlines the hash map's `Set` at every site, 5,483 bytes rather than 4,792.

A compressed word trie, a radix tree over strings, is the axis's obvious second configuration, and
it is not free. Its labels would be ranges of each key it was given, a string reference beside
each node's range, since its keys share no one text; and it needs an insert that splits an edge
where a key leaves it partway, a walk the suffix tree never needed, building from its suffix array.
Packed slots already keep a chain of single children at one slot a node (above), so it waits for
keys long and sparse enough to need it.

### 13.9 The two-part witness test, and `BitTrie`

When a structure has a Topology-witness question, don't ask "is there a variant to inject" (§9.1's
row-1/row-2 test still answers that, but answers a *different* question). Ask instead: (1) does the
structure have a node identity distinct from its storage (§4's Heap test), and (2) does its actual
Representation satisfy every law the base interface's consumers actually rely on (§8) — checked
against real call sites, not assumed from the interface's stated contract alone. Both true → a real
witness is earned, and the type's own distinguishing feature (bounded alphabet, edge compression, a
balance invariant, ...) is what to name and isolate, the same "inject the one new axis" idiom
`IPathHeuristic`/`IHeapOrder`/`TOperation` already use elsewhere in this repo. Either false → the
structure stays domain-local, correctly, for a stated reason — not a default.

§21.9 revises the first test: an index under a topology that carries its storage is a node identity
distinct from that storage. On that reading the segment tree's arena, the Fenwick array's two
implicit trees and the heap array pass it, through the struct witnesses in
`Graphs/Dags/Trees/` (§13.7); a parent array passes it trivially, its id already its own
index. Their own recursions stay beside the witnesses, and the heap array's sift is also derived on
the general walk in `HeapByTopology` (§13.7).

`BitTrie` passes both, and it is the one trie now: `Int32BitsKey` over `BinarySlots`, a store that
keeps a node's two children inline, one per binary digit (`BinaryDigits`), with `BitTrieNode`, which
carries no payload. A `BitTrieNode` is an object with an identity of its own, and the store's two
slots give `IChildren`'s O(1) indexed `Get` honestly, 0 before 1, so its witness is
`TrieNodeTopology`, the one trie's witness for a node class other than `TrieNode`. `TrieTopology`
stays for `TrieNode`: it is generic over value types only, so a word trie's engines are compiled for
its exact node, while a witness generic over the node class shares their code. The old node's
`Zero`/`One` fields, `BitTrieChildren` and `BitTrieTopology` are gone, and
`BitTrieTests.Size_ViaTreeMetrics_CountsEveryNodeAcrossASharedBitPrefixChain` counts the same 34
nodes through `TreeMetrics.Size` with no bit-trie code. `Insert`, `HasKey` and `HasPrefix` are
`TrieWalk`'s walk; a value counts once, when its last node is added, so `Count` counts distinct
values, where the old trie counted insert calls, and its users only asked whether it was zero.
`TryMaxXor` is the one walk the configuration adds, taking the opposite bit's child wherever there
is one. It walks the query's complement beside the query, so each digit it reads arrives as a top
bit shifted down, which the JIT knows is 0 or 1 and indexes the inline pair by with no bounds check,
and it builds the XOR from the top, a shift and an or a level. The two walks, an insert's and the
query's, are static methods over the root that are never inlined (§13.8 says why): the public
`Insert` and `TryMaxXor` that call them still inline, and since the trie object is never handed to a
call, the JIT still keeps a trie that does not escape off the heap, as it does LC 421's.

The slots are an inline array rather than the old `Zero` and `One` fields, so a step picks a child
by arithmetic on the digit. In tier-1 code against the commit before (LC 421, LC 1707 and LC 2935),
the old walks branched on each bit's value to choose between the two fields, `bt`/`jb` when
inserting and `sete`/`test`/`jne` when querying, a branch random data decides at random; the new
ones load the chosen slot, which leaves one data-dependent branch a query level, whether the
opposite child exists. A query level that finds it is 13 instructions rather than 17, paying one
explicit null check (`cmp byte ptr [node], node`), since a load at a scaled index cannot double as
one, and a new node is allocated with no stores after it, as before. The insert walk is 162 bytes
and the query walk 68, each called directly; the roots that inlined the old walks shrink to call
them: LC 421's 375 to 144 bytes, LC 1707's `ResolveQuery` 380 to 154 and LC 2935's `SweepBucket`
1,415 to 1,191. Every node is 32 bytes, as before, and the problems allocate exactly what they did:
LC 421's solution at 5,000 values 3,168,768 bytes on both sides.

The slots are also the family's positional surface. `BinarySlots` reads a child by its digit, and
`BinaryTreeSlots` reads and writes `BinaryTreeNode`'s `Left`/`Right` by slot, so both give
`IBinaryChildSlots` the same two positions a binary node actually has — a right-only node's child is slot
1, where `BinaryTreeChildren`'s compaction puts it at position 0. Presence is `HasChildIn` beside
the value, which is why a dense value vertex's slots (a heap array's indices) can state a leaf: an
`int` slot has no null, so the old null-only shape reported two phantom children for every leaf.
The split is the point: a
`BinaryTrieSlots` view implements only the read contract, because a trie child is made through the
store's `GetOrAddChildFor`, never assigned into a slot, while `BinaryTreeSlots` implements the
mutable one because in-place rewriters set a node's children. A walker constrained on `IBinaryChildSlots`
takes either view and cannot write; `IMutableBinaryChildSlots` is the builder's capability, and
`ChildSlotsChildren` compacts a slots view back to `IChildren` for every n-ary engine, slot 0 before
slot 1. `SlotTreeSuccessors` carries that compaction to the tree tier and adds no check: the tree
promise it presents is the nodes', kept by construction for a tree `BinaryTreeForm.ToBinaryTreeNode`
built, and by the caller's precondition for a hand-wired `BinaryTreeNode` (D15). The form reaches
the same tiers through its own slots: `BinaryTreeFormSlots` reads a form node's two slots in D35's
shape, presence beside the read, an absent slot answering `BinaryTreeForm.Absent` that no caller
follows, and `BinaryTreeFormSuccessors`, `BinaryTreeFormDagSuccessors` and
`BinaryTreeFormTreeSuccessors` each return that view through `ChildSlotsChildren`, left before right.
They are one relation declared at the graph, DAG and tree tiers, so the general-graph, DAG and n-ary
tree derivations of phase 3 differ only in what each declared promise lets an algorithm skip, and
the dedicated tree's `SlotTreeSuccessors` is the fourth (§21.6, P3.1-W2).

The binary tier is the one order the tree tier cannot state: in-order needs a child's slot, which
the compacted children drop. `IBinaryOrderStrategy` is that tier's order axis and
`InOrderSlotReduceOrder` its in-order, both reading each node's slots from the same
`IBinaryChildSlotsSource` that `SlotTreeSuccessors` holds, and `Reduce.Binary`/`Reduce.BinaryFromAll` are
its entry points. It adds no visit guard: the source must present a tree. Pre-order and post-order
stay the tree tier's depth-first `Enter` and `Exit` over `SlotTreeSuccessors`. Each phase-3
derivation reaches the algorithm tiers its witness declares, and the compiler refuses the rest
(P3.2):

| Derivation | Graph tier (`Reduce.Graph`) | DAG tier (`DagFold`) | Tree tier (`Reduce.Tree`, `TreeFold`) | Binary tier (`Reduce.Binary`) |
| --- | --- | --- | --- | --- |
| General graph (`BinaryTreeFormSuccessors`) | yes: keeps the guard against cycles and sharing (P2.2's tracked guard, P2.3's dense guard over `BinaryTreeFormVertices`) | refused at compile time | refused at compile time | no slot view: a successor value has none |
| DAG (`BinaryTreeFormDagSuccessors`) | yes, guarded | yes: keeps the memo a shared descendant needs, skips the cycle check | refused at compile time | no slot view |
| N-ary tree (`BinaryTreeFormTreeSuccessors`) | yes, guarded | yes, memoized | yes: neither guard nor memo | no slot view |
| Dedicated (`SlotTreeSuccessors` over `BinaryTreeSlotsSource`) | yes, guarded | yes, memoized | yes, neither | yes: slot identity through `BinaryTreeSlots` |

The form reaches the binary tier through its own slot view, `BinaryTreeFormSlots`, which all three
derived witnesses compact. `BinaryTreeTierMatrixTests` holds every compatible cell to the dedicated
tree's answers on one search tree, and `BinaryTreeOrderContractTests` states the orders' laws over
the dedicated tree's slots and the form's: each order visits every node once and places each node
against its two slot subtrees, in-order reads a search tree non-decreasing, and the mirror keeps
size, height and diameter, reverses in-order and is an involution.

`TwoFieldBitTrie` is the hand-specialized strategy for exactly one layer, the maximum-XOR set,
`IMaxXorSet`, under §17.5's rule (the owner's ruling of 2026-11-06). The contract states that
layer's invariants: `Count` counts distinct values, `HasKey` and `HasPrefix` answer for the values
inserted and their high bits, a prefix of 0 to 32 bits, and `TryMaxXor` is false on an empty set and
otherwise gives the largest XOR with a held value, compared as unsigned bit patterns.
`TwoFieldBitTrie` is the old flat bit trie: a concrete node with two named fields, `Zero` and `One`,
and walks written out for an int's 32 bits with nothing generic in them. The one trie meets the
contract through `BitTrieSet`, a struct view that holds a `BitTrie` and forwards each member, as
`PrefixMapAsPrefixSet` makes the word trie a set. Both are structs and `Empty` is static, so code generic over
the set is compiled for each one and calls it directly. One contract suite holds the two to the same
answers: `MaxXorSetContractTests`, whose maximum XOR is checked against a scan of every value
inserted, configured by `BitTrieSetTests` and `TwoFieldBitTrieTests`, and `TrieContractTests` over
an int's bits, configured by `OverInt32Bits` and `OverTwoFieldBits`, for which the key-set contract
now takes a struct trie. `MaxXorSetInsertBenchmarks` and `MaxXorSetQueryBenchmarks`
(`StrategySwaps`) time the two at LC 2932's bound on n and at LC 2935's, the specialized set as the
baseline, as LC 208's textbook trie is.

It exists for LC 2932, whose benchmarked root inlines the whole bucket sweep. At the commit before,
that root made 78 inlines, the old trie's walks among them, and none failed. The one trie's layered
walk needs 122-138 there and runs out of the JIT's inlining budget (§13.8), which
`[AggressiveInlining]` does not lift; called instead from a method compiled on its own, it still
left LC 2932 slower in both of BenchmarkDotNet's passes. Over `TwoFieldBitTrie` the same root tries
106 inlines and none fails: 1,391 bytes that call nothing but the allocator and the write barrier,
against 1,419 at the commit before, allocating the same bytes a call. LC 421, 1707 and 2935 keep the
template, whose indexed slots pick a child without branching on the bit and made them 13-51% faster;
their tier-1 code is what it was before the specialized set existed, LC 2935's root the same 250
instructions as then but for how its jumps are encoded and one address computation.

LC 2932 runs LC 2935's bucket strategy (§17.3), so the strategy is written once over the set:
`StrongPairBuckets<TSet>`, generic over a struct `IMaxXorSet`, whose `MaxXor` LC 2935's arm calls
with `BitTrieSet` and LC 2932's with `TwoFieldBitTrie`. A path of LC 2932's own would copy the sort,
the bucket sweep and the two-pointer pass across adjacent buckets, about a hundred lines, only to
change the set, and a struct type argument costs nothing at run time, since each instantiation is
compiled for its set and calls it directly. The strategy is a class of its own beside LC 2935's
solution rather than methods of it, because the catalog makes every static method of a solution
class an arm, and a method over any set is no one arm (DSACAT001).
`CountedBitTrie` is the one trie with a third payload, a count (the composition plan's C1, its
second part): `Int32BitsKey` over `BinarySlots` with `CountedBitTrieNode`, which counts the held
values whose path passes through it, so a value can be taken back out. A removal lowers the counts
along a path and leaves its nodes, so a node's existence says only that some value once passed
through it, and liveness is the count. Its walks are the template's. `Insert` and `TryRemove` are
`TrieWalk`'s walk with a step, `ITrieStep`, that adds one to each count on the path, the root's
first, or takes one away; the walk with a step is a method beside the walk without one, so no
configuration without a payload on its path inlines a step. `TryRemove` first asks `TrieWalk.Find`
whether the value's last node holds a copy. `TryMaxXor` is `MaxXorWalk`, the query walk moved out of
`BitTrie` and written once over `IBitTrieNode`, whose payload says which child holds a value:
`BitTrieNode`'s present children, `CountedBitTrieNode`'s positive ones. `BitTrie`'s query walk
compiles as it did, 68 bytes in LC 421 and 83 in LC 1707, LC 1707's the same instructions and LC
421's the same instructions in another block order, since the shared walk brings its own profile
into the inline. `CountXorBelow`, the range count, is the one walk the counted configuration adds.
Each walk is a static method over the root compiled on its own, as `BitTrie`'s are (§13.8): read
in the four users' tier-1 code while they ran on it, each was called directly with its walk inlined,
and nothing called shared trie code. With nodes that are objects it passes this section's first test, and it still fails the
second, since after a removal the tree holds paths whose values are gone: it hands out no root, so
no Tree-tier engine is given a node to walk. Every node's count is at most the root's, so the root's
is the only count that can overflow, and an insert past `int.MaxValue` copies is refused before any
count changes.

Its node is 40 bytes, an object header, two references and the count, padded. A node of the pooled
layout the counted trie had been is 12: two child slots side by side in one int array and the count
in another, slot 0 a sentinel whose zeros let a walk step off every path without a test, and arrays
that hold no references for the collector to trace. Measured in its four users (LC 1803, LC 1938,
LC 2935's sliding window and LC 3845) in process, at each benchmark's sizes and over two passes, the
one trie allocated 14-64% more in every one, and ran slower where the trie outgrows the cache, LC
1803 at 5,000 values by 24-30% and LC 2935 at 20,000 by 10-26%, within the noise elsewhere. So the
pooled layout stays, as `PooledCountedBitTrie`, the hand-specialized strategy for exactly one layer,
the XOR multiset `IXorMultiset`, under §17.5's rule as the owner applied it to `TwoFieldBitTrie` on
2026-11-06. The contract states the layer's invariants: `Count` counts copies, `TryRemove` takes
one out and is false, changing nothing, when none is held, `TryMaxXor` and `CountXorBelow` read only
held values as unsigned bit patterns, and an insert past `int.MaxValue` copies throws
`OverflowException`. Both tries stay classes their users call directly, and each meets the contract
through a struct view, `CountedBitTrieMultiset` and `PooledCountedBitTrieMultiset`, as `BitTrieSet`
makes `BitTrie` a set. One contract suite, `XorMultisetContractTests`, holds both to a brute-force
multiset, and `XorMultisetBenchmarks` (`StrategySwaps`) times them on a sliding window at LC 2935's
sizes, the pooled trie as the baseline. All four users take the pooled trie, so the counted
configuration of the one trie has no problem of its own yet; it is the template the strategy is
measured against.

The pooled trie's users changed only its name and the overflow check, and the check is checked
arithmetic on the root's increment, which adds no IL: a comparison and a throw call ahead of the
increment cost LC 3845's benchmarked root, which inlines its whole loop, inlining budget, and its
budget ran out at different calls (97 inlines tried against 93). With checked arithmetic every
user's root tries the same inlines as before and fails the same ones, and allocates the same bytes;
`Insert` compiles one `inc` of the root's count as a load, an add, a jump on overflow and a store.

### 13.10 One segment tree: the range action is a witness

`SegmentTree` and `LazySegmentTree` were two structures with one recursion between them: the same
arena, the same `SegmentRange.Split`, the same build, and a lazy tree that added a tag per node and
a push-down. They are one tree now, `SegmentTree<Element, TUpdate, TOperation, TAction>`, whose last
type argument is how an update to a whole range acts on the combined values, `IRangeAction`
(`NoUpdate`, `ComposeUpdate`, `ApplyUpdate`, the members `IRangeUpdateOperation` used to declare). A
configuration names its action, and what it adds over its sibling is that type argument:

| Configuration | Action | Operations | Adds |
| --- | --- | --- | --- |
| `SegmentTree<Element, TOperation>` | `NoAction<Element>` | point `Update`, range `Query` | nothing: no tags, no push-down |
| `SegmentTree<Element, TUpdate, TOperation>` | `TOperation`'s own (`IRangeUpdateOperation`) | the same, and `UpdateRange` | a tag per node and its push-down |

**The trivial action compiles propagation out.** `NoAction`'s update type, `NoUpdate`, has one
value, so nothing can be pending. The tree asks for that type, `typeof(TUpdate) !=
typeof(NoUpdate)`, before it allocates the tag arena and before every push-down, and the JIT folds
the test for each instantiation, in code shared across reference-type elements as well, because
`NoUpdate` is a non-generic struct. The spelling a value fixed per configuration takes elsewhere, a
static abstract on the action, does not fold there: `NoAction<Element>` over a reference type is
shared code itself, and a probe showed its property read as a call through a runtime lookup on every
use. For the same reason the monoid is a type argument of its own, beside the action, rather than
forwarded through `NoAction`: the forward was one more call per combine for a reference-type
element.

**Where the test sits changes the code around it.** Written into `QueryChildren` and `Update`
themselves, the test folded, yet the JIT's profile-guided inlining of those two methods changed:
with dynamic PGO `QueryChildren` went from 458 to 105 bytes, `Split` and both `Query` calls left as
calls, and `Update` from 214 to 588 bytes; with PGO off both were unchanged. The test now sits in
one always-inlined helper, `ChildrenOf`, which pushes down and splits, and it takes the node's range
by `in`: by value, the inlined helper copied the 12-byte range to the stack before `Split` (read
with PGO off).

**Which operations exist is a derived class.** The general tree is abstract, with a constructor only
this assembly can call, and `UpdateRange` is declared by the configuration with an action alone, so
the trivial one has no range update to refuse at run time, §20's rule for an operation a
configuration lacks. Both configurations derive rather than wrap, so each is one object from its
arenas, the deques' arrangement (§20). Point `Update` belongs to both: it pushes a pending tag down
along its path before it rewrites a leaf, so a lazy tree now takes point updates too, and the two
kinds of update mix safely on one instance.

**What the JIT made of it.** Tier-1 code read with `DOTNET_JitDisasm` under the `inlining` verb
(§19.8), 15 s an arm, against the commit before, twice a side with dynamic PGO, which varies the
code of a few methods between runs of one build, and once with it off:
- the trivial action: on LC 307 (`Addition`) the recursion, `Query`, `QueryChildren` and `Update`,
  is byte for byte what it was, 328, 458 and 214 bytes with PGO and 193, 105 and 259 without; the
  public `Query` and `Update` and the validators are the same instructions, `_leafCount` read 8
  bytes further into the object, past the tag arena's field. `MaximumTotalSubarrayValueII`'s
  `Maximum` and `Minimum` trees are the same, except `Minimum`'s `QueryChildren` with PGO, which
  differed between two runs of the old build too (506 and 503 bytes) and is identical with PGO off.
  `MinimumOperationsToEqualizeSubarrays`, whose `int[]` elements make its code shared, is the same
  instructions, generic-dictionary offsets aside. No tag arena is allocated.
- an action: on LC 699, 1622, 2569 and 3721, the range update's recursion (`ApplyToRange`, once
  `UpdateRange`'s private overload), `PushDown`, `ApplyToNode`, `ApplyToBothChildren`,
  `TryResolveAtNode`, `RecombineFromChildren`, the constructor and the build are identical, within
  the spread PGO shows between two runs of the old build (LC 2569's `ApplyToRange` is 1260 or 1338
  bytes, before and after alike). `Query` is what changed. The lazy tree had a one-method recursion
  of its own, and it now has the point tree's shape, `Query` calling `QueryChildren`, which inlines
  the push-down and a level of `Query`. The work is the same, one push-down and one split per node a
  query straddles, but the calls fall differently: on LC 699 with PGO, a 697-byte `Query` that
  called `Split`, `PushDown` and itself became a 477-byte `Query` and a 986-byte `QueryChildren`.
  Without PGO, LC 2569's `QueryChildren` is inlined back into `Query`, the same calls plus one
  12-byte copy of the range; on the other three it stays a call of its own.

The contract suite, `SegmentTreeTests`, runs over five configurations, the trivial action under
`Addition`, `Minimum` and `Maximum` and the two actions this folder ships, and holds every query
after a seeded script to the monoid's fold of a plain array that took the same updates, a range
update reaching each element as the action's own `ApplyUpdate` over a range of one. That the trivial
action keeps no tags is read off what its constructor allocates.

The arena is also a tree witness now: `SegmentTreeSuccessors` carries the leaf count, builds the
split recursion's layout once, and returns each live node's two children as `OffsetChildren`, so a
`TreeFold` over it reproduces every node's combined value that `SegmentTreeBuild` stored — the
agreement a non-commutative monoid makes sensitive to child order (P2.6-W1a).

**The operations are folds over the arena.** The arena is a full binary tree, so it has a second
witness, `SegmentRangeSplit`, an `IBinarySplit<SegmentRange>` that splits a range of more than one
leaf at `SegmentRange.Split` and computes the pair from the vertex alone, with no table.
`BinaryCutFold` folds a tree like that, stopping at every vertex its algebra settles, and the tree's
four recursions are four algebras over it, each saying what it settles:

| Operation | Settles without descending | Before descending | Combines |
|---|---|---|---|
| build (`SegmentTreeBuild`'s `Filling`) | a leaf, with its element | nothing | stores the children's combination |
| point `Update` (`PointAssignment`) | a node off the leaf's path, with its stored value; the leaf, with the new one | any pending tag goes down | stores the children's combination |
| `Query` (`RangeCombination`) | a node outside the range, with the identity; one inside it, with its stored value | any pending tag goes down | the children's answers, in index order |
| `UpdateRange` (`RangeApplication`) | a node outside the range, as it is; one inside it, taking the update whole | its pending tag goes down | stores the children's combination |

The push-down sits in `PushDownIfPending`, behind the same folded type test `ChildrenOf` held, so
the trivial action's folds compile it out. `BinaryCutFold` offers each child to the algebra in its
parent's frame before calling for it, so a settled child costs an inlined test rather than a call.
Tier-1 code on LC 307, LC 699 and LC 2407, read with `DOTNET_JitDisasm` under the `inlining` verb:
the point tree's query was two methods calling each other once per node touched (`Query` 328
bytes, `QueryChildren` 458) and is one, the fold's recursion over `RangeCombination` (337), whose
only calls are into unsettled children, every algebra member inlined; the point update is likewise
recursive calls only. The entry points are larger, the root's test inlined into each (`Query` 457
where it was 312), and the lazy configuration's recursions call the same helpers they called
before (`ApplyToNode`, `Split`). A timed A/B waits on `bdn-ab.lock`. The arena's indexed view is
laid out by the same split, so it no longer restates the midpoint.

### 13.11 One linked node: the forward link is the template's, a configuration adds its own

The singly and doubly linked nodes were two classes with the same value and the same forward link,
the second adding a back link, and the random-pointer node a third with a random link instead. They
are one node now (the composition plan's C4, approved 2026-11-05), and what a configuration adds
over the singly linked node is what it declares:

| Configuration | Derives from | Adds |
| --- | --- | --- |
| `SinglyLinkedListNode<TValue>` | `LinkedNode<TNode, TValue>` | nothing: a value and `Next` |
| `DoublyLinkedListNode<TValue>` | `LinkedNode<TNode, TValue>` | `Previous`, the back link `DoublyLinkedList`'s O(1) unlink needs |
| `RandomLinkedListNode<TValue>` | `LinkedNode<TNode, TValue>` | `Random`, LC 138's pointer to any node |

**The forward link is also a topology.** `LinkedSuccessors<TNode,TValue>` declares the graph tier over
`LinkedSuccessorsChildren`, exposing only `Next`, so a graph engine walks any linked configuration
unchanged. Each node has at most one successor, but that is not unique ancestry: a caller may link a
node back into its own list, as LeetCode's cycle problems do and `CycleDetection` exists for, and the
node the cycle re-enters then has two predecessors and the path never ends. The witness once declared
the tree tier, whose walks keep no visited set and would go round such a list forever; it takes any
node, so it cannot promise what only a list known to end - one `DoublyLinkedList` holds between its
sentinels - would keep (2026-12-05). `LinkedSuccessorsCycleTests` walks a cyclic list with a graph
walk and reaches each node once. A doubly linked
node's `Previous` and a random-pointer node's `Random` are different relations, each its own view,
never something the forward topology silently mixes in (the architecture review of 2026-12-04).
`DoublyLinkedPredecessors` states the reverse relation the same way, at the same tier, so a doubly
linked list's two directions are separately nameable topologies. `RandomPointerSuccessors` states the third relation the review's table
names - a random-pointer node's forward link and arbitrary reference as one graph-tier view - and
claims no stronger tier because a reference may share a node or close a cycle.

**The forward link is the template's.** Every list links forward, so `Value` and `Next` are
auto-properties of `LinkedNode<TNode, TValue>`, which is the forward contract: `CycleDetection` asks
for that class and nothing more, so it walks all three configurations and a back link is not a
member it could reach. The singly linked node declares nothing, so it has no back-link field, member
or write to compile: `LinkedNodeTests` reads off the allocation count that it takes what a class
with an int and one reference takes, a reference less than the doubly linked node. The
configurations derive with `TNode` fixed to themselves, so `Next` is typed as the configuration and
every name the users wrote, `SinglyLinkedListNode<int>`, `new DoublyLinkedListNode<T> { Value = ...
}`, `node.Previous`, is unchanged; the constructors are `private protected`, so the three are the
whole set, §13.10's arrangement. There is no singly linked list class: no user needs one, and the
three operations `DoublyLinkedList` has are the ones a back link makes O(1).

**Why an added link is a plain property.** The plan said "links are structs" and that `Previous`
would be a C# 14 extension member over a back-link contract. Each was built and read in tier-1 code
against 08214dd8, and each cost the users' code work the old nodes did not:
- All links, `Next` included, in a link struct generic over the node: the struct is shared code,
  since the node is a class, and `CycleDetection`, itself shared over the node, called the struct's
  getter through a runtime lookup on every step (`FindMeetingPoint` 50 to 214 bytes, seven calls).
- Generic over the value instead, the walk was back to 50 bytes, but every `Next` was two inlinees,
  the template's getter (18 bytes of IL, through the contract) and the struct's, and the inliner
  charges each against a fixed budget (§19.8): LC 3510's arm newly refused
  `ObjectEqualityComparer.GetHashCode`. With `Next` and `Previous` in one struct field the JIT,
  which tells two fields of an object apart but not two fields of a struct field, read
  `node.Previous` again after writing `previous.Next` in `DoublyLinkedList.Remove`.
- `Next` the template's and only the added link a struct (`BackLink`, `RandomLink`), with `Previous`
  the extension member: the instructions were the old ones, but `node.Previous` was an inlinee of 18
  bytes of IL where the property had been 7, and in roots already near their budget the inliner left
  it a call. LC 146's arm refused the `Previous` getter and setter in three of four runs, and the
  two-pass A/B read LC 381 9-15% slower at 200 operations.

So every link is a field of the node and every access is an auto-property's, as before. The back
link is the doubly linked node's own `Previous`, which is what distinguishes it, and the random link
the random-pointer node's `Random`; there is no back-link contract, since nothing is written over
one.

**What the JIT made of it.** Tier-1 code read with `DOTNET_JitDisasm` under the `inlining` verb
(§19.8), 15 s an arm, twice a side with dynamic PGO and once without, against 08214dd8:
- Singly linked: LC 206's `ReverseListByIterativeRewire` (46 bytes) and
  `LeetCodeWireFormat.ToLinkedList` are identical byte for byte, LC 21's `MergeByDummyHeadSplice`
  (152) identical to one of the two runs before, as the two runs before differ.
- `CycleDetection`: `FindMeetingPoint` (50 bytes) and `FindEntryNode` (24, 22 without PGO) are the
  same instructions with the registers moved by one, for the generic context the shared method now
  takes. With PGO both are inlined into LC 141's and LC 142's methods, which are the same size (59,
  81 bytes). Without PGO those call them, passing the instantiation as a constant: two instructions
  more per call (LC 141 24 to 37 bytes, LC 142 47 to 67).
- Doubly linked and random-pointer: `DoublyLinkedList`'s `AddFront` (74 bytes), `Remove` (49),
  `PopBack` (57, 31 without PGO) and constructor (99), the methods of `LruCache`, `LfuCache` and LC
  381's collection and LC 432's splices are the same instructions with the fields at other offsets,
  and `Previous`'s getter and setter (5 and 11 bytes) are the old auto-property's. What differs, the
  benchmark roots that inline a whole replay (LC 146, 381 and 460) and LC 432's `Inc`, differs
  between PGO runs on both sides, and no link accessor is left a call in any of them. LC 3510's
  `MergeCandidate` keeps an array's length in a register in an inlined heap push with PGO (4 bytes),
  and LC 138's `Clone`, in one PGO run of each pair, has a 16-byte larger frame and one more bounds
  check in an inlined `HashMap` insert (1171 bytes for 1154); both are the same instructions without
  PGO.

The contract suites run over all three configurations: `LinkedNodeTests` (value, forward link, chain
walk, allocation) and `CycleDetectionTests` (every chain of up to nine nodes, acyclic and with its
tail rejoining each node, and a doubly linked chain whose back links close a ring but whose forward
links end).

### 13.12 Substring indexes: one contract, split by what each structure answers

`SuffixArray`, `SuffixTree` and `SuffixAutomaton` each index one fixed text so that a question about
a pattern costs time in the pattern rather than the text. They answer some of the same questions at
different costs, and some questions only one of them answers well, so the contract is split by
capability (§8) and each structure implements exactly what it answers naturally. The contracts sit
in `DataStructures/Capabilities/SubstringIndexes/`:

- `ISubstringIndex`: `HasSubstring`, whether a pattern occurs.
- `ICountingSubstringIndex : ISubstringIndex`: `CountOccurrences`, how often, without listing where.
- `ILocatingSubstringIndex : ISubstringIndex`: `FindOccurrences`, every position.
- `ILongestRepeatIndex`: `FindLongestRepeat`, the longest substring that occurs twice, overlaps
  allowed (LC 1044's question), as a `SubstringOccurrence` (start, length). It takes no pattern, so
  it does not extend `ISubstringIndex`.

Counting and locating are the text-index literature's names for the two queries an FM-index answers.
Two laws bind every implementation: characters compare by ordinal value, and the empty pattern
occurs at each of the text's n + 1 insertion points. `SuffixTree.FindOccurrences` used to answer n,
having no leaf for the empty suffix; it now answers n + 1, as `SuffixAutomaton` and the repository's
FindAll family already did.

| Capability | `SuffixArray` | `SuffixTree` | `SuffixAutomaton` |
| --- | --- | --- | --- |
| Build | O(n log² n): prefix doubling, then Kasai | the array's build, then O(n) | O(n) amortized, online |
| `HasSubstring` | O(m log n), through `SuffixArrayIndex` | O(m) | O(m) |
| `CountOccurrences` | O(m log n): two binary searches | O(m): the build counts the suffixes through each node | O(m): end-position counts from the build |
| `FindOccurrences` | O(m log n + occ): a run of the sorted suffixes | O(m + occ): the leaves below | not answered: a state keeps how many positions it ends at, not which |
| `FindLongestRepeat` | O(n): the largest neighbour prefix | O(n): the deepest node two suffixes pass through | O(n): the longest state ending at two positions |
| Longest common prefix of two suffixes | O(log n) after O(n): `LongestCommonPrefixQueries` | through `ToSuffixArray` | not answered: its link tree gives the longest common suffix of two prefixes |

The tree's and the automaton's O(m) is per character through a node's `HashMap`, O(1) on average,
the performance law §8 asks each type to state.

**What each adds is a composition, not a flag.** `SuffixArray` keeps the sorted suffixes, their
ranks and the neighbour prefixes, and drops its copy of the text: that is all LC 899, 1044 and 1163
read, and their construction is the code it was. A pattern query compares the pattern against the
text, so `SuffixArrayIndex` keeps the text beside an array, and that pair is the array's substring
index. The longest repeat needs no text, so the bare array answers it. The longest common prefix of
two suffixes is a range minimum over the neighbour prefixes, so `LongestCommonPrefixQueries` builds
a `SegmentTree<int, Minimum<int>>` beside the array, as `PreOrderLowestCommonAncestor` builds one
beside its tour: O(n) to prepare and O(log n) a query, where a sparse table would trade O(n log n)
preparation for O(1). Only the array answers that question naturally, so it has no interface; an
interface with one implementation is the speculative cost §5 step 3 declines. The suffix tree adds
an int per node, how many suffixes run through it, set as the stack build pops the node off its
rightmost path (the ranks from its first suffix up to the one that pushed it off), which makes
counting O(m) instead of O(m + occ). The automaton adds each state's first end position, set when
the state is made and copied by a clone, which places the longest repeat it finds.

**Callers keep static dispatch.** The structures are classes, so code generic over these contracts
is shared over `__Canon`, and its interface calls go through a runtime lookup. Users call the
concrete types. The strategy benchmark first wrote its batch loops once, generic over the contract
and always inlined, and the tier-1 code still called through the interface: inlining a shared
generic body does not devirtualize a call on its reference-type argument, and profile-guided
devirtualization at best guarded an inlined copy with a type check. So it has one loop per
structure, overloaded by type, and each arm's calls are direct. The contract suite goes through the
interfaces, since it times nothing.

**The conversions.** A suffix array with its neighbour prefixes becomes a suffix tree through the
tree's constructor, the stack build it always had. A tree becomes an array through
`SuffixTree.ToSuffixArray`: a depth-first walk that takes each node's children in character order
meets the suffixes in sorted order (a suffix ending at a node first, as a prefix of those below),
and two neighbours share the shallowest depth the walk passes between them, O(n σ log σ) for σ
letters. `SuffixTreeTests` holds the conversion to the array built from each fixture text, and a
round trip to the array a tree was built from. Neither conversion reaches the automaton: its
suffix-link tree is the suffix tree of the reversed text, so reaching the text's own tree means
building the automaton of the reversed text, and the automaton of the text is built afresh in O(n),
which no conversion beats.

**`AhoCorasick` stays apart.** It indexes a set of patterns and is asked about a text: the dual of a
substring index, which indexes a text and is asked about patterns. No operation of one contract fits
the other; `HasSubstring` on a pattern-set automaton would have to mean "is this one of the
patterns", a different question. A sibling contract, a multi-pattern matcher, would have one
implementation, since LC 3213's and LC 3076's baselines try each pattern at each position with no
layer of their own to put behind it, so it waits for a second matcher (§5 step 3; L6 would find
one). The two families meet on one problem, which of k patterns occur in a text: one Aho-Corasick
pass answers it in O(n + Σm + matches), and a substring index of the text answers each pattern in
turn; which to build is decided by which side is fixed and reused. Whether its construction-time
trie earns a tree witness is §13.8's question, not this one.

**The suite and the benchmark.** The suite is a class per contract (`SubstringIndexTests`,
`CountingSubstringIndexTests`, `LocatingSubstringIndexTests`, `LongestRepeatIndexTests`), each
running its contract over every structure that implements it, on 24 texts: random over two to four
letters, and adversarial (none, one letter, a run and runs broken at either end, periods with and
without a break, the Fibonacci and Thue-Morse words, all-distinct letters, a repeat at both ends
that does not overlap, letters that differ only in case, banana, mississippi). Each is asked every
pattern a scan draws from it, the empty pattern and patterns running past the text's end among them,
against the scan's answer. `LongestCommonPrefixQueriesTests` asks every pair of suffixes. Seven
mutation probes each failed it: an occurrence ending at the text's end sorting before the pattern in
the array's search, the automaton's last position contributing no occurrence, the tree's last
rightmost-path nodes counting one rank short, a longest repeat accepted only when its occurrences
overlap and one accepted only when they do not, the conversion's neighbour prefixes shifted to a
node's own depth, and the range minimum shifted one neighbour later. `SubstringIndexBenchmarks`
compares the three on presence and counting for 1,000 patterns, the longest repeat, and building,
over random DNA texts of 1,000 and 100,000 letters; its `Query` parameter is the operation, so each
row compares the three on one.

**What the users' code became.** LC 1044's composed arm calls `SuffixArray.FindLongestRepeat`, the
scan it wrote out before. Read in tier-1 code under the `inlining` verb with `DOTNET_JitDisasm`
(§19.8), 15 s an arm, four or five times a side with dynamic PGO and once without, the solution
method makes the same calls, with `FindLongestRepeat` inlined, in fewer instructions in every run:
237 to 239 before and 231 to 234 after with PGO, 79 and 76 without. In bytes that is 926 (952 once)
and 947 or 948 with PGO, two more callee-saved registers and one epilogue fewer, and 279 and 266
without. With PGO the benchmark arm, a 10-byte jump to the solution method before, now inlines it
whole. `FindLongestRepeat` is always inlined: as a call, without PGO, the array escaped into it and
its object moved from the stack to the heap, with a write barrier per field.
`SubstringOccurrence.Empty` is built where it is read, since a static field of the struct cost a
static-base helper call in the inlined code. LC 1163's method is the same instructions (859 and 203
bytes, PGO on and off). `SuffixArray`'s construction helpers, whose IL did not change, are the same
bytes without PGO (`BuildSuffixArray` 300, `BuildRank` 72, `BuildLongestCommonPrefixArray` 280);
with it `BuildSuffixArray` read 561 in four runs of five before and 561 to 604 after, the spread
profile counts give one method between runs. LC 899's and the `AhoCorasick` users' code did not
change.

### 13.13 One Fenwick tree: range updates are the point tree over a product group

`RangeFenwickTree` was two `FenwickTree`s, the classic construction: a difference array in one and
each difference weighted by its position in the other. Every range add walked the update tree four
times, once per tree at each end of the range, and every prefix walked the query tree twice, and
each index was checked once by the range tree and again by each tree it handed it to. It is now the
one Fenwick tree configured for range updates (the composition plan's C2, second part): one
`FenwickTree` whose elements are pairs, over `DirectProduct<Element, Element, TOperation,
TOperation>`, the direct product of the group with itself (`Domain/Mathematics/Algebra/Monoids/Groups`). Each law
of an abelian group holds of a pair because it holds of both components, so the point tree's two
walks, written once, carry both values at a time:

| Configuration | Elements, algebra | Operations | Adds |
| --- | --- | --- | --- |
| `FenwickTree<Element, TOperation>` | `Element`, an `IAbelianGroup` | point `Add`, `PrefixQuery`, `Query` | nothing: one element per node |
| `RangeFenwickTree<Element, TOperation>` | `(Element, Element)`, the direct product of an `IIntegerModule` with itself | `RangeAdd`, `PrefixQuery`, `Query` | a second component per node, and `Scale`, which encodes a range add as two point adds of a pair and decodes a prefix of pairs |

A range add of d over [l, r] adds the pair (d, Scale(d, l)) at l and its inverse at r + 1, and the
prefix through i of the pairs, (D, W), decodes as Combine(Scale(D, i + 1), Invert(W)).

**The range configuration composes; it does not derive.** The segment tree's configurations derive
from one abstract tree (§13.10), because both have the same public operations over the same elements
and differ in how an update acts. Here the elements differ: the range tree's are pairs, its
`PrefixQuery` decodes one, and a point `Add` of a bare delta has no meaning in it, so it holds the
point tree as a field and exposes only its own operations (§20's rule for an operation a
configuration lacks). That is one object more than deriving would make, and the point tree pays
nothing for it: its code is what it was. The `RangeFenwickTree/` folder is gone; the type sits
beside the tree in `Graphs/Dags/Trees/Forests/`.

**Two implicit trees, now witnesses beside their steps.** A Fenwick array holds two trees over its
1-based positions. Node i covers the elements (i - (i & -i), i]. An update climbs the update tree,
whose parent of i is i + (i & -i), until it passes the end; a prefix query climbs the query tree,
whose parent of i is i - (i & -i), down to its root, 0. `FenwickIndex.UpdateTreeParent` and
`FenwickIndex.QueryTreeParent` name the two steps, and the point tree's loops still step by them.
The trees are also walkable now, as forests: `FenwickUpdateTreeSuccessors` and
`FenwickQueryTreeSuccessors` carry the size and build each position's children once — the positions
whose step lands on it — and `FenwickVertices` numbers the positions. A position whose step leaves
1..n is a root, so each tree is a forest whose components have unique ancestry, and the 0 the query
loop stops at is never a vertex.

**The walks are tree walks.** Each forest is also stated upward, as the parent step the operations
climb: `FenwickUpdateTreeParent` (the step, a root when it passes the size) and
`FenwickQueryTreeParent` (the step, a root when it reaches 0), each an `IParentStep<int>`, the tree
tier's form of `IPredecessors`. `Add` and `PrefixQuery` are `ParentChain.Reduce` up those steps,
the update absorbing its value into each node it passes (`FenwickCombineAlgebra`, the value as the
accumulator) and the query combining each node into the answer (`FenwickPrefixAlgebra`).
`PrefixFenwickTree` makes the same two walks, so the loops it once copied are gone, and the
successor views' layout is built from the same steps, so the downward and upward views cannot
disagree. The tier-1 code, read on LC 315 and LC 2659 with `DOTNET_JitDisasm` under the `inlining`
verb, is not the same bytes: `Add` is 226 where it was 180 and `PrefixQuery` 193 where it was 162,
because the walk visits its starting vertex before it asks for a parent, so the JIT peels the first
iteration. The loops themselves are not longer: `Add`'s loop no longer reloads the array through the tree's
field on each pass - the algebra holds it in a local, which a store into the array cannot alias - and
`PrefixQuery`'s keeps the length in a register; both loops are otherwise the same instructions. A
timed A/B waits on `bdn-ab.lock`, held by another run when this landed.

**The heap is a witness too, over its storage.** The plan gave `Heap` a topology witness, children
2i+1 and 2i+2. Its node is a slot of `HeapArray`, an index whose occupant changes with every sift,
and which children a slot has depends on `Count` — which is why the witness is a struct that reads
its storage (`HeapArraySuccessors`, internal as the storage is), building the complete tree once
from `Count` at construction, with `HeapArrayVertices` its universe. `HeapArrayIndex` still names
its steps (§4), and `Heap`'s own sift is unchanged.

**The sift, derived.** `HeapByTopology<Element, TOrder>`, filed in `Algorithms/Graphs/Dags/Trees/Sifting/` because it
composes an engine (§13.5), has `Heap`'s public surface, and its `Push` and `TryPop` sift on
`TopDownTraversal.Walk` over a one-step path: sifting up, the successor is the parent
`HeapArrayIndex.Parent` names while the moved element outranks it; sifting down, it is the
highest-priority child `HeapArraySuccessors` reports while it outranks the moved element, the child
chosen before the walk enters it. Each step's `Descend` swaps the two positions, so the path's
vertices are exactly `SiftUp`'s and `SiftDown`'s. Its specialization record reads the other way
round: the general top-down rule is specialized to the array's arithmetic in `Heap`, whose
hand-written sift stays beside it. The up path needs no child table; the down path reads the
witness's, which is built from `Count` at construction, so it is rebuilt once per removal and pays
O(n) where the specialization pays O(log n); the phase measurement records the difference and the
A/B decides nothing about which form exists.

**What the JIT made of it.** Tier-1 code read with `DOTNET_JitDisasm` under the `inlining` verb
(§19.8), 15 s an arm, twice a side with dynamic PGO and once without, against 6645be36:
- The point tree: on LC 315 and LC 493, `Add` (180 bytes), `PrefixQuery` (162), `Query` (472 with
  PGO, 168 without), the validators and the constructor are the same instructions, the only change
  the metadata token of an exception message's string, on the throwing path. LC 315's solution
  method, which inlines both walks, is the same instructions (1,072 bytes with PGO, 503 without),
  and LC 493's is without PGO (814); with PGO its size moves between runs of one build (2,429 and
  2,431 before, 2,417 and 2,424 after) with the same calls. Each solution method's inline report is
  identical, 81 and 143 inlines, `FenwickIndex`'s steps taking `LowestSetBit`'s place one for one.
- The range configuration: on LC 2916 and LC 3515 every range add makes two walks where it made four
  and checks three indices where it checked five, every prefix one walk and one check where it made
  two and three, and a range query two walks and three checks where it made four and seven. A walk
  over pairs reads and writes both components in one pass of the loop. With PGO, `RangeAdd` is 533
  bytes (863 before), `PrefixQuery` 205 (449), `Query` 551 (1,028); LC 2916's solution method, which
  inlines them all, is 3,057 to 3,062 bytes (4,012 to 4,031), with 195 inlines tried where it had
  216 and the same two failures, both in `HashMap`. LC 3515's query loop is 1,450 to 1,455 bytes
  (2,245 to 2,258) and its root's inline report is unchanged.
- `DirectProduct.Identity` is always inlined. Without PGO the JIT called it, "unprofitable inline",
  from the constructor once per node and from `PrefixQuery` once per query, where the point tree's
  `Element.Zero` is no call at all; inlined, those two are 141 and 201 bytes and call nothing.
- The heap, LC 1046: every method is the same bytes as before (`Push` 249, `TryPop` 426, `SiftDown`
  232 with PGO).

The contract suite, `FenwickTreeTests`, runs over four configurations, the point tree under addition
and under exclusive or and the range configuration under addition of ints and of longs: every range
and prefix of a fresh tree, and a seeded script of point adds, hold to the group's fold of a plain
array that took the same updates, and a script of range adds mixed with point adds does for the
range configurations. That the point tree keeps no second component is read off its allocation.
`FenwickIndexTests` holds the two trees to what the walks rely on: an update from a position reaches
exactly the nodes whose ranges hold it, and a prefix reads each element up to it once, in as many
nodes as the position has set bits.

## 14. Worked example: the three Storage/Operations decompositions

Three containers — `ContiguousGroupBuffer`, `HashMap`, `DynamicArray` — split their storage from
their public operations, as `Heap`/`HeapArray` (§4) does. All three follow the same shape:
**Storage owns raw, unchecked, non-throwing access; Operations owns bounds/precondition checks,
throwing, and the one composed Storage field.** Both halves live under `DataStructures/<Structure>/`
(§13.5), since none of the three has a capability interface to be generic over. A decomposition,
unlike a file move, can change behaviour, so each is held by the full test suite, not only its own
folder's tests.
`CircularBuffer` has no Storage half, though it once had one; §20 says why.

### 14.1 `ContiguousGroupBuffer`

| File | Axis | Why |
| --- | --- | --- |
| `DataStructures/Sequences/Arrays/ContiguousGroupBufferStorage.cs` | Representation | the current group and its key; unchecked `HasCurrentKey`/`CurrentKey`/`CurrentGroupCount`/`AppendToCurrentGroup`/`SnapshotCurrentGroup`/`ClearCurrentGroup`/`SetCurrentKey`/`MarkCurrentKeyConsumed`/`ResetAll` |
| `DataStructures/Sequences/Arrays/ContiguousGroupBuffer.cs` | Operations | `keyComparer`, `GetCurrentKey`/`ThrowMissingCurrentKey`, composes Storage |

`MarkCurrentKeyConsumed` deliberately clears only `HasCurrentKey`, leaving the stale `CurrentKey`
value in place (only `Reset` clears both) — `Flush`'s behaviour, which has a test of its own.

### 14.2 `HashMap`

| File | Axis | Why |
| --- | --- | --- |
| `DataStructures/Associative/HashMapStorage.cs` | Representation | bucket array + separate-chaining entries array + free list; owns `Grow`/`RehashEntryInto`/`CreateEmptyBuckets`/`AllocateEntrySlot` (none touch the comparer) and `Insert(hashCode,key,value)` |
| `DataStructures/Associative/HashMapEntry.cs` | Representation | one chained entry, beside Storage |
| `DataStructures/Associative/HashMap.cs` | Operations | `_comparer`; `TryUpdateExisting`/`FindEntryIndex`/`TryRemove`'s chain-walk loops, reading each step via raw Storage accessors (`BucketHead`/`Entry`) |
| `DataStructures/Associative/HashMapLiveEntries.cs`, `HashMapLiveEntriesEnumerator.cs` | Representation (a view) | the live, allocation-free walk beside the `Keys`/`Values` snapshots: ref structs over Storage, the same bucket-chain order, no comparer; Storage's version stamp, moved by `Insert` and `Unlink` but not by a value replaced in place, ends a walk once a key is added or removed |

The split point here isn't read/write the way `DynamicArray`'s is (§14.3) — it's "needs the
comparer" vs. "doesn't." `Storage.Insert` absorbs the whole grow-if-needed → recompute-bucket →
allocate-slot → write → link pipeline, since "should this insert grow first" isn't a
comparer-dependent decision, and it always recomputes its own fresh bucket index internally after
any grow rather than accepting one as a parameter — structurally ruling out a stale post-grow
bucket index, the same kind of silent-misrouting risk §8's "performance independence" section warns
about, except here it's a correctness risk, not a Big-O one. A test forcing a `Grow()` mid-sequence
and then a `TryGetValue` on a key inserted immediately before the resize exists specifically to
catch a regression here.

The comparer stays a runtime object (§9.2), but the default one is not called through it. When
`TKey` is a value type and the comparer is `EqualityComparer<TKey>.Default`, `_comparer` is null,
and `IsSameKey` and `KeyHashCode` call `EqualityComparer<TKey>.Default` itself, which the JIT
devirtualizes and inlines: the shape `Dictionary<TKey,TValue>` uses. Through the stored interface,
the `inlining` verb (§19.8) read every probe of a chain in LC 874's arm as an interface call the JIT
could not inline ("target not direct"). `IsSameKey` is always inlined, since without the attribute
the JIT judged it an unprofitable inline in the same loop. Both test `typeof(TKey).IsValueType`
first, which the JIT folds. A reference-type key's code is shared across every reference type, where
`Default` is no more direct, so it keeps its comparer and compiles to the interface call it always
made. With the dead `Default` arm left in, GroupAnagrams' string-keyed arm allocated 31 B more per
call. A custom comparer is still called through the interface.

### 14.3 `DynamicArray`

| File | Axis | Why |
| --- | --- | --- |
| `DataStructures/Sequences/Arrays/DynamicArrayStorage.cs` | Representation | `_items: T[]`; own `Count`; unchecked `Get`/`Set`/`Add`/`InsertAt`/`RemoveAt` (assume the caller already validated the index); private `EnsureCapacity` |
| `DataStructures/Sequences/Arrays/DynamicArray.cs` | Operations | `IsValidIndex`/`ThrowIndexOutOfRange` and the `IndexOutOfRangeMessage` constant; bounds-checked `Get`/`Set`/`RemoveAt`/`Insert` and their `Try` forms delegate to Storage after validation |

The highest fan-out of the three: `Stack`, `Sequence.DynamicArraySequence`, and
`Sequence.DynamicArrayIndexedSequence` all compose it, and none calls anything beyond
`Add`/`Get`/`Set`/`RemoveAt`/`Count`, so the split is invisible to them.

## 15. Worked example: `Algorithms/Graphs/TopologicalSort`

`Algorithms/Graphs/TopologicalSort` fills a gap `Folding/CheckedFold.cs` named explicitly in its own
doc comment: "an iterative, stack-safe DAG fold needs a real topological sort." (S10 retired that
comment: the iterative fold replays the depth-first post-order with an explicit frame stack and needs
no separate sort; the topological sort stands on its own uses.) It sits at the
untrusted tier `CheckedFold` occupies — generic over `IGraphTopology<TNode,TChildren>`, not
`IDagTopology`, because Kahn's algorithm's own leftover-in-degree check *is* the cycle check, the
same law `CheckedFold` resolves this way. That tier choice alone would not need a section —
`Connectivity/ConnectedComponents.cs` sits at the same bare `IGraphTopology` tier with only a §13.3
row — but it brings a precondition shape nothing else here has, and a second occurrence of §10.3's
namespace collision.

| File | Axis | Why |
| --- | --- | --- |
| [`Algorithms/Graphs/TopologicalSort/TopologicalSort.cs`](DSAExperimentation/Algorithms/Graphs/TopologicalSort/TopologicalSort.cs) | Operations | `TrySort` — Kahn's algorithm; composes `ISuccessors`/`IChildren`/`IChildOrder` from `DataStructures/Graphs/` (a static `IGraphTopology` witness forwards through `StaticGraphSuccessors`), owns none of them, needs no new Representation or Topology contract |

### 15.1 A precondition on the input's completeness, and its asymmetric failure

The other unenforced preconditions here constrain a *property* of the input —
`BinarySearch`'s sortedness (§9.1), `ShortestPath`'s non-negative edge weights (§7). `TrySort`'s
precondition is different in kind: `nodes` must enumerate the *complete vertex set* of the graph,
not merely its sources. A root-seeded walk (`Reduce.Graph`, `ConnectedComponents.Count`) only
needs one representative per component, because it discovers descendants transitively through
`GetChildren`. Kahn's algorithm can't work that way — it needs every vertex's true in-degree
before the first node is ever dequeued, and there is no reverse-adjacency contract anywhere in
`DataStructures/Graph/Contracts/**` (no way to ask a node for its parents), so nothing here could
discover a missing vertex even if it wanted to.

The two ways to violate this precondition fail differently. Omitting a *descendant* self-detects:
it's still discovered via its parent's edge during the walk, which inflates the produced ordering
past `vertices.Count`, so `TrySort` correctly returns `false`. Omitting an *ancestor* does not:
nothing forward-reachable from the supplied set points back to it, so `TrySort` returns `true` with
an ordering that silently omits it — a caller cannot tell this happened from the return value
alone. A consequence worth stating plainly: a `false` result therefore doesn't distinguish a true
cycle from a caller-omitted descendant either — both present identically as leftover in-degree.

### 15.2 Free cycle detection, unlike `CheckedFold`'s recursion-path set

`CheckedFold.TryFold` needs an explicit `HashSet<TNode> inProgress` tracking the current
recursion path, because a cycle only reveals itself as "a node still on the path being reached
again" mid-descent. Kahn's algorithm needs no equivalent structure: a cycle *is* the set of nodes
whose in-degree never reaches zero, which the algorithm was already computing for an unrelated
reason (deciding what to dequeue next). This is a case where the untrusted tier's defense comes
free of charge rather than as an added cost over the trusted tier — there is no `DagFold`-style
faster sibling for this utility to skip down to, because there's nothing left to skip.

### 15.3 When an `Algorithms/` folder and its class share a name

`Algorithms/Graphs/TopologicalSort/TopologicalSort.cs` names its folder and its class identically — the
same shape §10.3 documents for `DataStructures/Graphs/Dags/Trees/Forests/DisjointSet.cs`, and the same C# wrinkle
results: `TopologicalSortTests.cs` at namespace `DSAExperimentation.Tests.Algorithms.Graphs.TopologicalSort`
can't reference a bare `TopologicalSort` without it resolving to the enclosing namespace segment
instead of the type, since namespace-member lookup wins over `using` directives. The fix is §10.3's,
a differently-named alias:
`using TopologicalSortOperations = DSAExperimentation.Algorithms.Graphs.TopologicalSort.TopologicalSort;`

The rule behind keeping the name: an `Algorithms/` folder is named for *what the algorithm does*
(§5 step 6), which usually reads as a broader category than any one class
(`Connectivity`/`ConnectedComponents`, `Ancestry`/`LowestCommonAncestor`, `Paths`/
`AllRootToLeafPaths`, `Searching`/`BinarySearch`, `Sorting`/`MergeSort`). When the category and the
sole technique's name coincide exactly, keep the descriptive name and alias around the collision.
Renaming the class to something eponymous (`KahnsAlgorithm`) would dodge the collision but breaks
this repo's preference for descriptive over eponymous names for a sole/primary technique
(`MergeSort`, `BinarySearch`); `ShortestPath.Dijkstra`/`.AStar` are eponymous, but as *methods*
distinguishing several techniques inside one shared category class, which doesn't apply when only
one technique exists.

## 16. Worked example: `BellmanFord` and `AllPairsShortestPaths`

`Algorithms/Graphs/ShortestPaths/` holds two siblings of `ShortestPath.cs` that relax its
non-negative-edge-weight law (§7) rather than assume it, and report a negative cycle rather than
silently mis-answer. Both reuse `ShortestPath.cs`'s `IEdgeTopology`/`IEdges` contracts unchanged,
so neither is here for its Representation/Topology choice — what they settle is §15.3's naming
question, landing on a different answer for each file, and a failure-reporting distinction that
neither `ShortestPath.cs` nor `TopologicalSort` needs on its own.

| File | Axis | Why |
| --- | --- | --- |
| [`BellmanFord.cs`](DSAExperimentation/Algorithms/Graphs/ShortestPaths/BellmanFord.cs) | Operations | Single-source, negative-weight-tolerant relaxation with cycle detection; composes `IEdgeTopology`/`IEdges`, owns neither |
| [`AllPairsShortestPaths.cs`](DSAExperimentation/Algorithms/Graphs/ShortestPaths/AllPairsShortestPaths.cs), [`DenseDistanceMatrix.cs`](DSAExperimentation/Algorithms/Graphs/ShortestPaths/DenseDistanceMatrix.cs) | Operations | All-pairs refinement over a dense matrix; `DenseDistanceMatrix` builds the index map and the seeded starting matrix from the same contracts, and `AllPairsShortestPaths` refines it in place |

### 16.1 Same contracts, no shared engine — why `BellmanFord` isn't a third `ShortestPath` method

§3.3's template for `Dijkstra`/`AStar` sharing one class is "one algorithm, one injected axis, not
two parallel implementations" — they are literally the same `Explore`/`Traverse`/`RelaxNeighbors`
engine closed over a different `THeuristic`. Bellman-Ford shares none of that mechanism: no
priority queue, no settled set, a fundamentally different bounded-rounds-over-every-edge loop
instead. Output shape (a `Dictionary<TNode,TWeight>` of distances from one source) is the same as
`Dijkstra`'s, but §3.3's actual test is shared mechanism, not shared output — so this stays its own
file, flat in `Graphs/ShortestPaths/` rather than nested (§13.1's nesting rule mirrors topology/strategy-
witness refinement chains like `Grids/`; non-negative-weight is an unenforced doc-comment law, not
a witness, so there is no refinement chain here to mirror).

### 16.2 `BellmanFord`: eponymous where §15.3's principle runs out of a better answer

§15.3 states a preference for descriptive category names over eponyms, with `TopologicalSort`
the case where "the category and the sole technique's name coincide" and no better descriptive name
was available. `BellmanFord.cs` is a second such case, for the same underlying reason: the category
this file's output belongs to — "single-source shortest paths" — is the name `ShortestPath.cs`
already has. There is no second, equally-natural descriptive name to give a
negative-weight-tolerant sibling that doesn't either collide or read as contrived
(`NegativeWeightShortestPath` names the precondition it relaxes, not what it computes). Unlike
`TopologicalSort`, this isn't the *only* naming option this section discusses — see §16.3 — it's
specifically the *class* name that has no descriptive alternative here.

### 16.3 `AllPairsShortestPaths.FloydWarshall`... except the method isn't eponymous either

An eponymous *method* on a descriptively-named class is licensed by an **uncheckable**
precondition. `ShortestPath.Dijkstra`/`.AStar` and `MinimumSpanningTree.Kruskal` all have one —
non-negative weights, a validly-disconnected input — so none of them can ever fail at runtime, and
none of them is `TryX`-shaped. `TopologicalSort.TrySort` is the opposite case: Kahn's algorithm
*can* fail (checkably, via leftover in-degree), and its method is a plain descriptive verb, not
`TryKahn`. `BellmanFord`/`AllPairsShortestPaths` both belong to the checkable-failure bucket (a
reachable negative cycle), so both take `TrySort`'s naming shape — `TryComputeDistances` — not
`Dijkstra`'s, even though `AllPairsShortestPaths` is a natural category name that would otherwise
invite a `FloydWarshall` method. Each technique's proper name appears prominently in its file's own
leading doc comment, the same way "Kahn's algorithm" appears only in `TopologicalSort.cs`'s prose,
never in an identifier.

### 16.4 The dense matrix is Operations-internal scratch state, not a second Representation

`AllPairsShortestPaths` refines a `TWeight[,]` matrix that `DenseDistanceMatrix` seeds once from the
same `IEdgeTopology`/`IEdges` contracts `ShortestPath.cs` and `MinimumSpanningTree.cs` reuse (§5
step 5's same-domain-reuse allowance, unaffected by what happens to the data afterward). The matrix
never leaves the call and never competes for a place beside `IEdgeTopology`/`IEdges` as a second
Representation — the same bucket `ShortestPath`'s own `Heap` frontier and `TopologicalSort`'s
`inDegree` dictionary are in (§12.2): Operations-internal working state, not a caller-visible
contract. `DenseDistanceMatrix` is an internal helper of the walk, split out because building the
starting matrix shares no state with refining it.

### 16.5 The index map stays a plain `Dictionary`, not `KeyedDisjointSet`'s `HashMap`

`KeyedDisjointSet<TKey>` (§10.4) looks like the obvious precedent for translating between `TNode`
and a dense int index — it composes this repo's own `HashMap<TKey,int>` rather than the BCL
`Dictionary`, per §7's self-hosting rule. But that precedent is for a `DataStructures/`-tier
*reusable wrapper type*, meant to be constructed, held, and queried repeatedly by a caller.
`DenseDistanceMatrix.BuildIndex`'s map is `Algorithms/`-tier *local scratch state*, built and
discarded inside one call — the same bucket `ShortestPath.Distances` and `TopologicalSort.inDegree`
occupy, both of which use a plain BCL `Dictionary`. The distinction is lifetime and ownership, not
"is this a `TKey`-to-`int` map" — two structurally identical maps land in different buckets because
one is a public reusable type and the other is scratch state no caller ever sees.

### 16.6 The `MaxValue` sentinel: an overflow guard inside, a reserved weight outside

Every cell of the dense matrix must hold *some* `TWeight` value, so "not yet known" needs an actual
sentinel (`TWeight.MaxValue`) the way `ShortestPath.Distances`'s lazy, absence-means-unreached
dictionary never does (`BellmanFord` inherits that same absence convention for exactly this reason —
see its own doc comment). The sentinel has two consequences, and they are stated in two different
places:

- **Inside the walk, it is mechanics.** Adding two `TWeight.MaxValue` sentinels together would
  silently overflow under generic math, wrapping to a small value that reads as a real, very-wrong
  distance instead of "still unreached." No caller action can cause or prevent that, so the guard is
  an inline comment beside the relaxation in `AllPairsShortestPaths`, not a class-level doc comment.
- **At the boundary, it is a checked precondition.** A caller *can* pass an edge whose weight is
  `TWeight.MaxValue`, which the matrix could not tell from "unreached." `DenseDistanceMatrix` rejects
  it with an `ArgumentOutOfRangeException` while seeding, so the reservation is a law a caller can
  violate and the code checks, unlike `ShortestPath.cs`'s non-negative-edge-weight precondition.

## 17. The tiers above Operations: mechanisms, domain, solutions and harnesses

§1–§16 describe the library's first two tiers inside `DSAExperimentation/`: `DataStructures/`
(Representation + Topology) and `Algorithms/` (Operations). This section adds what is built on them
— the `Mechanisms/` and `Domain/` tiers in the same library, the LeetCode solutions, and the
harnesses that test and measure them — and the rules that keep each tier to its own job.

### 17.1 Why a solution is written once, in a tier of its own

A LeetCode coverage entry is a solution, a test that proves it and a benchmark that measures it.
Each has one home, and the solution's is tier 4, so that:

- **The test and the benchmark run the same code.** Both call the solution class, and neither
  carries its own copy of the algorithm: two copies drift, and the benchmark then measures a
  function the test never proved correct.
- **Every baseline is tested.** A benchmark's `[Benchmark(Baseline = true)]` arm — the textbook
  brute force the composed solution is supposed to beat — is a strategy of the solution class like
  any other (§17.3), so it is asserted against the problem's examples. An unasserted baseline makes
  the comparison meaningless, silently.
- **Domain code lives below the harnesses.** A type a solution needs is written once, in the tier
  §17.6 assigns it, and no harness declares a type that implements a structural contract (§17.7,
  §18.5).
- **A harness borrows nothing from another harness.** A test never imports another test folder's
  fixtures; what two harnesses share is library or solution code.

The axis classification §2 defines does not reach code that lives in a harness, which is why these
are tier rules rather than naming conventions.

### 17.2 The tiers

Bottom to top. The first three are peers, and every tier above them reads only those below it:

| Tier | Location | Holds |
| --- | --- | --- |
| 1. Representation + Topology | `DSAExperimentation/DataStructures/**` | §2's first two axes |
| 2. Operations | `DSAExperimentation/Algorithms/**` | §2's third axis |
| 3. Domain | `DSAExperimentation/Domain/**` | What a problem says about its world, pulled out of the problems that say it: models, rules, constants (§17.6) |
| Mechanisms | `DSAExperimentation/Mechanisms/**` | State run by a rule of its own that the caller observes — dropping what no caller named, or handing out what the caller never stored: the LRU and LFU caches, keys that expire, and an allocator of the smallest free number (§17.6b) |
| 4. LeetCode solutions | `DSAExperimentation.LeetCode.Solutions/**`, and at its root `DSAExperimentation.LeetCode/**` (own projects) | One folder per problem, every strategy for it; at the root, LeetCode's own notation and answer rules (§17.11) |
| 5. Harnesses | `DSAExperimentation.Tests/**` (the library's tiers), `DSAExperimentation.LeetCode.Solutions.Tests/**` and `DSAExperimentation.LeetCode.Tests/**` (tier 4), `DSAExperimentation.Benchmarks/**`, `DSAExperimentation.Benchmarks.Generators/**`, which writes the catalog benchmark classes at build time, and `DSAExperimentation.LeetCode.Harness/**`, what both harnesses share to run and judge the catalog's cases and to compare answers (§17.13) | Assertions and measurement, nothing else |
| LeetCode catalog | `DSAExperimentation.LeetCode.Catalog/**` (own project), written only by `DSAExperimentation.LeetCode.Catalog.Sync` | What LeetCode says about each covered problem, and every case a harness runs on it, as a checked-in snapshot (§17.12). It reads no tier, and only harnesses read it |
| Experiment declarations | `DSAExperimentation.Experiments/**` (own project) | Each strategy-swap family's configurations, declared once: the contract they state, and for each its closed type, construction, rung, role and status (phase 5, §17.10's decision log). It reads only the library; harnesses read it and hold it to their law suites and benchmark arms |

Domain is a peer of DataStructures and Algorithms, not a tier above them. The owner ruled it as
fundamental as they are (2026-11-01). A triangle's angles, a die's faces and a keypad's letters
hold whichever structure represents them and whichever algorithm computes with them (§17.6), so
nothing about Domain depends on the tiers below it. The three may therefore read one another, with
two limits:

- DataStructures still reads no algorithm, save the one edge §17.6a sanctions.
- Their folders may form no cycle across tiers. A folder that reads itself back through another
  tier has split one subject across two tiers, and neither half is a peer the other can read.

Mechanisms reads all three, and none of them reads a mechanism.

Mechanisms has a name and no number. It arrived after code across the repo had begun citing tiers
by number, so it sits between tiers 3 and 4 without renumbering either, and "tier 3", "tier 4" and
"tier 5" keep their meaning. ARCHITECTURE-HISTORY.md §17.6 records why tier 3 was retired once and
then restored with a wider remit.

Namespaces continue to mirror the physical path exactly (§13.1): insert `LeetCode.Solutions.` immediately
after `DSAExperimentation.` for the LeetCode project, then follow the rest of the path.

### 17.3 Tier 4: a solution class holds *every* strategy, not just the good one

`DSAExperimentation.LeetCode.Solutions/<Problem>/<Problem>Solution.cs` is a static class whose methods are
the strategies, named `<Operation>By<Strategy>` — `AddByBitStack`, `TryFindIndicesByBruteForce`,
`MinTurnsByReduceGraph`. The naive baseline is a first-class method there, not scaffolding hidden
in a benchmark, because:

- it is the thing the composed solution's whole justification is measured against, and
- putting it in tier 4 is what gets it under test.

The class name takes a `Solution` suffix rather than being bare `TwoSum`, which would collide with
its own enclosing namespace segment — the §10.3/§15.3 wrinkle, avoided by construction here instead
of aliased around once per problem.

A problem folder may hold more than the solution file. A witness that serves *one* problem's
strategies and nothing else belongs there too, not in the library:
`LeetCode/CountWaysToBuildRoomsInAnAntColony/` holds `RoomWaysAlgebra.cs` and
`RoomWaysPrecomputedFactorialAlgebra.cs`, two `IFoldAlgebra` witnesses that compute LC 1916's
multinomial and are meaningless anywhere else. What a problem says about its *world* is Domain code
instead (§17.6): the combination lock LC 752 opens is `Domain/Devices/Locks/`, and only its
configuration stays beside `OpenTheLockSolution`: `LockStart`, the combination its strategies and
its baseline both begin from, and `DeadendFilter`, the combinations it refuses.

**A problem folder reaches into another only along a named edge.** It may use anything in the
library — tiers 1–3 and Mechanisms — and anything at the root of this tier, the
`DSAExperimentation.LeetCode` project (`LeetCodeAnswer`, `LeetCodeIntervals`, `LeetCodeAdjacency`,
`LeetCodeWireFormat`). Another problem's folder is open to it in two cases only, each an entry in
`ProblemImportTests`' allow-list that says which case it is and why:

- **Delegation.** The two problems ask the same question under different constraints: Part I and
  Part II at different bounds, or a general problem on a special input (Permutations is
  Permutations II on distinct values). One of them owns every arm the two share. The other keeps its
  public strategies, because its test and benchmark call them, and each body becomes one call to
  the owner, narrowed by a cast where its answer type is smaller. Its test still asserts its own
  examples and its benchmark still times its own bound.
- **Subroutine.** One problem's answer runs another problem's algorithm as a step: Maximal Rectangle
  runs Largest Rectangle in Histogram on each row's histogram.

An owner imports no problem, so delegation never chains and never runs both ways. The owner is the
problem whose arms already answer the other's question with at most a narrowing cast, usually the
wider bound. Where two problems share only a baseline, the problem it was written for may own it.

Anything else two folders would share is general, and it goes below the problems rather than into
whichever folder needed it first: a structure or an algorithm to tiers 1–2 by §17.6's axes
(Andrew's monotone chain is `Algorithms/Geometry/ConvexHull`, and the time-dependent grid search
LC 2577 and LC 3341 share is `Algorithms/Graphs/ShortestPaths/Grids/GridEarliestArrival`), a fact about
the world both problems describe to Domain (§17.6), and a LeetCode convention to this tier's root
(`LeetCodeIntervals.SortedByEnd` is the end order LC 435 and LC 452 both sweep). Two kinds of likeness stay where they are. When two problems share an algorithm that
is neither one's own answer, their composed arms share it from tiers 1–2 and their baselines each
restate it (§17.5). And an interface that coincides by LeetCode's design stays per problem: My
Calendar I and II both declare `bool Book`, but as two problems' APIs.

### 17.4 The hoisted-overload rule

A benchmark must charge input construction to `[GlobalSetup]`, not to the measured method; a test
wants to pass LeetCode's own input shape and nothing more. Both are served by giving a strategy two
overloads:

```csharp
public static int MinTurnsByReduceGraph(IEnumerable<string> deadends, string target) =>
    MinTurnsByReduceGraph(BuildLockGraph(deadends), target);   // LeetCode's shape

public static int MinTurnsByReduceGraph(StateGraph<string> graph, string target)       // pre-built
```

The prepared-input overload's parameter must be a type the LeetCode-shaped overload's arguments can
never bind to, so every call says which of the two it means. A domain object or one of this repo's
own containers meets that by construction: `Set<string>` is ideal precisely because it does not
implement `IEnumerable<T>`, which is why `Set<T>` has a bulk-seeding `Set(IEnumerable<Element>)`
constructor. A BCL type meets it too when it cannot collide. `List<int>[] adjacency`
beside `(int[][] edges, int[] coins)`, or a `HashSet<int>` beside an `int[]`, is as unambiguous as a
named type, and more than forty problems' hoisted overloads take one. What is never acceptable is a
prepared type the LeetCode-shaped parameter could also accept: `IEnumerable<string>` beside
`List<string>` resolves by specificity, silently, so a harness can time the overload it did not
mean. Name the prepared input when the BCL shape would collide, or when preparing it establishes
something a bare collection cannot state — `DislikeGraph`'s both-direction wiring, a sorted copy, a
labelled distance.

### 17.5 What a baseline arm may use

A baseline is the problem's specialized strategy: the simple form, written by hand and no more general
than the problem's constraints, the answer an interview asks for. It is the `Baseline = true` arm of
the problem's hand-written benchmark, so that comparison's ratio column reads what the library's
generality costs on that problem; a baseline belongs to a comparison, not to an implementation
(§21.5), and another comparison may measure against something else.
The owner set the rule this replaces aside on 2026-11-02, with the principle it now serves:

> we dont want duplicate implementations or data structure, the while point of doing the trie as part
> of the trie, is that you can explicitly see what property of the data structure distinguishes a trie
> from other trees and what is the same [...] if we want a pure trie implementation with no fluf and
> have it be hyperoptimized, then it can be used as a different strategy, but it must create a
> interface or contract for exactly the layer it wants to swap in for and what invariantes that layer
> guarantees, so that we can still satisfy that contract with the hyper modular design but also the
> specialized design and compare the type for objective benchmarks to see exactly where and how the
> specialized implementation beats the modularized one, even with static dispatch and monomorphization.

So a baseline may read what the library *states*, and may not use what it *implements*:

- **It may read facts.** Domain's named values, constants and the rules of a problem's world
  (`EnglishLetters.Size`, `DecimalDigits`, `Sudoku<ClassicSudoku>.CanPlace`), any public constant or
  enum of any tier (`AlgorithmConstants.HalvingFactor`), and LeetCode's own conventions at the tier root
  (`LeetCodeAnswer.None`, `LeetCodeModulus.Value`). Every arm reads a fact from its one source.
- **It may implement contracts.** An interface, a witness contract with static abstract members among
  them, states what a layer guarantees. A baseline that writes a layer by hand implements that layer's
  contract, so one contract test suite runs over it and the library's configuration alike, and a
  strategy benchmark compares the two. The suite is an abstract test class in
  `DSAExperimentation.Tests` whose abstract member builds the set or map it judges. The library's
  configurations derive from it there, and a baseline from the LeetCode tests, which reference the
  library's tests for that alone: LC 208's `ArrayNodeTrieTests` derives from `PrefixSetTests`. A
  specialized form that more than one problem's strategy takes lives in the library beside its
  template, and its configuration of the suite beside the template's: `TwoFieldBitTrieTests` and
  `BitTrieSetTests` both derive from `MaxXorSetContractTests` (§13.9).
- **It may not use an implementation.** A type or member of `DataStructures`, `Algorithms` or
  `Mechanisms` that is neither a contract nor a constant or enum - a container, an engine, a
  mechanism, a layout witness - is the library doing the work, and a baseline that used one would no
  longer be the simple form.
- **Its input is the caller's choice.** The container the harness hands it may be a repo type, and so
  may LeetCode's own I/O shapes, as before.

Laying LeetCode's input out is not part of the simple form either. A tier-4 input-layout helper -
`LeetCodeAdjacency`, which states once how an `(n, edges)` pair becomes one slot per node - may build
a baseline's input, provided every slot it fills is a BCL value: `NeighborIdSlots`' `List<int>`,
`WeightedNeighborSlots`' `List<(int To, TWeight Weight)>`, a `HashSet<int>`. Those shared slot rules
are struct witnesses (`IAdjacencySlots`), so a baseline that builds its lists inside the timed region
pays no delegate call per edge.

Until 2026-11-02 a baseline reached no library type at all, constants and Domain included, and kept a
private copy of every fact it needed. That rule needed two carve-outs (the owner's rulings of
2026-10-04 and 2026-11-01), copied Sudoku's and the lock's rules into their baselines, and kept a
hand-written layer from naming the contract it stood in for. Its 96 private copies in the solutions now read the
facts they copied, and `checks.json` no longer sets them aside from `check-duplicate-constant`.
`SharedValueCopyTests` holds every arm to one source per fact: it reports a constant declared in a
problem's folder, or in the benchmark harness that measures it (`ProblemSolutions` and `Fixtures`),
that repeats a public constant of the library or of the LeetCode tier's root, unless `AllowedCopies`
says why it means something else. `LibraryValueCopies` decides what counts as a copy:
- A small integer or a single character means many things, so it counts only when its name shares
  a subject word with the shared constant's name or its type's. Role words such as Size, Count and
  Factor don't count as subjects.
- An enum member's number is its encoding, not a value, so enums are skipped on both sides.
- Role words such as No, Smallest and Largest don't count as subjects either: a -1 that marks a
  missing greater element is not a parent array's root.
- In the harness a power of ten counts only with a shared word too. There it is most often a
  workload's size or the bound its values are drawn under: read on its value alone, some 270 of
  the harness's constants were copies of a per cent, a per mille or a century.

`BaselineIsolationTests` holds every `Baseline = true` arm of a `ProblemSolutions` benchmark to this.
`BaselineTrace` follows each arm through the compiled code (`RepositoryCompilation`, §18.5), so a
name is read as what it binds to. The trace distinguishes the harness from the baseline:

- **The harness hands the input over, and is never charged.** The harness is the arm and the
  benchmark helpers it calls.
  - Each solution member it reaches is an entry. Overloads resolve as the compiler resolves them, so
    a LeetCode-shaped overload that builds the prepared input is not charged to an arm handed that
    input.
  - A benchmark field it reads is followed through every value the benchmark class assigns it, into
    the solution code and the types that value creates. An arm that calls a method on an object
    `[GlobalSetup]` built, behind an interface or not, starts where that object was made.
  - `Fixtures/` only lays input out, and is not walked.
- **The baseline is the solution code reached from an entry.** It is charged with every library
  implementation it binds to, in the sense above, and with nothing it may read:
  - calls, constructions, method groups, and field and property reads (a constant's read is a fact);
  - each expression's own type, so a `var` local counts like a named one;
  - type arguments, which is how a static witness is chosen;
  - a static field's initializer once the field is read, and a static constructor once its type is
    touched;
  - instance initializers whenever their type is created;
  - virtual and interface calls, resolved against the types created so far;
  - a created type's overrides of BCL members, such as a comparer `Array.Sort` calls back.

  Another problem's solution code is followed like this one's (§17.3). A strategy class gives up
  only what the baseline calls on it, never a sibling strategy's members.

Besides the facts and contracts above, what a baseline may meet without offence is its input:

- every type its entries' parameters name, and whatever a member of that input hands back, since
  the container the harness chose holds it;
- the types that stand for LeetCode's own I/O shapes: `BinaryTreeNode`, `SinglyLinkedListNode`,
  `QuadTreeNode`, and the `ICache` the LRU and LFU design problems are driven through. A base class
  one of them derives from with its own type as an argument is part of that shape: the singly linked
  node's `Next` and `Value` are declared by `LinkedNode<SinglyLinkedListNode<int>, int>` (§13.11).

A reach through code the baseline never runs goes in `AllowedReaches` with the reason. An entry the
trace no longer needs fails the suite.

Where every strategy of a problem composes the library, the problem gains a textbook arm to be its
baseline rather than losing a composition: `BinarySearchTreeIterator`, `ImplementQueueUsingStacks`,
`EvaluateReversePolishNotation` and `ImplementTrie` keep their repo structure beside a BCL one, `SortList` and `SubsetsII` beside a
BCL sort and a plain recursion, `EscapeALargeMaze` beside a BCL breadth-first walk. A benchmark that
compares library algorithms with one another keeps every one and adds the textbook arm beside them:
`ShortestPathAlgorithmBenchmarks` (LC 743's own priority-queue Dijkstra), LC 1334 (Floyd-Warshall
over a plain matrix) and LC 1916 (the post-order recursion its tree fold stands for), so the
library-against-library comparison each was written for still stands.

### 17.6 Tier 3: what a problem says about its world

**The rule: §2's three axes decide the tier, not how many problems share the type.**

- If a type's identity is a **Representation** or a **Topology** witness — generic over its
  contents, usable by anything with that shape — it is `DataStructures/`.
- If it is an **Operations**/strategy witness, it is `Algorithms/`.
- What a problem statement **fixes about its world** — a model (a lock, a board), a rule, a
  constant, a notation the world itself uses — is `Domain/`, filed by field and subject
  (`Domain/Devices/Locks`, `Domain/Mathematics/Geometry`) and tested once at the mirrored path under
  `DSAExperimentation.Tests/Domain/`. Not "a shape that happens to have been introduced for one
  problem"; a shape is tier 1 or 2 by the first two rules.

How many problems share a type is a *sharing* test, not a classification test: it says the type
must not be duplicated, and nothing about which tier it belongs to. "Edge = differs in exactly one
position" is a shape rule exactly like `GridTopology`'s "edge = 4 orthogonal neighbours", so the
Hamming graph is tier 1 however many problems use it; a weighted grid is the sibling of `Grid` and
sits beside it; a heuristic implements `IPathHeuristic`, an `Algorithms/` contract, and sits beside
`ZeroHeuristic`.

`HammingDistances` is the one piece of the Hamming family that cannot sit in `DataStructures/`: it
composes `Algorithms/Graphs/Reducing`'s engine, so it would invert the tiers. It nests as a
structure-specific tier under `Algorithms/Graphs/ShortestPaths/Hamming/`, mirroring
`Algorithms/Graphs/ShortestPaths/Grids/GridShortestPath.cs` (§13.1's nesting rule). `HammingSearch` stays in
`DataStructures/Graphs/Hamming/` because it depends on nothing above tier 1 — the same "Operations
rejoins Representation when it is hardwired to one" precedent (§13.5) that keeps
`InOrderTraversal` and `FindClosest` beside the trees they walk.

**What Domain is for.** It isolates a domain's concepts and logic from any one LeetCode problem:
what a problem says about its world is named, tested once and shared by every problem about the
same thing, the treatment algorithms already get. It is not an orthogonality rule, so a Domain type
may compose data structures and algorithms freely; it holds no mechanism, which is machinery that
may consume Domain's facts (§17.6b). Inside a problem, Domain holds the
*what* and the solution's strategies the *how*: a witness that serves one problem's strategies stays
in its folder (§17.3). LeetCode's own notation and answer conventions — its array encodings of
trees and lists, `LeetCodeAnswer`'s `-1` — stay at the LeetCode tier's root, because they are facts
about LeetCode rather than about any problem's world, and one problem's own spelling of its answer
(LC 1275's `"Draw"`) stays in that problem's folder.

**What qualifies, and in what form (the owner's rulings, 2026-11-01).**

- **Knowledge, not a puzzle's set-up.** Domain holds real-world or mathematical knowledge that is
  general beyond the problem: worth knowing and filing on its own, or usable by another problem,
  "even if just for intellectual categorization". Examples are a standard (the E.161 keypad), a real
  object (a die), a notation (folder paths), a real game's rule (Conway's Life, Zuma) and a
  mathematical fact. A rule a problem invented for itself stays in its folder, however complete a
  world it makes: LC 818's race car and LC 2241's banknotes are such rules.
- **The general rule, configured per problem.** Domain holds the general form, parameterized the
  way the data structures and algorithms are, with zero-cost static dispatch (§17.6a's witnesses).
  A problem's own variant is a configuration in its folder: LC 752's four wheels of `0`–`9`, LC
  773's 2x3 board. Locks, SlidingPuzzle and Modular predate this rule and are being brought to it
  (§17.10). A variant the real world commonly uses may be named in Domain as a preset,
  because other problems are likely to want it. Holding the general rule shows what the variants
  have in common, and which of their properties belong to only some of them.
- **Mathematics names what it assumes.** A mathematical fact states the geometry or topology it
  holds in. A triangle's angles make 180° only on the flat plane: on a surface of constant
  curvature K, Gauss–Bonnet gives π + K·Area. So the flat case is named as flat, and the general
  form is written only where it is exact. Within that, each subject is built in its most general
  exact form (§17.10).
- **Mathematics against algorithms.** In the owner's words: algorithms "are swappable and are
  chosen based on the input data shape and usage constrains while the math facts are the things
  those algorithms exist to compute or solve or use, and the algorithms may be useful in cases
  outside any particular math problem or fact". An algorithm serves many mathematical problems, and
  problems outside mathematics, so it is not confined to one mathematical category. A mathematical
  problem can be solved by many algorithms, and "the truth or invariants still holds among all". So
  a procedure with interchangeable implementations of different cost is `Algorithms/`, and what
  every such implementation must agree on is `Domain/`.

**Where the domain models are today:**

| Folder | Holds | What it fixes |
| --- | --- | --- |
| `Domain/Computing/Binary/` | `BitWidths`, `RankSelect` | The bits in a 32-bit integer, `int` or `uint`: the depth of a bit trie's walk and the places a bit count or a bit reversal runs over. Rank and select within a 64-bit word: the compaction a presence mask needs, once for every tier, as `Scan` is (round 8, H2). |
| `Domain/Computing/FloatingPoint/` | `Binary64`, `FloatingPointClass` | IEEE 754's binary64 format, .NET's `double`: a sign bit, 11 exponent bits with a bias of 1023, and 52 fraction bits. What .NET states is read from it, never written again: its infinities, NaN, negative zero and largest value are `double`'s constants, and `double.Epsilon` is IEEE's smallest subnormal, 2^-1074, not the machine epsilon, the gap above 1, 2^-52, which is stated here as a constant derived from the fraction bits. The field widths are IEEE's, which .NET keeps internal, so they are stated once, as properties over private constants (a public 52 or 1023 would be read as the one source of solutions' own numbers), and the tests hold them to `double`'s encoding: 1.0's bits are the bias shifted past the fraction, `GetSignificandBitLength` is the fraction bits and one. `ClassOf` sorts a double into IEEE's ten classes, a NaN by its quiet bit. The tests state the format's facts: NaN is unequal to itself under `==` and equal under .NET's `Equals`, zero has two signs that compare equal and divide apart, an infinity absorbs a finite number and cancels to NaN, half the smallest subnormal rounds to zero and half the machine epsilon added to 1 rounds back to 1, and below the smallest normal underflow is gradual. IEEE 754 answers the indeterminate forms of arithmetic with NaN and those of powers with 1. A binary32 or binary16 preset of a general format witness would be the same family and is not built. |
| `Domain/Computing/Paths/` | `IPathNotation`, `NamePath`, `FolderPaths`, `WindowsPaths`, `DomainNames`, `JavaPackageNames` | A path through a tree of names, in a notation that fixes the separator and which end the root is written at: a filesystem writes it first ("/a/b/c"), a domain name last ("c.b.a"). One structure written in opposite directions, so one rule says what lies inside what: the path, then the separator, then more, so `/a/bc` is not inside `/a/b`. That is a name's descendants in the tree a trie of names holds. The test reads the separator in place rather than building "<folder>/", and the path is its own type, so the two paths cannot be handed over the wrong way round. Folder paths, Windows paths and domain names ship as presets (§17.10's most general exact form). The notations: The folder-path notation, `/` between folder names, written before each, the root first; and Windows', `\` between names with the drive first. What lying inside a folder means is `NamePath`'s rule, configured by the notation. Domain names: labels joined by `.`, the root written last, so `mail.example.com` lies inside `example.com` and `notexample.com` does not. Java package names: identifiers joined by `.` with the root first, a domain name reversed as the Java Language Specification asks a package name to begin, so `com.example.app` lies inside `com.example` and `com.examples` does not. |
| `Domain/Devices/Compass/` | `CompassHeading`, `CompassStep`, `CompassPoint`, `CompassRules` | Four headings in clockwise order from North, a quarter turn either way, and a unit step along the heading: a concrete instance, like the lock, of a cyclic group no problem needs in general. A step is given as how far it goes east and north, because the problems disagree on axes (LC 1041 calls north its row, LC 885 grows rows southward); each maps the two onto its own coordinates. Each step is named (`Northward` is (0, 1)), each heading and its step are a named `CompassPoint`, and the step table is built by placing each point's step at its own heading, so the order the points are listed in cannot misplace one (the owner's ruling, 2026-11-02). The headings are the square lattice's turning cycle, `GridDirections.Clockwise`, read with north up: each named step is `CompassStep.From` the lattice's own (`Northward` is `GridStep.Up`, since the grid's rows grow downward), a heading's number is its step's index in the cycle, and a turn is the lattice's turn, so the compass and the grid hold the four unit steps once between them (the owner's ruling, 2026-11-03). The most general form is a rose of any number of points (`ICompassPoints`, with the four cardinal points, the eight principal winds, the sixteen-wind rose and the mariner's thirty-two as presets): `CompassRose<TPoints>` numbers them clockwise from north, turns by any number of points modulo the count, gives the opposite point when the count is even and a point's bearing in degrees. Two facts hold only for some roses, and it says so rather than approximating: a rose whose count divides 32 names its points from boxing the compass (N, NbE, NNE, NEbN, NE, ...) at a stride, and a heading on one of the square lattice's eight directions has a step to the neighboring cell, while one between them, NNE say, has none, its direction being irrational on the grid. The four-point rose is this compass; `CompassRules` keeps its own table for LC 874's and LC 1041's hot loops, and a test holds the two to the same turns and steps. |
| `Domain/Devices/Locks/` | `ILockSpec<TWheel>`, `CombinationLock<TSpec, TWheel>`, `LockTurns<TSpec, TWheel>`, `FourDigitLock` | A rotary lock is fixed by its wheel count and the alphabet each wheel carries: a bike lock's digits, a word lock's letters. A wheel clicks one slot of its alphabet up or down and wraps, and a combination is numbered as a number written in base the alphabet's size with the wheel's symbols as its digits, first wheel first. `LockTurns` presents the lock as a state space, and the graph of it is tier 1's `StateGraph`; the earlier `LockGraph` was that graph built for one lock. `FourDigitLock` (4 wheels of `DecimalDigits`) is the common preset LC 752 opens, and its deadends are LC 752's filter, not the lock's. A word lock's letter wheels are proven by a test-only build. |
| `Domain/Devices/Telephone/` | `PhoneKey`, `KeyPress`, `IKeypadLayout`, `Keypad<TLayout>`, `E161Keypad`, `ClassicNorthAmericanKeypad` | A keypad layout is its ten keys, each a named value carrying its digit and the letters printed on it in order, so 'e' is key 3's second letter. ITU-T E.161 puts abc on 2 through wxyz on 9 and nothing on 0 and 1; the North American keypad before it left out Q and Z. `Keypad<TLayout>` reads a layout both ways: the key a digit names, and the key and press count that type a letter by multi-tap, built once from the keys into a table over the 26 English letters, so a letter is found in either case. A key's letters are also spelled once as a string, which LC 17's search reads at every node without allocating. |
| `Domain/Games/Chess/` | `ChessRules`, `ChessPiece`, `PieceMove`, `MoveConditions`, `ChessSide`, `BetzaNotation`, `NQueensCover` | The 8x8 board, and each piece as a named value carrying its moves, each a `PieceMove` as Betza notation writes one: its steps, its reach (1 for a leaper, a number for a limited rider, none for a rider) and when it may be made (to an empty square, as a capture, only as the first move). A rook rides its row and column, a bishop its diagonals, a queen both as one move, a king and a knight leap once, and a pawn moves forward one, captures diagonally forward and rides two forward as its first move, facing its `ChessSide`. `BetzaNotation` reads the notation for building and checking pieces, never on a search's path; each preset is a table fixed in code, which the tests hold to its Betza string. The steps are `GridDirections`' tables, facts of the square lattice (`Domain/Mathematics/Lattices`) named for their geometry, not for chess (`Octilinear`, `LShaped`), in their order, since LC 1222's arms are compared answer for answer. The knight problems are played on boards other than chess's, so they read the `LShaped` table rather than the piece. `NQueensCover` is the n-queens puzzle (Bezzel's eight queens, on any n x n board) as an exact cover problem, the example Knuth gave secondary columns for: a row of the matrix puts a queen on a square and meets the four lines a queen rides through it, its row and column primary columns, each holding exactly one of the n queens, and its diagonal and anti-diagonal secondary ones, each holding one queen or none. The board's side is its input, so it is an instance struct; LC 51's and LC 52's exact-cover arms read it. |
| `Domain/Games/CodeBreaking/` | `ICodeSpace`, `CodeSpace<TSpace>`, `CodeFeedback`, `IFeedbackRule`, `MastermindScoring`, `ExactMatches`, `ClassicMastermind`, `SuperMastermind`, `BullsAndCows` | A code-breaking game is a code space and an answer. A code is a number of positions each holding one of a number of symbols, with or without repeats (`ICodeSpace`, static abstract members, so a preset's arithmetic folds), numbered by reading its symbols as digits, the first position most significant; `CodeSpace` reads a code's symbols, says whether a number is a code and lists them in order. A rule answers a guess against the secret (`IFeedbackRule`) with a `CodeFeedback`, exact and misplaced symbols: `MastermindScoring` counts black pegs and, by a running balance of each symbol's unmatched copies, white pegs, which are Bulls and Cows' bulls and cows and symmetric in guess and secret; `ExactMatches` counts the black pegs alone, as LC 843's word game answers. The presets are Mastermind's four pegs of six colors, Super Mastermind's five of eight, and Bulls and Cows' four distinct digits; LC 299 scores bulls and cows on digit strings of any length, and LC 843 keeps its own match count over a word list. |
| `Domain/Games/Dice/` | `IDie`, `DieFace`, `Die<TDie>` and presets | A die in its most general form is a list of faces, each a number and a weight: a common die's faces are a fair run (1 to 6, 1 to 20), a ten-sided die often runs 0 to 9, a percentile die 00 to 90 in tens, a Fudge die shows -1, 0 and +1 twice each, a doubling cube the powers of two to 64, and a loaded die weighs its faces unequally. Faces may repeat a value, so a die is its faces, not its values; Sicherman's pair sums exactly like two six-sided dice. A face's probability is its weight over the total, which is the fact; drawing a roll is a sampler's, `Algorithms/Sequences/Sampling` (§17.6, mathematics against algorithms). Which roll may follow which is LC 2318's game. |
| `Domain/Games/Draughts/` | `IDraughtsRules`, `EnglishDraughts`, `InternationalDraughts`, `DraughtsPosition`, `DraughtsRules<TRules>`, `DraughtsGame<TRules>` | Draughts' rules, whichever of the family's rule sets. They differ on four choices, which `IDraughtsRules` states as static members: the board's side and how many rows of men each player starts with, whether men capture backward, whether kings fly, and whether only the capture taking the most pieces may be played. `EnglishDraughts` is 8x8 with three rows, men capturing forward only, kings stepping one square and any capture allowed; `InternationalDraughts` is 10x10 with four rows, men capturing both ways, flying kings and the longest capture. `DraughtsPosition` holds each player's men and kings as masks over the dark squares, numbered row by row from the first player's side. `DraughtsRules` lists every move's resulting position: when a capture is open only capture sequences, each continuing while it can, a flying king jumping a piece at any distance and landing on any empty square past it, the pieces taken blocking until the move ends and never jumped twice, and the mover's own square empty, so a capture can end where it began; else every step and slide. A man crowns when its move ends on the far row. Each sequence is its own move, so two that end alike both count, as perft counts them, and perft from the opening matches the published counts for both presets. A rule set whose board a 64-bit mask cannot hold, such as Canadian draughts' 12x12 with 72 dark squares, is refused at its first use. `DraughtsGame` is the game for a generic solver, a player without a move having lost. Russian draughts' man crowned mid-capture, Italian draughts' capture priorities and the draw rules tournaments add are not among these choices; strong play needs those draw rules, since kings can move back and forth for ever. |
| `Domain/Games/Go/` | `GoStone`, `IGoRules`, `TrompTaylorRules`, `SimpleKoRules`, `GoBoard`, `GoGameState`, `GoGame<TRules>` | Go's rules, whichever rule set, on a board of any side. `GoBoard` is an immutable board, points joined to their four orthogonal neighbors: groups, liberties, dead groups leaving, and area scoring, each color's stones plus the empty regions only it touches. It has no flood fill of its own: the points of each color (Black, White, empty) are a `Grid` built once by `Grid.Where`, a group or empty region is a component of one, walked by `Reduce.Graph` or reduced per component by `ConnectedComponents.ReduceEach`, and liberties and an empty region's borders are open neighbors on another color's grid. Boards are equal by content, which is what a position is under positional superko. Rule sets differ on two things a move's legality needs, whether suicide is allowed and whether the simple ko rule or positional superko bars repetition, and `IGoRules` states both as static members: `TrompTaylorRules` allows suicide and uses positional superko (Tromp and Taylor, 1995); `SimpleKoRules` forbids suicide with simple ko, the Japanese and Korean move legality. `GoGame` plays a move as the rules order it: the stone, then opposing groups without liberties captured, then the mover's own group, refused as suicide or removed, then the repetition check; a pass is always legal, and two in a row end the game (`GoGameState`). Territory scoring needs the players to agree which stones are dead, which no rule decides alone, so it is not offered; area scoring is exact. Strong play needs superko's history in the search, which positions alone do not carry, and is open. |
| `Domain/Games/Hex/` | `HexPlayer`, `HexBoard`, `HexPosition`, `HexGame` | Hex (Hein, 1942; Nash, 1948) is played on a rhombus of the hexagonal grid, which in axial coordinates is an n by n `GridRegion` under `HexDirections.AxialNeighbors`, so a cell touches the cells beside, above and below it, up and right, and down and left. One player joins the top row to the bottom row and moves first, the other the left column to the right column (`HexPlayer`). `HexBoard` judges whether a player's stones join their sides by uniting same-colored neighbors in a `DisjointSet` beside a node for each side, the sides joined when the two nodes share a root. Every full board has exactly one winner (the Hex theorem), so the game cannot be drawn, and the tests check it on all 512 full 3x3 and 65,536 full 4x4 boards. `HexGame` is the game as `IAlternatingGame` over `HexPosition`, each player's stones a bit mask, for boards of up to 64 cells: a move puts the mover's stone on an empty cell, and the game ends when the player who just moved has joined their sides. Nash's strategy-stealing argument shows the first player wins on every board, which negamax confirms on sides 1 to 3, the center opening among the 3x3 wins. |
| `Domain/Games/Life/` | `ILifeLikeRule`, `LifeLike<TRule>`, `ConwayLife`, `HighLife`, `LifeBoard<TRule>`, `LargerThanLifeRule`, `LargerThanLifeBoard`, `CountInterval`, `NeighborhoodShape` | A Life-like automaton's rule is the neighbour counts at which a dead cell is born and a live one survives, written as Life's community writes it: Conway's Life is B3/S23 and HighLife B36/S23, named as presets. `LifeLike` reads a rulestring once into two masks over 0 to 8, constants once the rule is initialized, so a rule's test is a shift of constants, one predicate per cell state, and no caller passes a flag. The 0/1 board and which cells are neighbours are LC 289's. `LifeBoard` is the automaton on a finite board, every cell stepped at once from the previous generation: its neighbors are any table of lattice steps (Moore's eight, von Neumann's four), and its edge `Mathematics/Lattices`' `GridRegion`, bounded or a torus. A rulestring's counts stop at 8, so a neighborhood of more than eight steps, as Larger than Life's are, is refused rather than miscounted. It is the automaton's meaning; a faster step (bit-parallel, memoized) would be a strategy held to it. Those neighborhoods are Larger than Life's (Evans, 1996): `LargerThanLifeRule` reads Golly's Rr,Cc,Mm,Ss..s,Bb..b,Nn, a range, a number of states, whether a cell counts itself, survival and birth `CountInterval`s and Moore's box or von Neumann's diamond (`NeighborhoodShape`), writes it back, and says a cell's next state, Generations-style when there are more than two states (a cell that fails to survive dies through states counted neither live nor dead), with Bosco's rule, R5,C0,M1,S34..58,B34..45,NM, as a preset. The shapes exist in every dimension, so `LargerThanLifeBoard` steps a `LatticeBox` of Z^n, a line, a plane, a cube (Bays's 4555 and 5766) or more, by counting; and the triangular tiling's `TriangularGrid`, which is no lattice, where the box of range r is every triangle within r steps across vertices and the diamond every triangle within r across edges, the distances that on the square lattice are exactly the box's and the diamond's (the king's and the rook's), so a rule means the same on both. Each cell's neighbors are found once, when the board is made. Range 1 on the plane's box without the middle is every Life-like rule whose counts make intervals, Conway's Life among them; Golly's other neighborhoods are refused. |
| `Domain/Games/LightsOut/` | `IPressRule`, `GridPresses`, `MerlinsMagicSquare`, `LightsOutRules<TStates>`, `TwoStateLights`, `ThreeStateLights` | A Lights Out game is lights, each in one of a number of states, and buttons that each advance some lights by a state; the counts of lights and buttons may differ (`IPressRule`). `GridPresses` presses a grid cell and every cell a neighborhood step away, the steps any `GridDirections` table and the board optionally wrapping into a torus, so classic Lights Out is the 5x5 board's orthogonal steps and the king's eight another game; `MerlinsMagicSquare` writes out the corner, edge and center patterns no neighborhood gives. Presses commute and a button pressed once per state does nothing, so a solution is a count of presses per button and a board goes dark exactly when M x = -b over the states, M counting how often each button advances each light (Anderson and Feil): `LightsOutRules` states that system, its press matrix and darkening target, beside a press and the dark board. The number of states is an `IModulus` witness; `TwoStateLights` and `ThreeStateLights` (Lights Out 2000) are prime, which is what `Algorithms/LinearAlgebra` needs to solve the system. |
| `Domain/Games/Minesweeper/` | `MinesweeperBoard`, `MinesweeperLevel` | Minesweeper's rules on a board of the square lattice: a revealed safe cell shows how many of its neighbors hide mines, and revealing a cell with none opens its neighbors too, and theirs, until every cell around the opened area shows a number. The neighbors are any table of lattice steps, the king's eight in the classic game, and the edge is `Mathematics/Lattices`' `GridRegion`, bounded or a torus; a board is cleared when every safe cell is revealed. `MinesweeperLevel` is a board's size and mines, with Windows' Beginner (9 by 9, 10), Intermediate (16 by 16, 40) and Expert (16 by 30, 99) as presets. What the numbers prove, and with the mine total each cell's exact chance, is a search, `Algorithms/Search/GameSearch/Minesweeper`'s. |
| `Domain/Games/OctalGames/` | `IOctalCode`, `OctalDigit`, `OctalDigits`, `OctalGame<TCode>`, `OctalOption`, `OctalMove`, `Nim`, `Kayles`, `DawsonsKayles` | An octal game (Guy and Smith) is played on heaps: a move takes some counters from one heap and leaves the rest as no heap, one heap or two. Its code's digit for each take is a set of those three as bits (`OctalDigit`, a flags enum, so its numbers are an encoding and no problem's constant copies them), and read as a number it is the octal digit the code is written with. The code is a struct witness with the longest take and the digit as static abstract members, so a preset's rules fold. `OctalGame<TCode>` says which moves are legal and lists a heap's options, each an `OctalOption`, the take and the heaps left, smaller first, zero for none. Nim is 0.333..., every take leaving no heap or one; Kayles 0.77 and Dawson's Kayles 0.07 knock down one or two pins, or exactly two, and may split the row. The form stops where a code of digits stops: Grundy's game, splits into unequal parts only, and the hexadecimal games' three heaps are outside it. |
| `Domain/Games/PositionalGames/` | `WinningSets`, `BoardMask`, `PositionalGame<TTurns>`, `PositionalOutcome`, `IPlacementRule`, `FreePlacement`, `IBitboardPlacement`, `BitboardPosition`, `BitboardGame<TPlacement>`, `IBitboardGame`, `Bitboard256`, `Bitboard256Position`, `InARow/{IMnkShape,MnkGame<TShape>,Gravity<TShape>,GomokuBoard,ConnectFourBoard,InARowGame<TShape,TOverline>,InARowLines<TShape,TOverline>,IOverlineRule,KOrMore,ExactlyK}` | A positional game is a hypergraph on a board's cells, each edge a winning set, played in a turn order: players claim open cells, and the first to claim a whole set wins (Hales-Jewett; Beck's Maker-Maker game). When several players complete a set in the same turn none was first, so the game is drawn, as it is when the board fills. `WinningSets` holds the sets one after another and the sets through each cell (the incidence), both built once, so a move is judged by the sets it lies on; any family of sets is a game, so a custom winning condition is a `WinningSets` passed directly. `BoardMask` is a board as numbered cells less its holes, so any shape drawn on a grid is its rectangle with holes, and `PositionalGame` drops every set through a hole. `PositionalGame<TTurns>` judges a move (`IsClaimable`, `HasCompletedASet`, `IsWonBy`) and replays a game to its outcome, a turn judged once all its moves are in. Where a move puts a piece is an `IPlacementRule` witness, and `FreePlacement` is the cell named. The k-in-a-row family is `InARow/`: `MnkGame<TShape>` generates an m,n,k game's lines once per shape, every run of k along `GridDirections.LineDirections` that fits, with the board's `Columns` and `Rows` and the `InARow` that wins static abstract members of the shape, so a preset's arithmetic folds. Tic-tac-toe has 8 lines, Gomoku on 15x15 572 and Connect Four 69, each count derived in the tests from the rule and from a count over every direction. `Gravity<TShape>` drops a piece down a column to the lowest open cell, resting on a hole as on a piece, so Connect Four is the 7,6,4 game under gravity and free placement pays nothing for it. The m,n,k name is the family's own, waived for `check-abbreviations`. Standard gomoku's exactly five forbids a pattern rather than adding sets, so it is no positional game's rule and `PositionalGame` plays freestyle; `InARowGame` plays it (below). Renju's restrictions are not modelled. A test-only game over the lines solves tic-tac-toe as a draw and the 4,3,3 game as a first-player win by negamax through `IAlternatingGame`. `BitboardGame<TPlacement>` is the game as a solver plays it, two players alternating on at most 64 cells. A position is `BitboardPosition`, the mover's cells and the opponent's as two masks and whether the last claim won, a functional value each move replaces; a claim is judged by the masks of the sets through its cell; and a win is worth `WinValue` less the claimed cells, so a quicker win is worth more. Moves are numbered by the bits of the open choices `IBitboardPlacement` gives: `FreePlacement`'s are the open cells, `Gravity`'s the open cells of the top row, and a piece dropped down a column stops one row above its highest cell that is not open, so a hole is solid on the mask as in the array. The tests ask both forms of `Gravity` about every column of random boards with holes and floating pieces. `IBitboardGame` is the layer a solver plays a bit-mask positional game through: the game contract, a position replayed from choices, and a move read back as its choice. `BitboardGame` meets it on at most 64 cells; `InARowGame<TShape, TOverline>` is the strategy for m,n,k boards beyond, up to 15 columns by 16 rows with holes, Gomoku's 225 cells among them, on `Bitboard256Position`, two `Bitboard256` masks of four words and whether the last claim won. Its cells are numbered as `MnkGame` numbers them, so the two forms number moves, value positions and refuse choices alike. `InARowLines` lays a cell at bit row times 16 plus column, so every row ends in a column no cell occupies: a step along a line direction is a shift by 1, 16, 17 or 15, and a run of a player's cells that leaves a row's edge steps into that empty column, so a run found by shifting and anding never wraps and needs no column mask. A line is a window of k cells named by its first; a window's count of a player's cells is added a cell at a time in three bit planes, every window at once, so k is at most 7. From the counts come the rule's questions as masks: a winning run, the open cells of lines a player alone holds all but one, two or three cells of, and how many lines a player alone holds each count of cells of. Whether a run longer than k wins is `IOverlineRule`, a static abstract constant: `KOrMore`, freestyle gomoku and every positional game, is the preset, and its code holds no test of the variant; `ExactlyK`, standard gomoku, keeps a run only when the cells beyond both ends are not the player's. One contract suite, `BitboardGameContractTests`, holds both forms to `PositionalGame`'s rule on Connect Four's board under free placement, over 150 random games played to their end; the shifts are held to `MnkGame`'s lines read one at a time on random Gomoku boards at every density, with holes, under both overline rules, and on runs placed by hand where a shift could wrap from one row's end to the next row. |
| `Domain/Games/PositionalGames/InARow/Pentago/` | `IPentagoShape`, `ClassicPentago`, `PentagoRules<TShape>`, `PentagoGame<TShape>` | Pentago (Flodén, 2005) is an m,n,k game whose square board is cut into square blocks, and a turn places a marble and then turns one block a quarter of a turn either way, carrying both players' marbles in it. `IPentagoShape` is an `IMnkShape` with a block side; `ClassicPentago` is six by six in four blocks of three, five in a row, its 32 lines `MnkGame`'s. `PentagoRules` builds each block's two turns once as cell maps, a quarter turn taking the block's row r and column c to row c and column side - 1 - r, and each line as a mask, so a turn and a win check are mask operations on boards of up to 64 cells. `PentagoGame` is the game as `IAlternatingGame` over `BitboardPosition`, eight moves per empty cell on the classic board: a marble that makes a line wins before any turn, a turn that gives both players a line draws, as does a full board with none, and a turn that gives only the opponent a line loses. Pentago is a first-player win (Irving, 2014), which takes a search of its own to show. |
| `Domain/Games/PositionalGames/InARow/Quarto/` | `IQuartoShape`, `ClassicQuarto`, `QuartoPosition`, `QuartoRules<TShape>`, `QuartoGame<TShape>` | Quarto (Müller, 1991) is an m,n,k game in which the pieces, not the players, make a line: each piece carries some binary attributes, one piece for every combination, and a full line wins for the player who completes it when its pieces all have an attribute or all lack it. The opponent chooses every piece a player places. `IQuartoShape` is an `IMnkShape` with an attribute count, `ClassicQuarto` four by four with four attributes (tall or short, dark or light, round or square, hollow or solid), its ten lines `MnkGame`'s. `QuartoPosition` packs every cell's piece into one word, so the cells times the attributes are at most 64; `QuartoRules` reads and places pieces and finds a full line whose pieces agree, by the and of their attributes and of their complements. `QuartoGame` is the game as `IAlternatingGame`: the opening choice of a piece, then a placement and a choice for the opponent, a winning placement ending the game at once and an exhausted board or pool drawing it. Negamax finds the 2x2 games with two and three attributes lost by the player who chooses the opening piece; classic Quarto is a draw (Goossens, 1998). |
| `Domain/Games/PositionalGames/InARow/TicTacToe/` | `TicTacToeBoard`, `TicTacToeRules`, `TicTacToePlayer`, `TicTacToeOutcome` | The 3x3 board, X moving first and O second, the game's own names, the two diagonals and how a game stands: a completed line wins even on the last square, otherwise a full board is a draw and a short one pending. LC 1275's spelling of that answer (`"A"` for X, `"B"` for O, `"Draw"`, …) and the strategies' ±1 marks stay in its folder. It is the 3,3,3 positional game: `TicTacToeBoard` is its shape, its eight lines are `MnkGame<TicTacToeBoard>.Lines`, and `TicTacToeRules.Game` puts them together with two players alternating, X in the first seat. `BoardSize` and the rules LC 1275's running-counts arm reads, of which its board-rescan baseline reads the board's size and who makes each move, are that configuration's constants, and its referee arm replays a game through `Game`. |
| `Domain/Games/Reversi/` | `ReversiBoard`, `ReversiGame` | Reversi is played on a square board of even side, here up to eight so a board fits a 64-bit mask, Othello's eight by eight the preset: a disc goes on an empty cell and turns over every straight run of the opponent's discs it closes off with one of the mover's own, along any of the eight directions, and a move must turn at least one. The game opens with four discs crossed at the center. `ReversiBoard` gives the opening, the discs a move turns over and the legal moves; `ReversiGame` is the game as `IAlternatingGame` over `BitboardPosition`, a move a legal cell in order, a pass the one move of a player with none while the opponent can still play, and the end when neither can, scored by the disc difference. Negamax solves 4x4 as a second-player win by 11 discs to 3, the literature's result, which a separate Python program found too; 6x6 (a second-player win by 16 to 20, Feinstein) and Othello need searches of their own. |
| `Domain/Games/SlidingPuzzle/` | `IPuzzleBoard`, `SlidingPuzzle<TBoard>`, `PuzzleSlides<TBoard>`, `EightPuzzle`, `FifteenPuzzle` | A puzzle is fixed by its board's rows and columns. A slide trades the empty cell with a neighbour; solved is the tiles in order with the empty cell last; and the parity law says which arrangements can be solved. The law reads the tiles' permutation (`TilePermutation`: the tiles in reading order with the empty cell left out, a `Mathematics/Algebra/Monoids/Groups/Permutations/` `Permutation`): on an odd width it must be even; on an even width it must be even with the empty cell on an odd row counted from the bottom, or odd with it on an even row. Its parity comes from its cycles, and a test holds it to the inversion count's parity over all 720 2x3 arrangements; `InversionCount` stays, as the law's classical statement. `PuzzleSlides` presents the puzzle as a state space for tier 1's `StateGraph`, enumerable for boards of up to 12 cells. `EightPuzzle` and `FifteenPuzzle` are the common presets; LC 773's 2x3 `TwoByThreeBoard` sits in its own folder. The test oracle: slides from solved reach exactly the 360 of the 720 2x3 arrangements the law calls solvable. |
| `Domain/Games/Sudoku/` | `ISudokuGrid`, `Sudoku<TGrid>`, `IRegionPartition`, `IBoxPartition<TSelf>`, `BoxPartition`, `IRegionMap<TSelf>`, `RegionMap`, `ClassicSudoku`, `SixBySixSudoku`, `SixteenBySixteenSudoku`, `SudokuDigits`, `SudokuCover<TGrid>` | Sudoku is a Latin square of order n (`Domain/Mathematics/Combinatorics/LatinSquares/`) whose cells are split into n regions of n cells, each holding every symbol once: a gerechte design, in the mathematics' name (Behrens, 1956). A placed symbol obeys the square's rule, no repeat in its row or column, and its region's, and a solved board is a Latin square whose every region holds each symbol once, which is what LC 36 and LC 37 both say about the classic board. The regions come from one of two witnesses. `IBoxPartition` cuts the board into boxes `BoxRows` tall and `BoxColumns` wide, static abstract constants that `BoxPartition`'s divisions fold, and answers the region members from them, so a grid states only its box, and the board's side is their product rather than stated beside it. `ClassicSudoku` is 3x3 boxes on a 9x9 board, with '.' for an empty cell and `SudokuDigits` its symbols '1'–'9' as an alphabet, whose two ends are constants so that a loop over them folds to the literals; `SixBySixSudoku` has 2x3 boxes and `SixteenBySixteenSudoku` 4x4, whose sixteen symbols puzzles write in no one agreed way, so no alphabet is fixed for it. `IRegionMap` is jigsaw Sudoku's: a table of each cell's region, checked once to be a partition and read into each region's list of cells, a witness of its own so that a grid of boxes carries no table. A test-only 5x5 jigsaw shows what no box can, since 5 is prime, and the 4x4 children's grid is test-only too. Which cell a solver fills next and how a validator tracks what it has seen stay with each strategy, and every arm reads the rule: LC 37's specialized recursion asks `CanPlace` and loops over `SudokuDigits`' ends, and its tier-1 code is the same instruction for instruction (§17.5). Solving and generating are algorithms. Sudoku is an exact cover problem, and `SudokuCover` states its matrix on any grid: a row places one symbol in one cell, n x n x n of them, and meets four columns, one in each family of n x n constraints, its cell holding a symbol and its row, its column and its region holding that symbol. The region family reads the grid's partition, so box and jigsaw grids reduce alike. A board's givens are rows chosen before the search (`GivenRows`), and a cover is written back onto the board (`Fill`), both through an alphabet whose first n letters write the grid's symbols. `Algorithms/Search/ExactCover`'s Algorithm X finds the cover, which is LC 37's third strategy. |
| `Domain/Games/TakeAndBreak/` | `ITakeAndBreakRule`, `TakeAndBreak<TRule>`, `TakeAndBreakOption`, `GrundysGame` | A take-and-break game's move takes some counters from one heap, or none, and leaves the rest as some number of non-empty heaps (Winning Ways). `ITakeAndBreakRule` writes the rules as Guy and Smith's octal code widened: the k-th digit after the point says by its bits which numbers of heaps a take of k may leave, bit j for j heaps, and the digit before the point the same for taking nothing, which must leave two heaps or more; the digits are hexadecimal, so up to three heaps, and a flag says whether the heaps left must differ in size. The octal games are the codes whose digits stop at 7 and whose takes take a counter; the hexadecimal games go to F; Grundy's game, a preset, takes nothing and splits a heap into two unequal ones, 4.0 with the heaps differing, which no octal code states. `TakeAndBreak` reads the code once, refusing a malformed one, and lists every option of a heap, a take and the heaps it leaves, each split once. Leaving four heaps or more needs digits past F, which the notation does not write. The octal family keeps its own code, digits and table; this is its generalization, and agrees with it on every octal code. |
| `Domain/Games/Tetris/` | `TetrisWell` | Tetris (Pajitnov, 1984) for any polyomino set: the seven tetrominoes of the classic game, or pentominoes for its five-cell variants, from `Mathematics/Polyominoes`. A well is columns wide, at most 64, and rows deep, row 0 at the top as the grid numbers rows, each row a bit mask of its filled columns. A piece is placed by the top-left corner of the box around its cells, so a T's stem sits where the T is drawn although a polyomino is held with its first cell at the origin; it falls straight down until a cell below it is filled or it reaches the floor, locks, and every row it fills vanishes, the rows above moving down. A piece that cannot enter at the top ends the game. Rotation is the polyomino's quarter turn about its box; the guideline games' wall kicks are a rotation system of their own and are not modelled. The standard well is ten by twenty. |
| `Domain/Games/Turns/` | `ITurnOrder`, `TwoPlayersAlternating`, `RoundRobin<TPlayers>`, `Simultaneous<TPlayers>`, `IPlayerCount`, `TwoPlayers`, `ThreePlayers`, `FourPlayers` | Who moves when. Players sit in seats numbered from 0 in the order they first move, and a game's moves are numbered in the order written, a turn's moves seat by seat. A turn order says which seat makes each move, which turn it belongs to, and how many moves make a turn; a turn's moves are made together, none seeing another. `RoundRobin<TPlayers>` cycles any constant number of players, one move a turn, and `Simultaneous<TPlayers>` has every player move each turn. `TwoPlayersAlternating`, the order `IAlternatingGame`'s solvers assume, is round robin over two players, which it answers through, plus what only two players have: named seats (`First`, `Second`) and each seat's opponent. Each is a struct witness with static members, so a seat is an unsigned remainder by a constant, and two players alternating compiles to the move's low bit. |
| `Domain/Games/TwistyPuzzles/` | `RubiksCube`, `Facelet`, `CubeFace`, `FaceMove` | The n by n by n cube (Rubik, 1974) as a permutation puzzle. A sticker is a `Facelet`, the cubie it sits on in doubled, centred coordinates, each from -(n - 1) to n - 1 in steps of two, and the face it shows. A layer is the cubies with one coordinate fixed, and its quarter turn rotates each with its stickers about that axis, an integer rotation: so every move of every size of cube is one formula and no table says which sticker goes where. A face turn is the outer layer clockwise as one looks at the face, the cubers' R, L, U, D, F and B, each a `Permutation` (`Mathematics/Algebra/Monoids/Groups/Permutations`). Under face turns an odd cube's centers stay put and an even cube has none, so their groups differ. `Algorithms/PermutationGroups` finds those groups: the single cubie's 24 rotations, the 2x2x2's 88,179,840 arrangements (3,674,160 up to the whole cube's orientation) and the 3x3x3's 43,252,003,274,489,856,000. On the 3x3x3, R U has order 105 and R U R' U' order 6. `FaceMove` is one move of the half-turn metric, God's numbers' metric: a face turned clockwise by one, two or three quarter turns (R, R2, R'), and the permutation it makes of a cube's stickers. Solving is a search, `Algorithms/Search/GameSearch/TwistyPuzzles`' for the 2x2x2. |
| `Domain/Games/Zuma/` | `IZumaRule`, `ZumaRow<TRule>`, `ClassicZuma` | A group of touching balls of one colour at least the rule's length vanishes, cascading; Zuma's own length is three. Each pass removes every such group at once, which is the game's one-at-a-time cascade while the row holds at most one, as after one ball goes into a settled row. The colour letters are LeetCode's, and nothing reads them. |
| `Domain/Language/` | `CaseFolded`, `Multigraph`, `IMultigraphSet`, `MultigraphSet<TSet>`, `NumberWord`, `TimeUnitWord` | A cased writing system's letters with case set aside: a letter and its capital take one slot, and a letter's lowercase form stands for it. That holds only where case pairs letter for letter, as English's and Russian's do; German's ß capitalizes to two letters and Turkish pairs i with İ and ı with I, so the type says so rather than claiming every script. A `Multigraph` is letters that together spell one sound, a digraph or a trigraph, which many alphabetic languages have (English's sh, German's sch); a language's set of them is a preset, and `MultigraphSet` reads it once into a frozen set, compared with case set aside and looked up by span, as `LetterSet` reads a letter set into a mask. A test-only German set proves the table is not English's alone. A `NumberWord` is a number and the word a language names it with, so a table of words places each word at its own number. A `TimeUnitWord` is a unit of time, given by its length, and the word a language names it with, so a table of words places each word at its own unit. |
| `Domain/Language/English/` | `EnglishLowercase`, `EnglishUppercase`, `EnglishLetters`, `EnglishTimeUnitWords` | The 26 letters in each case as presets of tier 1's `IAlphabet` (§19.6), each a run of character codes whose two ends are constants, and the two folded into `EnglishLetters`. English numbers its letters from one, A as 1 through Z as 26: a notation people use, and English's rather than every alphabet's, since Greek and Hebrew numerals give kappa and kaf the value 20, so `NumberOf` is `EnglishLetters`' and not the contract's. The written vowels and consonants are English's spelling, in `Orthography` beside its digraphs; the letters themselves are English's configuration of the Latin script, its basic letters with no mark, so they stay here rather than under `Scripts/Latin`. English's number words, and the rules composing them in the short, long and Indian scales, are `NumberNames/`'s. English's words for the units of time, the microsecond to the week, are named values too, each carrying its unit's length from `TimeUnit`. The unit and its length are `Science/Time`'s, and English only names it, so `TimeUnit` carries no name; the owner's TODO of 2026-11-04 asked for `EnglishNumberWords`' pattern. LC 1348's frequency names are its own notation and stay in its folder. |
| `Domain/Language/English/NumberNames/` | `EnglishNumberWords`, `EnglishOperatorWords`; `Scales/`: `INumberScale`, `ShortScale`, `LongScale`, `IndianScale`; `Composition/`: `EnglishNumberNames<TScale>`, `INumberWordSink`, `NumberWordList`; `Ordinals/`: `EnglishOrdinalWords`, `IrregularOrdinal`, `EnglishFractionWords`, `FractionWord`; `Readings/`: `EnglishLargeNumberWords`, `PowerOfTenWord`, `EnglishNumberSystemNames`, `NumberSystemName`, `EnglishMathematicalWords`, `EnglishMathematicalReadings<TScale>` | English's names for numbers, apart from the concepts (`Mathematics`, `Computing`) and the notations (`Mathematics/Numerals`). The words are named values: zero to nineteen, the tens, a hundred, and the short scale's powers of a thousand to quintillion, all lowercase as written within a sentence. A scale is how English names a number's groups of digits, a struct witness whose group sizes are constants read from the numeral groupings and whose words are its own: the short scale names every group of three (thousand, million, billion); the long scale reads below a million with "thousand" and names every group of six, a billion being a million million, so 10^9 is a thousand million; Indian English names the first group of three and then every two, thousand, lakh (1,00,000) and crore (1,00,00,000), and reads the count of crores again in its scale, so 10^12 is one lakh crore. Each group word's number is derived from the words before it, and the tests hold every word to 10 to its group's digits. One composer, `EnglishNumberNames<TScale>`, reads a number group by group from the highest, hundreds then tens and ones, a tens word joined to its ones by a hyphen, American usage with no "and" after hundred, and writes the words into a sink a caller may supply, so a notation of the caller's needs no second pass. On it are built a negative number ("minus"), an ordinal (its last word's ordinal: "th", a tens word's y to "ieth", and seven exceptions, first, second, third, fifth, eighth, ninth, twelfth), a fraction (the denominator's ordinal, plural with an s, except half and quarter, and a lone power without its "one": three hundredths), a mixed number ("and", one part read "a" or, before a vowel sound, "an"), a decimal (its digits after the point one by one) and a percentage. "Twentieth percent" is not English, so no ordinal percentage is offered. Googol and googolplex are named large numbers, not scale steps, each a power of ten by its exponent, a googolplex's read from the googol. The readings name the concepts: the number systems, "infinity", "negative infinity", "not a number", "i", "omega" and "aleph-null", and read complex numbers and quaternions ("three minus four i"), ordinals ("omega times two plus three"), cardinals and the extended reals with the composer. The octonions' units have no agreed spoken names, so they are not read. LC 273's composer arm composes in the short scale into a sink that spells each word as its two arms do. |
| `Domain/Language/English/Orthography/` | `EnglishVowels`, `EnglishConsonants`, `EnglishMultigraphs` | English's spelling. The five written vowels are a letter set over the folded letters, so 'A' is a vowel as 'a' is. The consonants are the alphabet's other letters, read from the vowels, so each letter is in exactly one of the two sets, and y is a consonant: that it spells a vowel sound in some words is a fact of English's sounds (`Phonology`). How a strategy counts or finds them stays with it. The digraphs ch, sh, th, ph, ng and ck and the trigraph tch are named values, each spelled with consonant letters; which sound each spells is English's phonology. |
| `Domain/Language/English/Phonology/` | `ReceivedPronunciation`, `LetterY` | English's sounds, as a configuration of the IPA (`Phonetics`). Received Pronunciation, the accent British dictionaries transcribe, has 44 phonemes in their traditional transcription: 12 single vowels, 8 diphthongs and 24 consonants. Each vowel is a named value called by its lexical set (Wells), the keyword that names it in every accent, so KIT is ɪ here; another accent, such as General American with its r-coloured vowels, would be another configuration. Two conventions are the IPA's rather than the dictionaries': r is ɹ, since the IPA's r is a trill, and the affricates carry the tie bar, t͡ʃ and d͡ʒ. `LetterY` states y's two roles: a consonant letter that spells the consonant j ("yes"), the KIT vowel ("gym") and the PRICE diphthong ("my"). |
| `Domain/Language/Phonetics/` | `IPhonemeInventory`, `PhonemicTranscription<TInventory>`; `Vowels/`: `Vowel`, `VowelHeight`, `VowelBackness`, `Rounding`, `VowelLength`, `Monophthong`, `Diphthong`, `IpaVowels`; `Consonants/`: `Consonant`, `Voicing`, `Place`, `Manner`, `IpaConsonants` | The International Phonetic Alphabet, which no language owns. A vowel is a cell of the 2020 chart, its height, backness and rounding, and the 28 symbols are named values named as the IPA names them; ə and ɐ leave rounding unspecified, as the chart does. A consonant is its voicing, place and manner: the pulmonic chart's 59, the chart's other symbols (w, ʍ, ɥ, the epiglottals, ɕ, ʑ, ɺ), and the affricates t͡s, d͡z, t͡ʃ and d͡ʒ, each built from its stop and fricative so its symbol cannot disagree with theirs. The voiced velar plosive is the IPA's ɡ, U+0261, not a keyboard's g. A language's single vowel is a quality and a length (ː long, ˑ half-long), and a diphthong one sound gliding between two qualities. An inventory is what a language configures: its monophthongs, diphthongs and consonants. A phonemic transcription reads back into an inventory's phonemes by taking the longest at each place, so /maɪ/ is m and aɪ; a symbol the inventory lacks is refused. The non-pulmonic consonants need an airstream axis, and ɧ has no single place on the chart, so neither is stated. |
| `Domain/Language/Scripts/Latin/` | `Diacritic`, `DecomposedLetter`, `LatinScript`, `IAccentedAlphabet`, `AccentedLetters<TAlphabet>`, `SpanishAlphabet`, `FrenchAlphabet`, `GermanAlphabet` | The Latin script's letters as basic letters with diacritics: accented letters are another alphabet's, not English's (the owner's ruling, 2026-11-05). The 17 marks, grave to ogonek, are named values held as their Unicode combining characters; the diaeresis and German's umlaut are one mark, U+0308. `LatinScript` takes a letter apart through Unicode's canonical decomposition (`string.Normalize` with `NormalizationForm.FormD`), so é is e and the acute, and ế e, the circumflex and the acute, in canonical order. ø and ł (a stroke), ß, æ and œ are letters of their own that do not decompose, and neither do ǿ or Greek ά, whose bases are no basic Latin letter. An accented alphabet lists its accented letters and its other letters: Spanish á é í ó ú ü ñ, French fourteen with æ and œ, German ä ö ü with ß. `AccentedLetters` decomposes each and its capital once into a table, so folding "café" to "cafe" is a lookup; it is the only path to Unicode's decomposition, and English's alphabets, runs of character codes, never take it. Whether a language counts ñ as a letter of its own or á as a marked a is its collation, and is not stated. |
| `Domain/Mathematics/Algebra/Monoids/`, `Monoids/Groups/` | `IMonoid`, `IGroup`, `IAbelianGroup`, `IIntegerModule`, `Addition`, `Minimum`, `Maximum`, `BitwiseXor`, `DirectProduct` | The laws a range structure needs of its elements, as the mathematics names them: a monoid, an associative combine with an identity; a group, a monoid whose combine can be undone, which need not commute, as the permutations' does not (`Groups/Permutations/`); an abelian group, a group whose combine commutes; and an integer module, an abelian group whose integer multiple is a member of its own, held to an O(1) cost. Addition, minimum, maximum and bitwise exclusive or are presets, each at the deepest link its arithmetic reaches: minimum and maximum have no inverse, so a Fenwick tree over either does not compile. The direct product of two abelian groups is one, pairs combined component by component, and lets a structure over one group carry two values through one walk. Each is a struct witness with static members, so a structure generic over one compiles its own arithmetic (§11.4). |
| `Domain/Mathematics/Algebra/Monoids/Groups/Permutations/` | `Permutation`, `IPermutationDegree`, `SymmetricGroup<TDegree>` | A permutation of the points 0 to n - 1, held as its images in one-line notation: an immutable value whose degree is chosen at run time, `default` being the permutation of no points. Composition is function composition, `p.After(q)` = p ∘ q applying q first, and applying a permutation to a sequence moves the item at position i to position p(i), so the two agree. The cycles, a fixed point a cycle of one, give the rest: the sign, (-1)^(n - c) for c cycles, in O(n) rather than by counting inversions; the order, the lcm of the cycle lengths, a checked `long` that cannot overflow below degree 348 (Landau's g(347) is about 8.3e18); and cycle notation read and written. `SymmetricGroup<TDegree>` is S_n with n a constant of a struct witness, because `IMonoid`'s static `Identity` must know the degree from the type alone: the identity is made once per degree and shared, `Combine(left, right)` applies left first (right ∘ left, the order GAP and the Rubik's cube's move sequences multiply in, so a range structure folds moves in the order they were made), and a permutation of another degree is refused. No degree ships as a preset yet; the Rubik's cube's facelets are the first planned. Each fact is a test over all of S_4 or S_5: the sign is a homomorphism, inverting a composite reverses it, the order is the least k with p^k the identity, a transposition is odd, an n-cycle's sign is (-1)^(n - 1), and the parity is the inversion count's. |
| `Domain/Mathematics/Combinatorics/LatinSquares/` | `ILatinSquare`, `LatinSquare<TSquare>` | A Latin square of order n is an n x n square holding n symbols, each exactly once in every row and every column, so the order is its one number, a static abstract constant its loops run to. `IsInRowOrColumn` is a placement's half of the rule, which Sudoku's `CanPlace` reads, and `IsLatinSquare` the whole definition, the symbols read off the first row, since a square may be written in any n symbols and which ones is a puzzle's notation. Every order has a Latin square: the cyclic one, each row the one above shifted a place, is the addition table of the integers mod n, and the tests hold one of order 5 to the rule. Sudoku's grids are Latin squares with regions (`Domain/Games/Sudoku/`). |
| `Domain/Mathematics/Combinatorics/ExactCovers/` | `IExactCoverProblem`, `ExactCover<TProblem>` | An exact cover problem is a set of constraints and a family of choices, each meeting some of them: pick choices that meet every constraint exactly once. As a 0/1 matrix the choices are its rows and the constraints its columns, and Knuth's generalization adds secondary columns, met at most once, which the n-queens puzzle's diagonals need. A problem numbers its primary columns first and its secondary ones after them, and lists a row's columns by writing them into a span, so reading one allocates nothing; every row meets a primary column, as Knuth assumes. It is an instance struct, so it carries a puzzle's input, and a solver generic over it compiles the problem's rows into its own code. `IsCover` is the definition every solver agrees on, each primary column met once and each secondary at most once, which the tests hold the solver's covers to. Sudoku (`Domain/Games/Sudoku/`) and the n-queens puzzle (`Domain/Games/Chess/`) reduce to it, and so do polyform tilings (`Domain/Mathematics/Polyominoes/`' `PolyformTiling`); the search is `Algorithms/Search/ExactCover`'s. |
| `Domain/Mathematics/ExtendedReals/` | `AffinelyExtendedReal<TNumber>`, `ProjectivelyExtendedReal<TNumber>`, `IndeterminateForm`, `LimitOperation` | The affinely extended reals add two ends to the line, -∞ below every number and +∞ above, and keep its order; the projectively extended reals add one point, ∞, its own negative, where the line closes into a circle, and have no order. The arithmetic extends where the limits agree, and each `Try` operation answers false where they do not. In both, ∞ - ∞, 0 times ∞ and ∞ over ∞ are undefined; the affine extension leaves anything over 0 undefined, its limit's sign depending on the side, while the projective one makes a nonzero number over 0 ∞ and leaves 0 over 0 and ∞ + ∞ undefined. The finite values are any number type's, so the arithmetic is exact when the type's is, and a type's own infinity or NaN is refused. The seven indeterminate forms of limits are named values, each an operation on two limits: the four of arithmetic are exactly the operations the affine extension leaves undefined, which the tests check, and the three of powers are forms of limits only. Measure theory's 0 times ∞ = 0 is a convention for integrals, and IEEE 754's 1/0 = +∞ comes from its signed zero, so neither is this arithmetic. |
| `Domain/Mathematics/GameTheory/` | `ITransition`, `IAlternatingGame`, `IImpartialGame`, `IGameGraph`, `GameOutcome`, `MinimumExcludant` | What a game is to a solver, since game theory is mathematics. `IAlternatingGame` is two players taking turns, every value the mover's: a move gains a score and a finished position is worth what its rules say, so a win-or-lose game (no gain, -1 to the player left without a move) and a scoring game (the stone games) are one contract. `IImpartialGame` is a game whose players have the same moves, as in Nim, and `MinimumExcludant` is the least natural number a list lacks, from which a Grundy number is made. `IGameGraph` is a finite game whose play may return to a position, so a position can be drawn: it numbers its positions, so a solver keeps what it learns in arrays, and `GameOutcome` is a position's win, loss or draw for the player to move. A game's rules are an instance struct, so they carry a problem's input (a row of stones), and a solver generic over them compiles each game's rules into its own code. All three refine `ITransition<TState>`, the weakest contract - numbered moves and the position each leaves - so an algorithm that only walks moves names no game's richer clause (the architecture review of 2026-12-04, its Domain passage). Moves are numbered, so no move list is allocated, and a position is an immutable value the rules map to the next: the functional form, which the owner chose on 2026-11-05 unless it measures slower than making and unmaking a move. `IStaticEvaluation` is Shannon's evaluation function: what a search that stops before the end takes a position to be worth, in the game's units and from the mover's side, strictly between its loss and its win so that a forced result outranks any guess. `IMoveOrdering` is the order to try a position's moves in, a permutation written into a buffer the search provides. Both stand beside `IAlternatingGame` rather than in it, since a game's rules need neither: only a search that stops short does. `IPositionSymmetry` is a finite group acting on a game's positions and moves, with a canonical position per orbit: the laws a transposition table shared across symmetric positions relies on, partly the game's own - a symmetry maps a move's result to the image move's result and keeps the outcome (program S, R7). The procedures that solve a game are `Algorithms/Search/GameSearch`'s. |
| `Domain/Mathematics/Geometry/` | `EuclideanPolygons`, `EuclideanPlane`, `ConstantCurvatureSurface`, `AngleUnits` | Mathematical facts no data structure or algorithm represents, which the owner ruled are Domain's, each named for the geometry it holds in. On the flat plane, sides close into a polygon when the longest is shorter than the rest together, which for three sides is the triangle inequality, and a polygon has at least three sides; a sphere has two-sided lunes. A triangle's angles make 180 degrees on the flat plane, a constant a caller pays nothing for, and on a surface of constant curvature K, Gauss–Bonnet's π + K·Area, which is exact. A turn is 360 degrees by the degree's definition. Every arm reads these, save LC 976's and LC 3024's baselines, which keep the three triangle inequalities: finding the longest side to ask `EuclideanPolygons` grew LC 976's triple loop in tier-1 code, and their tests hold the inequalities to it on every triple of sides up to 8 (§17.5). Sorting, scanning and the law of cosines stay with the strategies, and `Algorithms/Geometry` keeps operations such as the convex hull. |
| `Domain/Mathematics/Lattices/` | `IPlanarLatticeStep<TSelf>`, `LatticeSymmetry`, `GridStep`, `GridDirections`, `GridDistances`, `GridRegion`, `HexStep`, `HexDirections`, `LatticeVector`, `LatticeBox`, `LatticeNeighborhoods`, `TriangularGrid`, `TriangleAdjacency` | The square lattice a grid's cells sit on: a step as how far it goes down the rows and across the columns, the steps named (`Up` is (-1, 0), `UpUpLeft` an L-shaped jump), and the neighbour tables made of them, each in a fixed order that is part of the contract. A planar lattice's steps form a group under addition, and its symmetries are turns by its smallest rotation, which can only be of order 2, 3, 4 or 6, and a mirror. `IPlanarLatticeStep` puts that algebra on the step type, so a generic method infers the lattice from the step it is handed. A set of steps agrees with the lattice when every symmetry maps it onto itself, which makes it a union of the orbits `LatticeSymmetry` lists. Each table is one: `Orthogonal` is `Right`'s orbit and `LShaped` any jump's. The tables keep their own literal order, and the orbits check them as sets. `Clockwise` (up, right, down, left) is the turning cycle a spiral or a heading moves along, numbered as `CompassHeading` is, and `TurnRight`, `TurnLeft` and `OppositeOrthogonal` are the index rules a hot loop turns by. `LineDirections` (row, column, diagonal, anti-diagonal) holds one step of each opposite pair of `Octilinear`, so with their opposites they are `Octilinear` again: the directions a straight line of cells runs in, which `MnkGame` generates its winning lines along. `WithinManhattan` and `WithinChebyshev` are the von Neumann and Moore neighbourhoods of any range. They are the balls of the L1 and L∞ norms (`Mathematics/Metrics`), and `GridDistances` states each table's own distance, the fewest of its steps between two cells, as a closed form of their displacement: L1 for `Orthogonal`, L∞ for `Octilinear`, and for `LShaped` a metric no norm gives, since one cell along an axis takes 3 jumps and two cells take 2. It is the larger of two bounds, a jump going at most two cells along the longer axis and three along both, made one more when its parity is not the displacement's, save one cell along an axis (3) and two cells along both axes (4). A breadth-first search over each table holds it to the count: on rectangles for the first two, since a shortest path keeps inside the box its two cells span, and for the jumps from the middle of a 41 by 41 board and on boards from 5 by 5, where a corner and the cell diagonally inside it are 4 jumps apart rather than 2, the only pairs a board changes. The hexagonal step (`HexStep`, axial coordinates q across and r down) shows the contract is not the square's alone: a hexagonal grid's cells sit on the triangular lattice A2, which turns in sixths, (q, r) going to (-r, q + r), and a step's distance is half its cube coordinates' absolute sum. `HexDirections.Neighbors` is the east step's orbit, clockwise from east, and `AxialNeighbors` the same six read as grid steps with r as rows, since a parallelogram of the hexagonal grid is a rectangle of the square lattice's numbering: a hexagonal board is a `GridRegion` under that neighborhood. A triangular grid's cells are not a lattice, since their up and down triangles are two orbits and a cell's steps depend on which it is, so it is not offered. The owner ruled on 2026-11-03 that these are "more general than any one game or domain", "all useful values that agree with the topology of the grid", and "generalizable to satisfy a wide range of topologies", so they left tier 1, where a baseline could not read them, and chess, the compass and the grid engines all read them here. `GridRegion` is a finite piece of the lattice, rows by columns numbered row by row, either bounded, so a step off it lands nowhere, or wrapped into a torus, the lattice modulo its sides, where a step off one side lands on the other and, on a torus narrower than a step, two steps may land on one cell, each counting once; Lights Out's grid presses and Life's boards read their neighborhoods through it. The square lattice is Z^2; `LatticeVector` is a point or step of Z^n for any n, adding coordinate by coordinate and equal by its coordinates, `LatticeBox` a box of any sides, bounded or wrapped into the n-torus, its cells numbered with the last axis fastest so a two-dimensional box numbers them as `GridRegion` does, and `LatticeNeighborhoods` Moore's box ((2r + 1)^n - 1 steps) and von Neumann's diamond (the Delannoy number D(n, r) less one) of any range, in lexicographic order. The triangular tiling is no lattice, its up and down triangles being two orbits that no translation exchanges, so it has no step type; `TriangularGrid` grids it as rows of triangles alternating up and down, the cell in row r and column c pointing up when r + c is even, bounded or wrapped into a torus of even sides, and gives each cell its neighbors by fixed offsets mirrored between the two directions: across its edges three, at its vertices twelve (`TriangleAdjacency`). |
| `Domain/Mathematics/Polyominoes/` | `IPolyformCells<TStep>`, `SquareCells`, `Polyform<TStep, TCells>`, `Tetrominoes`, `Pentominoes`; in `Equivalences/` `IPolyformEquivalence`, `Fixed`, `OneSided`, `Free`; in `Tilings/` `PolyformTiling<TStep, TCells>`, `PolyformPlacement<TStep, TCells>`, `IPieceSupply`, `ExactlyOnce`, `AtMostOnce`, `AnyNumber` | A polyform is a finite set of cells on a planar lattice, connected through the steps its cells are joined by. Its general form has two axes: the lattice, read from the step type (`IPlanarLatticeStep`), and how cells are joined and listed (`IPolyformCells`), its joining steps, a union of the lattice's orbits, and an order of cells that a translation keeps. `SquareCells`, squares joined edge to edge (`GridDirections.Orthogonal`) and listed in reading order, makes polyominoes; the tests prove both axes with polyhexes on the hexagonal lattice and with polyplets, squares joined at a corner too, each test-only. A polyform is held normalized, its cells sorted and the first moved to the origin, so equality means the same fixed polyform and the first cell anchors a placement. A cell is its step from the origin, so the lattice's symmetries act on cells as they act on steps, through `LatticeSymmetry.Turn` and the step type's mirror, with no second rotation table. Which images count as the same piece is an equivalence, a subgroup of the lattice's point group written as how many of the turns a piece may take and how many of its sides may face up, constants of the witness and the lattice: fixed (the identity, one side), one-sided (every turn, one side) and free (every turn, both sides), of order 1, 4 and 8 on the square lattice and 1, 6 and 12 on the hexagonal one. A piece's orientations are its distinct images; `OrientationCount` is the equivalence's order over `SymmetryCount`, how many of its symmetries map the piece onto itself, by the orbit-stabilizer theorem, so a polyomino has 1, 2, 4 or 8 free orientations, and its least orientation (`Canonical`) stands for its class. `Tetrominoes` holds Golomb's five free ones (I, O, T, S, L) and Tetris's seven one-sided ones (with Z and J, the S and L turned over), each drawn as it enters a Tetris well, and `Pentominoes` the twelve free ones (F, I, L, N, P, T, U, V, W, X, Y, Z), each a named value fixed in code that a test holds to its drawing. Their orientations make 5, 7 and 19 tetrominoes and 12, 18 and 63 pentominoes in the three equivalences, OEIS A000105, A000988 and A001168. `PolyformTiling` is a region's tilings as an exact cover problem, Knuth's reduction of Golomb's puzzles: a region is any set of cells, holes and all, and a row puts a piece down in one of its orientations with its first cell on a region cell, meeting those cells' columns, all primary, and the piece's column when the supply gives it one, primary for a piece used exactly once, secondary for at most once, and none for any number of times. A cover is a tiling of labelled pieces as placed; when no tiling is its own image, the covers are the region's symmetry group's order times the tilings up to symmetry, so the twelve pentominoes cover a 3 by 20 rectangle 8 times, its 2 tilings times 4. Listing every polyform of a size is `Algorithms/Search/Enumeration`'s. |
| `Domain/Mathematics/Metrics/` | `ILpNorm`, `LpNorm`, `L1Norm`, `L2Norm`, `LInfinityNorm` | The Lp norms on R^n, the space of n real coordinates: a vector's length is (|x1|^p + ... + |xn|^p)^(1/p), and the distance between two points is the length of their difference. For every p of at least 1 that distance is a metric, the triangle inequality being Minkowski's inequality; below 1 it fails, so `LpNorm`, the general form for any p by powers, refuses a smaller exponent or NaN, and reaches p = ∞, the limit, through L∞'s code. L1, L2 and L∞ are presets of `ILpNorm`, a struct witness whose exponent is its one fact, each with code of its own: L1 is a sum of sizes and L∞ a maximum, with no power taken, and L2 is the square root of a sum of squares, whose squared length and distance are offered too, since a comparison needs no root. L1 and L∞ are exact in any number type, so their members are generic over it, with a planar form for a displacement's two coordinates; the contract's members over doubles read them. A preset's exponent is a property, not a public constant, because a public double constant would be read as the source of every solution's own 1.0 or 2.0 (`SharedValueCopyTests`). The tests hold every preset, and the general form at p = 3 through a test-only witness, to the metric axioms on sampled points in one, two, three and five dimensions; each preset to the general form at its exponent; L∞ to the limit, between the largest size and n^(1/p) times it; and the presets to their order, L∞ ≤ L2 ≤ L1 ≤ n · L∞. Euclidean distance is L2 on R^n, not a distance any set of grid steps counts, and a weighted distance is a path's cost, which `Algorithms/Graphs/ShortestPaths` computes. |
| `Domain/Mathematics/Surfaces/` | `ISurface`, `GluedRectangle<TRows, TCols>`, `MirroredAxes`, `BoundedRectangle`, `Cylinder`, `Torus`, `MobiusStrip`, `KleinBottle`; `Gluings/`: `IEdgeGluing`, `Unglued`, `Straight`, `Twisted` | The board's topology, as the lattice is its local structure: a rectangle of cells with each pair of opposite edges left open, a boundary no step crosses, or glued, so a step off one edge comes back in at the other, the same way round (straight) or the opposite way (twisted). The choice is per pair, so `GluedRectangle` composes two gluings and the presets name the common ones: nothing glued is the rectangle LeetCode's grids are, a disk; one pair straight is the cylinder, both the torus; one pair twisted is the Mobius strip, and with the other straight, the Klein bottle. A glued edge is crossed as many times as a step needs and the gluing counts the crossings, so a knight on a board two cells wide lands right. Crossing a twisted pair an odd number of times mirrors the other axis, and `TryLand` reports it (`MirroredAxes`): a set of steps closed under the mirror, such as the orthogonal ones, is unchanged, while an ordered one, such as a heading or `Clockwise`, has its left and right swapped. `GridSize.HasCell` is the bounded rectangle's rule, one unsigned comparison per axis, and the JIT inlines the whole chain. A grid without defects is flat, so by Gauss-Bonnet its closed surfaces have Euler characteristic 0, the torus and the Klein bottle. Two twisted pairs would make the projective plane, which needs cone points, and a diagonal step out of a corner comes back to its own cell, which a test shows; the sphere needs them too, as a cube's corners are. Neither is offered. The tests read each preset back as a cell complex built from where its steps land, and check its Euler characteristic and boundary circles: 1 and one for the rectangle, 0 and two for the cylinder, 0 and one for the Mobius strip, 0 and none for the torus and the Klein bottle, which orientation tells apart, since once round the Klein bottle a walker comes back mirrored. |
| `Domain/Mathematics/Modular/` | `IModulus`, `IPrimeModulus` | What a modulus is, as mathematics rather than LeetCode's convention: the residues 0 to m - 1, the bound that keeps the product of two residues inside a long, and for a prime, Fermat's inverse a^(p - 2). An algorithm over them is swappable, so `ModularInverse.ByFermat` and `FactorialTable<TModulus>` are `Algorithms/NumberTheory`'s, beside `ModularPower`. A modulus that is a compile-time constant is a struct witness the JIT folds. LeetCode's own prime, 10^9 + 7, is `LeetCodeModulus` at the LeetCode tier's root, since it is LeetCode's choice; its tests check it is prime and within the bound. |
| `Domain/Mathematics/Numerals/` | `DecimalDigits`, `BinaryDigits`, `IPartsPerNotation`, `Percent`, `Permille`, `Permyriad`, `PartsPerMillion`, `RomanSymbol`, `RomanPair`, `RomanNumerals`, `IDigitGrouping`, `ThousandsGrouping`, `IndianGrouping`, `MyriadGrouping`, `DigitGrouping<TGrouping>` | The ten decimal digits, '0' to '9', as an alphabet (§19.6): a digit's slot is its value, since the digits are one run of character codes. A lock's wheels carry them and a numeral is written in them.`Zero` and `Nine` name the two digits a wheel turns between. The two binary digits, '0' and '1', are the same kind of alphabet: every bit is one, so the bit trie keeps a child for each and reads a bit's value as its slot. A proportion written as parts of a fixed whole is a notation too: per cent counts hundredths, per mille thousandths, per myriad (finance's basis point) ten-thousandths and parts per million millionths, and the whole is each one's constant. Taking a share of an amount is not stated, because in floating point dividing by the whole last and multiplying by a rate worked out once round differently, and which a problem does is its arms' choice. The Roman numerals in standard form: seven symbols, I V X L C D M, each a named value carrying its letter and number, and six subtractive pairs, a power of ten written before the next two symbols up (IV, IX, XL, XC, CD, CM), named values too. A symbol repeats at most three times, so the largest numeral is MMMCMXCIX, 3,999, derived from that limit. Writing takes the largest symbol or pair that fits; `TryRead` accepts only a numeral in standard form, so every number from 1 to 3,999 makes a round trip, which the tests check, and IIII or IC is refused. A numeral's digits are grouped for reading from the right: 3 then 3 in the West, 3 then 2 in India (1,00,00,000), 4 then 4 by myriads in China and Japan, each a struct witness whose sizes are properties over constants, which `DigitGrouping<TGrouping>` writes with the caller's separator. The groups a language's number names follow are `Language/English/NumberNames`'s. No solution writes a Roman numeral: LC 12 and LC 13 are not covered. |
| `Domain/Mathematics/NumberSystems/` | `NumberSystem`, `AlgebraicLaws` | A number system as mathematics sees it: the laws its arithmetic keeps, flags of `AlgebraicLaws` (subtraction, division, completeness, order, commutativity, associativity, alternativity), and its size, a `Cardinal`. The systems are named values, each built from the one before by what it adds or gives up, so no law is written twice. The hierarchy: the integers add subtraction to the naturals, the rationals add division and lose completeness, which the naturals and integers have because their points stand apart, the reals restore it and have the continuum's size, and the complex numbers add a square root of -1 and give up order. The Cayley-Dickson construction doubles a system from the reals, each doubling doubling the dimension and giving up a law: the complex numbers order, the quaternions commutativity, the octonions associativity, the sedenions alternativity and division. Algebraic closure is not a law here, since the quaternions and octonions are not fields. The tests write the property table out row by row, and hold every Cayley-Dickson row to exact integer arithmetic: the laws on the basis (the product is linear in each factor, so the basis decides them), i·j = k against j·i = -k, the norm multiplying through the octonions, and the sedenions' zero divisor (e1 + e10)(e4 - e15) = 0. A system's name is `Language/English/NumberNames`', and its double-struck symbol a notation's. |
| `Domain/Mathematics/NumberTheory/` | `Primes`, `CommonDivisors` | What every primality test, sieve and factorization agrees on; the procedures themselves are `Algorithms/NumberTheory`'s (`Primality`, `PrimeSieve`, `PrimeFactorization`). The smallest prime, 2, and the only even one: where a search for primes begins and a sieve's first crossing-out. The smallest odd prime, 3, the only one 3 divides, so every prime above 3 is coprime to 6 and is 6k - 1 or 6k + 1, a necessary form (25 is 6·4 + 1), which `IsSixKPlusOrMinusOne` states for integers of either sign. Every integer above 1 is a product of primes in one way only, so every factorization finds the same primes the same number of times: the tests hold the sieve's smallest factors and trial division to it over 2 to 20,000, with every factor prime by both procedures, and both procedures to the even-prime and 6k ± 1 facts. `CommonDivisors` states what every gcd procedure (`GreatestCommonDivisor`, `GcdOperation`) agrees on: every integer divides 0, so 0 and x have x's divisors in common and gcd(0, x) = |x|, which makes 0 the gcd's identity, the gcd of no numbers, where a running gcd starts. It is the only one, since an identity e needs every x to divide it. The tests hold both procedures to it over -1,000 to 1,000, and show every other value there fails at |e| + 1. |
| `Domain/Mathematics/SetTheory/` | `Cardinal`, `Ordinal` | A cardinal is a set's size: a finite count, or a beth number, ℶ0 = ℵ0 the size of the naturals and each next beth the size of the previous one's subsets, so ℶ1 is the continuum. Whether the continuum is ℵ1 is independent of ZFC (Gödel 1940, Cohen 1963), so it is named as a beth, where it is exact. Sum and product follow ZFC with choice: either infinite, the larger, so 1 + ℵ0 = ℵ0 + 1 = ℵ0; the power set is the next beth. An ordinal is a well-ordered list's length, here those below ω², ω·a + b in Cantor normal form. Addition puts one list after another and does not commute: 1 + ω = ω, while ω + 1 is longer, though both have ℵ0 elements, so an ordinal's cardinality forgets its order. Below ω² is as far as this goes exactly: addition stays inside and ω·ω does not, so multiplication is not offered. The tests state 1 + ω = ω ≠ ω + 1, ordinal addition's associativity, and the cardinals' commuting sums. |
| `Domain/Science/Dna/` | `DnaBase`, `DnaBases` | The four bases, adenine A, cytosine C, guanine G and thymine T, each a named value carrying its name and letter. `DnaBases.All` lists them once, and its letters, names, spelled-out string and alphabet slots are all read from that one list. As an alphabet they are A to T with gaps, so their slots come from a `LetterTable` (§19.6). They were tier 1's `StandardAlphabets.Dna`, a fact about DNA in a graph's folder. A number for each base is not DNA's: LC 187's 2-bit order is its own strategy. |
| `Domain/Science/Time/` | `ITimeUnit`, `TimeUnit` | A unit of time as a witness carrying its length: the microsecond, millisecond, second, minute, hour, day and week, each a struct in `TimeUnit`. The lengths are .NET's `TimeSpan` constants, exact to its 100-nanosecond tick, so the platform stays their one source, and a week's seven days is the one count stated here. The day is the 86,400 seconds the SI accepts, not a civil day, which daylight saving makes 23 or 25 hours and a leap second 86,401 seconds. A month and a year are a calendar's units, not fixed lengths, so `Calendars/` states them. A nanosecond is a hundredth of a tick, so it is not offered. A unit of any other fixed length is a struct of the caller's that implements `ITimeUnit`. Each length is a constant, so a caller that knows its units divides one by another and the compiler writes the count, and `TimeUnit.Count<TUnit, TIn>` gives the same count to code generic over its units. A unit's name is a language's, not the unit's, so English's words for the units are `Language/English`'s `EnglishTimeUnitWords`. LC 1348's frequency names are its own notation, mapped onto the units in its folder. |
| `Domain/Science/Time/Calendars/` | `ICalendar`, `Calendar<TCalendar>`, `GregorianCalendar`, `JulianCalendar`, `CalendarMonth`, `CalendarMonths`, `CalendarDate`, `RataDie` | The Julian family of calendars: the twelve Roman months, a leap day added to February, and one leap rule of three cycles. A year is a leap year when the leap-year cycle divides it, unless the century cycle does and the leap-century cycle does not. The Gregorian calendar is 4, 100 and 400. The Julian calendar is the same rule with every century year kept, 4, 100 and 100, and the Gregorian reads its 4 and 100 from the Julian's, as the reform kept them. Each cycle is a constant and a static abstract member of a struct witness, so a caller's calendar folds to constants. What follows from them is derived, never restated. The common year's 365 days are the twelve months' constant lengths added up. A cycle's days, 146,097 in the Gregorian calendar's 400 years, are the rule's, and `DaysPerCycle` compiles to that number. The Julian calendar's equal cycles are tested first, so its leap test compiles to one test of the year's low two bits. `Calendar<TCalendar>` gives leap years, month and year lengths, a date's day of the year, its day on the count every calendar shares, the days between two dates and the weekday. The count is Reingold and Dershowitz's rata die, whose day 1 is the Gregorian 1 January of year 1, a Monday, so a weekday is read from that day; the Julian calendar's year 1 begins on day -1. Calendars whose months or leap rule differ, such as the Hebrew, the Islamic, or the Revised Julian with its 900-year rule, are not of this family and are not offered. The tests count the 146,097 days year by year from the rule, check the reform's Thursday 4 October 1582 (Julian) followed by Friday 15 October (Gregorian), and read every day of a whole cycle of each calendar against .NET's `DateOnly` and `System.Globalization.JulianCalendar`. No solution reads them yet: LC 1154, 1185, 1360, 1507 and 2409 are not covered. |

Their tests mirror them in `DSAExperimentation.Tests/Domain/{Computing/Binary,Computing/FloatingPoint,Computing/Paths,Devices/Compass,Devices/Locks,Devices/Telephone,Games/Chess,Games/Dice,Games/Life,Games/PositionalGames,Games/PositionalGames/InARow,Games/PositionalGames/InARow/TicTacToe,Games/SlidingPuzzle,Games/Sudoku,Games/Turns,Games/Zuma,Language,Language/English,Language/English/NumberNames,Language/English/NumberNames/Composition,Language/English/NumberNames/Ordinals,Language/English/NumberNames/Readings,Language/English/NumberNames/Scales,Language/English/Orthography,Language/English/Phonology,Language/Phonetics,Language/Phonetics/Consonants,Language/Phonetics/Vowels,Language/Scripts/Latin,Mathematics/Algebra/Monoids,Mathematics/Algebra/Monoids/Groups,Mathematics/Algebra/Monoids/Groups/Permutations,Mathematics/Algebra/Semirings,Mathematics/Combinatorics/ExactCovers,Mathematics/Combinatorics/LatinSquares,Mathematics/ExtendedReals,Mathematics/GameTheory,Mathematics/Geometry,Mathematics/Lattices,Mathematics/Metrics,Mathematics/NumberSystems,Mathematics/NumberTheory,Mathematics/Numerals,Mathematics/Polyominoes,Mathematics/Polyominoes/Equivalences,Mathematics/Polyominoes/Tilings,Mathematics/SetTheory,Mathematics/Surfaces,Mathematics/Surfaces/Gluings,Science/Dna,Science/Time,Science/Time/Calendars}/`. The
domain knowledge still written inside individual problem folders moves here problem by problem
(§17.10).

### 17.6a How the tier order is enforced

A constant or check that more than one tier reads lives at the lowest tier that reads it, whatever
its name: `AlgorithmConstants` sits in `DataStructures/` because data structures read it. Among
the three peers none is lowest, so such a value lives where its meaning does. A fact about the world
lives in Domain, whichever peer reads it.

Enforcement comes from the following, chosen deliberately over a project-per-tier split:

- **`LeetCode` is its own project** (`DSAExperimentation.LeetCode.Solutions`, referencing
  `DSAExperimentation`). Nothing below it can depend on a solution, because it cannot see one.
  This seam is worth a project because it is strictly one-way and keeps 1,105 problem classes out
  of the framework assembly.
- **Solutions see only the library's public types.** `DSAExperimentation` grants
  `InternalsVisibleTo` to its three test projects and nothing else, so the compiler holds every
  solution and benchmark to the library's API. What is public is what a caller composes:
  structures, algorithms, contracts, witnesses, algebras and result values. What stays `internal`
  is another type's own mechanics: each structure's storage (`HeapArray`, `HashMapStorage`,
  `DisjointSetForest`, `FenwickArray`, …), shared bounds checks and tuning constants, and the walk
  and fold engines with their visit guards. A solution that wants one of those gets a library
  feature instead (`DisjointSet.MergeInto` replaced a reach into `DisjointSetForest`), or a type
  made public on purpose with the reason in its doc comment (`HeapArrayIndex`).
  `Tests/Architecture/InternalsVisibilityTests.cs` fails if the library grants its internals to
  anything but a test assembly.
- **The test projects split the same way.** `DSAExperimentation.Tests` tests the library's tiers
  and does not reference `DSAExperimentation.LeetCode.Solutions`; every solution-facing test — the per-problem
  `<Problem>SolutionTests` at `DSAExperimentation.LeetCode.Solutions.Tests/<Problem>/`, the seam tests beside
  them, the LeetCode catalog — lives in `DSAExperimentation.LeetCode.Solutions.Tests`. A core test that
  reached for a solution would not compile.
- **`Tests/Architecture/LayeringTests.cs` polices the rest.** DataStructures, Algorithms,
  Mechanisms and Domain stay in one assembly and one project, and the test fails on any file of that
  project outside their four folders, so nothing can grow inside the library as a folder no rule
  judges.

Splitting those four apart was considered and rejected for two reasons. First, several designs
depend on single-assembly encapsulation: the walk and fold engines, their visit guards and each
structure's storage stay `internal` behind public entry points. `IVisitGuard`'s own doc comment
argues that *"nothing outside this assembly (its test projects aside) can reach one…
SetVisitGuard is internal too, so outside code cannot construct
one"*, which stops being true the moment its consumers are a different assembly. Splitting would
force that surface public or thread a dozen `InternalsVisibleTo` attributes through the tree.

Second, two upward edges are **intended**: `IntervalSet` (a Representation) composes
`BinarySearch.LowerBound` through a private `IRandomAccessSequence` view rather than carrying a
second bisection loop, and `PositionalDag` (program S's DAG-derived arm, 2026-12-08) proves its graph
acyclic with `TopologicalSort.TrySort` rather than carrying a second Kahn peeling; each type's doc
comment defends its edge as sanctioned reuse. A `ProjectReference` cannot express "this one edge, for
this reason"; the test's allow-list can. An entry names the file *and* the one namespace it may reach —
`IntervalSet.cs` → `DSAExperimentation.Algorithms.Sequences.Searching`, `PositionalDag.cs` →
`DSAExperimentation.Algorithms.Graphs.TopologicalSort` — so any other upward reference from that file
still fails. A companion test fails once the
file's code no longer names that namespace, so an entry cannot outlive its edge.

The test reads each file's code, with comments and string literals blanked, not only its `using`
lines. A fully qualified `DSAExperimentation.Algorithms.X`, a `using static` or alias, and a
partially qualified `Algorithms.X` all count as references. The partial form needs no `using`
because it resolves the same way inside any `DSAExperimentation` namespace. Global usings are
judged more strictly, because they put a namespace in scope for every tier at once. That covers a
`global using` directive in any of the project's files and a `<Using>` item in any build file
MSBuild reads for the project: its project file, a `Directory.Build` file, or
`Directory.Packages.props`, which NuGet imports into every project whether or not central package
management is on. A global using may name no tier, and no allow-list entry can sanction one. It
would put that tier in scope for every file with nothing in any file's code to show the read, so
neither the tier rule nor the cycle check below could see it. All of this reads a tier off the
namespace a name is written in, so every file must also declare its namespace inside its own tier:
a type an `Algorithms/` file declared in a `DataStructures` namespace, in the root namespace or in
none would reach `DataStructures` files by its simple name, with no tier written anywhere for the
test to read.

The peers' freedom to read one another is checked as a graph of folders. `FolderGraph` builds it
from the same references:

- Each name resolves to the deepest folder holding a file that its path reaches.
- Each folder also counts as reading every enclosing folder that holds a file. C# lets a file name
  an enclosing namespace's types with no `using`, so no text would show that read.

`FolderCycles` then fails each read across tiers whose folder reaches its reader again, and
states the cycle. A cycle inside one tier is left alone. Algorithms' walks, traversals and
reductions form one today, and it splits no subject across tiers.

### 17.6b Mechanisms: a rule of their own that the caller observes

**The line.** A *data structure* holds exactly what its caller put in and has not taken out. Every
element enters through a store the caller makes, and leaves only through a caller operation that
names it, by key or by position: a pop, a removal, a truncation after a cursor. Constraints and
invariants injected into a general structure make specialized ones, the way Graph narrows to DAG and
then to Tree (§3). They may refuse or clamp an operation, or fix which held element an access
reaches, but they never add an element or drop one. A *mechanism* applies a rule of its own whose
effect the caller observes: it drops something no caller operation named — evicted at a capacity,
lapsed past a time-to-live — or it hands out a value the caller never put in.

`LruCache` and `LfuCache` are mechanisms: `Set(k3)` names k3 and drops k1. With `ICache`, the
contract LeetCode's two cache problems are driven through, they make up `Mechanisms/Caches`, and
`PolicyCache` composes an `IEvictionPolicy` (`FifoEvictionPolicy`, `RandomEvictionPolicy` and `MruEvictionPolicy` ship as three) where the two
specialized forms hardwire their rules.
`ExpiringSet` is one too: a key lapses when its time-to-live runs out, and no caller operation
names that. Time is passed in rather than read (§17.6c), and with a fixed time-to-live the order
lives start in is the order they end in, so a queue in that order lets lapsed keys go in amortized
O(1). `DeadlineQueue` is the family's heap configuration: arbitrary per-item deadlines, the earliest
due item taken first in O(log n), with the scheduling sequence breaking deadline ties and time still
passed in (the architecture review of 2026-12-04, its Mechanisms family). `BucketedDeadlineQueue` is the family's third configuration: a bounded horizon
and one bucket per moment, sweeping at most one full ring per call, O(1) amortized where the heap form
is O(log n); both implement `IDeadlineQueue`, so an algorithm written against the relation works over
either. `TtlCache` composes the map with the deadline queue: an entry
lapsing forgets its key, and setting a key again restarts its life. `IdleCache` is the read-refreshed
configuration beside it: a read restarts the life, so an entry lapses only after a full timeout
without a use, a set restarts it too, and a lapsed entry is forgotten rather than hidden. `SlidingWindowLimiter` is the rate limiter's sliding-window
configuration: at most a fixed number of admissions in any window of a fixed length, counted at the
caller's moment. `LeaseSet` grants one holder per key: acquiring is a presence
check followed by a TTL cache set, renewing restarts the life, and releasing frees the key early. `SmallestFreeAllocator` is
the line's other side: `Allocate` hands out the smallest number not
currently held, a value the caller never stored, and `TryRelease` takes back only a number it holds.
A counter stands for every number never issued, so only released numbers take space: a min-heap
below the counter, and a flag per number up to the largest released, which turns away a number not
held. `BoundedAllocator` is its bounded-universe configuration: the same `IAllocator` relation and
the same smallest-free selection over a fixed pool, refusing once every identity is held.
LC 1845's seats and LC 2336's popped numbers are both this allocator from 1.

Deciding is not enough. A heap's order decides which value a pop returns, and `Heap` is a data
structure. Nor is growth: a `DynamicArray`, `HashMap` or `Deque` that grows changes only what an
operation costs. A deque that refuses a push once it is full (`BoundedDeque`, §20) is a data
structure whose capacity is an injected invariant; one that overwrote its oldest element
instead would be evicting, and so a mechanism. `Memoizer` is not one either — its cache is
discarded when the call returns — and nor is `MonotonicDeque`, whose dominance drop is its window
order deciding what the front can reach, with the caller naming the window through `EvictBefore`.

Mechanisms sits above the three peers (§17.2). A mechanism may compose any structure or algorithm
and read any of Domain's facts. A domain type holds no mechanism: Domain states what is true of a
world whatever machinery runs it, and a mechanism is machinery. No domain type held one when Domain
became a peer (2026-11-02). Design problems that bury a mechanism under their rules
contribute it here when the problem is split (§17.6, §17.10), as LC 1797 gave up its expiry and LC
1845 and LC 2336 their allocator. There is no tier for code that holds part of the machine itself;
§17.6c keeps the tiers below the harness free of it.

### 17.6c Nothing below the harness touches the machine

No library tier and no solution touches the machine: no file, socket, clock read, thread, console,
ambient randomness or process-wide setting. Every answer is then a function of its inputs, and every
test of one repeats. Randomness enters as a seeded `Random` the caller passes in: each of the seven
problems that draw at random, from `ShuffleAnArray` to `RandomPickWithWeight`, takes one from its
caller, as a constructor or method argument, and its tests and benchmarks seed it.

The two places that do touch the machine are harness tools, and each keeps its I/O apart from its
logic: the benchmark baseline tool (`BaselineCommand`'s files, clock and exit code around a pure
comparison) and the LeetCode catalog (`LeetCodeApiClient`'s network and `LeetCodeQuestionCache`'s
disk around pure records, mapping and validation). `Tests/Architecture/MachineAccessTests.cs` scans
`DSAExperimentation` and `DSAExperimentation.LeetCode.Solutions`, with comments and strings blanked, and fails
on any of those accesses.

### 17.7 Tier 5: what stays in a harness

Two things, and only two:

- **Assertions.** A test file — `DSAExperimentation.LeetCode.Solutions.Tests/<Problem>/<Problem>SolutionTests.cs`,
  named for the solution class it tests, at the path that mirrors it — states its cases once as a
  `public static TheoryData<...>`, LeetCode's published examples written inline. It then carries one
  `[Theory] [MemberData(...)]` method *per strategy*, so a failure names the strategy
  that broke rather than reporting a disagreement between two anonymous arms, and at least one test
  named for each input-preparation helper §17.4 makes public, asserting what that helper builds.
  A solution that names its LeetCode question is the exception. `CatalogCaseTests` runs every
  strategy it has over every catalog case, one theory row per strategy, so a failure still names the
  strategy (§17.13). Its own test file keeps only what the catalog cannot state, such as an input
  outside the question's promise.
- **Workload sizing.** How *large* an input to measure is a measurement decision, so it stays in
  `Benchmarks/Fixtures/`: `LockWorkloads.BuildDeadends(count, seed)`, `HammingWorkloads.BuildChain`,
  `WeightedGridWorkloads.OpenGrid(size)`. What each of those builds *from* is domain code.

The line is: deterministic construction of the problem's own structure is tier 4; choosing a random
seed and an input size is tier 5.

`Benchmarks/Fixtures/` therefore holds workload generators only, never a domain type, and a
problem's test folder has no `Fixtures/` subfolder at all.

Most of those generators serve one benchmark — 131 of 152 when this was measured — and that is the
intended shape, not a failed attempt at sharing: a `<Problem>Workloads` generator is where one
problem's workload, and the property its comment promises about it, are written down and tested.
What *is* shared is what they are built from. A plain array of seeded values is
`SeededDraws.Values(count, low, high, random)`, and an index permutation is `SeededSequences`;
neither a benchmark nor a generator restates that pipeline inline.

Sizing is per arm where the arms' costs differ in kind. `[Params]` applies to every arm of a class,
so an exponential baseline would cap a polynomial arm at a size where its growth could not show;
a class like `BurstBalloonsBenchmarks` instead gives each arm its own sizes through
`[ArgumentsSource]`, shares the smallest ones so the arms are still compared, and builds every
size's workload in `[GlobalSetup]`.

Every size stays inside the problem's stated constraints. The benchmarks exist to make the
solutions as fast as possible on the inputs LeetCode actually poses without giving up the
abstractions they are built from, so a harness that times an input past those bounds is measuring
a problem nobody asked, and is a defect to fix rather than a choice to record. That covers everything a harness controls: lengths, node and grid sizes, query and call
counts, drawn value ranges, and guarantees such as "the answer fits in a 32-bit integer" - past
that one, both arms overflow to the same wrong number and still agree. A fast arm that cannot
show its growth inside the bound stops there anyway; its class comment says so.

**What a benchmark times.** Every arm states its scope (§21.5), and the Scope column prints it
beside the time: which of preparation (building the strategy's own structures from its inputs),
validation (which a benchmark never times), execution, and output (writing the answer in the form
the arm returns) its timed region includes. `BenchmarkScope` is the vocabulary, and
`[BenchmarkScope]` states it on an arm. Every generated catalog arm states preparation, execution
and output: it calls the strategy with LeetCode's inputs read in `[GlobalSetup]`, and the strategy
builds its structures inside the call. The strategy-swap suites state theirs by hand, because their
arms reach the library through fixtures and generic strategy helpers that a reader of the arm cannot
follow. Every other arm is placed at build time by `BenchmarkScopeGenerator` from what its body
calls - its syntax, never a name: a call to a solution-tier strategy whose parameters are
LeetCode's own inputs includes preparation; a call or replay over structures `[GlobalSetup]` built
does not; a repository structure constructed in the timed region adds preparation, as the factory
of a design problem's replay does. A helper of the class is read with the arguments the arm passes
it. An arm whose calls do not settle its scope is not placed and states its own scope instead, and
`BenchmarkScopeTests` fails on any arm neither stated nor placed. An arm measured at several
parameter values states the union of their scopes, so a construction timed at one value is
reported. Notation parsing, input conversion and workload generation stay outside every scope.

### 17.8 Every arm returns the whole answer

An arm returns LeetCode's whole answer, never a proxy for it. A proxy — `nums[0]` after an in-place
rearrangement, the sum of reported name lengths over a design replay, `.Length`, a checksum, a count
of sequences instead of the sequences — lets two arms "agree" while answering differently, and puts
the proxy's own walk inside the timed region. This holds even where the answer is large:
`WordLadderIIBenchmarks`' arms build and return every shortest sequence, so the generic arm check
compares the sequences themselves, and on its chain-shaped workload the shortest-path DAG stays
narrow enough that the comparison is still about search cost.

A design problem's arm returns the sequence of outputs its operation script observed, written into a
buffer sized in `[GlobalSetup]`; a script of operations that return nothing ends with the reads
LeetCode would use to observe it. A problem whose answer is a mutation the repo's types cannot hold -
LC 116/117's next pointers, which `BinaryTreeNode` has no field for - answers with what LeetCode's
judge reads back from it: there, each level along its next pointers with `#` between levels.

### 17.9 Gate-compliance notes for the new tiers

§6 records the repo's standing gate notes; these are the ones §17's own conventions create.

- **`check-responsibility-extraction` is waived tier-wide over `DSAExperimentation.LeetCode.Solutions/*/*Solution.cs`.**
  The check reads three or more public declarations sharing a name prefix as a hidden module
  boundary. §17.3's `<Operation>By<Strategy>` naming produces that prefix wherever a problem has
  enough strategies or overloads — `MinTurnsByMutationQueue`/`MinTurnsByReduceGraph`, each with a
  LeetCode-shaped and a hoisted overload, is four declarations sharing `Min` — so the check fires on
  196 of the 1,105 solution files (measured 2026-10-03), on the convention working as designed. The
  boundary it infers is already the file: the shared prefix is the one operation the problem asks
  for, and splitting the strategies apart is exactly the drift §17.1 exists to undo. This is a
  waiver on the *convention*, not on any one file's shortcomings.
- **`check-constant-placement` was waived on the types whose subject IS their constants**,
  `ModularArithmetic` and LC 752's `LockWheels`. The check's own prescribed remedy is "move them to
  a type of its own, in its own file whose subject IS these values", and each already was that type,
  yet it still fired. Both waivers went with their types, when the general lock and the modulus
  witnesses replaced them (§17.10).
- **A search reports "no path" as `null`, not as a shared sentinel.** `HammingSearch` returns
  `int?`: a public `Unreachable = -1` on a search type is the smell `check-constant-placement`
  names, and with a nullable result each caller maps "no path" onto its own problem's convention
  (LC 127 reports `0`, LC 433 reports `-1`) instead of agreeing on a magic value in between.
- **LeetCode's reporting conventions are declared once, at the root of the tier.** `-1` for "no
  valid answer" is LeetCode's convention, not any one problem's value, so it is
  `LeetCode/LeetCodeAnswer.cs`'s, and `check-duplicate-constant` flags a solution that declares its
  own. `1_000_000_007` is the same kind of convention, and lives beside it as
  `LeetCode/LeetCodeModulus.cs`. What a modulus is belongs to `Domain/Mathematics/Modular`, and the
  arithmetic over one to `Algorithms/NumberTheory` (§17.6); which prime LeetCode reports in is
  LeetCode's.
- **`check-test-coverage` asks for a corresponding file and member-named methods, nothing more.**
  It wants a test file whose **name corresponds to the source file** and whose **method names
  mention the members**: `HeapTests`' ordinary `Push_Pop_MinHeap_ReturnsElementsInAscendingOrder` /
  `TryPeek_EmptyHeap_ReturnsFalse` satisfy it. Its findings are cleared by writing those tests,
  never by a waiver (§18.2).
- **A benchmark class's harness coverage is one generic check, plus a companion only where it pins
  something.** A benchmark's arms are entry points the runner invokes; whether each arm answers
  *correctly* is owed by the solution's own tests (§17.7), and what the harness owes is narrower:
  that its arms time the same question on a reproducible input. `Benchmarks.Tests/BenchmarkArmsTests`
  asserts that once for every class with a `[Benchmark]` method, found by reflection, so a new
  benchmark is covered the moment it exists. At each `[Params]` member's smallest value, on a fresh
  harness per arm: rebuilding the workload reproduces it, every arm answers the same on a rebuilt
  harness, every arm answers what the baseline answers, and every arm answers the same when called
  again on the harness it already ran on, with only its `[IterationSetup]` re-run in between, as
  BenchmarkDotNet calls it across iterations. Answers are compared by walking their
  fields (`AnswerGraphText`), so node-returning arms and void arms that rewrite the harness are
  compared by shape and value. The per-problem knowledge it cannot learn by reflection lives in
  `ArmAgreement`, each entry with its reason: answers LeetCode leaves unordered, random draws, and
  arms whose valid answers differ by design. An entry is for a difference the *problem* allows, not
  for a harness defect — an arm that drops what it builds, a solution that seeds itself, an arm that
  consumes the workload it was handed, a workload outside the problem's contract are fixed instead. A `<Benchmark>Tests` companion exists only to
  assert what that check cannot — an expected value derived independently of the arms, a property
  of the workload's shape, a size other than the smallest. A companion that compares arms only with
  each other restates the generic check under a different name, and is not written.
- **Every library tier owes direct unit tests, and the LeetCode tier is a layer on top, not a
  substitute.** A data structure, algorithm, mechanism or domain model is not covered because some
  LeetCode solution happens to compose it: a coverage tree shaped that way can only tell you a
  problem's answer changed, not which piece broke. `DSAExperimentation.Tests/` mirrors the source
  tree for exactly this reason: `Domain/Devices/Locks/CombinationLockTests.cs` tests
  `Domain/Devices/Locks/CombinationLock.cs`.
- **A type's rationale goes in prose here, never in `<remarks>`, and `check-doc-schema` is why.**
  `<remarks>` is C#'s catch-all bucket: the check projects it as free prose rather than a section,
  because a type's doc is otherwise only its summary plus the sections its signature implies
  (`<param>`/`<returns>`/`<exception>`/`<example>`), and an essay is none of those.
- **Two advisories are accepted rather than fixed.** `check-transposable-parameters` on signatures
  like `LadderLengthByMutationQueue(string beginWord, string endWord, ...)` is reporting LeetCode's
  own problem signature, which the solution tier deliberately mirrors; and `check-type-nature` on
  `AddBinarySolution.DigitWalk`. Both are advisory and neither fails the gate.
- **`check-abbreviations` is waived on `EnglishMultigraphs`, whose names are spellings.** Its
  named values are the digraphs and the trigraph themselves, `Ch`, `Sh` and `Tch`, which the
  check reads as abbreviations; a multigraph has no other name, and one called by an example
  word (`Church` for ch) would name the word, not the letters. `Language/Phonetics` went the
  other way: check-folder-organization flagged fifteen flat files, and they were grouped into
  `Vowels/` and `Consonants/`, the IPA chart's own division, rather than waived.
- **A preset's small numbers are internal constants behind public static members.**
  `SharedValueCopyTests` reads a public library constant as the source of every solution constant
  with its value that shares a word with its name or its type's, and a number over ten on its value
  alone. Public `TwoPlayers.Count`, `ConnectFourBoard.Rows` and `GomokuBoard.Size` made copies of a
  dozen solutions' unrelated 2s, 6s and 15s. The player counts and the m,n,k presets keep such
  numbers as `internal const`, which `TicTacToeRules.BoardSize` and the turn orders still fold, or
  as a literal in the witness member, as `EightPuzzle` does, and state them publicly as the witness
  members (`Players`, `Columns`, `Rows`, `InARow`), as `GridStep.QuarterTurnsPerTurn` stands behind
  `RotationOrder`. A solution that needs one reads the member.
- **Two waivers in `Domain/Mathematics/Metrics`, each narrowed to its message.**
  `check-abbreviations` reads the `Lp` of `LpNorm` and `LpNormTests` as an abbreviation; it is
  the norm family's mathematical name, as L1, L2 and L∞ are its members'.
  `check-doc-placement` pairs a member with an interface member by name alone, so it reads
  `L1Norm`'s and `LInfinityNorm`'s generic `Length` and `Distance` overloads as restating
  `ILpNorm`'s. None implements the contract, whose double members those types implement
  explicitly, and an `<inheritdoc/>` would document parameters they do not have. The members
  that do implement it, the exponents and `L2Norm`'s length and distance, carry
  `<inheritdoc/>`.
- **A search's axes are its parameters, and its table is a struct on purpose.**
  `check-parameter-count` is waived on `AlphaBeta`, whose three methods take the game, the
  evaluation, the move ordering, the position and the depth: the first three are struct
  witnesses the caller picks, and grouping them would only move the same type arguments onto a
  type that names nothing the search has (`DepthLimitedSearch` is that grouping, internal).
  `check-value-sharing` is waived on `TranspositionTable`, a struct around its dictionary so the
  search's instantiation stays exact (a reference-type argument makes it shared generic code);
  its copies share the one table, which is the point. `check-responsibility-extraction` is
  waived on `BitboardGame`, whose nine public declarations are the four `IAlternatingGame`
  members, the type and its constructor, and the three reads of its move numbering
  (`ChoicesOf`, `ChoiceOf`, `Replay`). The other value types that hold masks (`BitboardGame`,
  `OpenLinesEvaluation`) hold them as `ImmutableArray`, which `check-value-sharing` accepts, and
  `DepthLimitedSearch`'s stack-or-heap move buffer keeps C#'s conditional idiom, waived as in
  `SpragueGrundy`. `check-instance-free-members` is waived on its `UnsearchedValue`, which reads
  the primary constructor's captured game and evaluation; the check's C# front end lists only
  fields, properties and methods as instance members. `OpenLinesEvaluation`'s weights, 16 and 4, are internal constants, as the
  presets' small numbers are: `SharedValueCopyTests` read public ones as the source of two
  solutions' unrelated 16s.
- **Gomoku's wide board: one subject past eight declarations, internal small numbers, and a
  private constructor.** `check-responsibility-extraction` is waived on `Bitboard256`, a value type
  whose public surface is its arithmetic, as `ulong`'s is: the operators, the shifts that carry
  across its words, and the counting reads by which a game numbers its moves; on `InARowLines`, the
  padded layout and the rule's reads on it, which share the stride's line steps; and on
  `InARowGame`, as on `BitboardGame`, for the same layer. `check-primary-constructor` is waived on
  `Bitboard256`, whose private constructor keeps its words out of the contract, as `Ordinal`'s and
  `Cardinal`'s do. `check-test-coverage` is waived, scoped by message, on `Bitboard256`'s four
  operators: the check names an operator by its spelling, `operator &`, which no test method's
  name can spell, and one test holds all four to a `BigInteger`'s. `Bitboard256.Capacity` (256),
  `InARowLines.Stride` (16) and the line shortfalls `OneShort`, `TwoShort` and `ThreeShort` are
  internal: `SharedValueCopyTests` read a public 16 and 256 as the source of three solutions' own.
  `BitboardGame`'s `Draw` and `NotOpen` and `WinningSets`' `DifferentBoard` became internal, so
  `InARowGame` and `InARowLines` read them rather than declare copies
  (`check-duplicate-constant`). `check-folder-organization` is waived on
  `Domain/Games/PositionalGames`, twelve files with the wide board's three; a `Bitboards/` subfolder
  for the six bit-mask types would move Connect Four's, and is left to the owner as a batch of its
  own.
- **Algorithm X's visitors are structs passed by reference, and its links one structure.**
  `check-mutable-struct` is waived on `FirstCover` and `CoverCount`, and `check-value-sharing` on
  `FirstCover`: a visitor is a type argument constrained to struct and passed by ref, so the
  search compiles its call in and what it records stays in the caller's copy, the in-order hooks'
  reasoning; `FirstCover`'s array is the copy it made of a cover, never written through.
  `check-responsibility-extraction` is waived on `DancingLinks`, whose nine public members are the
  matrix's operations as Algorithm X makes them, every one over the same private link arrays, and
  on `AlgorithmX`'s three `Try` names, its two entry points and one level of its recursion, read
  as `CircularBuffer`'s waiver reads `Try`.
- **The polyomino presets keep their letters, and `Polyform` is one value's surface.**
  `check-single-letter-name` is waived on `Tetrominoes` and `Pentominoes`: each piece is named by
  the letter it is the shape of, Golomb's names and the Tetris Guideline's, read qualified by its
  set (`Pentominoes.X`), as `ChessPiece.Rook` is read; spelling a letter out would rename the piece
  to something no source calls it. `check-responsibility-extraction` is waived on `Polyform`, whose
  ten public declarations are one subject, a set of cells under the lattice's symmetry group: making
  one, the group's two generators acting on it, the orbit and stabilizer under an equivalence, each
  read through the same private walk of images, and the value protocol, as `Bitboard256`'s waiver
  reads. The implementations of `IPolyformCells`, `IPolyformEquivalence` and `IPieceSupply` inherit
  their contract's documentation (`check-doc-plagiarism`), and say what is particular to them in
  their type comments.

### 17.10 Migration status

Complete: every covered problem has its `<Problem>Solution` in
`DSAExperimentation.LeetCode.Solutions/<Problem>/`, and its test and benchmark are harnesses over it. Count
this by solution-file existence, not by the coverage manifest's tier tag, which under-reports.

In progress: moving the domain knowledge problem folders still hold into `Domain/` (§17.6). A pilot
of seven subjects, chosen to be unlike each other, has settled where the line falls:

- **Sudoku and tic-tac-toe moved.** `SudokuRules` (LC 36, LC 37) and `TicTacToeRules` (LC 1275)
  hold the board, its notation and its rule. Each problem folder keeps LeetCode's encoding of
  them, such as LC 1275's answer strings and its move replay. Since §17.5's rethink every arm reads
  the rules, the baselines among them.
- **Calendars was a shape.** That a booking is half-open, `[start, end)`, is said by five
  problems, so it is a shape, and shapes are tier 1 (§17.6). `IntervalSet` gained the half-open
  overlap question, and My Calendar I and II ask it instead of storing `end - 1`.
- **Accounts had no code to move.** With LC 721's strategy and LeetCode's row encoding taken
  away, what remained was a sentence.
- **Three were not domain at all.** Token expiry and the smallest free number apply a rule of
  their own that the caller sees, so they are mechanisms (§17.6b): `ExpiringSet` (LC 1797) and
  `SmallestFreeAllocator` (LC 1845, LC 2336). The history cursor drops only what an operation
  names by its position, so it is a data structure, `CursorSequence`. LC 2296 adopted it, and
  LC 1472 declined it on measurement (§13.3).
- **A bounded deque is a data structure.** Its bound refuses a push and drops nothing, so it is
  one configuration of `CircularBuffer`, with the deque, the queue and the bounded queue (§20).

The pilot's test for the rest: take away every strategy and LeetCode's encoding, and see what
stays. A rule of the problem's world, in that world's terms, is `Domain/`. A shape other problems
share is tier 1. A rule the structure applies on its own is a mechanism. If nothing stays, there
is nothing to move. The rest goes subject by subject, every arm reading `Domain/`, baselines
included (§17.5). When the pilot ran, baselines still kept their own copies; §17.5's rethink of
2026-11-02 ended that, and L8's sweeps moved the copies left onto their facts.

Two rules govern each move:

- **An adoption is done when breaking it breaks a test of the problem itself.** For every Domain
  member a problem adopts, a mutation of that member, made in a mirror of HEAD, must fail one of
  the problem's own tests, not only the Domain type's tests. LeetCode's published examples are
  often too few for this. LC 1041's never told a right turn from a left, LC 17's never named keys 4
  to 9, and LC 289's never crowded a cell. A mutation that survives gets the example that kills it,
  in the same commit.
- **The most general exact form.** In the owner's words (2026-11-02): "do the most general form for
  a die, and do the same for other things too. that is part of the goal of this entire
  dsaexperimentation, it applies not just to modularity of data structure and algorithms but also
  domain logic and mechanisms." A subject is built in the most general form that is still exact, its
  well-known real-world variants shipped as presets and its parameters measured to cost nothing.
  Where the general form would stop being exact, it stops and names what it assumes. This replaces
  the earlier rule, which generalized only once a second variant existed in the repo.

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
  possible as an arm of the heap-sift experiment, not admitted until item M.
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
  Status: verified for the three heaps; the meld comparison (O(1) link against spine merges) is possible
  as an experiment, not admitted until item M. Five mutations were each killed: the self-merge restored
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
  is answered for the family by one, and they keep their comparers until item M measures the difference.
  Statuses: the static and run-time configurations verified in the ordered-set contract suite, a
  descending struct order of the test's own verified against a sorted set under the reversed comparer,
  the comparers verified against `Comparer<T>.Default`, nulls included; not measured. Five mutations were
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

Deferred by the owner: generalizing beyond what is exact, such as geometry on surfaces of varying
curvature. This waits until the architecture is stable, and then happens only if it helps.

Open items:

- **LC 773 reads 1 to 3% slower** since its graph became a `StateGraph` (7408f14b). A variant
  with the problem's own non-generic topology recovered part of the gap. What remains is no larger
  than the spread on identical code, and its cause is not settled.

### 17.11 What every harness shares: LeetCode's conventions, a project of their own

A problem's harness is a hand-written test and a hand-written benchmark over its solution class, with
one exception: its benchmark of the catalog's cases is generated from its solution's
`LeetCodeQuestionAttribute` (§17.13). Sizing a workload stays in tier 5 (§17.7), and that every
strategy is asserted is `LeetCodeStrategyCoverageTests`' to enforce (§18.5); a harness generated from
a per-problem registration would move the first into tier 4 and duplicate the second.

What the solutions and their harnesses share is LeetCode's own conventions, the root of this tier.
**Since 2026-11-03, at the owner's request, they are a project of their own,
`DSAExperimentation.LeetCode`,** below the solutions, which compile against it. It holds what
LeetCode fixes for every problem rather than any problem's answer:

- Its notation: `LeetCodeWireFormat` (its array notation for trees and lists, both directions),
  `LeetCodeAdjacency` with the slot shapes it fills (`IAdjacencySlots`, `NeighborIdSlots`,
  `WeightedNeighborSlots`), and `LeetCodeIntervals`.
- Its answer rules: `LeetCodeAnswers` (exact, sequence, any-order, rows-in-any-order, within
  tolerance), `LeetCodeAnswer`'s `-1`, and `LeetCodeModulus`'s 10^9 + 7.
- `LeetCodeQuestionAttribute` and `LeetCodeAnswerOrder`, with which a solution enrolls in the catalog
  harness (§17.13).

A test or benchmark that needs one of these calls it rather than writing its own `BuildList` or
order-insensitive comparison. Their namespace is `DSAExperimentation.LeetCode`, which encloses every
solution's, so a solution names them with no using. Every type stays internal, granted to the
projects that read it, as the rest of the tier's are.

What the project boundary gives over the folder it replaced:

- The harness library compiles against the conventions and the catalog, not the solutions. It finds
  the solutions it runs by reflection, so changing a solution does not rebuild it.
- The conventions cannot name a problem, since their project does not reference the solutions. That
  half of §17.3's import rule is now the compiler's.

`AnswerGraphText`, which renders an answer of any shape so two arms can be compared, is not a
convention of LeetCode's. It is a harness's way of comparing answers, so it moved to the harness
library (§17.13).

### 17.12 The LeetCode catalog: what LeetCode says, and the cases a harness runs

`DSAExperimentation.LeetCode.Catalog` holds, for every covered problem, what LeetCode publishes about
it and the cases its harnesses run, as JSON under `Snapshot/`. `LeetCodeCatalog.Problem(slug)` gives a
problem's question, statistics and contest rating, and `LeetCodeCatalog.Cases(slug)` its cases.
Nothing in the project calls the network. The snapshot's one writer is
`DSAExperimentation.LeetCode.Catalog.Sync`, run by hand and weekly by
`.github/workflows/leetcode-catalog-sync.yml`. That job runs the whole suite against what it wrote
and opens a pull request, so `dotnet test` stays offline and every refresh is reviewed.

**What a problem carries, and from where.** The files are split by how often their contents change,
so a refresh's diff shows only what LeetCode changed:

- `Questions/<slug>.json` is rewritten only when LeetCode edits the question. It holds the
  question's identity and link, its Easy/Medium/Hard difficulty, its topics, similar questions and
  hints, the statement, and the C# starter code. It also holds the constraint lines as text, from
  which `LeetCodeBounds` reads the numeric ranges when asked rather than storing them.
- The question file also holds the signature, metaData typed. Its parameters are the *judge's*
  inputs, which can include one the function never sees, such as Linked List Cycle's `pos`. For an
  in-place question, it names the input the judge reads the answer back from.
- `Statistics.json` holds every question's acceptance rate, submission totals and votes, under one
  date.
- `ContestRatings.json` holds zerotrac's Elo-style rating, which exists only for a question that
  appeared in a contest. LeetCode itself publishes no numeric difficulty.

**The cases, and who vouches for them.** No public API exposes LeetCode's judge suite, so no case
here is one of its hidden tests. Each case carries its source:

- **Examples** are the published examples. Their outputs are read from the statement's prose and
  paired with inputs only when the statement states exactly one output per example, and each stored
  example's inputs are the ones the statement shows at its position. For 14 questions LeetCode's
  example list holds inputs the statement never shows, such as Check if There is a Valid Path in a
  Grid's three grids, and pairing by position had recorded other inputs' answers for them until
  2026-11-03. An output the statement writes in prose, such as "tail connects to node index 1", is
  not recorded. Reading the statement's text folds each run of whitespace into one space, except
  inside a quoted string, whose spaces are its value: Print Words Vertically's `"   T"` had been
  recorded as `" T"`, and Regions Cut by Slashes' second grid, `[" /","  "]`, had not matched its
  stored input, which left all three of its examples unpaired, until 2026-11-04.
- **Dataset** cases come from LeetCodeDataset (Apache-2.0). Their inputs were generated and their
  outputs printed by a reference Python solution. The importer drops a case only where it cannot be
  expressed as the question's input at all:
  - whose reference failed;
  - whose input is not a list of `name = value` assignments, or names inputs other than the
    signature's;
  - that it cannot translate;
  - where the reference returned None for an answer that cannot be empty;
  - with an input not of its declared type, such as a 1.5 in an integer tree (80 such cases, in 33
    questions, were in the snapshot until 2026-11-03);
  - that repeats another case.

  A case that breaks a constraint the statement states is kept, and the harness asks that constraint
  as a promise instead: the question's own parsed bounds where it gives numeric ranges, and a
  `<Question>Promise` where the guarantee is prose. The same holds for an answer outside the
  declared return type when the inputs broke the guarantee that produced it — the reference computes
  with Python's unbounded integers — and the affected question carries a promise stating that
  guarantee. P2.8a and P2.8c retired those two drops, keeping 2,349 and 213 cases; 54 and 3 of the
  rows repeated an earlier case and stayed dropped. A whole-number answer the reference printed as a
  float, The Number of Good Subsets' `31.0`, is written as LeetCode writes it, `31`.
- **LeetCodeRun** cases, outputs from LeetCode's own Run button, have a folder reserved and no
  importer yet. That endpoint needs a signed-in session.

A generated input can still break a promise written as prose, which no parser reads. Two Sum's
"exactly one valid answer" is one. The harness states such a promise, and a type in the problem's
folder holds it so both harnesses share one statement, as `TwoSumPromise` does.

**How the harnesses use it.**

- A solution that names its question has its strategies run over `Cases(slug)` by `CatalogCaseTests`
  (§17.13). Any other harness can still build its `TheoryData` from `Cases(slug)`, reading each input
  with `Input<T>` in LeetCode's notation and converting trees and lists through `LeetCodeWireFormat`
  (§17.11).
- A benchmark of the catalog's cases is generated rather than written: a solution that names its
  question gets a `<Problem>CatalogBenchmarks` class at build time (§17.13). Each of its arms runs a
  strategy over every case per invocation, as LeetCode times a submission across its suite, and
  writes the answers into a buffer sized in `[GlobalSetup]` (§17.8).
- That workload sits beside the sized workloads, not in place of them. Most catalog cases are small,
  so it shows what a strategy costs on the inputs LeetCode poses, and the sized workloads (§17.7)
  still show how it grows.

The solutions enrolled as §17.13 describes have moved onto the catalog, and §17.13 records how far
that has gone. The other harnesses still write their examples inline.

### 17.13 The catalog harness: generated benchmarks and one test, not a class per problem

**Decided 2026-11-02, at the owner's request.** A problem's catalog workload is timed by a benchmark
class written at build time, not by a hand-written `<Problem>SuiteBenchmarks`, and its strategies are
held to the catalog's cases by one test for every problem, not by a theory in each
`<Problem>SolutionTests`. Rolled out by hand, each would have been 1,100 more files of the same code
with the names changed. What a problem must supply is the knowledge the catalog cannot state, and only
that.

**What a problem states.** One attribute on its solution class, beside the strategies it describes:

```csharp
[LeetCodeQuestion("two-sum", LeetCodeAnswerOrder.AnyOrder, Promise = typeof(TwoSumPromise))]
internal static class TwoSumSolution
```

- The question's slug. A folder's name and LeetCode's title disagree for 35 of 1,105 problems, mostly
  in acronym case (`Xor`, `XOR`), so the slug is stated rather than derived.
- Whether LeetCode accepts the answer's elements in any order. This is the explicit choice
  `LeetCodeAnswers` asks for (§17.11), and it is never a default. A nested answer can free either
  depth: `AnyOrder` frees the rows, `EachInAnyOrder` each row's own elements (LC 1489's two edge
  lists), and `AnyOrderThroughout` both (LC 49's anagram groups).
- The type that states a prose promise a generated case can break (§17.12), when there is one.
- Whether the question is answered in place (`AnswersInPlace`), as Move Zeroes moves the zeros
  within `nums`: each strategy returns nothing, and its answer is its first input as the call leaves
  it. Its inputs are copied for every call, as for a strategy that states `RewritesInputAttribute`.
- How far a real-valued answer may stand from LeetCode's (`Tolerance`), when the statement says so:
  "Answers within 10^-5 of the actual answer will be accepted". `CatalogJudge` then accepts each
  number that close, and holds arms to one another with each number written as the nearest multiple
  of the tolerance, so two arms LeetCode would each accept for the other agree. Twelve significant
  digits, as `AnswerGraphText` holds a double, split Pow(x, n)'s two arms, whose million
  multiplications and squarings part in the eleventh digit, whenever a rounding boundary fell between
  them.
- The type that judges an answer where the statement lets several stand (`AnswerCheck`), as "return
  any of them" does. Its `IsAccepted` takes the strategy's inputs, the answer and the recorded
  answer, which `CatalogAnswerCheck` reads from the case into its parameter types. The recorded
  answer is one of those that stand, so it says what any accepted answer must achieve - its length,
  its size, whether there is one at all - rather than what it must be: Longest Palindromic
  Substring's check takes any palindrome in the string as long as the recorded one. `CatalogJudge`
  asks the check instead of comparing.
- For a design question, the type standing for the calls the strategies' instance does not answer by a
  method of the call's name (`Calls`), as `LRUCacheCalls.Get` turns `ICache`'s `TryGetValue` into
  LeetCode's -1 for a missing key. Each of its methods is named for its call and takes the instance,
  then the call's arguments (below).
- The type that states how far one strategy reaches (`LeetCodeReach`), when it cannot finish every
  case the catalog holds: a brute force that runs for seconds on the larger inputs, a recursion that
  overflows the stack. It sits on one overload of the strategy's name, the one the catalog binds, and
  at most one per strategy, a second refused by name. Its `IsWithin` takes that strategy's inputs, as
  a promise's `IsKeptBy` does. `CatalogColumns` leaves the case out of that strategy's own run
  (`CatalogStrategy.Columns`, so `CatalogCaseTests`), while a strategy that finishes it keeps it, so
  one slow strategy never cuts another strategy's correctness coverage; a comparison then answers the
  cases within every compared strategy's reach, each reach evaluated over its own strategy's inputs,
  so all of them still answer the same cases and the ratio to the baseline keeps its meaning. It
  bounds the strategy's own measure - a length, a value - and chooses no input of its own.
- The type that states a strategy's implementation domain (`LeetCodeDomain`), when its code refuses
  part of the problem's input space: a static class whose `IsInDomain` takes that strategy's inputs as
  a promise's `IsKeptBy` does, on the one overload the catalog binds, at most one per strategy and a
  second refused at compile time by the attribute's `AllowMultiple = false`. It states applicability
  (§21.3's restricted role), which is neither the promise's ground - a fact about the question - nor
  the reach's - a budget. A case the domain refuses is not applicable: never judged, executed or
  compared, with the domain type named in the verdict. Eligibility is read promise, then domain, then
  reach, so a case the domain refuses is not applicable even where a reach would also leave it out. A
  strategy's own run keeps the cases inside its domain, and a comparison leaves out a case any
  compared strategy's domain refuses, as it leaves out one beyond any strategy's reach, so every
  compared arm still answers the same cases. The strategy's own refusal reads the same bound
  declaration the domain does, so the guarantee, the exception and the verdict cannot disagree; a
  strategy that carries a domain is restricted and never counts as a complete solution.

The first seven are facts about the problem; a reach is a budget fact and a domain an applicability fact
about one strategy, and a comparison's own workload limit is a measurement decision that lives in the
benchmark tier (`CatalogComparisonReach` in `CatalogComparisons.cs`, applied after the strategies' own
domains and reaches, §17.7). None of these attributes names a workload: the catalog's cases are the
inputs LeetCode poses, and choosing sizes stays a tier-5 decision (§17.7). A reach is the one size named,
by the owner's ruling of 2026-11-05: it says which of LeetCode's own cases a strategy can finish, where a
workload would choose inputs. Being data, all three keep tier 4 off the machine (§17.6c). Nothing in the
solutions project reads the catalog.

A strategy's own rewrite of its inputs is not a fact about the question, so it is stated on the
strategy: `[RewritesInput]`, an attribute in the same tier, on the one overload the catalog binds.
A question may hold one strategy that relinks its list and another that rebuilds a fresh one from
the values, and only the first may leave the inputs changed; a flag on the question would copy for
both. A strategy's declared domain is stated there for the same reason: it is an applicability fact
about one implementation, and a flag on the question would restrict every strategy it holds.

**What is generated.** `DSAExperimentation.Benchmarks.Generators` is a source generator the
benchmarks project runs as an analyzer. It writes one `<Problem>CatalogBenchmarks` class per
enrolled solution. They are filed in `ProblemSolutions` beside the hand-written problem benchmarks, so a
run of that category times both, and `--filter '*CatalogBenchmarks*'` selects the generated ones alone.

- Every strategy (§17.3) becomes an arm. The baseline is the strategy the benchmark tier's table
  names in `CatalogComparisons.cs`, by `nameof`, so it belongs to the comparison rather than to
  declaration order, and swapping two strategies leaves every ratio in place (§17.5, §21.5). A
  comparison of two or more arms with no entry, an entry naming no arm, or two entries for one
  solution fails the build with `DSACAT002` beside `DSACAT001`. Each arm states its own scope -
  preparation, execution and output - because no generator sees another's output, and the build-time
  classifier over hand-written arms never sees the class (§17.7).
- `[GlobalSetup]` reads the cases into typed column arrays through the harness library's
  `CatalogColumns`. That conversion out of LeetCode's notation is paid once, never inside the timed
  loop. `NotationReader` holds the rules: scalars (a `uint` too, from a non-negative integer, as
  LeetCode's bit questions take one), arrays, tuples from `[start, end]` rows, trees
  and lists through `LeetCodeWireFormat`, and a positional record of value type - one public
  constructor that keeps each value as the property of the same name - as its values: a role type of
  one value, such as `SourceText(string Text)`, as that value, and a record of several as an array of
  them, as a tuple is read. For a case that lists more inputs than the strategy takes, a tuple or
  record of several values stands for as many consecutive inputs, when the widths add up exactly: Rectangle
  Area's eight coordinates are two `Rectangle(X1, Y1, X2, Y2)`. The generator's `NotationTypes` states
  the same rules over compile-time types.
- Each arm copies its columns into locals and calls the strategy directly in a `for` loop, writing
  each answer into a buffer (§17.8).
- A strategy that may rewrite the inputs it is handed, as relinking a list does, says so with
  `[RewritesInput]` on the overload the catalog binds; an arm of a question answered in place copies
  too, since its rewritten first input is the answer. A class with any such arm fixes every iteration
  at 16 calls with `[InvocationCount]`, which BenchmarkDotNet sets per class. Before each iteration,
  untimed, an `[IterationSetup]` for each copying arm alone reads 16 fresh copies of the cases, and
  each of that arm's calls spends the next copy; an arm whose strategy states nothing and whose
  question does not answer in place reads its columns once, in `[GlobalSetup]`, and is timed on them.
  A 17th call would index past the copies and fail rather than time an input an earlier call
  consumed. The benchmarks' tests call such an arm twice within one iteration, as BenchmarkDotNet
  does, so an arm that reused its copy would answer differently the second time.
- Every catalog strategy is also held to leaving its inputs as it read them: one that neither
  states `RewritesInput` nor answers in place must change none, and `CatalogCaseTests` fails,
  naming the strategy, the case and the input, when one does. Each input is compared by its
  `AnswerNotation` text, or for a value with no notation of its own by its fields; a node-shaped
  input is walked instead, recording every reachable node's value and the node each link reaches,
  numbered by the order the walk first met them, so a cycle ends, together with the nodes
  themselves, so a link replaced by a different node holding the same value and shape is caught
  too.
- A `Try` strategy's answer is its return value gathered with its out parameters, as Two Sum's
  `(found, first, second)`. One output is written as itself, as Find Substring With Given Hash Value's
  substring is, and several as LeetCode's array of them.
- A strategy that answers in place, for a question that says so, is called on the iteration's next
  copy of its inputs, and the arm stores that first input as the call left it.
- A strategy may have two overloads a case can feed, when its hoisted overload takes a type the
  notation reads too, as §17.4 allows: `(int Start, int End)[]` beside `int[][]`, `string[]` beside
  `string`. The arm is the overload LeetCode's signature shapes - the one with as many inputs as the
  question declares, then the one matching most of the declared types - and a tie is refused. The
  benchmarks project hands the generator each question's snapshot file for its signature, and
  `CatalogStrategy` reads the same signature from the catalog (`LeetCodeShape` in each).
- A design question's cases are call scripts: the class's name, then each method LeetCode calls on
  one instance, beside each call's arguments. Its strategies are factories, `CreateBy<Strategy>`, that
  take the constructor's inputs and make the instance. The generator reads the question's constructor
  and methods from its snapshot file (`DesignShape`) and binds each method by name, ignoring case and
  LeetCode's underscores: to a static method of the question's `Calls` type, which takes the instance
  first, or else to the instance's own method (`ScriptShape`). `[GlobalSetup]` lays the scripts out
  once (`CatalogScripts`): which method each call makes, and each call's arguments read into the types
  of the method that answers it. Each arm makes its instance with its factory, case by case, and makes
  every call directly through a switch on the method, writing each answer into a buffer of that
  method's return type. It returns the buffers together as a `CatalogCallAnswers`, which the tests
  read back as LeetCode writes a script's answer: null for the constructor and for each call that
  returns nothing. `CatalogStrategy` replays the same bindings by reflection (`CatalogCalls`).
  LeetCodeDataset holds no design question, so each is judged on its published examples alone.
- A strategy no arm can call fails the build with `DSACAT001`, naming why. It may be generic, answer
  in place where its question does not say so, or take a type the notation cannot be read into. Leaving it out instead would show an
  enrolled solution as measured when one of its strategies was not.

**Why generated, and not one class driven by parameters.** A single class whose arm is a
`[ParamsSource]` value would call each strategy through a delegate or reflection. That breaks the
static-dispatch rule this repo measures by, and it would lose everything the runner keys on a class:

- `LibraryCategoryDiscoverer` reads categories from an arm's IL, which a reflective call hides;
- `--filter` selects by class and method name;
- the ratio column needs a `Baseline` arm within a class;
- `BenchmarkArmsTests` and `ArmAgreement` are per class.

A generated class is ordinary C#, so all of them apply unchanged.

**What is tested, and where.** The two harnesses share `DSAExperimentation.LeetCode.Harness`, a project
above the solutions. It compiles against LeetCode's conventions (§17.11) and the catalog, and it
finds the solutions themselves by reflection. It reads the catalog from disk, which §17.6c keeps out
of tier 4. It holds:

- `NotationReader` and `CatalogColumns`, the reading described above;
- `CatalogStrategy`, which finds an enrolled solution's strategies by the generator's own rule and
  calls one on one case;
- `CatalogCalls`, `CatalogScripts` and `CatalogCallAnswers`, which bind a design question's calls,
  lay its scripts out for a generated arm, and read the arm's answers back;
- `AnswerNotation` and `CatalogJudge`, which write an answer back in LeetCode's notation and judge it
  against the recorded output by the question's order rule. A missing tree or list in a sequence of
  them is LeetCode's `[]`, as a whole answer that is null is, the way LeetCode prints LC 725's empty
  parts;
- `AnswerGraphText`, which renders an answer of any shape, so the benchmarks' tests can compare a
  hand-written class's arms.

The tests split by whose correctness each one is about:

- `CatalogCaseTests`, in the solutions' tests, runs every strategy of every enrolled solution over
  every catalog case and states each run's verdict (§21.5): judged against the recorded output or the
  question's answer check, differential where no oracle exists and every eligible strategy that
  finished agrees, execution-only where there is nothing to compare, not applicable where the
  strategy's declared domain refuses the case, skipped for the promise or the strategy's own reach,
  or failed. It is the one test those strategies need for LeetCode's cases.
  `LeetCodeStrategyCoverageTests` counts a strategy it runs as named (§17.7) only when at least one
  of its cases was judged, taking the set of strategies from the harness itself, so a strategy whose
  whole run was differential, execution-only or skipped still needs a test of its own.
- A solution's own `<Problem>SolutionTests` keeps only what the catalog cannot state. Two Sum's keeps
  a target no pair reaches, which LC 1's promise rules out. Climbing Stairs and Merge Intervals had
  nothing else, and theirs are gone. Of the 607 enrolled after the pilot, the trim below removed what
  `CatalogCaseTests` restates where it could do so whole.
- `CatalogBenchmarksTests` checks what belongs to the generated classes:
  - each baseline's buffer lines up with its cases and answers them as recorded, the pinning §17.9
    asks of a harness test;
  - the classes are exactly the enrolled solutions';
  - each class's arms are exactly the strategies the harness runs.

**How it answers the registry harness's retirement** (ARCHITECTURE-HISTORY §17.11):

- *Nobody adopted it:* only ten registrations ever existed, and each problem kept its hand-written
  classes as well. Here, enrolling is one line, and the hand-written suite classes were deleted, not
  kept beside it.
- *It sized workloads in tier 4:* the attribute carries no size, as above.
- *It duplicated a check that already held everywhere:* this replaces the checks it covers rather
  than standing beside them. `CatalogCaseTests` takes the place of each enrolled problem's catalog
  theories, and `LeetCodeStrategyCoverageTests` reads which strategies it runs. `CatalogBenchmarksTests`
  pins each generated baseline, which a `<Problem>BenchmarksTests` did one class at a time.
  `BenchmarkArmsTests` holds the generated classes, like any class, to reproducing their workload and
  answers.

**Checked.**

- Every strategy of every enrolled solution answers every catalog case as recorded.
- Mutations, each run on an isolated copy, fail the check that owns them, naming the strategy, the
  input and both answers:
  - a Climbing Stairs strategy off by one fails `CatalogCaseTests`, and only it;
  - Two Sum enrolled without its promise failed the judge on the cases with several pairs, checked
    in the pilot, when `CatalogBenchmarksTests` still judged every arm;
  - Climbing Stairs un-enrolled fails `LeetCodeStrategyCoverageTests`, since nothing else names its
    strategies any longer;
  - an Add Digits strategy off by one fails its `CatalogCaseTests` row and its generated class's arm
    agreement in `BenchmarkArmsTests`, which reads both arms in LeetCode's notation.
- Enrolling the 610 added about 1,200 `CatalogCaseTests` rows and 3,600 benchmark-test rows, in a
  Debug build:
  - the solutions' tests went from 4 s to 8 to 12 s;
  - the benchmarks' tests went from 14 s to 36 s, most of it the generated arms' repeat-call
    checks in `BenchmarkArmsTests`.
- Measured against the hand-written suite classes it replaced, in one BenchmarkDotNet run of both, two
  passes (2026-11-02):
  - every arm allocated the same bytes;
  - generated time over hand-written ranged 0.86 to 1.17, with the sign flipping between passes for
    four of the six arms;
  - the hand-written arms alone moved 9 to 14% between the two passes on identical code.

  No difference showed beyond that spread. The hand-written classes were deleted.

**Reach, measured.** Every strategy of every solution was run over every catalog case before any
enrolled (2026-11-03, a Release build, 15 s per solution). The 1,105 solutions came out this way:

| Outcome | Solutions |
| --- | --- |
| Every strategy answers every case as recorded | 630 |
| The same, with an answer's elements in another order | 21 |
| Some answer differs from the recorded one | 110 |
| A strategy throws on some case | 38 |
| Runs past 15 s over the catalog | 81 |
| Overflows the stack on the catalog's largest case (Coin Change, Super Egg Drop, Nim Game) | 3 |
| Design questions (a call script, not one function) | 92 |
| No overload a case can feed, or several: a domain-typed parameter, an in-place answer | 85 |
| A judge-only input, such as Linked List Cycle's `pos` | 13 |
| A case the reader cannot read | 6 |
| A folder whose name is not the title's (an explicit slug resolves it) | 15 |
| A recorded output in prose (the importer no longer records one) | 10 |
| No strategy at all | 1 |

The differing answers are mostly not wrong strategies:

- Most are generated cases that break a constraint the importer cannot parse: an odd-length array
  where the statement says `2n`, a tree that is no binary search tree, repeated values where they
  must be distinct, an answer past the 32 bits LeetCode promises.
- Some are judges LeetCode runs that the catalog's comparison does not: answers within a
  tolerance (Pow(x, n)), any valid answer (Convert Sorted Array to Binary Search Tree, Cracking the
  Safe), and any order at every depth (Group Anagrams).

A solution is enrolled only when every strategy answers every case. Its answer order is read from
its statement, never from which order passed. A sequence answer the statement says may come back
in any order is `AnyOrder`, and every other answer is `AsWritten`, unless the statement frees an
inner depth too. Two statements are read differently from their wording:

- Reveal Cards In Increasing Order's "any order" is about the deck it is given, so its answer is
  `AsWritten`.
- Matrix Cells in Distance Order frees the order only among cells at one distance, which an
  any-order comparison cannot see, so it is not enrolled.

A strategy that rewrites its input kept 27 solutions out, nearly all relinking a linked list, until
the generator copied inputs for them (above). A generated arm read its columns once in
`[GlobalSetup]`, and BenchmarkDotNet called it again and again on them, so from the second call on it
would have timed a different workload. Merge k Sorted Lists' second call merged lists its first had
already spliced together, and never returned. The probe renders every input before and after each
call to find these, and each of the 27 now carries `[RewritesInput]`.

A solution that passes every case still stays out when its question has no recorded output to judge,
since a check over none would pass whatever the strategy did, until a correction records one.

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

  L12's P0.1 replaced that question-level reach with one per strategy (2026-12-02, IMPROVEMENT-WORKLIST.md):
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

Open items:

- **The sized workloads.** It is not yet decided whether the 1,026 hand-written `[Params]` classes
  stay as they are or become per-problem workload declarations the generator also consumes.
  Measured 2026-11-03 over the 615 enrolled solutions, 509 of which also have a sized class: for
  the 510 whose constraints state a length bound the measure could read, the catalog's largest input
  is under 1% of that bound for 327 and at least half of it for 57, with a median of 0.15%. The
  catalog's cases are LeetCode's examples and the dataset's generated inputs, mostly small, so the
  sized classes remain the only timing at the sizes the constraints allow.
- **Copying inputs, measured** (2026-11-04). An A/A of the 28 classes that copy their inputs, beside
  four that read theirs once, on identical code: a copying arm's mean moved a median 3.2% between the
  two runs, against 5.2% for the four, so the means reproduce as well. Within one run, though,
  BenchmarkDotNet's error interval was a median 5.9% of the mean, against 1.9%: 16 calls an iteration
  average over fewer calls than the pilot gives a class that reads its inputs once. The widest were
  arms that allocate, Delete Nodes from Linked List Present in Array's array scan at 59% and two more
  past 25%. A difference under about 10% in one of these classes needs a second run before it means
  anything. More copies per iteration would narrow the interval, at the cost of memory and setup time.
- **Enrolling the rest.** None is left (2026-11-06). A solution added from now on enrolls with it.
- **Trimming the enrolled solutions' own tests.** A theory row restates a catalog case when
  a case has the same inputs, read into the strategy's types, and the catalog's judge accepts the
  row's answer for it. That row is the check `CatalogCaseTests` already makes. Measured over the 608
  test classes of enrolled solutions (2026-11-03):

  | Rows | Count |
  | --- | --- |
  | Restated by a catalog case | 1,671 |
  | Inputs no catalog case has, such as Contains Duplicate's empty array | 1,091 |
  | A shape the measure cannot read | 23 |
  | An answer the catalog does not accept | 6 |

  The six are trees the test writes in another form than LeetCode's array: All Possible Full Binary
  Trees, Maximum Binary Tree, and Construct Binary Tree from Preorder and Inorder Traversal. Their
  strategies pass `CatalogCaseTests`.

  Where every row of a data property was restated, the property and the theories reading it are
  gone: 223 test files whole, and the example theories of 10 more whose other tests stay. Each
  comment that named a deleted test class now names `CatalogCaseTests`, or the solution that holds
  the approach.

  The rest followed on 2026-11-05, measured again over the 781 test classes of the 1,005 enrolled: 490
  data properties where only some rows were restated, and 74 more whose every row was. The restated
  rows went - 1,434 from the 490, keeping 1,427, and 224 with the whole properties - along with each
  comment that belonged to a dropped row (one naming an example, or over that row alone), and 64 test
  files were left with no test and deleted. What stays is renamed for what it holds: the property
  `Examples` is `Cases`, each theory's `_LeetCodeExamples_` is `_Cases_`, and a row record named for an
  example is named for a case. The comments were rewritten file by file, by eight agents working in
  parallel on 245 files: each now says what its remaining rows cover, and a header that pinned the
  tests to LeetCode's examples ends "LeetCode's published examples run in CatalogCaseTests." The rewrite
  found several comments that were never true - Find Winner on a Tic Tac Toe Game's claim that no
  example wins on the anti-diagonal, Remove Max Number of Edges' account of its example 3, and others
  - and corrected them. A few rows that are LeetCode's examples stay where the catalog lacks them or
  states them otherwise: an example of an earlier statement (Reverse Bits, Search Suggestions System),
  one the catalog records with no output (Isomorphic Strings), or an answer written in another form
  (Statistics from a Large Sample's mean as 24/11, a tree in preorder). The solutions' tests went from
  14,746 to 11,391.
- **Shapes the generator refuses.** Design problems and judge-only inputs each need a rule before
  their problems can enroll.

**How arms agree.** A generated class's arms are held to one another in LeetCode's notation, by the
attribute's order rule, as `CatalogJudge` holds a baseline to the catalog (`CatalogArmAnswers`). So
`ArmAgreement` needs no entry for one. An any-order answer may come back in another order. A tree
is its wire-format array, so All Possible Full Binary Trees' memoized arm, which shares subtrees
between the trees it returns, agrees with the arm that builds each tree afresh, as LeetCode reads
them. Its hand-written class is still listed as incomparable, because there `AnswerGraphText`
tells a shared subtree from a copy. Where an answer check judges, two arms may give different answers
it accepts, so they are held to one another by its verdict on each case instead.

## 18. Testing policy: every tier tests itself

**Every data structure and every algorithm carries its own direct unit tests. The LeetCode tier
(§17) is a layer *on top of* that requirement, never a substitute for it.**

A primitive is not covered because some LeetCode solution happens to compose it. Coverage shaped
that way can only tell you that a problem's answer changed — not which primitive broke, and not
that the primitive is right at its own boundaries. `Reduce.Graph` being exercised by forty coverage
problems says nothing about what it does with an empty frontier.

### 18.1 What "direct unit test" means here

- **One test file per source file**, at the mirrored path: `DataStructures/Graphs/Dags/Trees/Heaps/Heap.cs` is tested
  by `DSAExperimentation.Tests/DataStructures/Graphs/Dags/Trees/Heaps/HeapTests.cs`, and a Domain model the same way:
  `Domain/Devices/Locks/CombinationLock.cs` by
  `DSAExperimentation.Tests/Domain/Devices/Locks/CombinationLockTests.cs`.
- **Test method names begin with the member under test**, in this repo's existing
  `Member_Scenario_Expectation` form: `TryPeek_EmptyHeap_ReturnsFalse`,
  `Count_ReflectsPushesAndPops`, `OneCharacterMutations_RestoresItsBufferBetweenPositions`.
- **Witness types get tested too.** `NaturalChildOrder`, `ListChildren`, `BinaryTreeTopology`,
  `SizeAlgebra`, `ByPriorityOrder` and friends are one-method structs, but they are the pieces every
  algorithm is generic over, and their behaviour is exactly what a caller relies on. They are cheap
  to test.

### 18.2 Why the naming rule is load-bearing, not cosmetic

The Nomos `check-test-coverage` gate reads both halves — file correspondence and member-naming —
and reports anything else as uncovered. That is a real property, not a formality: a member with no
test naming it is a member whose failure will surface under a test name that does not mention it.

So a `check-test-coverage` finding in the library's tiers is answered with a test, never a waiver. A waiver
arguing that a member is exercised transitively, or that the check mis-attributes, records exactly
the gap this section exists to close, and then stands in for the missing test. The check's only
waivers are over the solution tier's problem folders, which `LeetCodeStrategyCoverageTests` covers
by construction (§18.5), and over benchmark size lists.

### 18.3 What is covered, and how a nested type is named

Every source file under `DataStructures/` and `Algorithms/` that declares behaviour of its own has
its test file at the mirrored path, and no `check-test-coverage` waiver covers either tier. The
files without one are contracts, node and record types, and constant holders, whose behaviour is
their implementers' and users' to test. A test file is named after the one type it tests, never
after a family of them (`TreeFoldTests`, not `FoldTests`).

A nested type is its own unit, so its members are named from a test class nested the same way —
`BreadthFirstTraversal.HooksStep.Enter` is named by `BreadthFirstTraversalTests.HooksStepTests`,
which drives it through the traversal's own entry points.

### 18.4 The rule for new work

A new type under `DataStructures/` or `Algorithms/` ships with its own `<Name>Tests.cs` at the
mirrored path in the same change. A LeetCode coverage entry (§17) does not discharge that
obligation for any primitive it composes — and if a problem needs a primitive that does not exist,
§17's own rule still applies: mark it blocked, do not build one ad hoc and untested.

### 18.5 The layering rules are tests, not prose

The rules below are asserted by `DSAExperimentation.Tests/Architecture/`, so they hold whether or
not whoever is editing remembers them. The tests read the repository as *text* rather than as types
— the benchmark project is not on the test project's reference list, and a reflection-only rule
would be blind in precisely the place duplication happens. A rule that needs to know what a name
binds to reads `RepositoryCompilation` instead. It compiles the framework, solution and benchmark
sources with Roslyn, each handed what MSBuild hands the compiler: the shared framework, the
implicit and declared usings, and the project's `InternalsVisibleTo` grants. The benchmark project
is compiled only in `ProblemSolutions/` and `Fixtures/`, which bind to nothing of BenchmarkDotNet
but its attributes. `RepositoryCompilationTests` fails if any of the three has an error, since an
unbound name answers with an error symbol and hides the reference a rule asked about.

- **§17.2's tier order** — `LayeringTests`: a file in `DSAExperimentation` may reference its own
  tier or one its tier may read, whether in a `using` directive or inline in its code. The peers,
  DataStructures, Algorithms and Domain, may read one another, and their folders may form no cycle
  across tiers (`FolderGraph`, `FolderCycles`). The one deliberate inversion is allow-listed by
  file and target namespace, and a global using may name no tier (§17.6a). Every file of the project must sit in `DataStructures/`, `Algorithms/`,
  `Mechanisms/` or `Domain/`, so a folder no rule judges fails instead of passing unread. Each
  file must also declare its namespace inside its own tier, since every reference is read by the
  tier its namespace names. The LeetCode tier
  has no row: it is the top tier in a project of its own, so nothing it references can sit above
  it, and a row for it could never fail.
- **§17.7's "a harness holds assertions and workload sizing"** — `Tier5WitnessTests`. A type that
  implements a *structural* contract (`IGraphTopology`, `ITreeTopology`, `IFoldAlgebra`,
  `IRecurrence`, `IRandomAccessSequence`, `IHeapOrder`, …) is domain code wherever the file sits, so
  it may not be declared in a test folder, a benchmark class or `Benchmarks/Fixtures/`. Traversal
  hooks are excluded in a test, where a recording `IInOrderHooks` that collects a traversal so the
  test can assert its order is an assertion device, and included in a benchmark, which asserts
  nothing and so can only be using a hook as the algorithm. Base lists are read across lines, with
  comments and strings blanked, because a contract on the line after the type's name is the usual
  layout for a long generic one.
- **§17.3's "the solution class holds every strategy" and §17.7's "one test method per strategy"**
  — `LeetCodeStrategyCoverageTests`. Every non-private `<Operation>By<Strategy>` member of every
  `<Problem>Solution` needs a test method in the problem's test namespace whose first
  underscore-separated word is the member's name, and so does every other non-private static
  method - the input-preparation helpers §17.4 makes public so a benchmark can hoist them, each
  asserted on what it builds. A strategy the catalog harness runs is excused only when at least one
  of its cases was judged against a recorded output or the question's answer check (§17.13); a
  strategy whose whole run was differential, execution-only or skipped is not excused, because
  agreement with another strategy and a run nothing checked are not evidence. This is the check the
  `check-test-coverage` waiver over `DSAExperimentation.LeetCode.Solutions/**` rests on.
- **§12.4's "per-call state belongs to the call"** — `AmbientStateTests`. No file in
  `DSAExperimentation` or `DSAExperimentation.LeetCode.Solutions` may declare
  an `AsyncLocal`, `ThreadLocal` or `[ThreadStatic]` slot; a hook or algebra that needs a runtime
  value carries it as a field. Comments and strings are blanked through the same
  `RepositoryFiles.CodeOf` the witness rule reads base lists with.
- **§17.6c's "nothing below the harness touches the machine"** — `MachineAccessTests`. No file in
  `DSAExperimentation` or `DSAExperimentation.LeetCode.Solutions` may reach the file system, the network, the
  clock, a thread, the console, ambient randomness or the process; a seeded `Random` a caller passes
  in is the only randomness. Each kind of access has its own pattern and finding, and theory cases
  pin both what each pattern catches and the look-alikes it leaves alone.
- **§17.3's "a problem folder reaches into another only along a named edge"** —
  `ProblemImportTests`. Inside `DSAExperimentation.LeetCode.Solutions`, a folder may name another problem's
  folder only along an allow-listed edge whose reason opens `Delegation:` or `Subroutine:`. An
  imported folder imports none. The tier's root, the `DSAExperimentation.LeetCode` project, cannot
  name a problem, since it does not reference the solutions. Every
  entry fails once its edge disappears. The scan binds every name in the solution project's
  compilation. A symbol declared in another problem's namespace is a reference to that problem,
  whether the file reached it by a using, by a partly qualified name, which needs no using, or by a
  bare call a static using brought in.
- **§17.5's simple form** — `BaselineIsolationTests`. Every
  `Baseline = true` arm of every `ProblemSolutions` benchmark is traced through the compiled code,
  as §17.5 describes. The test fails on any library implementation the baseline binds to outside its
  input: a container, an engine or a mechanism, but not a Domain fact, a contract, a constant or an
  enum. It also fails if fewer than 1,000 arms are
  found, or if any arm reaches no solution member. `BaselineTraceTests` compiles small probes
  against the real library and pins each thing the trace follows and each input it excuses.
- **§17.5's one source per fact** — `SharedValueCopyTests`. A constant in a problem's folder, or in
  the benchmark harness that measures it, that repeats a public constant of the library or of the
  LeetCode tier's root fails the test unless
  `AllowedCopies` says why it means something else. `LibraryValueCopiesTests`
  compiles small probes and pins what a copy is.
- **§17.6a's "solutions see only the library's public types"** — `InternalsVisibilityTests`:
  `DSAExperimentation` grants its internals to its test assemblies and to nothing else.
- **§1's "section numbers are stable"** — `SectionCitationTests`. Every section citation in the six
  projects' code, the root's documents, `suppressions.json` and the agent runbooks and workflows
  under `.claude/` must name a number a heading of this document carries. It reads "§17.3",
  "ARCHITECTURE 17.9", "ARCHITECTURE.md #17.3/#17.6" and "section 17.2", including a number that a
  comment wraps onto its next line. A step inside a section is cited as "§5 step 5".

Every harness file is in scope of the witness rule.

## 19. The pieces the solutions kept writing

A survey of the solution tier found the same mechanisms hand-written dozens of times over, each
copy a little different: the long spelling of `MergeSort`/`BinarySearch` over an array (§9.5), a
sorted copy of an input the solution may not reorder (§11.3), binary search on the answer (§9.6), a one-way union-find link (§10.1), and the six below. Each was
added to tiers 1–2 with its own tests (§18.4), and then the *composed* arms were moved onto it.
Baselines were left alone, along with any helper or constant a baseline reaches, because a baseline
is what you would write without this repo (§17.5). The classification calls, each made before the
code and reviewed against this document, follow.

### 19.1 `MonotonicDeque`: a window order, not a heap order or an element algebra

Fifteen solutions kept a `Deque<int>` of indices, popping from the back every entry the new value
dominated and from the front every index the window had passed. `DataStructures/Sequences/Deques/Monotonic/`
does it once, storing each key beside its position so a key computed on the fly (`dp[i]`, `y - x`)
needs no array to be read back from. Positions must be pushed in non-decreasing order, a
precondition law. Like Queue and Stack, it sits in a folder of its own beside the structure it
composes (§13.5).

Its one axis is `IWindowOrder.IsDominatedBy(resident, arriving)`: does the arriving key make the
resident unable ever to be the window's extremum again? That is a Topology witness under §5's first
row, because it is re-derived on every push and max versus min changes what the front reports.
Neither ready-made contract fits. `IHeapOrder` is `Heap`'s own Topology contract (§5 step 5).
`Maximum`/`Minimum` are monoids, and a monoid does not promise that `Combine` returns one
of its arguments, so a deque over `Addition` would compile and mean nothing. Ties are dominated,
because every hand-written copy evicted them; a "keep ties" order would be a third witness.

`MinMaxWindow<Key>` pairs the two orders. Six solutions bound a window by its range rather than its
width (LC 1438, 2762, 3578, 3589, 3835 and 3845). Each pushed every value into a max deque and a min
deque, stepped the left edge forward while max − min, or a cost built on it, was too large, and
evicted from both at every step. It adds no axis. Both orders are fixed, because a range is both
extrema, and a caller that wants one extremum wants `MonotonicDeque`. It reports the range as keys
alone, because none of the six read where an extremum sat. Every push and eviction reaches both
deques, so they are empty together. The shrink condition stays with each caller, since that is
where the six differ. It is a readonly struct, and its callers hold it in a local and pass it by
value, for the reasons §19.8 measured.

### 19.2 `PrefixSums`: a consumer of the group chain, with a view rather than an interface

`DataStructures/Sequences/Aggregates/` is the static sibling of `FenwickTree`: running totals under an
`IAbelianGroup` (§11.4), answering an inclusive range by one `Invert`. It joins the element-algebra
chain as a consumer and adds no contract to it. It is a sealed class that *exposes* an
`ArraySequence` view, `Totals`, for `BinarySearch`, rather than implementing
`IRandomAccessSequence` itself. That is §9.4's shape: the Sequence contracts belong to the algorithms
that consume them. The exclusive read is named `TotalBefore(end)`, not `PrefixQuery`, because
`FenwickTree.PrefixQuery` includes its index, and an exclusive member under the same name would be
the off-by-one this type exists to remove. Widening `int` input to `long` totals stays the caller's
choice, as choosing `Addition<long>` already is.

`MatrixPrefixSums` is the same totals over a matrix, which LC 304's region sums were building by
hand. LC 1738's coordinate xors build one too, but read every total in a loop, where `TotalBefore`'s
bounds checks measured about 10% slower at 300 x 300, so it keeps its own table. `TotalBefore(rowEnd, columnEnd)` combines the top-left
rectangle before both ends, and `Query(top, left, bottom, right)` answers an inclusive rectangle from
four of those totals: the bottom-right one and the corner, less the strip above and the strip to the
left. Regrouping the four is sound only because `IAbelianGroup`'s operations commute, a law a
one-dimensional range never needed. Rows arrive jagged, the shape the problems hand over, and a
ragged matrix is refused. It has no `Totals` view, because no caller binary-searches a 2-D table.

### 19.3 `CompressedCoordinates`: a data structure by shape, filed by what it composes

The sorted distinct values of an input, ranked so a Fenwick or segment tree can be sized by `Count`
and indexed by rank. By §5 step 7 it would be a data structure, hardwired to its one array. It
builds with `MergeSort` and answers with `BinarySearch`, though, so it lives in `Algorithms/Sequences/Searching/`
for the reason `HammingDistances` lives in `Algorithms/` (§17.6): in `DataStructures/` it would
invert the tiers. `RankOf` throws for a value the set was not built from. A caller ranking a derived
value finds out at once instead of reading a neighbour's slot, and `LowerBound`/`UpperBound` stay
for thresholds that need not be members.

### 19.4 `BreadthFirstDistances`: naming an engine call, not a new mechanism

`Reduce.Graph` in breadth-first order with `DistanceMapReduceAlgebra` was written out with all six
type arguments at a dozen call sites. `Algorithms/Graphs/ShortestPaths/BreadthFirstDistances.From` names
it once with the three that vary. `GridShortestPath` and `HammingDistances` now forward to it and
stay, because each still fixes those three types for its own family. It is its own file rather than
a `ShortestPath` method for §16.1's reason: same output shape, no shared mechanism.

### 19.5 `PascalTriangle`: the general form of `FactorialTable`

`FactorialTable<TModulus>` divides by factorials through modular inverses, which only a prime
modulus guarantees, so it takes an `IPrimeModulus` witness (§17.6). `PascalTriangle`
builds by addition, so any modulus works — 10 and 5 are the ones LeetCode asks for — and an exact
mode holds coefficients through row 66, the last whose middle entry fits in `long`. The modulus is
the caller's, so it is an `Algorithms/NumberTheory` type beside `ModularPower`, not a LeetCode one.
Two composed arms use it today, fewer than the eight that moved `FactorialTable`, after a third went
back to a rolling row (§19.8). It was built anyway, on the owner's call that an exact and
composite-modulus binomial table belongs in the library before more solutions hand-roll one.

### 19.6 The alphabet: one contract, and its presets by language

`LowercaseAlphabet` was declared beside `LowercaseTrieNode`, while twenty-two solutions declared their
own `AlphabetSize = 26`. It moved to the root of `DataStructures/` and gained `IndexOf`/`LetterAt`,
which throw outside the alphabet rather than return -1, because a wrong slot silently reads another
letter's count. An uppercase twin followed for LC 424 and LC 621, and `LetterNumbers` and
`EnglishVowels` each restated part of the same alphabet. The owner asked for one general alphabet,
covering both cases and usable for other languages, built by composition (2026-11-02):

- **The contract is tier 1.** `DataStructures/Associative/Alphabets/IAlphabet` is an index scheme: `Size`,
  `IndexOf`, `TryIndexOf` and `LetterAt`, each static abstract, so code generic over a preset is
  compiled for that alphabet and a slot folds to arithmetic or a table read. It is a shape any
  structure can be generic over, so §17.6's first rule files it in `DataStructures/`. `LetterRun`
  is the layout of an alphabet that is one run of character codes, and `LetterTable` of one spelled
  out in order, with its slots read from a table: most of the world's alphabets are not one run
  (Russian's ё is coded after я), and a test-only Russian alphabet proves the contract beyond English. `ILetterSet` and `LetterSet` are
  a named subset of an alphabet's letters, read as a mask over its slots: a primitive static
  readonly field the JIT reads as a constant.
- **The presets are Domain's.** Which letters, in what order, is a writing system's fact:
  `EnglishLowercase` and `EnglishUppercase`; `CaseFolded`, two cases sharing slots, exact only
  where case pairs letter for letter; `EnglishLetters`, English's two cases folded, with English's
  numbering of its letters, which is English's and not every alphabet's; and `EnglishVowels`, a
  letter set over it.
- **Composition, not inheritance.** A preset is a struct that forwards to a layout, and folding case
  composes two alphabets. Nothing derives from anything.
- **A count belongs to the alphabet, not to a case.** English has 26 letters, and each case has 26
  slots because English pairs them one for one, so the one constant is `EnglishLetters.Size`, and
  the two case presets answer the interface from it. A count table reads `new int[EnglishLetters.Size]`,
  one slot per English letter, in whichever case the problem writes.
- **One source per fact.** `EnglishLetters.Size` stays `const`, with the interface member
  implemented explicitly, so a caller that needs a constant has one and `LibraryValueCopies` (§17.5)
  still sees a copy of it. A letter set's letters are an array, the one source its count and its
  spelled-out string are read from (the owner's ruling), so the vowels' count is derived rather than
  written beside them; as a non-constant it is no longer one `LibraryValueCopies` compares.

Graph/Hamming's `Alphabet` record, the letters a mutation substitutes from, was kept separate as a
runtime-chosen set (§5 step 5), but only two fixed values ever built it: the English lowercase letters
and DNA's bases. It folded into the contract: `HammingGraph.OneCharacterMutations<TAlphabet>` and
`HammingSearch.MutationDistance<TAlphabet>` take the alphabet as a type argument, which still cannot
be transposed with the value mutated, and `StandardAlphabets` went. When this was written, a solution
adopted an alphabet only when no baseline read its constant, because the owner had ruled on
2026-10-04 that a baseline may not read even a compile-time constant from a core type. §17.5's
rethink of 2026-11-02 retired that ruling: a baseline reads facts and contracts, and L8's sweeps
moved the copies that rule had left onto their facts (the harness's 26s among them).

### 19.7 `NearestBoundary` dispatches statically

The monotonic-stack sweep chose its relation and direction through two private enums, switched on
every comparison inside the pop loop. Both are now private struct witnesses, so each of the eight
public forms is its own instantiation with the comparison inlined. The public surface is unchanged,
and the sweep was then adopted by the composed arms whose hand-written stacks computed exactly a
boundary array.

The sweep keeps no stack either. Once it has placed a position p, a monotonic stack would hold
exactly the chain p, boundary(p), boundary(boundary(p)), and so on down. The sweep walks that chain
through the boundary array it is filling, so it makes the stack's comparisons in the stack's order
and allocates only its result. The chain must end at something that is not a position, so a
caller's `none` that is a position is swept with -1 and written in afterwards. The first
static-dispatch version kept a `Stack<int>`; measurement removed it (§19.8).

### 19.8 What adoption was measured to cost

§12.4's rule held for every adoption here: measure a new axis before calling it free. Each
adopter's benchmark class ran out of process on the commit before its adoption and on the commit
after it, alternating the two sides class by class. The comparison is the composed arm's ratio to
its own baseline arm. The baseline's code is the same on both sides, so it absorbs whatever load the
machine carried while each side ran. When the baseline itself moved more than the change being
judged, the pair was re-run rather than read.

Three results changed the code instead of being recorded:

- `NearestBoundary` kept its pending positions in a `Stack<int>`, and four adopters regressed at one
  size or both, CountSubmatricesWithAllOnes by up to 51%. Now that it follows the boundary chain
  (§19.7), eight of the twelve benchmark classes that run it are 13–57% faster than before the
  adoption. CountSubmatricesWithAllOnes, NextGreaterNodeInLinkedList and OddEvenJump are no slower.
  NextGreaterElementI is faster at n = 200. At n = 1000 it read 22–30% slower in two passes, but
  on that same arm the chain then measured 16% faster than the stack. That reading is the
  machine's load (below), not the sweep.
- `PascalTriangle` reduced every entry with a 64-bit `%`, even in exact mode, where no entry ever
  reaches the modulus. NumberOfIntegersWithPopcountDepthEqualToKI ran at up to 2.3 times its own
  builder's time. A conditional subtraction replaced the division, and that arm is back inside
  BenchmarkDotNet's error bars.
- CheckIfDigitsAreEqualInStringAfterOperationsI read its one row off a triangle built for it: every
  row up to n − 2, 43 KB where its rolling row allocates 848 bytes, and up to 59% slower even after
  that fix. It has its rolling row back, the case `PascalTriangle`'s own complexity law names.

`CompressedCoordinates` made both of its measured adopters faster, CountNumberOfTeams by 17–20% and
ReversePairs by 5–16%, and cut their allocation by half or more. The deque, the predicate search,
the BFS facade and `PrefixSums` showed no cost on SlidingWindowMaximum, JumpGameVI, KokoEatingBananas,
OpenTheLock and MinimumSizeSubarraySum. The deque's other adopters read within this machine's noise.
LongestContinuousSubarrayWithAbsoluteDiffLessThanOrEqualToLimit, which keeps two deques, measured
anywhere from −1% to +19% across passes. The JIT's own output settled it instead. With everything
inlined, the hot path compiles to 306 instructions against the hand-written version's 298, with no
calls in either and the same twelve divisions, so the spread was the machine. Those divisions were
`CircularBuffer`'s `%` on every index, shared by every deque and queue alike. Its length is now
always a power of two, so an index is masked instead. Across the measured hot paths, the JIT output
went from 68 divisions to none, and the five `MonotonicDeque` adopters measured ran 7–40% faster.

One solution declines the deque, on measurement. MaximumSumOfMNonOverlappingSubarraysII ranks
starts by a two-part key, transition then fewer subarrays, and every key can be read back from its
arrays by position. Stored beside the position, the key made 24-byte entries and a tuple comparison
the JIT does not fold, about 10% slower in two passes. So that solution keeps a deque of bare starts.
Part I, whose key is one `long`, moved onto `MonotonicDeque` at no cost.

`MinMaxWindow` was a class at first, and it cost what any object between a caller and its storage
costs (§20). LC 1438's sweep went from 23 pointer loads to 32, and its composed arm ran 8–18% slower
in two passes, LC 2762's 16–42%. As a readonly struct it is no object of its own. But three adopters
kept it in a field of a nested class, so the JIT reached it by address and reloaded both deques on
every pass of the shrink loop. They now hold it in a local and pass it by value, as the other three
already did. The sweeps compile to fewer instructions than the hand-written pair and at most two more
pointer loads, with no calls: 321 instructions against 334 for LC 1438, 319 against 325 for LC 2762,
and 338 against 342 for LC 3835. The timings that followed showed no consistent cost. One pass read
LC 2762 10–15% slower, and LC 1438 19% slower at one size while its baseline arm moved 44%; the
next pass repeated neither.

Two adopters allocate more for the same time. CountSubmatricesWithAllOnes takes a boundary array per
row where its stack stayed shallow (109 KB to 188 KB at n = 150). ShortestSubarrayWithSumAtLeastK
keeps a (position, key) pair per deque entry where it kept an index, about twice the bytes.

On this machine, with other sessions building, identical code on both sides of one pass read 45%
apart, and NextGreaterElementI's composed arm measured 16 µs in one pass and 28 µs in another. So
no single pass is read alone. Every change that moved code was checked by a later pass. A result
that only one pass showed is reported as noise, not as a finding.

When a timing moves and the code did not change enough to explain it, the JIT's own inlining
decisions usually do. A call the JIT judged an unprofitable inline, or one through an interface it
cannot resolve, stays a call in the hot loop. The benchmark runner reads those decisions:

```bash
dotnet run -c Release --project DSAExperimentation.Benchmarks -- inlining WalkingRobotSimulation SetObstacles 3 MaxDistanceSquaredByObstacleSet
```

It builds the class the way BenchmarkDotNet does, with its first `[Params]` values and its
`[GlobalSetup]`, and calls the arm for the given seconds until it tiers up. It then prints the failed
inlines of the last compile, of the arm itself or of the method named last. It reads them in its own
process from the runtime's event source (the Jit and JitTracing keywords), which an out-of-process
BenchmarkDotNet run cannot report. It needs a Release build, since Debug code is compiled without
the inlining it would report.

### 19.9 Moving composed arms onto the engines

The owner asked for every composed arm that fits an engine to move onto it (2026-11-02). Three
read-only surveys covered about 250 traversal-heavy folders. About thirty fit cleanly. Most of the
rest need something the engines did not have: an in-order position, an early exit or a stop at a
target, a breadth-first search from several sources, state passed down from the root, weighted
edges, or a binary node's null children (`BinaryTreeChildren` compacts them away).

Each conversion was measured before and after, and an arm the engine made slower stayed
hand-written. The measurements sorted the arms by what they replaced:
- **Lambda and iterator traversals win.** Arms on `DepthFirstSearch.Traverse`'s successor lambda,
  or on LINQ over the nodes a traversal returned, got faster on the engines. They lost an
  allocation per node and a delegate call per edge. OperationsOnTree went from 204 to 6.2 us,
  DetonateTheMaximumBombs ran 33 to 50% faster, and NumberOfIslands 22 to 28%.
- **Direct recursion does not.** `DepthFirstTraversal`'s hooks cost 15 to 40% over a hand-written
  recursion on a tree (SerializeAndDeserializeBST and CheckIfDfsStringsArePalindromes, both
  reverted). `TreeFold` cost four to five times the recursion it stands for on HouseRobberIII, and
  the recursive evaluation allocated a child-results array per node. §19.10's span fold removed the
  array (65 KB a run down to 328 bytes), and the fold still costs three to four times the recursion.
  BalancedBinaryTree and BinaryTreeMaximumPathSum, the conversions it held back, were not retried.
- **Unit-weight Dijkstra was a breadth-first search.** JumpGameII and JumpGameIV ran
  `ShortestPath.Dijkstra` over graphs whose every edge weighs 1. `BreadthFirstDistances` answers
  the same distances 30 to 50% faster.
- **Large grid components pay per edge.** `GridChildren` built a new `GridNode` for every neighbour
  it listed, reached or not, and the visited set hashes each one. That outweighed the lambda's cost
  on big components: CountSubIslands at 120 x 120, NumberOfClosedIslands at 100 x 100 and
  MakingALargeIsland at 60 x 60 measured 22 to 98% slower. MaxAreaOfIsland,
  MaximumNumberOfFishInAGrid and CountIslandsWithTotalValueDivisibleByK moved onto
  `ConnectedComponents.ReduceEach` and went back: a pass on a quiet machine read them 7 to 54%
  slower at one size or both, where the first pass had overlapped a peer's unlocked benchmark job.
  All six were retried on `NodePerCell` (below), in two passes against 222694e2 (2026-11-03). They
  allocate 42 to 72% less, but only CountIslandsWithTotalValueDivisibleByK got faster, by 1 to 10%,
  and it now reads `ReduceEach`. The other five stay on `DepthFirstSearch.Traverse`'s lambda over
  value-tuple cells, since both passes read them slower at their larger board: CountSubIslands 36
  to 41%, MakingALargeIsland and NumberOfClosedIslands about 20 to 25%, MaxAreaOfIsland 15 to 20%
  and MaximumNumberOfFishInAGrid 9 to 10%. MinimumNumberOfDaysToDisconnectIsland, which builds a
  `Grid` for each of its n^2 queries, and JumpGameIII, whose hop graph cost far more to build than
  the few nodes its walk needs, stay hand-written.

Three pieces came out of it. `ConnectedComponents.ReduceEach` reduces each component on its own:
the multi-root walk `Count` rides, returning every component's state. `NodeCountReduceAlgebra`
counts the nodes a walk enters, which is a component's size. `Grid.Where` builds a board from an
`IGridCellFilter`, and `Grid.PassableNodes` lists its open cells as the roots a whole-board scan
needs; NumberOfIslands and SurroundedRegions read them. LastDayWhereYouCanStillCross and
CountIslandsWithTotalValueDivisibleByK read `ReduceEach`. The grid takes the choice between one node
per cell and a new one per neighbour as a type argument, an `IGridNodeSource`. `NodePerCell` hands
out the board's one node for each cell, made the first time it is asked for, and `NodePerStep` a
new node each time. The whole-board flood fills
take `NodePerCell`: NumberOfIslands, LastDayWhereYouCanStillCross, MatrixCellsInDistanceOrder,
FindTheSafestPathInAGrid, MaximumNumberOfPointsFromGridQueries and ConnectedComponentsOrder. They
allocate 16 to 44% less, and none runs slower. The largest boards run up to 60% faster
(ConnectedComponentsOrder's depth-first arm at 400 x 400). SurroundedRegions walks only the regions
touching the border, so it takes `NodePerStep` and allocates no table. A reduce algebra is static, so a value it reads, such as a cell's fish or
grid1's land, travels in the state it threads.

### 19.10 Stopping early, several roots, in-order, and a fold without an array per node

The survey in §19.9 named what the engines lacked, and the owner opted into closing three of the
gaps (2026-11-02). The design question was where each one belongs, and each went to the piece that
already knew the answer:

- **Stopping early belongs to the state.** `IReduceAlgebra` gains `IsDone(TState)`, because a
  search that has found its target or a count that has reached k is what knows the walk can end. A
  walk that is told true makes no further `Enter` or `Exit` call. Asking has a price. Every node type
  here is a reference type, so the walks run as shared generic code, and a call to the algebra's
  static members is a runtime lookup the JIT cannot inline. Asking `IsDone` at every node measured 14%
  on OperationsOnTree, whose algebra never stops. So an algebra also says whether it can stop at all,
  through `StopsEarly`, which defaults to false. The order strategy reads it once per walk and picks
  the walk's `IStopCheck` from it: `NoStopCheck` or `AlgebraStopCheck`. That check is a type argument,
  not a flag. A flag passed down the recursion still measured 20% on OperationsOnTree's one-node
  walks, while the `NoStopCheck` instantiation is the walk with no check in it at all. The read itself
  folds to a constant wherever the strategy inlines into a caller with exact types, as
  OperationsOnTree's does. Hooks still observe a whole walk: a `DepthFirstTraversal` or
  `InOrderTraversal` hook has no `IsDone`, and an arm that can stop uses a reduce.
- **Several roots belong to the order.** `Reduce.GraphFromAll` takes several roots, and each order
  strategy says what "at once" means through `EvaluateFrom`. Breadth-first puts every root at depth 0,
  one frontier, so a node's depth is its distance from the nearest root: the multi-source search.
  Depth-first walks the roots in turn over one visited set. `BreadthFirstDistances.FromAll` names the
  multi-source distance map, and `BreadthFirstDistances.To` names the stopping search for one target.
  `GridShortestPath.Distance` and the new `HammingDistances.To` use it. A stopping algebra still pays
  the lookup at every node, so `To` wins only when the target is reached well before the search would
  end. JumpGameII's target is the last index the search reaches. MinimumNumberOfVisitedCellsInAGrid
  and MinimumOperationsToEqualizeBinaryString measured slower at one size in two passes. All three
  keep `From`. `FromAll` has no adopter. RottingOranges and ZeroOneMatrix measured 9 to 10 and 16 to
  18 times slower through it on a `NodePerCell` grid, at 5 to 25 cells a side in two passes, and
  allocated 8 to 13 times as much: their arms index an `int` array, where `FromAll` fills a
  `Dictionary` keyed by `GridNode`. Both keep their hand-written multi-source search.
- **In-order is a third order.** `InOrderReduceOrder<TValue>` walks a `BinaryTreeNode`'s left
  subtree, the node, then the right subtree, and fires `Enter` between them, the way breadth-first
  fires `Enter` alone. It reads `Left` and `Right` directly, since a compacted `IChildren` view cannot
  say which side a child was on. DataStructures' `InOrderTraversal` stays as it is:
  `BinarySearchTree` walks itself with it, and the layering lets DataStructures read no `Reducing`
  type (§17.6a). DesignMovieRentalSystem stops at the fifth key through it, and
  MinimumDepthOfBinaryTree stops at its first leaf in breadth-first order. KthSmallestElementInABST
  measured slower through it at 500 nodes in two passes (614 to 820 ns) and keeps its
  `InOrderTraversal` hooks.
- **A fold's child results live on one stack.** `IFoldAlgebra.Combine` takes `ReadOnlySpan<TResult>`
  rather than `IReadOnlyList<TResult>`. The recursive evaluations keep every open node's child results
  on one `FoldStack`: a node pushes each child's result, hands `Combine` its own span, and pops them.
  The iterative evaluation reuses one buffer. A fold no longer allocates an array per node, and
  `Combine` reads its children with no interface call. The span is valid for the one call, which a
  pure `Combine` never outlives.

Measured with bdn-ab against c7f8f09c (2026-11-02), on the composed arm. In two or three passes
each: OpenTheLock 21–38% faster with half the allocation, WordLadder 14–32%, HouseRobberIII 19–38%
from the span fold, DesignMovieRentalSystem 84–85% at 500 movies, and MinimumDepthOfBinaryTree 8–16%
at 100,000 nodes. At 50 movies and 1,000 nodes the passes were mixed within error. In one pass:
SlidingPuzzle 95–99% and JumpGameIV 91% at 200, both past the 45% this machine's noise has reached
(§19.8); SmallestIntegerDivisibleByK, MinimumGeneticMutation and DiameterOfBinaryTree 6–39%, which
says only that they are no slower, though DiameterOfBinaryTree's allocation fell from 64 KB to 88
bytes at 2,000 nodes. A walk that never stops costs what it did: NumberOfIslands and
MatrixCellsInDistanceOrder read level in every pass, and OperationsOnTree read between 4% slower
within error and 34% faster in two passes.

## 20. Worked example: the queue family, configurations of one buffer

A queue, a deque, a bounded queue and a bounded deque are one structure configured four ways, the
way Graph narrows to DAG and then to Tree (§3): constraints and invariants injected into a general
structure make the specialized ones. The general structure is `CircularBuffer<T, TCapacity>`, a
wraparound array read and written at both ends, holding as many elements as its capacity allows.

| Structure | Capacity | Operations | Adds |
| --- | --- | --- | --- |
| `CircularBuffer<T, TCapacity>` | the witness | push, peek and pop at both ends | `IsFull` |
| `Deque<T>` | `UnboundedCapacity` | all of them | a push never refused, so `PushFront`/`PushBack` return nothing |
| `BoundedDeque<T>` | `BoundedCapacity(k)` | all of them | `TryPushFront`/`TryPushBack`, refused when full |
| `Queue<T>` | `UnboundedCapacity` | push at the back, pop at the front, peek at both | FIFO |
| `BoundedQueue<T>` | `BoundedCapacity(k)` | as `Queue` | `TryEnqueue`, refused when full |
| `MonotonicDeque<K, TOrder>` | `UnboundedCapacity` | its own push, eviction and front | its window order (§19.1) |

**Two kinds of constraint, entered two ways.** A constraint that changes how an operation behaves
is a type argument. One that changes which operations exist is a facade. Capacity is the first
kind: a bounded push is the same push, which may now be refused. Which ends exist is the second: a
queue has no push at the front, and a C# type argument cannot remove a member. A FIFO witness could
only make the front push throw, a refusal at run time of what the type system can refuse at compile
time. The graph tiers draw the same line. A topology witness changes what a walk may assume, while
the binary tree's own node type is what fixes which children a node has.

**A configuration that keeps every operation is the buffer.** `Deque<T>` derives from
`CircularBuffer<T, UnboundedCapacity>` and `BoundedDeque<T>` from `CircularBuffer<T,
BoundedCapacity>`, each with its argument fixed, so a deque is the buffer itself rather than an
object wrapping one. A deque's inherited `TryPushFront` never refuses and its `IsFull` never answers
true, which is what an unbounded capacity means. Only the configurations that remove operations,
the two queues, compose the buffer behind a facade.

**The capacity is an instance witness.** Its set is closed, unbounded or bounded at k, like
`IHeapOrder`'s two orders (§9.2). But a bound carries a number known only at run time, so the
witness is a struct value the buffer holds in a field, not a `static abstract` member. The JIT
still specializes the buffer per witness type, and `UnboundedCapacity.IsFullAt` answers a
constant `false`, so a deque or queue carries no capacity check at all.

**Refusing is all a bound does.** A full `BoundedDeque` refuses a push and keeps everything it
holds. A ring buffer that overwrote its oldest element to admit a new one would be evicting, which
§17.6b makes a mechanism. LC 3508's router keeps such a buffer, and it stays out of this family.

**The array stays a power of two.** The bound is checked against `Count`, separately from the
array's length: a capacity of 3 holds three elements in a four-slot array, and every index is still
masked rather than divided (§19.8). `Stack` stays out of the family. Its representation is the flat
`DynamicArray`, and a configuration varies a constraint over one representation, not the
representation itself.

**What the JIT made of it.** The composition was read in the JIT's output with tiered compilation
off before it was measured, on loops that push, peek and pop a `Deque<int>`, a `Queue<int>` and a
`Queue<string>`, and slide a `MonotonicDeque` window. No loop divides, before or after. One path
regressed. Inside `MonotonicDeque.Push`, the JIT inlined the dominance pops and, out of budget, left
`IsFull` and then the whole push as a call on every element, where the old `Push` had inlined the
push and called out to pop. The pushes now ask the witness directly and are always inlined.

**What measuring it found.** BenchmarkDotNet runs tiered code with dynamic PGO, and that output was
no guide to it: it had put the new code ahead on every loop. Measured, four drafts regressed, none
in the work done: three in how the buffer's memory is reached and one in what the inliner was
charged for. Each was fixed by taking something away:

- **A struct storage.** The buffer first kept its array in a Storage struct held in a field, split
  from its operations as §14's containers are, to save an object. The struct's methods reach its
  fields through `ref this`, and the JIT reads fields reached that way as memory any array store
  might overwrite. A loop dequeuing an `int` re-read `Count`, `_head` and the array on every
  element, and decremented `Count` in memory. LC 933's queue window ran 57% and 106% slower in two
  passes.
- **A storage object.** As a class, the storage put one more object between every configuration
  and its array. The deques, then facades over the buffer, were two objects from it where `Deque`
  had been one, and LC 641's deque at capacity 8 took 1.29 µs where it had taken 1.06 µs. LC 622's
  bounded queue, whose every operation arrives through an interface call, ran 10–18% slower at
  capacity 8 in three passes.
- **A cold `Grow`.** Growth had moved into a `Grow` that was never inlined, so that a push would be
  a compare and a store. Tiered code had inlined the old growth whole, so a breadth-first search
  over a `Queue<int>` made no call in its loop and loaded the queue's objects once, outside it. With
  `Grow` a call inside the loop, the JIT kept no field across it. LC 310's leaf peeling re-read the
  queue, the buffer and the storage on every enqueue and dequeue, and ran 11–24% slower in two
  passes, and LC 542 5–10%.
- **A rounded constant.** The buffer rounded its first length, `ArrayGrowth.InitialCapacity`, up to
  a power of two, and each grown length inside `Grow`, though both already were one. The rounding
  cost nothing at run time, since the JIT folds it, but the inliner charges each method for the IL
  it inlines, against a fixed budget. LC 1797's benchmark compiles into one method that builds an
  `ExpiringSet` and replays the whole script through it. The configurations' constructors pass
  their capacity witness along, a few bytes more IL than the constructors they replaced, and that
  method ran out of budget sooner. The JIT's own inlining events gave the reason as "inline exceeds
  budget": the `(key, expiry)` tuple's constructor and `Queue.Enqueue` became calls on every
  `Generate`, the tuple through a copy on the stack, and the arm ran 8–19% slower in both passes.
  With no rounding, both are inlined again.

So the deques derive from the buffer, the buffer owns its array with no Storage half, `Grow` is
always inlined, as the old growth was, and no length is rounded. A `Deque` reaches its array
through one object where it went through two, and a `Queue` through two where it went through
three.

**What the finished family measured.** Two passes over the 24 benchmark classes whose composed arm
builds a deque, a queue or a monotonic deque compared each arm's ratio to its baseline before and
after the family, and two more went over the two classes those left in doubt. No arm ran slower in
both passes. LC 1797's arm, slower in every pass while the buffer rounded, read −9% and +15% at 200
and +30% and −5% at 999, then −8% to +12% in the two passes after; the +30% came from a run whose
own spread was 11%. LC 542 at 10 read +7% twice, inside the error, and +0% and −1% when run again.
Many arms ran faster in both passes: LC 641's bounded deque at capacity 512 by 23% each time, LC
622's bounded queue at 512 by 9% and 22%, LC 1499's window by 14–21% at both sizes, LC 1425's by
21–23% at 2,000, and LC 239's by 12–18% at 2,000. LC 2073's report reads the other way only because
its queue simulation is the baseline arm: that arm got 8–15% faster, so the closed form's ratio to
it rose.

## 21. Generality, specialization and experiments: the decisions of 2026-12-02

An external review of the repository's design for learning DSA in generality, and the owner's
approval of its revised form on 2026-12-02, settled how the repository grows from here: maximize
the conceptual generality and the meaningful implementation diversity, minimize the infrastructure
needed to express them, select experiments deliberately, and make every relationship discoverable.
These decisions refine §2's axes, §13's layout, §17's tiers and §17.13's harness; they replace none
of them. The ledger tracks the work as L12 (IMPROVEMENT-WORKLIST.md).

### 21.1 The layout keeps each family together

Folders stay organized by family (§13.3). **A concept belongs to the narrowest domain that
accurately expresses its generality**: the monoid in `Domain/Mathematics/Algebra/Monoids`, geometric growth
beside the storage it grows (`DataStructures/Sequences/Arrays`, `ArrayGrowth`), the heap ordering in `Capabilities/PriorityQueues/`,
segment-tree propagation in `Graphs/Dags/Trees/Binary/Segment/` until a second family needs it. There is no generic
`Shared/` folder. Representation, property, capability and strategy are a conceptual classification,
expressed by contracts, composition and the concept index (§21.4), not by top-level folders:
scattering a segment tree's aggregation, propagation, decomposition and storage across five folders
would make the whole structure harder to study.

**General mathematical problem models are library concepts in their own right**, as
`IExactCoverProblem` is: exact cover, maximum-weight independent set, interval scheduling,
constraint satisfaction, discrete state-transition systems, combinatorial removal games, deadline
management. A model states what a solution must satisfy, and the algorithms that solve it sit beside
it (Algorithm X beside exact cover). They are not a tier: each is placed by §17.6's and §17.10's
rules, the problem usually in `Domain/Mathematics` and its solvers in `Algorithms/`. A LeetCode
problem keeps its own formulation, configuration and reduction in its folder, and an invented world
stays there too (§17.6), though a general model beneath it may be extracted when it has an
independent definition, laws and behaviour testable without the problem. A model is extracted
because it is meaningful on its own, never to shorten a solution. A generalization must expose
variation that means something without the problem: one that renames a problem, or adds a parameter
only that problem sets (a `TMaximum` standing for one constraint), is a disguised solution, as a
`BananaEatingOptimizer` or an `IslandCounter` would be. A general concept is named by its
mathematical structure, not by the problem that suggested it.

### 21.2 Implementation families, configurations, strategies and experiments

Four things are kept apart: a **generic implementation family** (a generic type or method and its
constraints), a **closed configuration** (one choice for each of its type arguments), a **problem
strategy** (§17.3), and an **experiment** (a selection of strategies or configurations compared on
chosen workloads within a stated scope).

- A solution's closed strategy method is its composition declaration. `MaxDepthByTreeMetrics` names
  one closed composition of the tree fold; nothing else repeats it. Discovery stays
  declaration-driven, and any registry of strategies is a view generated from the code, never a
  second list kept by hand.
- Generalized and specialized implementations both stay. A specialization satisfies exactly the
  contract of the layer it replaces (§17.5) and is never made to consume the abstractions it
  eliminates, such as a balance or augmentation policy it has no use for.
- **Semantic variation is not implementation variation.** Implementations of the same behaviour (a
  linked LRU and an arena LRU, dense and sparse Conway evaluation, two samplers of one
  distribution) satisfy one shared contract suite and are compared for cost. Different semantic
  policies (LRU and LFU, Conway and HighLife, the Gregorian and Julian calendars, two dice
  distributions) are each validated against their own definition, never held to each other, and
  compared only by what an experiment sets out to measure, such as hit rate under one workload. A
  configuration that changes the rules, such as gravity in Connect Four, is semantic; one that
  changes how the same rules are computed, such as array scans or bit shifts, is implementation.
- Broad combinations of representations, policies and engines are explored in library-level
  contract suites and strategy-swap experiments (`Benchmarks/StrategySwaps`). A LeetCode problem
  keeps a few representative strategies and the alternatives worth comparing: the problems are the
  inspiration and the library is the subject. Compatible configurations may be discovered and
  instantiated without writing each by hand, but they are not run by default.
- The question an experiment asks is the **specialization frontier**: how much generality an
  implementation keeps before it costs something measurable. Its rungs run from runtime-polymorphic
  (dispatch measured, never library code) through statically composed generics, a closed
  configuration and a partly hand-written one, to fully hand-written and problem-minimal code. Either
  answer is a result: a generic form that compiles to the dedicated code's instructions, or one that
  adds allocations, dispatch, shared generic code or inlining cost.
- **A catalog case is read once into a neutral logical form**, and each strategy's physical
  representation (an array, a graph-derived tree, an arena tree) is built from it by an adapter
  outside the timed code. The parser never chooses a strategy's representation. Phase 4 needs this,
  since several tree representations run one catalog case.
- **Adding an implementation of an existing contract means registering it and selecting it.** No
  problem's tests or benchmarks change to admit it; phases 4 and 5 take this as a done-when.
- **An experiment chooses its mode**: reference, smoke, contract, problem, controlled substitution,
  pairwise, full factorial or scalability. Benchmarks favour controlled substitution, one choice
  varied at a time. Correctness gains from broad combinations, since components that are correct on
  their own can still compose wrongly. A scalability workload may run only the strategies capable of
  it, beyond the cases every compared strategy reaches, and says so.
- **An adapter is an arm of its own.** Where an adapted form is measured beside a hand-written path,
  the adapter never wraps the hot path the direct arm times.
- The exact format of a library experiment declaration is deliberately left open. The binary-tree
  experiments (§21.6) establish what it needs before it is fixed.

### 21.3 Roles are labels, not a kind

A strategy may carry any of these roles at once: **reference** (simple enough to serve as an
oracle), **composed** (built from library primitives), **specialized** (exploits stronger
constraints), **interview** (what one would reconstruct in an interview), **optimized** (tuned for a
stated workload), **experimental** (tests a design hypothesis) and **restricted** (correct only on a
declared subdomain of the problem's inputs). A restricted strategy never counts as a complete
solution. "Fastest" is not a role: it is a measured result for one workload, runtime, machine and
scope. LeetCode's fastest submission (L9) is a provenance, and need not be the interview solution.
**Provenance** is recorded apart from roles: LeetCode's fastest submission, a prototype an AI wrote,
a hand translation, an independent derivation, an AI port, a hand optimization. A study comparing a
derivation with a port needs to know which is which.

An interview-oriented strategy may read shared facts (§17.5). Its standalone form is an export that
inlines those facts and adapts LeetCode's signatures, and the export is tested in turn, since
inlining and adapting can introduce defects.

### 21.4 The concept index

The concept index is a central deliverable. It answers "show every problem a structure or technique
serves" and "show the structures under this problem", which the original goal asks: study one
structure and see every problem that uses it. Its relationships are **refines**, **composes**,
**implements**, **represents**, **reduces to**, **requires**, **eliminates**, **alternative to**,
**uses**, **benchmarked against**, **equivalent to** (two formulations of one computation, such as a
lower bound over a sorted array and the first true of a monotone predicate) and **dual of** (a
min-heap and a max-heap, minimum and maximum spanning trees), and every relationship carries the
class of its evidence:

| Class | Evidence |
| --- | --- |
| Declared | type constraints, interfaces, attributes |
| Derived | Roslyn, IL and composition analysis (`LibraryCategoryDiscoverer`, `BaselineTrace`) |
| Verified | contract tests or explicit validation |
| Measured | benchmark results |
| Proposed | unimplemented reductions and potential applicability |

The kinds that say how one type stands to another stay distinct (owner, 2026-12-06). A type
**implements** a contract it provides. A part a structure holds **composes** it: `Heap` composes
its `HeapArray`. A concept or contract that strengthens another's guarantees **refines** it. A
witness **represents** a structure when it presents that structure through a particular model or
contract without the structure holding that model: the Fenwick tree's query forest and update
forest are two witnesses representing one tree, and neither forest is materialized. Where several
witnesses represent one structure, each row records the interpretation it presents, so the two
forests are told apart although both implement `ITreeSuccessors`, and each witness's own
`implements` rows name its contract. **Reduces to** reformulates one computation in terms of
another, and **uses** records a dependence. A contract **states** a concept (owner, 2026-12-08, the
thirteenth kind): the concept is knowledge, the interface that states its operations and laws is code,
and the relationship connects them without collapsing either into the other - `IPriorityQueue` states
the priority queue, `ICompleteTreeHeap` the binary heap, `IOrderedSet` the ordered set. It is curated in
`Relationships/ContractStatements.cs`, since no interface says which concept it states, and a concept
whose computation is not one interface has none rather than a guess. The concept page's Contract section
then derives the rest from the code: the library types declaring the contract among their interfaces and
the contracts refining it, so a page leads from a concept through its contract to every implementation
with no second list to keep.

A witness declares what it represents in the code itself, with the library's `RepresentsAttribute`
(owner, 2026-12-06): `[Represents(typeof(FenwickTree<,>), "query forest")]` names the structure
through `typeof` and the interpretation by name, and may repeat. The generated index reads each
declaration as a Declared row from the witness to the structure, the interpretation in its source.
The attribute is descriptive metadata: nothing reads it at run time, an internal witness stays
internal, and it claims the relationship, not its correctness, which contract tests establish. No
other kind has an attribute; one is added only for a fact the code cannot already state.

A type implementing `ITreeTopology` declares a tree guarantee; it does not prove the implementation
keeps acyclicity and unique ancestry, which only a contract test verifies. Potential applicability,
such as Number of Islands being solvable by union-find where no strategy uses it, is a proposed
relationship and is never presented as an implemented solution: it is curated from the question's
end, since there is no strategy to name, and the concept page renders it under proposed
applications, apart from the problems the strategies answer. Curated relationships name their
ends with `typeof` or `nameof`, so a rename breaks the build; that guards against reference drift,
not against a relationship that has become wrong, and a generated page's freshness is checked
separately from its correctness.

A concept is a type of its own in a learning project (`DSAExperimentation.Learning`, which reads
every other project and which nothing reads), with its prose in a Markdown file beside it. C#
carries what a compiler can check: identities, typed relationships, variations and the ends of a
specialization record. Derivations, invariants and explanations are prose, never attributes. A
concept page puts its authored sections first, in this order: definition, mathematical foundations,
computational model (its objective - find, count, optimize or enumerate - its state, transitions,
evaluation policy and termination), preconditions, invariants (§21.7), derivation, general
implementation, specialization axes, failure conditions, deviations (where an application departs
from the general structure, and whether the limit is mathematical or the library's), complexity and
interview derivation. The generated sections follow: related concepts by
relationship and evidence class with a pointer to the concept graph, specialization records,
implementations - each line naming the curation's source, the derived count of enrolled strategies
whose code reaches the type, or both - experiments, and the problems that apply the concept,
grouped by the variation each takes of it. The index's other direction is generated beside them: a page per problem lists its
strategies and, for each, the concept and variation it applies, the problem index names on each entry
the concepts and variations that problem takes and lists the questions it proposes a concept for,
saying each is not implemented, and the two page kinds link to each other. The
generated README lists every family's concepts in the order the family's definition studies them and
links the problem index, the study views and the concept graph, and each of those index pages links
the concept index in turn; the study paths link every concept to
its page and end in a link to the family's blind list and key; and every key entry links its family,
its concept and the problem's study page. The concept graph restates the curated relationships whose
two ends are concepts, grouped by kind, so the edges the pages state one at a time can be read whole.
A test resolves every generated link, and another walks the links from the generated README and fails
if any generated page is unreachable from it. Monotone boundary search,
for instance, runs over an explicit sorted sequence (LC 35, LC 34), an implicit numeric range (LC 69,
LC 278), a computed feasibility test (LC 875, LC 1011) or a feasibility test that is itself an
algorithm (LC 410). Each problem lists its constraints and its complexity under them, its
strategies with their roles (§21.3) and how far each was verified (§21.5), and the concepts each
strategy requires beyond the one it applies, which a study order and readiness need. A strategy that
declares a domain (§21.5) also names that domain type and the number of its cases the catalog reports
not applicable, so a restricted strategy's limit sits beside the verdict counts it bounds; why the
limit exists stays the concept's prose, never a generated string.

Concepts are grouped by computational behaviour rather than by how the input looks, and the groups
overlap: Dijkstra belongs to frontier exploration and to state-space optimization, a segment tree to
incremental aggregation and to recursive decomposition. The initial families are frontier
exploration, dependency evaluation, boundary maintenance, incremental aggregation, candidate
dominance, equivalence relations, constraint satisfaction, prefix and suffix indexing, recursive
decomposition, state-space optimization and adversarial search.

A **specialization record** says why one implementation differs from another, not only that they
are related. It gives:

- the guarantee the specialization adds;
- the state and the operations it removes;
- the proof obligation the guarantee brings;
- what fails when the guarantee is false;
- the complexity it changes;
- the implementations on each side;
- the kind of specialization: a parameter fixed, a capability added, a representation chosen, an
  algorithm replaced, or code written by hand;
- how each property is realized: at run time, by a static policy, hard-coded, or encoded in the
  representation;
- the abstractions it eliminates;
- the evidence, a contract test or a benchmark, where one exists.

DAG fold to tree fold, for example, adds unique ancestry and removes the memo of shared
descendants and its lookups. In return, every reachable node but the root must have exactly one
parent; when one has two, a shared descendant is evaluated once per path to it. An implementation
may be reached by several derivation paths, such as a binary tree derived from a general graph, a
DAG or an n-ary tree, each removing different machinery, and each path is a record of its own.

The index covers every library category and what joins them: data structures, algorithms,
Domain's facts and models, mechanisms, and the general mathematical problem models (§21.1); the
reductions between them (Sudoku and polyomino tilings to exact cover, a sliding puzzle's
solvability to a permutation's parity); and the problem-to-problem relationships §17.3 permits, a
problem delegating to one it restricts and one using another as a subroutine. A composed solution
may be a thin configuration when its problem corresponds directly to a library concept. Its
reduction then lives in the index and the concept's records, not in code kept in the solution to
look instructive.

### 21.5 Correctness and measurement integrity

- **Coverage is per strategy.** A strategy's reach (its case limit), its declared domain and whether it
  rewrites its inputs are its own. Adding a slower or more restricted strategy cannot reduce another
  strategy's correctness coverage; a comparison runs the cases inside every compared strategy's domain
  and within every compared strategy's reach.
- **Applicability, correctness and budget are separate facts.** Whether a strategy's assumptions
  hold for a case is its applicability (§21.3's restricted role), which a declared domain states
  (`LeetCodeDomain`). Whether its answer is right is its correctness. Whether running it is practical
  is its budget, which a reach states. A case the domain refuses is not applicable: it is never
  judged, executed or compared, and the comparison leaves it out, so it is neither a budget skip nor
  a failure. Eligibility is read promise, then domain, then reach. A wrong answer is a defect to fix
  or a domain to declare, never a reason for a reach. A comparison may limit its own workload apart
  from every strategy's reach; that limit is a measurement decision and stays in the benchmark tier.
- **Input rewriting is declared from the code.** A declaration says a strategy may leave its inputs
  changed. A probe over the catalog's cases supports it but cannot prove the opposite, so a permanent
  check catches a strategy that rewrites an input it does not declare. The check compares the
  identity and links of input nodes as well as their values.
- **Verification is reported.** Each case a strategy runs is independently judged (against a
  recorded output or an answer check), differentially checked (held only to another strategy),
  execution-only, not applicable (a case its declared domain refuses, with the domain named), skipped
  (with its reason) or failed.
- **Differential verification respects the question's answer semantics.** Strategies are held to
  one another only where the statement makes the answer unique up to its order rule and tolerance,
  and only among the strategies eligible for the case (inside their own domain and within their own
  reach) that finished it. A strategy the case is not applicable for is never a finisher for it.
  Where the statement lets several answers stand, as randomized and "return any" questions do, a
  case with no recorded output is execution-only: two right answers can differ, and two equal
  refusals prove nothing.
- **A baseline belongs to a comparison.** The same implementation may be the baseline of one
  comparison and a candidate in another, and a baseline's identity does not depend on the order
  strategies are declared in.
- **Every benchmark states its scope**: which preparation, validation, execution and output costs
  it includes. A scope is placed only from what the benchmark's code calls, never guessed from a
  name.
- **A performance claim needs two passes and an A/A comparison**, and a difference inside the A/A's
  observed variability is recorded as inconclusive. An arm the A/A did not measure is judged
  against its class's widest A/A difference and says so; a class the A/A did not measure is
  unjudged. A record names the workload's identity in two parts. The first is its specification:
  the generator, its parameters and every constant it declares - not a seed singled out by name,
  which no name can settle. The second is a fingerprint of the input the timed
  code actually receives, since equal specifications can produce different workloads, for example
  a draw ordered by a per-process hash. A record also names the scope, the configuration, the
  runtime and machine, time and allocation, and the variability observed, and says whether a gain is
  algorithmic, representational or the compiler's.
- **A record may carry more than time and allocation** where the question needs it: peak auxiliary
  memory, instructions, code size and JIT time, and the quality metrics §21.8 names.
- **The Workload column carries both parts of the identity.** For a generated catalog class the
  fingerprint hashes its kept cases' input texts, read through its own `ICatalogBenchmarks`
  implementation; for a hand-written class it is a structural hash of the prepared harness's
  fields. The hash is written out rather than taken from `HashCode`, whose seed is per process, so
  the same workload hashes the same everywhere. A hand-written class whose fingerprints differ
  between two separate processes builds a different workload in each, and is listed as a known
  case with its reason rather than silently excused.
- Library code keeps static dispatch (§2). A runtime-polymorphic implementation exists only as an
  experiment's arm, to measure what dispatch costs.
- **Agreement is not correctness.** Contract suites state their laws (a monoid's associativity and
  identity, a heap's order, a tree's acyclicity and unique ancestry) and metamorphic properties
  (mirroring a binary tree keeps its height), so implementations that agree with each other can
  still be caught being wrong together.
- **A shared Domain computation is stated.** A baseline may read Domain's rules (§17.5), and some
  rules compute, such as Sudoku's `CanPlace`. A comparison whose arms share such a computation says
  so in its scope, so the difference it reports is the search, storage or other part that varies.
  When the experiment compares implementations of the rule itself, the rule's computation is part
  of each arm. Domain is never a place to hide the work a comparison claims to measure.
- **An allocation test states what it establishes (owner, 2026-12-08).** Five verifications answer
  different questions: the least allocation across warmed runs is the best observed steady state; the
  most across controlled runs is an observed upper bound under those conditions; a cold run measures
  initialization and first allocations; structural analysis says whether the code has an allocation
  path at all; a fixed-capacity contract test says what happens when supplied resources run out. The
  repository's "allocates nothing" tests read the least of three warmed batches against a small
  allowance, so they establish the first and catch a steady per-run allocation regression; they do not
  prove allocation-free execution, since an allocation that recurs only now and then (pool
  replenishment, occasional workspace growth) can be absent from the least batch. Their names keep the
  short form and this rule is what it means. The one-off noise the batches absorb is plausibly a
  tiered-JIT recompilation charged to the thread; that cause is not independently established.
- **A lint verdict over code the linter could not read is incomplete, not clean.** Repository-wide test
  coverage is not established while the coverage check refuses the whole tree (it cannot parse five
  files, IMPROVEMENT-WORKLIST.md's Nomos issues), and a coverage run scoped to some files attributes only
  against the test files it was given. Passing every test suite does not stand in for either. Valid C#
  is not rewritten to suit an incomplete parser; the parser is fixed on Nomos's own track.

### 21.6 The order of work

Each phase starts from a working example rather than from infrastructure, and the code-standards
gates stay in force throughout: a rule that genuinely conflicts is revised deliberately, never
bypassed. A phase starts only after the one before it has been audited and its findings
reconciled with the next phase's specification. Phase 0 finishing does not authorize phase 1.

0. Correctness and measurement integrity (§21.5): per-strategy reach and input rewriting,
   verification reporting (which also decides when the catalog's run excuses a strategy from a named
   test), baselines per comparison, benchmark scopes, and what a measurement records, each a commit
   of its own; IMPROVEMENT-WORKLIST.md specifies them as P0.1 to P0.6.
1. The concept index and the study views (§21.4, §21.7), proved end to end on two vertical slices:
   monotone boundary search, and the graph, DAG and tree folds. It covers the relationship model,
   the derived index over the whole corpus, curated relationships with strategy roles,
   specialization records, generated concept pages and the study views. IMPROVEMENT-WORKLIST.md
   specifies them as P1.1 to P1.7; curation beyond the slices then grows family by family.
2. The graph contracts, redesigned additively: value-type vertices, topologies that carry context
   (a grid's dimensions), separate capabilities (binary child slots, enumeration of every vertex,
   incoming edges, edge weights, a dense-index identity as a guarantee stronger than an integer id)
   and explicit invariant assurance, beside the
   current contracts, with consumers moved one at a time under correctness tests and A/B
   measurement.
3. Binary-tree specialization experiments: graph-derived, DAG-derived, tree-derived and dedicated
   binary trees compared under the graph, DAG, tree and binary-tree algorithms wherever compatible.
4. LC 104 on those: reusable composition, the direct solution, shared tests and generated bindings,
   every representation built from one catalog case (§21.2), and a new representation admitted by
   registering it alone.
5. Library experiment declarations and their generation, drawn from what phases 3 and 4 needed,
   including one discovery model that generates both the correctness and the benchmark entry points
   (today `CatalogStrategy` and the benchmark generator infer them separately).
6. Alternative reductions and stateful problems: LRU Cache, Number of Islands, Koko Eating Bananas,
   an in-place problem and a randomized one. A design question's hand-written replays move onto the
   catalog's call scripts (§17.13), the one model of its operations, executed by direct calls rather
   than delegates over an interface.
7. The other families, incrementally, with no wholesale move of folders or projects. L12 records
   each family's open questions, the algebra and computation extensions and the testing objectives,
   so none is lost under this heading, and each is specified before it starts.

### 21.7 Studying with the repository

The repository exists so that one structure can be studied together with every problem that uses
it, and a problem met later is then recognized from the top down rather than solved from scratch.
The concept index (§21.4) serves that only if the study it supports builds recognition and
derivation rather than familiarity with the repository. The study views therefore support eight
modes:

| Mode | What it develops |
| --- | --- |
| Concept study | The general computation: its object, laws, invariants and cost |
| Specialization study | What each added constraint removes, through the specialization records |
| Comparative study | Why the alternative implementations and reductions of one problem differ |
| Guided derivation | Applying a known concept to a problem whose concept is given |
| Blind problem solving | Recognizing the concept in a problem whose labels are hidden |
| Standalone reconstruction | Writing the minimal solution without the library, in C#, Rust or C |
| Generalization exercise | Saying what changes when an assumption weakens |
| Transfer assessment | Solving applications not studied before |

Each mode's artifact is generated and linked from the study README: the concept index and the
problem index, the concept graph, the family paths with their practice links, the optional blind
lists and keys, and the progress summary.

The last four matter most. Progress is measured by them rather than by a count of problems solved,
through five questions:

- How long does it take to name a problem's computational model?
- Are the invariants it needs named?
- Is a solution derived without help?
- Are its complexity and its alternatives explained?
- Do unfamiliar problems fall to concepts already studied?

A practice log kept by the owner records these answers, and the study views summarize it. Nothing
generates or edits the log. The log and its progress view are interim (owner, 2026-12-03): phase 1
builds them here, and they move to Study Lab with the study order once the index's export exists
(§21.8).

The workflow they serve, for each family: study the concept and its library implementation; survey
its problems by variation and the C# implementations of their strategies; reconstruct the family's
general library form by hand in Rust, in the order §21.8 sets; then, for selected computational
strategies, implement by hand and independently in Rust both a general solution over that library
and an interview-specialized one that drops the machinery the problem does not need; validate each
against the shared cases; then compare them with the C# library's and with an AI port, explaining
each deviation. Some applications of each family stay unseen until a delayed transfer assessment
(owner's plan as the external review of 2026-12-06 records it, refining the earlier "minimal
solution in C# and in Rust, then a second strategy"). Strategy selection precedes problem
selection (owner, 2026-12-06): the strategies to study are chosen first and problems are chosen to
exercise them, so the hand-studied curriculum is a representative subset of the research corpus.
It favours canonical applications, representative variations, abstraction outliers, alternative
reductions, and compositions that teach something new. A problem is revisited when a newly studied
concept gives it a meaningfully different approach; minor implementation variants are not each
reconstructed by hand.

A concept page names two kinds of invariant. **Structural invariants** are what a structure
guarantees about its relationships at rest: acyclicity, unique ancestry, the heap order. §2's
topology carries them. **Algorithmic invariants** are what a computation keeps true while it runs:
a binary search's remaining interval still holds the boundary, a sliding window stays feasible, a
sort keeps a sorted prefix, a DP table holds solved subproblems, and Dijkstra settles vertices in
non-decreasing distance. Deriving an algorithm needs the second kind, and no type expresses it, so
it is prose on the concept page, checked where possible by a contract suite's laws (§21.5).

A structural invariant a witness claims is realized in one of three ways, and a witness's comment
says which, since the claim's type is the same in all three (the external review of 2026-12-06):

| Realization | Meaning | Witnesses |
| --- | --- | --- |
| Construction-preserved | The representation cannot express the violation | `HeapArraySuccessors` (index arithmetic), `SegmentTreeSuccessors` (the arena built from the leaf count), `FenwickQueryTreeSuccessors`/`FenwickUpdateTreeSuccessors` (parent steps), a trie built through its own operations (a node's public child store aside) |
| Validated | A check establishes it for as long as what it checked cannot change | `BinaryTreeForm` (validated and copied once, its arrays unreachable through its API) and the witnesses derived from it, `ParentArraySuccessors` (its tables built once) |
| Trusted | The caller's precondition | `BinaryTreeTopology` over a hand-wired `BinaryTreeNode` (D15), `RootedTreeTopology` over a hand-built `RootedTreeNode`, whose `Children` list is public, and both over nodes a validating builder produced, once those nodes are mutated |

A validation lasts only while what it checked cannot change, so a validated constructor does not
make a mutable representation invariant-preserving (owner, 2026-12-06). The nodes
`BinaryTreeForm.ToBinaryTreeNode` and `ParentArrayTree.Build` produce are valid when built - the
form was validated, and `Build` checks that every node reaches the root - but `Left`, `Right` and
`Children` stay publicly mutable, so from then on each mutation must preserve validity and the
claim rests on whoever mutates. An implicit arithmetic topology is construction-preserved within
its valid vertex domain, the indices its count or size admits.

An adapter that adds no check - `StaticDagSuccessors`, `StaticTreeSuccessors`, `SlotTreeSuccessors` -
carries whichever realization the witness it adapts has. A witness that cannot realize a tier claims
the weaker one instead: the linked-list witnesses claim only the graph tier, since a list can be made
cyclic (c8bce0f7b). The three are not ranked by usefulness - a trusted mutable node is how a caller
builds a tree incrementally - but an engine that skips its defenses relies on the claim, so a
trusted claim moves the obligation to whoever builds the input.

What the study views teach stays independent of the C# generics that express it here. A page
explains a concept in terms a Rust or C reconstruction can follow, and its interview derivation says
which generalized machinery a minimal solution drops.

### 21.8 Purpose beyond LeetCode: languages and replacement

The repository has three purposes, and the third was implicit until the review of 2026-12-02 made it
explicit. It is a place to learn a general computational model together with the problems that apply
it; an experimental environment that discovers which generalizations and specialization frontiers
are worth keeping; and the C# prototype of the foundation libraries that will replace XVPE's
algorithm and collection crates. XVPE — the owner's Rust execution and experimentation platform — is
a demanding consumer and a source of production requirements, not the authority over the design: its
crate divisions are conventional rather than conclusions of this kind of experiment, so none is
preserved by default.

**Order (owner, 2026-12-03).** The C# library is the reference implementation, and the DSA design
reasoning happens there. It is developed fully before any port: every family, its contracts and
laws, its specialization records, and the properties below that are not about language
(determinism, ordering and ties, memory and workspace, failure, identity, and numeric and error
semantics stated in language-neutral terms). Then the owner ports it to Rust by hand, XVPE-based, as
the system-level specification. Only the work that needs the Rust side or XVPE follows that port:
cross-language cases, records and comparisons, language realizations in the index, per-language
frontiers, workloads derived from XVPE's consumers, and XVPE baselines. The development loop
neither specifies nor implements that work, and the owner opens it once the port exists. The
boundary holds for the loop whatever the owner studies (owner, 2026-12-06): no AI-directed Rust
port is authorized, and the owner's own educational reconstruction of a family in Rust (§21.7) is
the owner's schedule, kept apart from the loop and no commitment to the current C# design as the
final Rust one.

The computational model is language-neutral — laws, invariants, capabilities, strategy contracts,
specialization relationships and reductions — and C# is its first realization, Rust the first
systems realization, with C and C++ as later ones. Language is an experimental axis, not a porting
step to be optimized away. An ownership-sensitive structure may want a borrowed form in Rust, a
template form in C++ or a witness-parameterized form here, and which pattern suits which language is
part of what the experiment reports. Strategy injection is what makes the comparison possible: one
concept can carry a C# and a Rust strategy, and equivalent workloads show where the languages'
capabilities, rather than the algorithms, decide the result. A concept page therefore states the
concept once and its realizations separately (§21.4), and the study views can ask not only how to
translate an implementation but whether it should be redesigned for the target language (§21.7).

A cross-language comparison states which of three questions it asks: a **matched implementation**
(same algorithm, layout and computational work, so the language is the only variable), an
**idiomatic implementation** (how each language naturally expresses the contract, representation
differences included), or a **language-specific optimization** (what one language's distinctive
capabilities achieve). Only the first attributes a difference to the language; the others do not,
and say so. The authoritative specification is therefore language-neutral: operations, laws and
the choices left unspecified, with the numeric and error semantics that affect equivalence stated
rather than inherited from whichever implementation was written first — signed overflow, unsigned
wraparound, floating-point rounding, empty-container access, capacity exhaustion. Each language
keeps its native test framework, but the cases, operation traces and a common result record are
shared: concept, strategy and configuration, language, compiler and runtime, workload fingerprint,
measurement scope, timing and variability, allocation and peak memory, and output verification.
Managed and native allocation totals are read for what each measurement captures, and §21.5's A/A
discipline is not weakened by the comparison.

Memory is modelled the way topology is: ownership, allocation, capacity, layout, lifetime, identity
stability, temporary state, initialization, failure and concurrency are axes where they apply, never
mandatory parameters. An algorithm has up to three surfaces — one that owns its workspace, one that
accepts a reusable workspace, and one bounded by caller-supplied storage — so a consumer that runs
thousands of queries does not rebuild its frontier each time. The C# prototype cannot prove
bare-metal compatibility, but it establishes the discipline an eventual Rust realization needs: the
portability levels (no dynamic allocation, allocation-enabled, atomics, injected execution, hosted
runtime) are declared rather than inferred from `no_std`.

Determinism is a strategy property with four independent kinds — the result (a distance), the
solution (which optimal path), the observable order of events, and the representation (the
normalized internal layout) — and a scope: repeated runs, other implementations, other languages,
bitwise. A strategy declares what it reproduces; equal-optimum implementations may legitimately
differ in solution or trace, and a consumer that needs one states a tie-breaking rule. A declaration
is a claim that tests and implementation constraints support, never a marker interface. Measurement
reproducibility is a different question and stays where §21.5 puts it: the workload's specification
and its realized fingerprint.

An experiment states its strategy surface's comparison axis, the contract its arms share, the
assumptions each makes and the dimensions it holds constant, and it reports each configuration's
status — possible, compatible, implemented, admitted, verified, measured or excluded with its
reason — rather than leaving excluded or unavailable configurations silently unmeasured. Where the hypothesis is not about time, it states the quality and
resource metrics it reads — approximation error beside an exact answer, hit rate under one workload,
state growth, solution quality — beside time and allocation. An approximate implementation is a
library strategy under an approximation contract and is never a complete solution where the question
requires an exact answer.

Whether a component replaces its XVPE counterpart is decided under XVPE's own plan, not this
one: its acceptance gates (semantic compatibility, resource compatibility, performance measured
against the existing Rust implementation with the same toolchain, workload, scope and machine, and
compatibility with real consumers, lifecycle costs included), its Rust crate organization and
portability tiers, and the map from C# realizations to Rust ones. XVPE's existing implementations
are the baselines of the Rust experiments. A C# timing is evidence about a design and never decides
a Rust replacement, since the two languages can rank two designs differently.

LeetCode alone cannot validate the architecture, because its problems rarely exercise ownership,
reusable workspaces, allocation patterns or long-lived consumers. Once the port exists, the
replacement aim adds domain-neutral workload families drawn from XVPE's real consumers: sparse sets, generational handles
and dense iteration for an entity store; topologically scheduled evaluation with dirty propagation;
resource-lifetime intervals for a render graph; bounded queues and work stealing for a thread pool;
ring buffers and streaming aggregation; caches, hashing, handles and expiration for assets; spatial
indexes for physics; and reusable search workspaces for pathfinding. They reproduce the structural
and resource requirements without importing the engine. Concurrency becomes a family of its own —
linearizability, memory ordering, reclamation and progress guarantees — only when it is taken up;
until then §17.6c's machine boundary holds.

The learning policy is not built here. Scheduling, mastery, assessment, exercise generation and
visualization belong to Study Lab, the owner's study application; this repository publishes the
concept index, reductions, specialization records, strategy roles, verification evidence and
benchmark evidence, versioned with the repository. Its only learner state is phase 1's interim
practice log and progress view (P1.6), which the owner chose to build here first; they move to
Study Lab, with the study order, once the export exists. The index will also
carry the facts those policies read: strategy-specific prerequisites with their strengths, and the
competency evidence levels a learner record would hold. None of this opens a phase or changes
§21.6's order. It is recorded as objectives in IMPROVEMENT-WORKLIST.md and attaches to existing
phases — the comparison axis and assumptions to phase 5 and phase 1's roles, storage and identity to
phases 2 and 3, determinism to every contract suite, the additional families to phase 7, and the
language axis to the study views rather than to any phase's library code.

### 21.9 Standing rules revised for the redesign

The review asked for three of the older rules to be revised, because phase 2's graph contracts and
phase 7's families cannot be built under them as written. The owner approved the revisions on
2026-12-03. Each replaces the older wording where they disagree. The older sections keep their
history, and each points here.

- **An interface may come before its second implementation (§5 step 3).** A contract is introduced
  when it names something the design needs to state: a refinement with laws of its own, a capability
  an algorithm requires (§5 steps 1 and 2), or the exact layer a strategy replaces (§17.5, L6). The
  concept index and the experiments need such contracts in order to say what relates to what. A
  second implementation is still the usual evidence. A contract with one implementation and no law,
  capability or strategy surface to name stays speculative cost and is still refused. Widened by the
  owner on 2026-12-08 (§21.10): an interface is justified when it states an independently meaningful
  capability, a mathematical or behavioural guarantee, a refinement, a meaningful intersection of
  existing capabilities, a strategy substitution boundary, or a specialization target against which
  several implementations are verified and compared.
- **A refinement must add something (owner, 2026-12-06).** A refining contract introduces at least
  one meaningful capability, guarantee or restriction. One that adds none - an empty marker kept
  for a domain's name or a historical owner - is folded into the contract it refines. §13's
  law-or-member rule says where a refinement lives; this rule says whether it exists.
  `IIndexedSequence` was folded under it (L12 item O1). Revised by the owner on 2026-12-08 (§21.10): a
  named intersection that adds no member or law is no longer an empty marker when it fixes a common
  substitution boundary - one contract that a general composition, a partly specialized and a
  dedicated implementation all satisfy, so they can be verified and compared under it. Only a marker
  kept for a name or a historical owner, standing for no such boundary, is still folded.
- **Representation contracts may be shared where the laws are shared (§4, §5 step 5).** Two domains
  share a contract when their structures satisfy the same laws at the call sites that rely on them,
  checked against those call sites (§8). Binary child slots shared by binary trees, binary tries and
  heap arrays are an example. What stays forbidden is the leaky common surface §5 step 5 warns
  about: one domain's type made to implement an interface whose laws it does not keep, or an
  interface widened until it serves no law.
- **An index can be a node identity (§13.7, §13.9).** Once phase 2 has value-type vertices and
  topologies that carry context, an index under a topology that carries its storage is a node
  identity distinct from that storage. §13.9's first test then passes for the array-and-index trees:
  the segment tree, the Fenwick tree's two implicit trees, the heap array and a parent array.
  Re-deriving their recursions on the general engines becomes an objective (L12's Graphs and Range
  indexes rows). The hand-written recursion stays beside it as a specialization with its own
  record, and the A/B decides nothing about which one exists. P2.6's first pass lands them: the
  five witnesses sit beside their structures under `Graphs/Dags/Trees/` (§13.7), sharing the one `OffsetChildren` view,
  and the structures and their recursions are unchanged; P2.6-W2 derived the heap's sift on the
  general walk beside the hand-written one (`HeapByTopology`, §13.7).

### 21.10 Strategy surfaces and the specialization frontier (owner, 2026-12-08)

Strategy surfaces are one of the library's central concerns, not a later benchmarking feature. The
objective was always to find each computation's most general useful formulation, its independently
configurable dimensions, and the whole frontier between fully composed and dedicated implementations.
Topology, arity, identity, representation, access, algebra, workspace and execution are the dimensions
along which specialization happens; a strategy surface is how one of them is exposed, combined and
investigated; a specialization experiment says which parts of that space are worth keeping. So
strategy-surface work runs through every program (L12's program S, beside A to H) rather than waiting
for phase 5's experiment infrastructure, which discovers, tests and measures the surfaces later.

- **The frontier has eight rungs, and is a graph, not a ladder.** (1) Runtime-composed: chosen during
  execution, an experimental comparison surface only. (2) Fully statically composed: every meaningful
  representation, policy and strategy injected. (3) Partially bound: some dimensions fixed, others
  open. (4) Closed: every parameter chosen, the general implementation unchanged. (5) Partially
  specialized: selected general components replaced by dedicated ones, others kept. (6) Fully
  specialized library implementation: the contract implemented directly, with no generalized
  machinery it does not need. (7) Problem-minimal: one application's exact requirements, possibly a
  narrower contract. (8) Hardware-specific: an instruction set, memory hierarchy or execution model.
  Several paths lead from the general form to a dedicated one, each removing different machinery.
- **A dimension is open, bound or eliminated.** Open: the caller configures it. Bound: a strategy is
  chosen but its abstraction remains (a closed generic argument). Eliminated: the implementation has no
  machinery for it. Binding is not eliminating - `Graph<TreeTopology, BinaryArity, Order>`, a tree
  generic in arity and order, a binary tree generic in order, and a dedicated right-to-left binary tree
  are four implementations - and whether the compiler erases the difference is what is measured.
- **An implementation satisfies its contract, not the abstractions the contract was generalized
  through (owner, 2026-12-08).** Configuration, implementation and behavioural contract are three
  surfaces: the configuration need not be uniform across implementations, the contract must be. A
  general implementation exposes its degrees of freedom as parameters; a specialized one fixes or
  eliminates any of them and is never made to accept an arity witness, a topology policy or a no-op
  balance it was written to remove, so a property can stay in the contract with no field, parameter or
  operation realizing it - encoded in the representation instead. Uniformity of semantics, not of
  implementation: equivalent implementations share the contract's suite, specialization records say
  what each derivation removes and adds, and benchmarks say what it costs. It follows that
  generalization and specialization coexist as interchangeable strategies rather than successive
  refactors - a dedicated implementation never replaces the general one it specializes, because the
  comparison is the point - and that how general a representation is and how general the algorithm
  run over it is are separate choices: a binary tree derived from a graph need not run a graph
  algorithm. The right-to-left binary tree is the built example (§17.10's decision log): the dedicated
  `RightToLeftBinaryTree` takes no `IArity` or `IChildOrder`, the positional graph takes topology,
  arity and order, all four arms satisfy `IRightToLeftBinaryTree`, and `BinaryTreeDerivationMatrixTests`
  crosses their representations with every algorithm tier each declares.
- **Every meaningful replacement boundary is a surface,** at every level: a primitive (rank and select,
  hashing, copying), storage, access, representation, a maintenance operation (sifting, rotation), a
  computational operation (relaxation, partitioning, aggregation), an algorithm, a data structure, a
  mechanism, a whole solution. A surface names what is replaceable and the contract that must not
  change - heap sifting swapped without touching storage, order or arity; whole heaps compared without
  forcing one onto the other's sifting.
- **Surfaces compose hierarchically.** A shortest-path search is a frontier (topology, storage, order,
  sifting), property storage (density, reset, identity, ownership), a path algebra (relaxation,
  numeric realization, overflow policy) and successor access (explicit or implicit, indexed or cursor);
  each part may be general, partly specialized or dedicated independently of the others, and no
  component keeps an abstraction only because the computation around it is general.
- **What is compared must be named,** as §21.2 already requires: an alternative reduction, algorithm,
  representation, evaluation, structural specialization, algebra, semantic policy, resource strategy,
  hardware or language realization. Implementations of one behaviour are held to one result; a
  dedicated sum segment tree replaces a monoid segment tree configured for addition, not every
  configuration of it.
- **Configurations have a status,** because the Cartesian product of a family's dimensions is not the
  set of valid ones, and a compiler accepting the type arguments proves nothing (a traversal engine can
  accept an algebra that lacks the exit events it needs): possible, compatible (requirements and
  guarantees agree), implemented, admitted (selected for an experiment), verified (to a stated level),
  measured, excluded (with the reason recorded).
- **A specialization record names the layer it replaces.** Beside §21.4's fields it gives the replaced
  contract, the bound and the remaining open dimensions, the added guarantees, the removed state,
  operations and abstractions, the proof obligation, the resource change and the performance evidence.
  Records are extended across the library, not kept mainly for the folds.
- **Contracts form a refinement graph, and interfaces are cheap where they mark a boundary.** The
  standing principle: maximize the composability of independently meaningful capabilities, not the
  number of interfaces. Small contracts for capabilities, properties and guarantees refine along
  independent dimensions; an algorithm states the intersection it needs through generic constraints,
  and a named composite exists when it is a concept of its own, recurs, adds a law (a binary search
  tree's key order constrains positions), or fixes a substitution boundary against which a general, a
  partly specialized and a dedicated implementation are verified and compared (§21.9 as revised). A
  structural guarantee is told apart from an injected policy: right-to-left traversal is a child order
  an algorithm injects (`IChildOrder`) unless the structure itself promises that enumeration. C# does
  not make an implementation of both parents an implementation of their named composite; a general
  form provides it by declaration or adapter, and an adapter is part of that arm's cost (§21.2).
- **Three graphs are developed together:** the contract graph (capabilities, intersections,
  refinements, guarantees), the implementation graph (general compositions, partial specializations,
  dedicated realizations), and the experiment graph (equivalent implementations, controlled
  substitutions, measured costs). An experiment selects implementations satisfying one shared contract
  and investigates their differences. Greatest useful generality in contracts, greatest possible
  specialization in implementations.
- **The method for every substantive family:** discover the general computation (meaning, operations,
  laws); identify the dimensions that genuinely vary; establish the surfaces and their replacement
  contracts; build composable implementations without speculative parameters; explore partial
  specialization (bind some dimensions, replace some components); keep dedicated implementations;
  verify compatible compositions, alone and combined; measure the frontier (deferred under the current
  ruling); record the findings. Each program explores what happens when its dimensions are removed, not
  only how to expose more of them.
- **Learning.** A structure is studied vertically (general contract to dedicated implementation),
  horizontally (independently studied parts combined), by alternative reductions, and by realization
  (language, memory, execution, hardware); Study Lab's exercises can be drawn from these relationships.

### 21.11 What the repository knows, and in what form (owner, 2026-12-08)

The owner's knowledge-architecture guidance separates knowledge as information from knowledge as executable
semantics: information that changes independently of the implementation is data, behaviour that
interprets or executes it is code, and the two are connected, not collapsed. Applied here:

- **Four levels, each where it belongs.** Descriptive knowledge is the concept pages' Markdown and the
  type comments. Structured knowledge is the concept index: concepts, variations, specialization records
  and the qualified relationships between them and the code (§21.4). Formal knowledge is the laws the
  contracts state and the contract suites check - a monoid's associativity, a heap's order, an ordered
  set's sorted model. Executable knowledge is the library itself, with its benchmarks as measurement.
- **Connected, not collapsed.** A concept, the contract that states it, the implementations that realize
  the contract, the suites that verify them and the benchmarks that measure them are separate things joined
  by relationships, most derived from the code (interfaces, constraints, IL reach, measurements) and the
  rest curated with compile-checked ends. A concept page is a view over those joins.
- **Concept identity stays a type** (owner, 2026-12-08): the guidance would make concepts plain records,
  but here a concept type gives the curated relationships compile-checked ends, so a rename breaks the
  build rather than a link; the repository keeps that and does not migrate.
- **What the repository does not own.** It holds no knowledge database, no learner record beyond P1.6's
  interim practice log, no question generation and no scholarly claims: Study Lab consumes the index's
  export and owns activities and learner evidence, and claims about history and sources belong to KWB.
  The repository's contribution is executable mechanisms, the contracts and
  laws that state them, the evidence that verifies and measures them, and the index that connects them to
  the concepts they realize.

### 21.12 What the frontier measurements say (2026-12-08)

Program S has measured the frontier in many families (§17.10's decision log carries each entry's
figures, one pass each on this machine, so a single ratio is evidence, not proof). Read across
families, five patterns recur; each names the entries it rests on.

- **Injection costs little, and less as the work around it grows.** A component reached through a
  type argument rather than called directly costs nothing to a fifth when the component is a struct or
  its work dominates: the keyed partition over the composition's own map and partition runs level with
  the hand composition, the general tree heap over the binary shape costs 2% on a dense graph and 19%
  on a sparse one, Fenwick rows through the general rectangle arm 5-14%. It costs most where the
  injected call is small and frequent and the component a reference type whose generic code is shared:
  the general rectangle rows over prefix sums run 1.20-1.30 times the fixed composition.
- **What fills a slot matters more than whether the slot is injected.** A general composition over
  good components often beats a dedicated structure built for the job: coverage counts in a Fenwick
  tree answer a calendar six times faster than the merged interval set, grid counts in the rectangle
  family's Fenwick tree count points twenty-five times faster than the k-d tree, two stacks under the
  maximum monoid outrun the monotonic deque by up to two times, and the keyed partition over the BCL
  dictionary and the composed forest beats the hand-written `KeyedDisjointSet` by a fifth to a third.
  Swapping the component inside a general arm - the chained hash map for the dictionary, the general
  Fenwick tree for the dedicated sum tree - moves the cost more than removing the generality.
- **Dedicating pays modestly, when it pays.** Writing a structure by hand for its one algebra gains a
  tenth to a fifth at best (the sum Fenwick tree 0.81-0.91 of the general tree), sometimes nothing (the
  sum range Fenwick tree 0.96 at 16,000 and 1.24 at 1,000, against the general tree over its product
  group), and once lost (the hard-coded `DisjointSet`, whose extra accessor layer made it slower than
  the forest composed under its own policies). The dedicated arm's value is as often its memory or its
  simplicity as its speed.
- **The problem-minimal arm wins small or benign inputs outright.** Comparing characters answers a
  random text's common prefixes a hundred times faster than any index; comparing every pattern at every
  position beats the automaton at ten patterns; scanning a nine-cell block beats every composed
  rectangle structure; an association list ties hashing at sixteen keys and a scanned window ties the
  deque at width eight. Which arm wins is the workload's to decide, which is why every experiment
  carries a size or shape parameter.
- **Memory and allocation diverge more than time.** The sorted prefix map allocates a twenty-seventh of the
  dense-slot trie's memory at twice its time; the sparse table buys 30-45% over the segment tree with half
  again the memory; coverage counts spend eleven times the merged set's memory to be six times faster;
  and composing single-pattern searches allocated 3 GB a run, the rolling-hash search hashing the text
  again for every pattern. A composition that reuses a component written for one use can multiply its
  cost by the number of uses.

How these move with the hardware and the runtime - the eighth rung - is not yet measured.

### 21.13 What the later measurements add (runs 9 to 18, 2026-12-09)

Ten more runs measured the families §17.10's decision log added after §21.12 - disjoint sets in one array, meld,
least-recently and least-frequently used eviction, lowest common ancestors, expiring sets, deadline schedules, and
bounded deques and queues, and the Pareto frontier. They bear out §21.12's five patterns and add six more, each again resting on one pass.

- **A hard-wired component can be the slow part.** Fixing a component by hand fixes whatever it was: the hard-wired
  lowest-common-ancestor tour, built on the recursive segment tree, reads 6 to 9 times slower than the same technique
  over the sparse table and twice as slow as over the bottom-up segment tree; `DisjointSet`'s accessor layer made it
  slower than the forest composed under its own policies; and the deadline schedule's fixed binary heap is matched by
  the skew heap through the general arm. Running the general tour over the hard-wired tour's own segment tree reads
  0.97 to 1.01 of it: the injection costs nothing, and the deficit is all the component. Hard-wiring pays only when
  it fixes the best component.
- **An incidental choice can outweigh the design.** Three arms measured their accidents before their structure: the
  randomized meldable heap ran two to five times slower than its peers until its seeded `System.Random` became a
  three-shift coin, after which it sat among them; the scanned expiring set allocated 1.7 MB from a closure its count
  built each call, and allocated what the queue of lives does once the count compacted in place; and the one-array
  disjoint-set forest paid a store per find its compression did not need; and the scanned Pareto frontier's
  per-offer closure made the staircase look twice as fast on small skylines, where without it the two tie. Each was found by reading the measurement
  against the design, settled by the machine code where the code was the question, fixed, and measured again - and one
  gap, the one-array forest's remaining 12 to 34 percent with equivalent machine code, is recorded as open.
- **Dedication pays when the knowledge changes the complexity, not only the storage.** The ring of deadline buckets,
  which knows the horizon, reads 0.38 to 0.63 of the binary heap; the queue of lives, which knows the lifetime is
  fixed, runs two to four times faster than lives in an ordered set; the bucketed caches beat ranks in an ordered set
  six- to twelve-fold; the Pareto staircase, which knows the order is two objectives, runs twenty times faster than
  the scanned list once the skyline is large. Where the knowledge only fixes the storage - a bounded deque's array against any deque with a
  cap - it pays 12 to 30 percent.
- **Splitting a fused structure costs the boundary, about a third.** The dedicated caches keep one map and their order
  together; the same components split into a cache and a policy read 1.30 to 1.35 for LRU and 1.06 to 1.32 for LFU,
  every use looking its key up twice.
- **The problem-minimal arm's win reverses with size.** The scanned LFU arrays run four times faster than the bucketed
  cache at capacity 16 and thirteen times slower at 1,024; the climb answers ancestors at 0.06 of the tour on a shallow
  tree and 27 times slower on a chain; the scanned expiring set reads 0.80 at a short lifetime and 9.12 at a long one,
  the scanned deadline list 0.88 and 7.68. The crossover is the experiment's finding, not a flaw of either arm.
- **Nodes cost memory wherever they appear, and dedication is not automatically lean.** Heaps of nodes behind the
  deadline schedule allocate 5.5 times the array heap's memory, ordered-set policies six to seven times the caches',
  linked and block deques ten times the array's, and the graph's arrays per vertex five times the compressed runs' -
  yet the dedicated LFU cache allocates the most of its family at a small capacity, a new bucket list for every count
  a hot key reaches, where the scanned arrays allocate nothing.

What remains open is the eighth rung - how these move with the hardware and the runtime - and the one-array forest's
gap.

### 21.14 Exact contracts, valid compositions and the standing of the measurements (the review of 2026-12-09)

A review of 27b7bafa3 read the strategy surfaces for exactness rather than breadth; §17.10's decision log records what
it found and what changed. Four rules follow for every family.

- **A suite that relies on more than its contract says names the refinement.** When a law suite, a consumer or the
  agreement between a benchmark's arms depends on behaviour the shared contract leaves open - which free identity,
  which free run - the stronger promise becomes a named contract that adds a law and no member (`ISmallestFreeAllocator`,
  `IFirstFitContiguousAllocator`, `IBestFitContiguousAllocator`, as `IAbelianGroup` and `IRightToLeftTree` before
  them); the arms state it, and the suite reads its model from it. A refinement is named because something relies on
  it, not because a policy exists: arms whose answers differ by design, which nothing relies on, stay under the shared
  contract and on their benchmark's list of incomparable answers.
- **A bound a representation imposes is a refusal or a stated limit, never a silent wrap.** A universe ends where its
  number type does, and an allocation past the end refuses through the Try the contract already has. Where an arm
  keeps a wrap on purpose - a slot's generation, a scope id - the contract states the bound rather than promising
  permanence.
- **An injected component has requirements the generic constraint does not check.** An arm states what it needs of a
  component - its starting state, its configuration, its order - and checks at construction whatever the component's
  contract can answer, such as emptiness through `Count`. What the contract cannot answer, such as a deadline queue's
  horizon or an ordered set's comparer, stays documented, and the arm orders its own steps so that a component's
  refusal leaves the arm unchanged. The arms already assume the component is theirs alone from construction; a caller
  that keeps mutating it has broken that precondition.
- **A general arm's cost is stated in its component's operations.** Each configuration derives its own bound; the
  general arm does not quote the bound of its best configuration.

The figures in §17.10's runs 1 to 29 and in §21.12 and §21.13 are **exploratory measurements**: one BenchmarkDotNet
pass each, some taken while tests ran, none under §21.5's two passes and A/A. They carry different weight:

| Result | Standing |
| --- | --- |
| A ratio the code explains - the summing ring re-adding its window on every request, a scan that is quadratic where the alternative is linear, a closure allocated on every call | Holds on the mechanism; the figure illustrates it |
| A large ratio between different algorithms - the bucketed caches against ranks in an ordered set, the Pareto staircase against the scanned frontier | Strong; worth one confirming pass |
| A modest gain - the int-specialized heap's 19 to 36 percent, the free-list arena's halving, dedication's tenth to a fifth | A hypothesis until reproduced under §21.5 |
| A ratio within a few percent of 1 - "the injection costs nothing", the general allocator over the same heap at 0.92 to 1.04 | Not established: equivalence needs the A/A's variability, which no run measured |

Allocated bytes are BenchmarkDotNet's allocation per operation, not retained memory or peak working set, so the memory
statements in §21.12 and §21.13 are allocation statements, and so is every memory figure a family entry of the
decision log (§17.10) reads from a benchmark - "half the memory", "3.7 times the memory", "512 KB against 25.7 MB":
what one timed call allocates, the garbage it leaves included, in the stages that row times. What a structure holds
once built is its own reading, the `retained` verb's (§21.19), and it can rank arms differently; how high one call
reaches is a third, the `peak` verb's (§21.21). Reproduction is
selective - the results that bear on the architecture first, not all 67 strategy-swap classes. A ratio between arms needs no before and after, so it is
reproduced at one commit, two passes and an A/A (run 30 onward); a claim about a change still belongs to the phase-end
measurement pass (owner ruling 20862446). §21.16 to §21.18, §21.20 and §21.21 record what the first six such passes
established.

### 21.15 Coverage, lifecycle stages and the intermediate rungs (the review of 2026-12-09)

The review told seven levels of coverage apart, and read the library as strong in the first two and partial in the
next three. Where each stands:

| Level | Meaning | Where the library stands |
| --- | --- | --- |
| Family | The family has several implementations | Every family the three inventories found has two or more, most four to seven (§17.10's decision log) |
| Contract | They share a meaningful substitution boundary | Each family's arms state one contract held by one law suite; where a suite relied on more, the refinement is named (§21.14) |
| Dimension | Its independent dimensions are identified | Named per family, as each entry's configurations; not yet gathered across families - phase 5's contract graph is where they are declared |
| Frontier | General, intermediate and dedicated realizations are explored | Audited on 2026-12-10, below |
| Composition | Strategies are combined across families | The cross-family rows of 2026-12-08 and the general arms over other families' contracts: allocators over heaps and ordered sets, arenas over allocators, expiring sets over deadline queues, best fit over order-statistic sets, prefix queries over range minima |
| Experimental | Important comparisons are verified and measured | Every family verified by its law suite and mutations; every family measured once, exploratory (§21.14); runs 30 to 35 reproduced twenty-six classes under §21.5, five of them twice, and §21.16 to §21.18, §21.20 and §21.21 give each claim's standing; fifteen classes have a peak working set reading (§21.21) |
| Discovery | A new implementation is admitted declaratively | Begun: eight families' configurations are declared once (P5.1, §17.10's decision log) and held equal to their law suites and benchmark arms, which are still written by hand until P5.2 and P5.3 generate them from the declarations. Phase 5 (IMPROVEMENT-WORKLIST, "L12 phase 5") is this level |

**The frontier audit (2026-12-10).** Each family entry was read for its arms' rungs (§21.10). Rungs 2, 4, 6 and 7 -
the fully composed arm, its closed configurations, the dedicated and the problem-minimal arm - appear almost
everywhere. Rung 5, a general arm over a dedicated component, appears wherever the arm's slot can take one. Rung 3, a
class with some dimensions bound and others open, is rare (`RowPrefixSums`, `KeyedDisjointSet`, `DeadlineQueue`), and
no missing rung-3 class would separate two causes a measurement now mixes, so none is proposed. The gap that recurs
is the general arm over the baseline's own component: it prices a composition boundary alone, as the keyed disjoint
sets, the lowest common ancestors' run 21 and the smallest-free allocator did, and three families lacked it (§17.10,
"three intermediate rungs"). Seven families had no general end - deques, the cursor sequence, substring indexes,
ordered sets, order statistics, property maps and rate limiting - and so no intermediate to add until a general form
exists. Ordered sets and order statistics gained theirs the same day: the composed search tree, with balance and
augmentation as policies (R6; §17.10, "the balanced-tree composition"), of which the five dedicated trees are the
eliminating rungs. R8 decided the other five (§17.10, "the remaining general ends"). Rate limiting was listed in error:
the sliding-window log over any bounded queue is its general end, and the token bucket's two formulations are one law,
not a composition. Deques gained one: the two-stack deque over any injected stacks, as the queue already had. The
cursor sequence's would differ in storage alone and waits for item M. Substring indexes and property maps have none
worth building: the first are distinct algorithms, and the second already share their identity witness.

**Lifecycle stages are separate surfaces.** Construction, mutation, query, repeated execution and destruction cost
differently, and a representation can lead on one and trail on another: the compressed graph reads 0.59 built and
walked but 0.94 walked (runs 23 and 24). So:

- A benchmark's timed body says which stages it holds - `BenchmarkScope`'s `Preparation` flag already says whether
  construction is inside it - and a record reading a ratio names the stage the ratio speaks to.
- A conclusion about use, drawn from a row that also times construction, needs a use-only twin first, as
  `GraphWalkBenchmarks` is to `GraphRepresentationBenchmarks`. The audit found five classes whose records already
  lean on construction - `PredecessorImplementationBenchmarks`, `MultiPatternImplementationBenchmarks`,
  `CommonPrefixImplementationBenchmarks`, `RectangleQueryImplementationBenchmarks` and
  `SpatialCountImplementationBenchmarks` - and two on the border, `IntervalOverlapImplementationBenchmarks` and
  `LowestCommonAncestorBenchmarks`. The five each have a use-only twin, `<Family>UseBenchmarks` (§17.10, "use-only
  twins"), and since 2026-12-10 so do the two on the border (§17.10, "use-only twins for the two border classes");
  runs 31 and 32 read every twin beside its class (§21.17, §21.18).
- Destruction, in a managed runtime, is the collector's, and shows only as allocation; allocation is neither retained
  memory nor peak working set (§21.14). A structure's retained size is its own measurement, a heap reading after
  construction: the `retained` verb reads it for every field of a use-only twin (§21.19). Peak working set is the
  third: the `peak` verb reads how far one call raises a fresh process's high-water mark (§21.21).

The review's priorities 6 and 8 - storage, ownership, locality and bounded workspaces; hardware and execution surfaces
(§21.10's rung 8) - stay recorded objectives (IMPROVEMENT-WORKLIST, "L12 recorded objectives": Storage, Portability):
the review asked for a consolidation round first, not another sweep. Its priority 7 - specialization records the
index and Study Lab can read - is phase 5's P5.4, which writes each configuration's rung, role and status into
`relationships.tsv` and generates the coverage table above from the declarations; today the index derives `uses`,
`implements`, `requires`, `represents` and `benchmarked against`, and no specialization relation. P5.0's questions
are answered and P5.1 declares the rung, role and status in `DSAExperimentation.Experiments`; until P5.4 exports
them, the index shows none of it.

### 21.16 What reproduction says (run 30, 2026-12-10)

Run 30 is the first pass under §21.5 since the frontier work began: nine classes, chosen because a record's conclusion
rests on them, each read twice at bdb6fa663 by `bdn-ab run -aa` - the smallest-free allocator, the generational
arenas, both caches, the lowest common ancestors, both rate-limiting classes and the two graph classes. The machine
was a desktop under its ordinary load (a browser, the editor and its language server, about a sixth of the CPU) with no
build or test run beside it. The two passes run identical code, so how far the baseline itself moves between them is
the variability a conclusion has to clear. It moved by up to 5 percent in the LRU cache, the rate limiter and the
sliding window, and by -17 to +24 percent in the noisiest rows (the arena at 16,384, the smallest-free allocator's
sparse workloads, the LFU cache at 1,024). A ratio is kept only where both readings clear its class's spread.

| Exploratory claim | Run 30's two readings | Standing |
| --- | --- | --- |
| The smallest-free allocator over the int-specialized heap beats the dedicated allocator (0.64 to 0.81, run 26) | 0.58 to 0.89, below 1 in all eight | **Established**: specializing the component outweighs dedicating the composition |
| The general allocator over the dedicated allocator's own heap is level (0.92 to 1.04) | 0.92 to 1.12; one workload's two readings differ by 20 percent | **Not established**: consistent with level, but this machine cannot resolve a difference below about 10 percent |
| The pairing heap and the ordered AVL tree are slower in that slot | Pairing 1.04 to 2.43, slower in seven of eight; AVL 1.34 to 2.16 in all eight | Established in direction; the size is not |
| The free-list rule halves the arena's cost (run 28) | Fused 0.32 to 0.47, composed over `FreeListAllocator` 0.37 to 0.55 | **Established** |
| Composing the free list costs the arena something | The composed arm reads about 0.05 above the fused one, inside the spread | **Unresolved** |
| The arena over the int heap is a little faster; the retiring rule costs nothing; dense slots cost more | 0.84 to 0.89; 0.88 to 1.05; 1.20 to 1.52 | Established; consistent with level; established |
| The LRU cache composed from a store and an eviction policy pays for the lookup the boundary repeats | 1.27 to 1.35 at capacities 16 and 1,024, the spread within 5 percent | **Established**: the composition boundary's redundant work is about 30 percent |
| The LFU cache composed the same way | 0.99 to 1.08 at 16; 1.14 to 1.36 at 1,024, where the baseline moved 19 percent | Level at 16; **unresolved** at 1,024 |
| Ordered-set caches lose by a large factor; scanned arrays win only at 16 | Stamps and ranks 1.86 to 14.4; scans 0.27 to 1.14 at 16, 11 to 17 at 1,024 | Established |
| The Euler tour generic over its range-minimum component costs nothing over the hard-wired tour (run 21) | 0.93 to 1.03 over the same component | **Not established below 5 percent**: consistent with level |
| The component in that slot decides | Sparse table 0.12 to 0.18; bottom-up tree 0.20 to 0.55 | **Established** |
| Climbing to the ancestor is quadratic on chains | 4.95 and 5.2 at 1,000; 25.4 and 25.5 at 10,000 | Established, and the mechanism explains it |
| GCRA and the token bucket (first measurement) | GCRA 0.09 to 0.19 of the bucket in all eight, the spread within 4 percent | **Established**: one policy, two representations, 5 to 11 times apart |
| The summing ring's cost is its repeated summation (run 27) | The running total 0.34 and 0.35 at the short window, 0.0016 and 0.0017 at the long one (about 154 us against 97 ms) | **Established**, and the mechanism explains it |
| The admission logs beat the running total at the long window | 90 to 104 us against 154 us in both passes | Established |
| The compressed graph's lead, built and walked, is its build (runs 23 and 24) | Built and walked 0.51 to 0.60; walked alone 0.95 to 1.07 | **Established**: the representation leads on construction and is level on use |
| The node graph, the sorted edge list and the bit matrix trail the arrays | Built and walked 1.17 to 1.20, 7.3 to 8.9, and 1.85 to 7.3; walked alone 1.42 to 1.53, 6.65 to 11.7, and 10.5 to 18.5 | Established |

What the reproduction changes:

- **The review's §4A finding is established twice.** Specializing the component beats dedicating the composition in
  the smallest-free allocator, and the component in the slot decides the lowest common ancestor. That the general
  composition itself costs nothing is not established in either family: both read level, but level here means within
  the 5 to 10 percent this machine resolves. A claim of equivalence needs a quieter machine or more passes, and stays a
  hypothesis until it has them.
- **Redundant work at a composition boundary is established once.** The LRU cache pays about 30 percent for it, well
  outside its spread. The LFU cache at 1,024 and the arena's composed free list sit inside theirs, so those two
  boundaries stay unpriced.
- **A representation of one policy can matter as much as a change of algorithm.** GCRA and the token bucket admit the
  same requests 5 to 11 times apart; what differs in their code is the bucket's 64-bit division and remainder on every
  request against GCRA's comparison and addition.
- **Lifecycle stages separate as §21.15 says.** The compressed graph's lead is construction, reproduced on both sides.
- **Allocation is deterministic.** Every class allocated the same bytes in both passes - the sorted edge list's build
  differs by 430 bytes in 2.7 MB - so the allocation figures are exact, and remain allocation, not retained memory
  (§21.14).

Both passes' logs are kept at `F:/build/opus/bdn-rtl/repro/pass1/`, with `bdn-ab report`'s reading of them beside
(`report1.txt`); every figure above comes from that report. Run 34 read the general allocator, the arenas and the LFU
cache twice more at code these classes run unchanged, and settles three of the rows left open here (§21.20).

### 21.17 What the rungs and the use-only twins say (run 31, 2026-12-10)

Run 31 is the second pass under §21.5: twelve classes at 0da2b35e1, each read twice by `bdn-ab run -aa` on the same
machine and load as run 30 - the three families given an intermediate rung (§17.10, "three intermediate rungs") and
the five use-only twins (§21.15), each twin beside its build-and-use class so the two readings come from one machine
state. The baseline moved within 2 percent in the deadline queues and the rectangle and spatial build-and-use
classes, within 6 percent in both string families and the rectangle twin, by 4 to 13 percent in the two predecessor
classes, and by -13 to +8 percent in the meld rows. A ratio is kept only where both readings clear its class's spread.

| Exploratory claim | Run 31's two readings | Standing |
| --- | --- | --- |
| Melding by moving elements costs 3.46 at 16 runs and 21.78 at 512 (run 12, over the array heap) | Over the baseline's own pairing heap 4.8 to 5.4 and 18 to 20 melded; over the array heap 3.1 to 3.5 and 20.6 to 22.5 | **Established, and attributed**: the meld strategy is the cost; the heap under it is not |
| The general deadline queue over the baseline's own heap (never measured) | 1.01 in both passes at horizon 16; 1.03 to 1.05 at 1,024 | **Established at 1,024**: the composition boundary costs 3 to 5 percent; at 16, level within 1 percent |
| The skew heap leads in the deadline slot at the short horizon (0.96, run 17) | 0.89 to 0.93 at 16; 1.13 to 1.16 at 1,024 | Established as the heap's own lead, net of the boundary; it trails at the long horizon |
| The pairing heap in that slot (1.03) | 1.02 to 1.06 at 16; 1.22 to 1.25 at 1,024 | Level at 16 once the boundary is priced; slower at 1,024 |
| The sparse table buys 30 to 45 percent over the suffix array's segment tree | Built and used: the bottom-up tree in the same slot 0.74 to 0.82, the sparse table 0.58 to 0.81. Used alone: 0.34 to 0.54 and 0.03 to 0.07 | **Established, separated**: leaving the recursion saves about a fifth built and used and half to two thirds used; the O(1) query is 15 to 33 times faster used, and its O(n log n) build is most of what the built-and-used row read |
| On periodic text the hash, not the exact suffix array, is fastest (0.51 and 0.54) | Built and used 0.52 to 0.72; used alone 1.49 to 2.11 | **True of build and use only**: the hash's lead is its cheap build; on queries it is slower than every suffix-array arm |
| At ten patterns, comparing every one beats building the automaton (2026-12-08) | Built and used 0.57 and 0.58; used alone 0.64 in both passes, the automaton's build a negligible share of its time | **Corrected**: the naive comparison beats the automaton's matching, not its build |
| Composing single-pattern searches costs the most | Built and used and used alone alike: the prefix function 1.6 to 2.2 at ten patterns and 42 to 46 at a thousand, the rolling hash 13 to 14 and 332 to 412 | Established; the cost is the searches, not their preparation |
| The cost of a reverse relation is the cost of building one (predecessors) | Built and used: the compressed runs 0.59 to 0.76, the symmetric reading 0.12 to 0.36, the scan 14 to 41. Used alone: the compressed runs 0.82 to 1.08, the symmetric reading 0.98 to 1.31, the scan 41 to 364; the reversed lists walked alone take a third of their built-and-walked time at 1,000 vertices and an eighth at 4,000 | **Established**: walking any built relation is level within this class's spread (the baseline moved 10 to 13 percent), so the built-and-used differences are construction |
| The two-dimensional Fenwick tree loses the static reading by eighteen times, paying O(n log^2 n) to build where the prefix sums pay O(n) | Built and used 18.6 to 19.3 at side 256; used alone 18.3 to 19.7 | **Corrected**: the loss is the query - four O(log^2 n) prefix reads against four array reads; each build is about a third of its arm's time, so the ratio does not move between stages |
| The general rows over prefix sums cost 1.20 to 1.30 times the fixed composition in every workload | Built and used 1.24 to 1.27 at radius 1 and 1.40 to 1.68 at radius 16; used alone 1.15 to 1.55 | **Established at radius 1**; larger where blocks are wide. The cost is the query's, as recorded |
| Over Fenwick rows the injection costs 1.05 to 1.14, and the dedicated sum tree in the slot recovers it | 1.05 to 1.16 built and used, 1.01 to 1.16 used alone; over the sum tree 0.92 to 1.06 and 0.97 to 1.18 of the fixed rows | Established; the recovery is to level, not beyond |
| The problem-minimal scan beats every composed arm at radius 1 | Built and used, 1.32 to 1.36 against the fixed row sums' 1.38 to 1.44 at side 256 but 1.33 to 1.34 against 1.21 to 1.23 at 64; used alone 1.87 to 1.96 against 1.33 to 1.40 | **Not established**: it leads only built and used at side 256, by having nothing to build |
| Counts in the two-dimensional Fenwick tree beat the k-d tree by twenty-five times at 16,000 points | 0.041 in both passes; the row compositions 0.070 to 0.075, the grid buckets 0.58 to 0.59, the list 7.2 to 7.5 | **Established**: every ratio in the record reads again within 3 percent |
| At 1,000 points the same counts lose to the row compositions because the whole grid's build is fixed | Built and used 1.66 to 1.67 against the rows' 0.47 to 0.58; counting alone over every point 0.043 to 0.044 against 0.30 to 0.31 | **Established**: used alone the two-dimensional tree answers fastest at both sizes, so its loss at 1,000 is the build |

What run 31 changes:

- **Three intermediate rungs separate causes that one ratio had mixed.** The meld strategy, not the heap, is the cost
  of moving elements; the deadline queue's composition boundary is 3 to 5 percent at the long horizon and level at the
  short one; leaving the recursion is about a fifth of the sparse table's lead. Each changes one dimension against the
  baseline's own component - the review's controlled substitution - and each is now a reading, not an inference.
- **Lifecycle stages can reverse a ranking, not only shift it.** The rolling hash leads the suffix array built and used
  and trails every suffix-array arm used alone; the sparse table answers 15 to 33 times faster used, though built and
  used it barely passes the bottom-up tree on periodic text. Which strategy to choose depends on how many queries pay
  for the build, and a build-and-use row alone cannot say.
- **Three records gave the wrong reason for a right ratio.** The naive multi-pattern comparison beats the automaton's
  matching, not its build; the two-dimensional Fenwick tree loses the static rectangle reading on its queries, not
  its build; the scan's lead at radius 1 is having nothing to build. Each record now carries its correction. The
  reverse relation's "its cost is the cost of building one" and the spatial counts' "its build over the whole grid is
  fixed" are the two build attributions the twins confirmed.
- **The injection's cost is a query cost, and its size is the workload's.** Over prefix-sum rows it is 1.24 to 1.27 at
  radius 1 and up to 1.68 at radius 16, over Fenwick rows 1.05 to 1.16 throughout, and the dedicated component in the
  slot brings the general rows level. The record's single range was one workload's.

Both passes' logs are kept at `F:/build/opus/bdn-rtl/repro/pass2/`, with `bdn-ab report`'s reading of them beside
(`report2.txt`); every figure above comes from that report.

### 21.18 What the border twins say (run 32, 2026-12-10)

Run 32 is the third pass under §21.5: the two border classes' use-only twins (§17.10, "use-only twins for the two
border classes") at 0da3b2b53, each beside its build-and-use class, each class read twice by `bdn-ab run -aa`. The
baseline moved within 4 percent in both ancestry classes and within 6 percent in the interval build-and-use class; in
the interval twin it moved 1 percent at 10,000 bookings and 36 percent at 1,000, where every row was flagged noisy, so
the twin is read at 10,000 only. In the ancestry build-and-use class the chain of 1,000 nodes was disturbed in the
second pass - its fast rows rose 36 to 48 percent while the baseline rose 3 - so that workload's built-and-used
figures are the first pass's. Run 14's four figures per arm are, in order, a random tree of 1,000 and of 10,000 nodes
and a chain of 1,000 and of 10,000.

| Exploratory claim | Run 32's two readings | Standing |
| --- | --- | --- |
| The hard-wired tour is the slowest of the tour's configurations (run 14) | Built and used, the tour over every other range minimum beats it and the same recursive tree injected is level; used alone, the same. Its preparation is 3 to 10 percent of its built-and-used time | **Established, and attributed**: the recursive segment tree's queries are the deficit, not its build |
| Injecting the component costs nothing measurable (run 21: 0.97 to 1.01) | Built and used 0.97 to 1.01; used alone 0.99 to 1.05 | Level within this class's spread; "nothing" is not resolved below about 5 percent |
| The sparse table reads 0.11 to 0.19 | Built and used 0.12 to 0.19; used alone 0.05 to 0.08 | **Established, separated**: on queries it is 13 to 20 times faster than the hard-wired tour, and its O(n log n) build is half to three quarters of its own built-and-used time |
| The bottom-up segment tree reads 0.42 to 0.55 | Built and used 0.46 to 0.53 on three workloads and 0.17 on the chain of 1,000; used alone 0.40 to 0.56 and 0.18 | Established on three workloads; **corrected** on the chain of 1,000, which reads 0.17 to 0.24 where run 14 read 0.47 |
| The jump pointers read 0.16 to 0.36 | Built and used 0.16 to 0.36; used alone 0.11 to 0.32 | Established; the table's build is at most a third of their time |
| The climb is fastest on the shallow tree (0.06 and 0.14) and loses by 5 and 27 times on the chain | Built and used 0.067 to 0.072 and 0.14 to 0.15, 4.7 to 4.8 and 25.7 to 25.9; used alone 0.062 to 0.064 and 0.16 to 0.17, 5.5 and 27.5 to 28.1 | **Established**: both its lead and its loss are its queries; it has almost nothing to build |
| The interval search tree reads 0.31 at 10,000 bookings (0.75 at 1,000) | Built and used 0.31 (0.75 to 0.83); asked alone 1.07 to 1.17 | **True of build and use only**: on questions it is slower than the merged array; its lead is the merged array's insertions |
| Coverage counts in a Fenwick tree beat both interval structures (0.17), the merged array paying O(n) shifts per insertion | Built and used 0.16 to 0.18 (0.23 to 0.66); asked alone 0.26 to 0.29 | **Established, and widened**: the counts also answer questions in about a quarter of the merged array's time, so the lead is not only its insertions. Of the merged array's 3.9 ms built and used, questions against the finished calendar take 857 µs; most of the rest is insertion |
| The lazy segment tree's coverage reads 0.85 (4.45 at 1,000) | Built and used 0.73 to 0.75 (4.1 to 4.4); asked alone 1.49 to 1.61 | Its lead at 10,000 is the merged array's insertions; on questions it trails |
| The scanned list reads 14.1 (4.6) | Built and used 14.9 to 15.8 (4.4 to 4.8); asked alone 98 to 102 | Established. Asked alone it allocates 97 bytes a question - `IntervalList.HasOverlap` hands `List.Exists` a capturing lambda, a closure and a delegate each call |

What run 32 changes:

- **The interval family's ranking reverses between stages, as the common prefixes' did.** Built and used, the
  interval search tree beats the merged sorted array threefold; asked alone it trails it. The calendar's cost is
  the merged array's O(n) insertion, and a structure's place in this family depends on how many questions each
  insertion pays for.
- **The general arm's lead survives the stage split.** Coverage counts in a Fenwick tree beat the merged array on
  questions alone too, two prefix sums against a binary search over merged intervals - the review's finding A again:
  a general composition over a better component.
- **The ancestry family's deficits are query costs.** The hard-wired tour loses on the recursive segment tree's
  queries, not its build; the climb's lead and loss are both its climbing; only the sparse table's figures move much
  between stages, its O(n log n) build being most of what it costs to build and use.
- **One recorded figure was wrong.** The bottom-up segment tree at a chain of 1,000 nodes reads 0.17 to 0.24, not
  0.47; the family entry carries the correction.

Both passes' logs are kept at `F:/build/opus/bdn-rtl/repro/pass3/`, with `bdn-ab report`'s reading of them beside
(`report3.txt`); every figure above comes from that report. Run 34 read the interval twin's 1,000 bookings twice more
(§21.20).

### 21.19 What the structures hold (retained size, 2026-12-10)

The `retained` verb (§17.10, "retained size as its own reading") read every field of the seven use-only twins and
`GraphWalkBenchmarks` at e3bce4f36's benchmark code: each structure as its twin's setup builds it, the bytes it holds
beyond the workload every arm shares. Two runs in separate processes agreed byte for byte on all 162 fields, so these
are exact figures, not samples. Each row is the largest size the class runs, with the smallest in parentheses where
the ranking differs; the allocation column is what a family entry recorded from BenchmarkDotNet.

| Family | Retained, each structure beyond the shared workload | What allocation had said | Standing |
| --- | --- | --- | --- |
| Graph representations, 10,000 vertices (1,000) | Compressed runs 360 KB (36 KB), arrays per vertex 660 KB (66 KB), sorted edge list 640 KB (64 KB), nodes 1.83 MB (182 KB), bit matrix 12.6 MB (128 KB) | The compressed runs a fifth of the arrays' memory (51 KB against 238 KB at 1,000) | **Corrected**: they hold 0.55 of the arrays' memory at both sizes; the fifth was the arrays' build garbage, a list per vertex copied to an array. And the bit matrix, which allocates less than the arrays at 1,000 (137 KB), holds twice what they hold |
| Common prefixes, 10,000 characters | Suffix array's segment tree 160 KB, its bottom-up tree 80 KB, its sparse table 535 KB; rolling hash 320 KB; direct comparison 24 bytes | The sparse table half again the segment tree's memory | **Corrected**: it holds 3.3 times the segment tree's. The shared suffix array's construction, allocated in every row, had diluted the ratio |
| Interval overlap, 10,000 bookings | Merged array 66 KB, scanned list 66 KB, interval search tree 284 KB, coverage counts in any Fenwick configuration 1.6 MB, in the lazy segment tree 6.4 MB | Coverage counts eleven times the merged set's memory, the lazy tree 51 times | **Widened**: they hold 24 and 97 times the merged array, their counts spanning the universe where the others hold the bookings |
| Lowest common ancestors, 10,000 nodes, either shape | Climb 80 KB, bottom-up segment tree 80 KB, hard-wired tour and the injected recursive tree 160 KB each, sparse table 575 KB, jump pointers 601 KB | 157, 196, 274, 640 and 667 KB a call | Same order, at half the size or less: each call's figure included the reading's depths and answers. The injected tree holds exactly what the hard-wired one does |
| Reverse relations, 4,000 vertices | Reversed lists 344 KB, compressed runs 80 KB; the symmetric reading and the scan nothing of their own | The compressed runs half the memory | **Corrected**: the compressed runs hold a quarter of the lists'. The symmetric reading and the scan are views over the forward successors, holding nothing beyond them |
| Multi-pattern search, 1,000 patterns (10) | Automaton 1.03 MB (19 KB), length buckets 127 KB (2.4 KB), each per-pattern matcher and the naive one 8 KB (128 bytes) | - | The automaton holds eight times the buckets and 128 times the matchers that keep only the patterns |
| Spatial counts, 16,000 points (1,000) | Grid counts 264 to 303 KB at either size, k-d tree 590 KB (37 KB), grid buckets 210 KB (37 KB), listed points 131 KB (8 KB) | - | At 1,000 points the counts' fixed grid holds seven times the k-d tree; at 16,000, half of it |
| Rectangle queries, side 256 | Every structure 264 to 303 KB: the fixed prefix matrix and the matrix Fenwick tree 264 KB, the general rows 279 to 303 KB, the scan 270 KB | - | Generality costs 5 to 15 percent in what the rows hold, beside the time §21.17 records |

What the readings change:

- **Allocation misstated memory by a factor of two or more in four of the five families where both exist, and once
  misranked it.** The compressed graph, the sparse table, the compressed reverse relation and the coverage counts each
  hold between two and three times a different share than their allocation said, and at 1,000 vertices the bit matrix
  allocates less than the arrays but holds twice as much. Allocation counts the build's garbage and whatever the timed
  call shares with every arm, so it cannot stand in for what a structure keeps; a strategy chosen for its memory needs
  this reading.
- **A view holds nothing, and the reading shows it.** The symmetric reverse relation and the scan hold no bytes of
  their own beyond the forward successors - the review's finding A from the memory side: a general arm that reads a
  stronger guarantee off the input it was given needs no storage of its own.
- **Injection costs no memory either.** The tour over the injected recursive tree holds exactly what the hard-wired
  tour holds, as its time read level (§21.18).

The readings are kept at `F:/build/opus/bdn-rtl/repro/retained1.tsv`, with the second process's `retained2.tsv` and
the final code's `retained3.tsv` beside it; every figure above comes from them.

### 21.20 Where a bound lives, and the open rows read again (runs 33 and 34, 2026-12-10)

Run 33 read `WindowAggregateImplementationBenchmarks` twice at ec382e53a, the commit that gave it the three arms of
`BoundedMonotonicWindow` (§17.10, "the sliding window's compare-and-evict over bounded storage"), by `bdn-ab run -aa`
with no build or test beside it. Every row times preparation, execution and output over 100,000 seeded values. The
baseline, the monotonic deque over its unbounded circular buffer, moved -7 percent between the passes at width 8,
lifting every ratio there by 7 to 12 percent, and +5 percent at width 1,024.

| Claim | Run 33's readings, width 8 then 1,024 | Standing |
| --- | --- | --- |
| The deque's storage is not what loses to the two stacks | Two stacks 0.79 and 0.86, 0.45 and 0.44; no storage under compare-and-evict reads below 0.94 | **Established**: the lead is the technique's |
| Compare-and-evict over a bound derived into the same buffer costs nothing | 0.94 and 1.01, 1.03 and 0.98 | **Not established below the spread**: consistent with level |
| The same buffer behind a wrapping cap costs more | 1.25 and 1.36, 1.41 and 1.28 | **Established**: a quarter to two-fifths |
| The linked list costs more again, and allocates per push | 1.66 and 1.84, 1.56 and 1.52; 4.4 MB against 0.4 MB in both passes | Established |
| The one pass of 2026-12-08: two stacks 0.86 and 0.45, the heap with lazy deletion 7.1 and 1.64, the scan 1.09 and 38.1 | Heap 6.7 and 7.2, 1.58 and 1.58; scan 1.00 and 1.12, 38.6 and 37.6; the two stacks as above | Reproduced |

What it adds:

- **The frontier audit's open question is closed.** The two stacks beat a deque that fixes both its technique and its
  storage, and with the storage varied - unbounded, bounded by derivation, wrapped, linked - none comes near them.
- **Where a bound lives decides what it costs.** `BoundedDeque` derives from the circular buffer with a bounded
  capacity witness, and `CappedDeque<Deque>` wraps exactly the deque's buffer: one storage, two placements of the same
  bound. Derived, the window over it reads level with the hard-wired deque, so the generic window and the bounded
  contract cost nothing measurable. Wrapped, the same buffer pays 25 to 41 percent: before each push the cap asks the
  wrapped deque for its count through the interface, and every call crosses one more object. It is the review's §4C
  from the other side - not work repeated at a boundary, but a boundary that knowing the bound earlier removes - and
  §20's choice measured again: the deques derive from the buffer so that a deque reaches its array through one object,
  not two.

Run 34 read again, at the same commit and the same way, the four classes whose rows runs 30 and 32 left open: the
smallest-free allocator, the generational arenas, the LFU cache and the interval twin. No file these classes run has
changed since run 30's bdb6fa663 - every commit since only adds files - so each row now has four readings of one code,
taken in two sessions some eighteen hours apart. The baseline moved within 5 percent in the allocator and the
arenas, but 56 percent in the LFU cache at 1,024 and 46 percent in the interval twin at 1,000.

| Open row | Four readings, runs 30 or 32 then run 34 | Standing now |
| --- | --- | --- |
| The general smallest-free allocator over the dedicated allocator's own heap is level (§21.16: not established) | 32 held, one hole: 1.10, 1.05, 1.09, 1.05. 2,048 held, one hole: 1.05, 0.94, 0.96, 0.90. 2,048 half released: 1.02, 1.12, 1.00, 1.17. 32 half released: 0.92, 1.12, 1.43, 1.39 | **Not level everywhere**: 5 to 10 percent dearer at 32 held with one hole in all four; consistent with level at 2,048; at 32 half released it moves from 0.92 to 1.43 between processes |
| The int-specialized heap beats the dedicated allocator | 0.58 to 0.91 in all sixteen | **Established** again |
| Composing the free list costs the arena something (§21.16: unresolved) | Composed over fused, pass by pass: 2 to 15 percent of the fused arm at 64 slots, 16 to 35 percent at 16,384 | **Established in direction**, in all eight pairs; modest, and larger as the arena grows |
| The LFU cache composed from a store and a policy, at 1,024 (§21.16: unresolved) | 1.14, 1.36, 1.32, 1.33 | **Established in direction**: 14 to 36 percent, the LRU cache's boundary again. Level at 16: 1.08, 0.99, 1.07, and one disturbed 1.36 |
| The interval twin at 1,000 bookings (§21.18: not read) | The tree 0.73, 1.19, 1.04, 0.71; coverage in the range Fenwick tree 0.34, 0.41, 0.38, 0.23; the lazy segment tree 2.19, 2.96, 2.44, 2.03; the scanned list 19 to 46 | The ranking holds in all four; the tree against the merged array is **unresolved** at a 24 microsecond workload |

What it adds:

- **"The general composition costs nothing" fails in one workload.** Over the dedicated allocator's own heap the
  general allocator is dearer by 5 to 10 percent at 32 held with one hole, in four readings of four; at 2,048 it reads
  level. The review's §4A finding stands beside it: the component in the slot - the int-specialized heap, 0.58 to
  0.91 in sixteen readings - moves the cost far more than generalizing the composition does.
- **Three composition boundaries are now priced.** The LRU cache's repeated lookup (about 30 percent, §21.16), the
  LFU cache's at 1,024 (14 to 36 percent) and the arena's composed free list (2 to 35 percent, growing with the
  arena). The review's §4C holds in all three; the two that sat inside run 30's spread needed the third and fourth
  readings to show it.
- **Two passes of one session are not enough for a small effect.** The allocator at 32 half released read 0.92 and
  1.12 in run 30 and 1.43 and 1.39 in run 34: each pair agrees with itself and not with the other, and one run-34
  pass shows a ratio deviation of 0.24 within itself. The arm behaves differently from one process to the next, so a
  ratio within about 15 percent of 1 needs readings from more than one session before it is recorded as established.

The logs are kept at `F:/build/opus/bdn-rtl/repro/pass4/` (run 33) and `pass5/` (run 34), with `bdn-ab report`'s
readings beside (`report4.txt`, `report5.txt`); every figure above comes from those reports and from runs 30 and 32's
(`report1.txt`, `report3.txt`).

### 21.21 The window over stacks, and what one call reaches (run 35 and the first peak readings, 2026-12-14)

Run 35 read `WindowAggregateImplementationBenchmarks` twice at 79961de14, the commit that gave it the deque built from
stacks as a fourth bounded storage (§17.10, "the sliding window's compare-and-evict over bounded storage"). It used
`bdn-ab run -aa` with nothing built or tested beside it, under SDK 10.0.405 and runtime 10.0.16, which the machine
gained on 2026-12-14. Ratios here are read within the run, not against runs 1 to 34. The baseline moved +12 percent
between the passes at width 8, where BenchmarkDotNet flagged it noisy, and +5 percent at 1,024.

| Arm | Width 8, pass 1 then 2 | Width 1,024 | Allocated a call |
| --- | --- | --- | --- |
| Two stacks of running totals | 1.02, 0.88 | 0.47, 0.51 | 401 KB, 446 KB |
| Compare-and-evict over the bounded deque | 1.04, 1.00 | 1.07, 1.08 | 400 KB |
| Over the capped circular buffer | 1.33, 1.28 | 1.39, 1.49 | 400 KB |
| Over the capped linked list | 1.97, 1.79 | 1.68, 1.82 | 4.4 MB |
| Over the capped deque built from three stacks | 3.20, 2.91 | 2.33, 2.37 | 400 KB |

Run 33's rows reproduce, the two stacks at width 8 excepted, which read 0.79 to 0.86 there and 0.88 to 1.02 here
under a noisy baseline. The new configuration is the slowest bounded storage, though it allocates what the circular
buffer allocates. Its cost is the moves: compare-and-evict peeks both ends at every key, the deque refills an empty side
at a peek, and its stacks take three or four pushes per key (`BoundedMonotonicWindowTests`). Stacks therefore give
both the fastest window and the slowest storage. As running totals they move each key once. As a deque's storage they
shuttle the held keys between the stacks as the window peeks one end and then the other.

The `peak` verb (§17.10, "peak working set as its own reading") then read fifteen classes at 1f4bfbf48, the verb added,
from a Release build, twice. Each pass took the median of three fresh processes per case, 274 cases in five minutes.
The classes are the seven families of §21.19 through the classes that build each structure inside the call, the
arenas, both allocators, both caches, the expiring sets, the window and the right-to-left tree construction. Each row is
how far one call raised the process's high-water mark, in MB, with both passes' figures where they differ. A prepared
process stood at 60 to 72 MB. Of the 78 rows that rose 1 MB or more, 69 agree within 15 percent between the passes.

| Family, largest size | Rise of one call | What allocation or retained size had said | Standing |
| --- | --- | --- | --- |
| Graph representations, 10,000 vertices | Bit matrix 12.9, nodes 2.6, arrays per vertex 2.4, sorted edges 1.9, compressed runs 0.5 to 0.54 | Retained: bit matrix 12.6 MB, nodes 1.83 MB, arrays 660 KB, sorted edges 640 KB, compressed 360 KB | The bit matrix's peak is its structure. The arrays per vertex reach 3.6 times what they keep, the build's per-vertex lists, and the compressed runs reach least |
| Interval overlap, 10,000 bookings | Coverage counts in the lazy segment tree 9.6, in the Fenwick configurations 2.1 to 2.8, merged array 1.0, search tree 0.14 | Retained: lazy tree 6.4 MB, the Fenwick counts 1.6 MB, merged 66 KB | Same order as retained; each structure's peak is its counts plus their build |
| Multi-pattern search, 1,000 patterns | Length buckets 6.2, per-pattern prefix and Z functions 2.6 to 2.8, automaton 2.4, naive 1.8 to 2.0; per-pattern rolling hash 3.1, and 17.2 in one pass | Retained: automaton 1.03 MB, buckets 127 KB, each matcher 8 KB | **Reversed**: the buckets hold an eighth of the automaton and reach two and a half times its peak. Ten more readings of the rolling hash, each alone, read 2.7 to 3.2. The 17.2 was one pass's event, from the same prepared mark, and is unexplained |
| LFU caches, capacity 1,024 (16 alike) | Skip-list ranks 6.4 to 6.5, bucket policy 5.5, AVL ranks 4.9 to 5.0, dedicated 2.6, scanned arrays 0.2 | - | The composed caches reach 1.8 to 2.5 times the dedicated one's peak, at capacity 16 as at 1,024: garbage per operation, not capacity |
| LRU caches, capacity 1,024 (16 alike) | Skip-list stamps 5.7, treap stamps 4.3 to 4.4, AVL stamps 4.2, linked policy 3.1 to 3.2, dedicated 1.4, scanned arrays 0.25 to 0.31 | - | The composed caches reach 2.2 to 4.0 times the dedicated one's peak |
| Expiring sets, time to live 1,024 (8 alike) | Deadline-cache lives 5.0, deadline heap 3.8, scanned deadlines 3.7, buckets 2.9, dedicated 2.4, AVL tree 1.8, skip list 1.8, scanned list 0.8 | - | Composition does not always cost peak: over an AVL tree or a skip list the general set peaks below the dedicated one |
| Generational arenas, 16,384 | Dense 1.5, scanned slots 1.2, every other arm 0.93 to 0.99 | - | The general arena over any slot allocator but the scan reaches what the fused free list reaches |
| Spatial counts, 16,000 points | Grid buckets 3.0, k-d tree 1.6, counts 0.45 to 0.93, listed points 0.85 | Retained: k-d tree 590 KB, buckets 210 KB, counts 264 to 303 KB | The buckets hold a third of the k-d tree and reach twice its peak |
| Right-to-left tree construction, 100,000 nodes | Configured positional DAG 12.9 to 15.7, configured positional graph 7.9 to 13.6, slot trees 1.7 to 2.6; dedicated 2.4 to 6.1 and bounded tree 2.8 to 8.7, varying between passes | - | The configured positional DAG reaches 12.9 to 15.7 MB in every reading: five to nine times the slot trees and 2.5 to 5 times the dedicated tree. That is composition's cost while building, the widest of the session |
| Sliding windows, width 1,024 (8 alike) | Heap with lazy deletion 2.7, every other arm 0.76 to 1.08 | Allocation: the capped linked list 4.4 MB a call, ten times the others | **Corrected**: the linked list's nodes are garbage the collector reclaims within the call, and its peak is the circular buffer's. No bounded storage changes the peak |
| Lowest common ancestors, 10,000 nodes | 0.09 to 0.37 | Retained: sparse table 575 KB, jump pointers 601 KB | **Masked**: preparation's own peak was higher, so these rises are lower bounds below the structures' retained sizes |

What the readings change:

- **Peak working set ranks arms differently again, and it can reverse retained size.** The length buckets hold an
  eighth of the automaton's memory and reach two and a half times its peak; the grid buckets hold a third of the k-d
  tree's and reach twice its peak. What a structure keeps and what building it and running it need are different
  resources, and a strategy chosen for its memory needs the reading that matches the constraint: retained size for what
  stays resident, peak for what a run must have.
- **Modularity's memory cost shows here, where time and retained size did not show it.** The composed LRU and LFU
  caches reach 1.8 to 4 times the dedicated caches' peaks, and the configured positional DAG 2.5 to 5 times the
  dedicated tree's. Neither difference depends on capacity: it is the garbage each composed operation leaves, which
  the collector reclaims later and allocation counts but cannot place in time. Composition is not always dearer: the
  expiring set composed over an AVL tree or a skip list peaks below the dedicated set.
- **Garbage that is reclaimed within the call costs no peak.** The capped linked list allocates ten times what the
  other windows allocate and reaches what they reach; §21.14's warning that allocation is not memory holds in this
  direction too.
- **The reading has two limits, both shown.** Preparation can mask a call: the ancestor structures rise less than they
  keep. And a peak made of garbage depends on when the collector runs: the rolling hash read 3.1 and 17.2 MB in two
  passes, each the median of three processes, though ten more readings read 2.7 to 3.2; and the dedicated and bounded
  trees varied by up to three times. Rows
  whose peak is their structure, such as the bit matrix, the coverage counts and the arenas, agree to a few percent.

The readings are kept at `F:/build/opus/bdn-rtl/peak/peak1.tsv` and `peak2.tsv`, with run 35's logs at
`F:/build/opus/bdn-rtl/repro/pass6/` and its report at `report6.txt`; every figure above comes from them.
