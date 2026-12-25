# Architecture representation decisions

This file holds the detailed representation-decision sections linked from
[ARCHITECTURE.md](ARCHITECTURE.md). The section numbers are the architecture document's
stable IDs; these sections record the reasoning and evidence behind specific representation
choices while ARCHITECTURE.md states the rules in force.

Navigation: [DOCUMENTS.md](DOCUMENTS.md) · [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md).

### 13.7 What joins `Graphs/`, and `ICache`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#137-what-joins-graphs-and-icache).

A structure that implements one of the graph topology contracts lives under `Relations/Graphs/`,
in the folder of the shape it is built from. `BinaryTreeTopology` implements
`ITreeTopology<BinaryTreeNode<TValue>,BinaryTreeChildren<TValue>>`, so the binary tree sits at
`Relations/Graphs/Acyclic/Forests/Trees/` — the same relationship `Grids/` has with `IGraphTopology`.

A tree-*named* structure is not thereby a static tree witness. `SegmentTree` (both configurations,
§13.10), `FenwickTree`, `RangeFenwickTree`, and `Heap` (§4) are all array + index-arithmetic
representations whose node is a position in their own storage, which a static `GetChildren(node)`
cannot carry: how many children a position has depends on the array's length or `Count`. The engines
take `ITreeSuccessors<TVertex, TChildren>` with a successor *value*, though, and §21.9 revises the
identity test: an index under a topology that carries its storage is a node identity distinct from
that storage. So each is a tree witness through a struct that holds the storage or the layout its
indices are identities under, each beside the structure it describes under `Relations/Graphs/Acyclic/Forests/Trees/`:

- `SegmentTreeSuccessors` and `SegmentTreeVertices` carry the leaf count and the arena layout the
  split recursion visits, so `TreeFold` over the arena yields every live node's combined value.
- `FenwickUpdateTreeSuccessors` and `FenwickQueryTreeSuccessors` carry the array's size and each
  implicit tree's children; `FenwickVertices` numbers the 1-based positions.
- `HeapArraySuccessors` and `HeapArrayVertices` read a `HeapArray`: the successor's complete tree is
  read once from the storage at construction, and the universe follows its `Count`; both are
  internal, as the storage is. `HeapByTopology` derives `Heap`'s sift on the general walk (§13.7's
  array-tree answer), its down-sift over the successor witness; the universe numbers the same
  slots, and the walk, rooted at slot 0, never reads it.
- `ParentArraySuccessors` validates a parent array at construction and keeps its own children
  tables; `ParentArrayVertices` carries its ids as the dense universe, with a node id its own index.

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
`Relations/Graphs/Properties/` state what an algorithm keeps beside a graph apart from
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
`ScopeIssuer` (`Values/Identity/`), and an issuer refuses a name carrying another's. Each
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
parents prove each suite reports the defect it exists to catch. Each witness's promise has one of
the three realizations §21.7 names — construction-preserved, validated, or trusted (the caller's
precondition):

- `BinaryTreeTopology` has no validating construction path at all: `BinaryTreeNode` is public and
  its `Left`/`Right` are settable, so the promise is the caller's precondition (trusted). The suite
  holds the library's own builder (`BinarySearchTree`) and the tree fixtures to it; for a
  caller-built tree the guarantee is the caller's. Retiring the setters is an owner-queue question
  (D15).
- `RootedTreeTopology`'s nodes are validated at construction, but the witness is trusted once they
  can change: `ParentArrayTree.Build` validates its array — exactly one root, every parent id in
  range, and every node's parent links reaching the root — and throws `ArgumentException` on a
  second root, an out-of-range id, a cycle or an unreachable node. The two dataset questions whose
  generated rows broke their own parent-array constraints state those constraints as promises
  (`CountWaysToBuildRoomsInAnAntColonyPromise`,
  `LongestPathWithDifferentAdjacentCharactersPromise`), so a harness reports those rows as outside
  the question rather than running them; the cases stay in the snapshot. `RootedTreeNode.Children`
  stays freely mutable, so the validation lasts only until the first mutation; after it — or for a
  tree wired by hand — the promise is the caller's precondition.
- `TrieTopology`, `TrieNodeTopology` and `HashedTrieSuccessors` are construction-preserved for a
  trie built through its own operations: a node is made only by its store's `GetOrAddChildFor` (the
  library's trie node constructors are internal) and is attached under exactly the node the store
  walked from, so every node has one incoming edge. A node's child store stays public by reference
  (`TrieNode.Children`, `Trie.Root`), so a caller who mutates it takes over the promise. A test
  inserting keys counts each node's incoming edge as one.
- `ParentArraySuccessors` is validated, not construction-preserved: it validates the array before
  reading it — one root, every other entry an id in range, every node reaching the root — and
  throws `ArgumentException` on a cycle, a second root or an unreachable node, so a malformed array
  cannot become a tree-tier vertex. It then builds children tables it never exposes for writing, so
  the validation lasts for the witness's lifetime. `ParentArrayTree.Build` validates the same rule
  since P2.5-W3 (`7eb6e2e1`); the witness checks its own array and does not presume `Build`'s.
- `SegmentTreeSuccessors` is construction-preserved: its layout is computed from the leaf count and
  walked by `SegmentRangeSplit`, the split the tree's own folds descend by, so only the indices
  those folds visit are vertices, each reached once from node 0.
- `FenwickUpdateTreeSuccessors` and `FenwickQueryTreeSuccessors` are construction-preserved and are
  forests, not trees: a position's parent step strictly increases or strictly decreases, so no
  component has a cycle, and the positions whose step leaves `1..n` — past the end for the update
  tree, at 0 for the query tree — are exactly the components' roots. Unique ancestry holds within
  each component, and the position 0 the query loop stops at is never a vertex. The concrete
  `FenwickUpdateTreeParent` and `FenwickQueryTreeParent` realize the same arithmetic as
  construction-preserved parent steps, while `IParentStep` itself leaves acyclicity to the caller.
- `HeapArraySuccessors` is construction-preserved within the storage's `Count` captured when the
  witness is made: children 2i+1 and 2i+2 below `Count`, the complete tree `HeapArrayIndex` names,
  whose walk from slot 0 reaches every slot once. It is internal, as `HeapArray` is. The derived
  sift walks it: removing its `ITreeSuccessors` stops `HeapByTopology` compiling.
- `HeapArraySlots` is the same array's child-slot view in D35's shape: its children are the same
  arithmetic, read live from the storage, and presence is `HasChildIn` beside `ChildIn`, so a leaf
  reports none where the old null-only shape would have reported two phantom children for a dense
  `int` vertex. It implements the read contract only, because an implicit array tree's slots are
  arithmetic and cannot be emptied.
- `StaticTreeSuccessors` and `StaticDagSuccessors` hold nothing and inherit the wrapped witness's
  realization, and a DAG-tier fixture proves sharing a descendant is allowed where only the DAG law
  applies. `SlotTreeSuccessors` and the binary right-to-left adapters add no check and inherit too:
  validated for a `BinaryTreeForm`'s slots, the caller's precondition for a mutable `BinaryTreeNode`
  (hand-wired or built by `BinaryTreeForm.ToBinaryTreeNode`).
- `RestrictedPathSuccessors` (LC 1786) and `WaysSuccessors` (LC 1976) are the two solution
  witnesses, construction-preserved: each graph's `Build` freezes the relation once, after the one
  Dijkstra run that assigns every node's distance, storing each node's accepted successors by the
  node's own id. Every stored edge strictly decreases that distance — the tests assert the strict
  decrease and that ordering by decreasing distance is a topological order — so acyclicity follows
  from the build, and a consumer that later changes a node's `Dist` cannot change the relation the
  fold walks. Freezing is why these replaced the two static child topologies that filtered a
  mutable `Dist` per call.

§21.7's table is the authoritative list of the remaining witnesses — `DaryHeapSuccessors`,
`BoundedTree`, `RightToLeftBinaryTree`, `PositionalDag`, their right-to-left configurations,
`QuadTreeSuccessors`, `QuadTreeOccurrenceSuccessors`, the parent steps and the adapters — each under
one of the same three realizations. The same distinction is structured metadata in the Learning
model (`InvariantAssuranceCatalog`), checked by reflection against every concrete tree/DAG witness
and published as `invariantAssurances` in `knowledge-model.json` (§21.8); adapters record that they
inherit the realization of what they wrap.

`LruCache`/`LfuCache` sit in `Transitions/Retention/Caches/` and `Transitions/Retention/Caches/` beside
`Transitions/Retention/Caches/ICache.cs`, which both implement; §17.6b says why they are mechanisms rather than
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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#138-whether-a-trie-gets-a-witness-is-a-representation-question).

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
the one trie, `Relations/Graphs/Acyclic/Forests/Trees/Tries/Trie<TStore, TValue>`, takes where a node keeps its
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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#139-the-two-part-witness-test-and-bittrie).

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
`Relations/Graphs/Acyclic/Forests/Trees/` (§13.7); a parent array passes it trivially, its id already its own
index. Their own recursions stay beside the witnesses, and the heap array's sift is also derived on
the general walk in `HeapByTopology` (§13.7).

`BitTrie` passes both, and it is the one trie now: `Int32BitsKey` over `BinarySlots`, a store that
keeps a node's two children inline, one per binary digit (`BinaryDigits`), with `BitTrieNode`, which
carries no payload. A `BitTrieNode` is an object with an identity of its own, and the store's two
slots give `IChildren`'s O(1) indexed `Get` honestly, 0 before 1, so its witness is
`TrieNodeTopology`, the one trie's witness for a node class other than `TrieNode`. `TrieTopology`
stays for `TrieNode`: it is closed over the concrete `TrieNode<TStore, TValue>`, so a word trie's
engines are compiled for its exact node, while a witness generic over the node class shares their
code. The old node's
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
promise it presents is validated for a `BinaryTreeForm`'s slots, and the caller's precondition for a
`BinaryTreeNode`, whether hand-wired or built by `BinaryTreeForm.ToBinaryTreeNode`, since `Left` and
`Right` stay settable (D15). The form reaches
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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1310-one-segment-tree-the-range-action-is-a-witness).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1311-one-linked-node-the-forward-link-is-the-templates-a-configuration-adds-its-own).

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
auto-properties of `LinkedNode<TNode, TValue>`, which is the forward contract: `LinkedSuccessors`
reads that class's `Next` field for both its graph-tier successor and child views and its
`ITrySuccessor.TryNext` view, and the generic `CycleDetection` walks it through `TryNext`, so it
walks all three configurations and a back link is not a member it could reach. The singly linked node declares nothing, so it has no back-link field, member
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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1312-substring-indexes-one-contract-split-by-what-each-structure-answers).

`SuffixArray`, `SuffixTree` and `SuffixAutomaton` each index one fixed text so that a question about
a pattern costs time in the pattern rather than the text. They answer some of the same questions at
different costs, and some questions only one of them answers well, so the contract is split by
capability (§8) and each structure implements exactly what it answers naturally. The contracts sit
in `Products/Sequences/Substrings/`:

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1313-one-fenwick-tree-range-updates-are-the-point-tree-over-a-product-group).

`RangeFenwickTree` was two `FenwickTree`s, the classic construction: a difference array in one and
each difference weighted by its position in the other. Every range add walked the update tree four
times, once per tree at each end of the range, and every prefix walked the query tree twice, and
each index was checked once by the range tree and again by each tree it handed it to. It is now the
one Fenwick tree configured for range updates (the composition plan's C2, second part): one
`FenwickTree` whose elements are pairs, over `DirectProduct<Element, Element, TOperation,
TOperation>`, the direct product of the group with itself (`Operations/Monoids/Groups`). Each law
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
beside the tree in `Relations/Graphs/Acyclic/Forests/Fenwick/`.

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
tier's refinement of `ITrySuccessor`. `Add` and `PrefixQuery` are `ParentChain.Reduce` up those steps,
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

**The sift, derived.** `HeapByTopology<Element, TOrder>`, filed in `Relations/Graphs/Acyclic/Forests/Trees/Heaps/` because it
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

### 13.14 One fold for every family of terms: the family is described and its other half generated

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1314-one-fold-for-every-family-of-terms-the-family-is-described-and-its-other-half-generated).

A family of formulas or terms is an abstract record with a sealed record for each kind of node. Each family
had its own recursion for every question asked of it: its free names, substitution, equality up to the
names it binds, a normal form, a truth value. The recursions differed in the parts they went into and in
the names those parts bind, which the declaration of the family already lists. C# has no type parameter
that ranges over containers, so one recursion cannot be written over all of them directly. It is written
over a contract, and a generator writes each family's side of the contract (Program Y, proof G).

**The description is the declaration.** A family is marked `[TermFamily]`. A case's parts are its
parameters of the family's type, alone or in an `ImmutableArray`. Four marks say what the types cannot:

```csharp
[TermFamily]
public abstract partial record LambdaTerm;
public sealed record Variable([Occurrence] string Name) : LambdaTerm;
public sealed record Abstraction([Binds(nameof(Body))] string Parameter, SimpleType ParameterType, LambdaTerm Body) : LambdaTerm;
public sealed record Application(LambdaTerm Function, LambdaTerm Argument) : LambdaTerm;
```

`[Occurrence]` is a name that stands for a term, `[Binds]` a name that the case binds and the parts it is
bound in, and `[Label]` a value of the names' type that is no name of the family. The mark on the binder
matters most: a fold that knew only the parts would call `x` free in `λx. x`.

**What cannot be read does not build.** A parameter that holds parts in another container, a string without
a mark in a family whose names are strings, a case that is not a sealed record, and a binder over something
that is not a part are errors, `DSATERM001` for the family and `DSATERM002` for the case. The generated
constructor is `private protected`, so another assembly cannot add a case that the generator never read.

**What is written once.** `ITerm<TTerm>` gives a node's parts and puts others in their place, and
`INamedTerm<TTerm, TName>` adds the names. Over the two:
- `TermRecursion.Fold` is the library's `TreeFold` over the parts, and `Unfold` grows a term from a seed.
  A layer gives the top node and the seeds of its parts, or a finished term that is not opened again.
- `TermNames` has the free names, substitution of one name or of several at once, and equality up to
  bound names. Substitution renames a binder when it would capture a name, and only then.

All of them keep their stack on the heap, so a term nested 100,000 deep is read, changed and compared.

**What is generated beside the contract.** Each family has an `IReading<TResult>` with a method for each
case, and `Fold` takes one. A reading that lacks a case does not compile, where a `switch` over the cases
answers a missing one when it is met. `Mapping<TResult>` is a reading that changes nodes on the way to
another reading, so a map followed by a fold makes one pass.

**When to use which.** An answer that is made from the answers for the parts is a reading. A change from
the top down, such as a normal form, is an `Unfold`. A question whose answer depends on where the node
stands, such as a type under an environment, stays a recursion of its own or becomes a reading into a
function. `Term`, whose nodes hold a run of arguments and a symbol, states the contract by hand.

`TermNamesTests` holds the one version to the three hand-written ones it replaced, on every term up to
five nodes for the lambda terms and System F's types and up to four for the dependent terms, with
replacements that would be captured. `TermLawsTests` checks each family's parts against the record's own
constructor, read by reflection, and a planted family that hands its parts out in the wrong order fails.

### 13.15 One formula, several readings: what a formula means is said by the numbers and by the rules they keep

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1315-one-formula-several-readings-what-a-formula-means-is-said-by-the-numbers-and-by-the-rules-they-keep).

The library had two types for arithmetic formulas, one that was turned into gates and one that was
evaluated and compiled. `ArithmeticExpression` takes the place of both (Program Y, proofs H and I). It is
a family of terms (§13.14) with inputs, integers and the four operations, and says nothing of what they
are done on.

**A meaning is a reading.** `Evaluation` runs a formula, `StackProgram` compiles it, `Differentiation`
gives the formula of its derivative, `Pricing` adds up prices, and `HighLevelSynthesis` builds the gates.
No reading names another, which `ReadingIndependenceTests` reads from the source, and the formula names
none of them, so a new one changes no file.

**The numbers are a type parameter.** `IArithmetic<Element>` is the four operations and a number for each
integer. `IntegerArithmetic` takes it from a ring that divides with a remainder, `FieldArithmetic` from a
field, `FloatingPlusTimes` from the type itself, and `WrappedInteger` is a machine word of any width,
which is what the gates compute. The gates and the evaluation are compared on every input of small words.

**Numbers say which laws they keep.** `ILawfulArithmetic<Element>` answers for each `ArithmeticLaw` with
0 when it is exact, with a bound on the error when it holds up to rounding, and with nothing when it does
not hold. Doubles regroup a sum up to a stated error; words that go around do not undo a product by
dividing; integers have no exact quotient.

**A rule names its law and is proved when it is made.** `ArithmeticRule` refuses two sides that are not
one fraction. `ArithmeticIdentity` decides that by evaluating both on a grid with one point more in each
input than the degree of the difference, over fractions that are not reduced, which is a proof and not a
sample. It also refuses a right side that divides by something the left one does not, since that would
have no value at some point where the left one has. That a rule follows from the law it names is not
proved: fractions keep every law and cannot tell. The tests hold each rule to its law over words and
integers, which break some.

**Rewriting is for one kind of numbers.** `ArithmeticRewriter<TArithmetic, Element>` refuses a rule whose
law the numbers do not keep, or keep less exactly than the caller accepts. `Cheapest` compares every
formula that the rules reach, up to a limit, by an `IFormulaCost` that names its measurement, and gives
the steps to its choice and whether the limit cut the search short. `GateCost` counts the gates of the
circuit, so it is measured and the same on every machine.

Rewriting itself is not about arithmetic. `RewriteSystem<TTerm, TName>` works on any family of terms, by
`TermMatching`, a match against a pattern whose names are holes, and `TermPosition`, a node of one term
with the way back up.

Open: the search keeps each formula by itself, and the ways to write a sum of n terms grow faster than
n!. Sharing the parts that formulas have in common would reach further.

### 13.16 Places: a part of a nested value is described once and read, replaced and undone from that

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1316-places-a-part-of-a-nested-value-is-described-once-and-read-replaced-and-undone-from-that).

A record's `with` changes one part. A part deeper down takes one `with` for each level, and the way there
is written once for reading and again for changing. A `Place<TWhole, TPart>` says the way once, by how one
level is read and how it is replaced, and `Then` puts two places together (Program Y, proof J).

**A place that may be absent has another type.** A term that is one of several cases has the parts of its
own case only. `OptionalPlace` has no `Read`, only `TryRead`, and replacing where the place is absent
gives an equal value back. A place followed by an optional one is optional.

**Three laws**, which `PlaceLaws` checks on every value given to it: what was put is what is read, putting
back what was read changes nothing, and of two puts the second is all that counts. Undoing follows from
them. `Replace` can hand out its undo, which puts the earlier part back into any later value, so a change
made elsewhere in the meantime stays.

**A family's places are generated.** Each family of terms (§13.14) has a static class `Places` with a class
for each case. Its `Case` is the term as a node of that case, optional, and there is a place for every
parameter. `SystemF` uses them: the two cases with a type written in them are listed once, and both
renaming a type variable and finding the ones in use go through that list.

A place is not a `TermPosition`. A position belongs to one term and knows the nodes around it, and a place
is a way into any value of a type.

**Cost.** A place holds two delegates, and a change through d levels calls about 2d of them and makes d new
records. For one level, `with` is shorter and faster and stays the right choice.

### 13.17 Quantities: a kind of quantity says how it follows from others, and its arithmetic is generated

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1317-quantities-a-kind-of-quantity-says-how-it-follows-from-others-and-its-arithmetic-is-generated).

A formula over bare numbers takes a mass where a length belongs, and grams where it wants kilograms. A
`Quantity<TKind, TNumber>` is a number of the kind's own unit, and `TKind` says what it is an amount of
(Program Y, batch 5).

**A kind, not a unit, is the type.** Energy and torque have the same unit in the SI, and adding one to the
other does not compile. A unit is a quantity like any other: `5.0 * Kilometre` is a length, and a length
divided by `Metre` is a number. Degrees Celsius start somewhere else than kelvin, so a `UnitScale` has a
zero and a step.

**A kind is one line.** It says which two kinds it is the product or the quotient of, or whose reciprocal it
is, and a basic kind says its unit. `QuantityKindGenerator` writes the operators between the kinds, the
units and the dimensions from those lines. More lines give further ways to reach the kind, and the build
fails when one of them has other units (`DSAQTY002`), or when two kinds claim the same product and nothing
decides between them (`DSAQTY003`). A product that no kind claims does not compile, so the way a formula is
bracketed names the quantities it passes through.

**The number is a parameter.** The arithmetic asks for the operators of C# and nothing else, so an
impedance is over complex numbers and a check can be over `Rational`.

**A law is written once, for its structure.** `ExponentialDecay` is what loses the same share in every equal
step. Nuclei, a drug, a reaction, organic matter in a river and light in a filter are its uses, and the kind
of the rate, for a time or for a length, tells them apart. `Saturation`, `RateNetworks`, `HarmonicMotion` and
the other files of `Domain/Science/Laws/` came about the same way, out of 19 files that were named after
fields. A formula that is only a product or a quotient of two kinds, such as Hubble's law or Little's, has no
function: the kinds state it.

**What was fixed, what was measured and what was fitted are apart.** `DefinedConstants` are exact because the
units are defined by them, and laws may read them. `MeasuredConstants` carry their uncertainty as `Measured`,
and a law gets them as an argument. `EmpiricalFits` are formulas that hold no law, only a good match in a
range that each one states.

**Cost.** A quantity is a struct with one field. The JIT keeps it in a register like the number itself.
