# Architecture worked examples

This file holds the worked examples linked from [ARCHITECTURE.md](ARCHITECTURE.md).
The section numbers are the architecture document's stable IDs; these are illustrations and
rationale, while ARCHITECTURE.md states the rules in force.

Navigation: [DOCUMENTS.md](DOCUMENTS.md) · [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md).

## 4. Worked example: `Relations/Graphs/Acyclic/Forests/Trees/Complete/Heaps`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#4-worked-example-relationsgraphsacyclicforeststreescompleteheaps).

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
| `Relations/Orders/PriorityQueues/IHeapOrder.cs` | Topology | The ordering invariant (min vs. max), generic over `T` only |
| `Relations/Orders/PriorityQueues/MinHeapOrder.cs`, `MaxHeapOrder.cs` | Topology | Closed-set witnesses of `IHeapOrder<T>` |
| `Relations/Graphs/Acyclic/Forests/Trees/Complete/HeapArrayIndex.cs` | Representation | Pure `parent`/`left`/`right` index arithmetic — the array *is* a complete binary tree; parallels `GridChildren`'s coordinate arithmetic |
| `DataStructures/Sequences/Arrays/HeapArray.cs` | Representation | The growable backing store |
| `Relations/Graphs/Acyclic/Forests/Trees/Complete/Heaps/Heap.cs` | Operations | `Push`/`TryPop`/`TryPeek` — the sift walk that combines the arithmetic and the comparison; owns neither on its own |
| `Relations/Orders/PriorityQueues/IPriorityQueue.cs` | Operations | The priority-queue relation a consumer is written against: insert, read the highest-priority element, remove it |
| `Relations/Orders/PriorityQueues/IMeldablePriorityQueue.cs` | Operations | Meld, the refinement the linked heaps share: absorb another queue of the same kind, leaving it empty, refusing itself |
| `Relations/Graphs/Acyclic/Forests/Trees/Complete/ICompleteTreeIndex.cs` | Topology | The complete tree's shape as positions over a flat array — the axis whose binary case is d = 2 |
| `Relations/Graphs/Acyclic/Forests/Trees/Complete/BinaryHeapIndex.cs`, `DaryHeapIndex.cs` | Topology | The binary and general d-ary witnesses of the shape contract |
| `Relations/Graphs/Acyclic/Forests/Trees/Complete/Heaps/DaryHeap.cs` | Operations | The same sift walk over any complete-tree shape; `Heap` is its binary configuration, and both satisfy `IPriorityQueue<T, TOrder>` |
| `Relations/Graphs/Acyclic/Forests/Trees/Heaps/PairingHeap.cs` | Operations | The pointer-based witness of `IPriorityQueue<T, TOrder>`: O(1) push and meld, O(log n) amortized pop by the two-pass merge, iterative so a long child list costs no recursion depth; `Meld` is the capability no array heap has |
| `Relations/Orders/PriorityQueues/BucketQueue.cs`, `IBucketKey.cs` | Operations | The integer-keyed witness of `IPriorityQueue<T, TOrder>`: elements filed in buckets by a non-negative key that must agree with `TOrder` (a precondition law), O(1) push and a cursor scan on pop; with `PriorityBucketKey` it is Dial's shortest-path frontier over small integer weights |
| `Relations/Graphs/Acyclic/Forests/Trees/Complete/Heaps/IndexedHeap.cs` | Operations | A binary heap over integer keys, each held once, whose priority is updated in place (decrease-key or any change) in O(log n); not an `IPriorityQueue` witness, since it keeps one priority per key where that relation releases every push; the closed frontier of Prim and `ShortestPath.DijkstraByDecreaseKey` (the decrease-key alternative to the lazy core), each of which also takes any `IIndexedPriorityQueue` |
| `Relations/Graphs/Acyclic/Forests/Trees/Binary/Heaps/LeftistHeap.cs` | Operations | The mergeable configuration: a static ordering over null-path-ranked linked nodes whose push, pop and meld are one merge, satisfying `IPriorityQueue<T, TOrder>` (§13.7) |
| `Relations/Graphs/Acyclic/Forests/Trees/Binary/Heaps/SkewHeap.cs` | Operations | The second mergeable configuration: no stored rank, the merge swaps children unconditionally, balanced amortized - the pair the mergeable axis is compared on (§13.7) |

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#41-the-other-containers).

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

## 9. Worked example: `Algorithms/Sequences/Searching/BinarySearch`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#9-worked-example-algorithmssequencessearchingbinarysearch).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#91-why-sortedness-is-a-law-not-a-topology-witness).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#92-why-the-comparer-stays-a-runtime-object-not-a-witness).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#93-stating-the-o1-assumption-three-times-not-once).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#94-a-second-representation-earned-on-day-one).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#95-array-overloads-the-witness-picked-for-the-caller).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#96-binary-search-on-the-answer-is-a-rule-over-an-interval-not-a-sequence).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#10-worked-example-datastructuresgraphsdagstreesforests).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#101-why-the-linking-policy-is-a-complexity-law-not-a-topology-witness).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#102-why-the-partition-itself-needs-no-topology-witness-at-all).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#103-a-non-generic-type-named-like-its-folder-and-the-c-wrinkle-that-comes-with-it).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#104-dense-int-indexed-with-a-keyed-wrapper-beside-it).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#11-worked-example-algorithmssequencessortingmergesort).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#111-one-contract-per-capability-the-sorting-domains-refinement-was-folded).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#112-a-law-a-read-only-contract-never-had-to-state).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#113-no-searchrange-style-mutable-cursor-and-no-witness-for-the-comparer).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#114-element-algebras-one-chain-across-three-structures-and-why-111-does-not-split-it).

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

**Two strengths of one law (Program Y, proof E).** A sum of doubles is associative up to rounding, and a
sum of integers exactly. A generic struct cannot claim a law for `long` and withhold it for `double`, so
they are two types, `Addition` and `FloatingAddition`, and the chain has a rung for each strength. Below
the exact laws, in `Operations/Monoids/`, sit `IMagma` (`Combine`) ← `IUnitalMagma` (+ `Identity`), which promise
no law, and ← `IRoundedMonoid`, which promises associativity up to a stated error. `ISemigroup` and
`IMonoid` derive from them, and `IMonoid` answers 0 for the error of everything that claims it. The
semirings have the same three rungs: `ISemiringOperations` ← `IRoundedSemiring` (in `Operations/Semirings/`)
← `ISemiring`. What each structure asks for follows from what it does with the values:

| It | So it asks for | Which are |
| --- | --- | --- |
| combines in one fixed order | the operations | `FoldedRange`, `ScanWindow`, `WeightedStep`, `UnitWeights` |
| groups the values its own way, each used once | the laws up to rounding | `SegmentTree`, `BottomUpSegmentTree`, `TwoStackWindow`, `Scan`, `ExceptSelf`, `MarkovChains`, `WeightedAutomaton` |
| takes a part out again by subtracting, or draws a yes or no from comparing two results | the exact laws | `PrefixSums`, the Fenwick trees, `LexicographicProduct`'s first component, `WeightedTransducer` |

The structures with no operation to pass in, such as `SumFenwickTree`, say the same through their element
type: `IBinaryInteger` is the one constraint C# has that rules rounding out, and it stands for that law and
not for an operation the code uses. `LawStrengthTests` tries the structures of the table with a witness of
each strength, and finds by reflection every type and method of the library that accepts less than an exact law,
so a new one fails until somebody has said why it may.

A law can also be missing from an exact algebra. `LexicographicProduct` needs a step to keep different first
components different, and max-min is exact and does not: widths 3 and 2 are both 1 after a step of width 1. So
the first component is an `ICancellativeSemiring`, which adds only that law.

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#12-worked-example-algorithmsgraphstraversaldepthfirstdepthfirstsearch).

`DepthFirstSearch` is an algorithm with no Representation axis at all, and it shows that a
capability which looks exactly like a Graph `Topology` contract can still resolve to a plain runtime
object once it leaves Graph's domain. It uses none of the graph framework's contracts: it is generic
over nothing but a bare successor function.

| File | Axis | Why |
| --- | --- | --- |
| [`Algorithms/Graphs/Traversal/DepthFirst/DepthFirstSearch.cs`](DSAExperimentation/Algorithms/Graphs/Traversal/DepthFirst/DepthFirstSearch.cs) | Operations | `Traverse` — the only file this algorithm needs; there is no Representation to write |

### 12.1 Why the successor relation is a runtime object, not a witness

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#121-why-the-successor-relation-is-a-runtime-object-not-a-witness).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#122-no-representation-axis-at-all--the-mirror-image-of-dynamicarray).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#123-notnull-deliberately-not-class--and-the-precondition-this-algorithm-cant-check).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#124-a-third-answer-instance-members-on-a-struct-type-parameter).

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

## 14. Worked example: the three Storage/Operations decompositions

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#14-worked-example-the-three-storageoperations-decompositions).

Three containers — `ContiguousGroupBuffer`, `HashMap`, `DynamicArray` — split their storage from
their public operations, as `Heap`/`HeapArray` (§4) does. All three follow the same shape:
**Storage owns raw, unchecked, non-throwing access; Operations owns bounds/precondition checks,
throwing, and the one composed Storage field.** Both halves live under `DataStructures/<Structure>/`
(§13.5), since none of the three has a capability interface to be generic over. A decomposition,
unlike a file move, can change behaviour, so each is held by the full test suite, not only its own
folder's tests.
`CircularBuffer` has no Storage half, though it once had one; §20 says why.

### 14.1 `ContiguousGroupBuffer`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#141-contiguousgroupbuffer).

| File | Axis | Why |
| --- | --- | --- |
| `DataStructures/Sequences/Arrays/ContiguousGroupBufferStorage.cs` | Representation | the current group and its key; unchecked `HasCurrentKey`/`CurrentKey`/`CurrentGroupCount`/`AppendToCurrentGroup`/`SnapshotCurrentGroup`/`ClearCurrentGroup`/`SetCurrentKey`/`MarkCurrentKeyConsumed`/`ResetAll` |
| `DataStructures/Sequences/Arrays/ContiguousGroupBuffer.cs` | Operations | `keyComparer`, `GetCurrentKey`/`ThrowMissingCurrentKey`, composes Storage |

`MarkCurrentKeyConsumed` deliberately clears only `HasCurrentKey`, leaving the stale `CurrentKey`
value in place (only `Reset` clears both) — `Flush`'s behaviour, which has a test of its own.

### 14.2 `HashMap`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#142-hashmap).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#143-dynamicarray).

| File | Axis | Why |
| --- | --- | --- |
| `DataStructures/Sequences/Arrays/DynamicArrayStorage.cs` | Representation | `_items: T[]`; own `Count`; unchecked `Get`/`Set`/`Add`/`InsertAt`/`RemoveAt` (assume the caller already validated the index); private `EnsureCapacity` |
| `DataStructures/Sequences/Arrays/DynamicArray.cs` | Operations | `IsValidIndex`/`ThrowIndexOutOfRange` and the `IndexOutOfRangeMessage` constant; bounds-checked `Get`/`Set`/`RemoveAt`/`Insert` and their `Try` forms delegate to Storage after validation |

The highest fan-out of the three: `Stack`, `Sequence.DynamicArraySequence`, and
`Sequence.DynamicArrayIndexedSequence` all compose it, and none calls anything beyond
`Add`/`Get`/`Set`/`RemoveAt`/`Count`, so the split is invisible to them.

## 15. Worked example: `Algorithms/Graphs/TopologicalSort`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#15-worked-example-algorithmsgraphstopologicalsort).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#151-a-precondition-on-the-inputs-completeness-and-its-asymmetric-failure).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#152-free-cycle-detection-unlike-checkedfolds-recursion-path-set).

`CheckedFold.TryFold` needs an explicit `HashSet<TNode> inProgress` tracking the current
recursion path, because a cycle only reveals itself as "a node still on the path being reached
again" mid-descent. Kahn's algorithm needs no equivalent structure: a cycle *is* the set of nodes
whose in-degree never reaches zero, which the algorithm was already computing for an unrelated
reason (deciding what to dequeue next). This is a case where the untrusted tier's defense comes
free of charge rather than as an added cost over the trusted tier — there is no `DagFold`-style
faster sibling for this utility to skip down to, because there's nothing left to skip.

### 15.3 When an `Algorithms/` folder and its class share a name

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#153-when-an-algorithms-folder-and-its-class-share-a-name).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#16-worked-example-bellmanford-and-allpairsshortestpaths).

`Algorithms/Graphs/ShortestPaths/` holds two siblings of `ShortestPath.cs` that relax its
non-negative-edge-weight law (§7) rather than assume it, and report a negative cycle rather than
silently mis-answer. Both take integer weights only, because that report rests on exact sums: with
rounded ones a cycle worth nothing can pass for a negative one, so a floating weight goes through
`SemiringRelaxation`, which can also answer that it is undecided (§18.6). Both reuse `ShortestPath.cs`'s `IEdgeTopology`/`IEdges` contracts unchanged,
so neither is here for its Representation/Topology choice — what they settle is §15.3's naming
question, landing on a different answer for each file, and a failure-reporting distinction that
neither `ShortestPath.cs` nor `TopologicalSort` needs on its own.

| File | Axis | Why |
| --- | --- | --- |
| [`BellmanFord.cs`](DSAExperimentation/Algorithms/Graphs/ShortestPaths/BellmanFord.cs) | Operations | Single-source, negative-weight-tolerant relaxation with cycle detection; composes `IEdgeTopology`/`IEdges`, owns neither |
| [`AllPairsShortestPaths.cs`](DSAExperimentation/Algorithms/Graphs/ShortestPaths/AllPairsShortestPaths.cs), [`DenseDistanceMatrix.cs`](DSAExperimentation/Algorithms/Graphs/ShortestPaths/DenseDistanceMatrix.cs) | Operations | All-pairs refinement over a dense matrix; `DenseDistanceMatrix` builds the index map and the seeded starting matrix from the same contracts, and `AllPairsShortestPaths` refines it in place |

### 16.1 Same contracts, no shared engine — why `BellmanFord` isn't a third `ShortestPath` method

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#161-same-contracts-no-shared-engine--why-bellmanford-isnt-a-third-shortestpath-method).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#162-bellmanford-eponymous-where-153s-principle-runs-out-of-a-better-answer).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#163-allpairsshortestpathsfloydwarshall-except-the-method-isnt-eponymous-either).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#164-the-dense-matrix-is-operations-internal-scratch-state-not-a-second-representation).

`AllPairsShortestPaths` refines a `TWeight[,]` matrix that `DenseDistanceMatrix` seeds once from the
same `IEdgeTopology`/`IEdges` contracts `ShortestPath.cs` and `MinimumSpanningTree.cs` reuse (§5
step 5's same-domain-reuse allowance, unaffected by what happens to the data afterward). The matrix
never leaves the call and never competes for a place beside `IEdgeTopology`/`IEdges` as a second
Representation — the same bucket `ShortestPath`'s own `Heap` frontier and `TopologicalSort`'s
`inDegree` dictionary are in (§12.2): Operations-internal working state, not a caller-visible
contract. `DenseDistanceMatrix` is an internal helper of the walk, split out because building the
starting matrix shares no state with refining it.

### 16.5 The index map stays a plain `Dictionary`, not `KeyedDisjointSet`'s `HashMap`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#165-the-index-map-stays-a-plain-dictionary-not-keyeddisjointsets-hashmap).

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

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#166-the-maxvalue-sentinel-an-overflow-guard-inside-a-reserved-weight-outside).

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

## 20. Worked example: the queue family, configurations of one buffer

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#20-worked-example-the-queue-family-configurations-of-one-buffer).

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

