# Range aggregation

## Definition

Combine the elements of any contiguous part of a fixed-length sequence into one value, under an
operation that is associative and has an identity, by combining stored partial aggregates rather than
reading each element of the part. The library's contract is `IRangeQuery<Element>` - a sequence whose
inclusive range `[left, right]` yields one combined value - and its configurations are
`SegmentTree`, `FenwickTree`, `RangeFenwickTree`, `SparseTable` and `PrefixSums`, each storing a
different shape of partial aggregates over a different-strength algebra.

## Mathematical foundations

Let the elements be a sequence and let the operation be a monoid: associative, with an identity. The
combined value of a range is the fold of that range's elements in index order, written identity when
the range is empty. Associativity is what makes the fold independent of how the sequence is grouped,
and that is the whole license for a stored partial: a partial aggregate is the fold of the elements it
spans, and a range aggregate is the fold of the partials that partition it. Strengthening the algebra
strengthens what may be stored: with an inverse (a group) a range is an upper prefix total combined
with the inverse of the lower one, so no partial beyond the prefixes is needed; with idempotence
(`x * x = x`) two partials may overlap, so any range is covered by two power-of-two blocks. Changing
the stored shape changes what a query combines, never what it computes.

## Computational model

The objective is to answer - to minimize the work of each query and update on a sequence that does not
change shape. The state is the stored partial aggregates and the algebra's type. The transitions are a
query, which selects a set of stored partials whose spans partition the range and combines them in
index order, and an update, which changes one element and rebuilds the partials whose spans contain it.
The evaluation policy is the algebra's `Combine`, applied once per partial the query meets. Termination
is exhausted partials: the range is covered and the combined value is returned. Which selection a query
performs - O(log n) subtrees, O(log n) low-bit blocks, two overlapping power blocks, or two prefix
totals - is the configuration's, not the concept's.

## Preconditions

A range must lie inside the sequence and its left index must not exceed its right, which every
configuration checks and refuses with `ArgumentOutOfRangeException`. The algebra must keep the laws its
configuration states, which none of them checks: `SegmentTree` needs only a monoid; `FenwickTree`,
`PrefixSums` and `RangeFenwickTree` need inverses (the library states an abelian group, since a range
is a difference of two totals); `SparseTable` needs an idempotent monoid, since its two covering blocks
overlap. `FenwickTree`'s native update is `Add`, an increment of one element by a delta - a point
overwrite is expressed as the delta between old and new, not as a `Set`. `SparseTable` and
`PrefixSums` state no update at all: a caller that changes an element rebuilds them.

## Invariants

Every stored partial equals the fold of the elements its span covers, in index order. A query's
selected partials partition the range exactly once - except under `SparseTable`, where the two blocks
overlap in the middle and idempotence makes the duplicate harmless. After an update, every partial
whose span contains the changed element is recombined with the new value before the structure answers
again; `SegmentTree` and `FenwickTree` rebuild exactly the path from the element to the root, so every
other partial is untouched and still true. `PrefixSums` and `SparseTable` keep the invariant by
construction and have no update to re-establish it.

## Derivation

A linear scan answers a range by folding its elements: correct, O(length) per query, nothing stored.
Associativity permits a stronger move: store the fold of selected spans once and combine the few
stored values a range needs. Which spans to store is the design question. Store every power-of-two
block: a range is covered by two blocks when the algebra is idempotent, giving O(1) queries after
O(n log n) preparation, but no update is cheap because every block is eventually wrong. Store the
halves of a binary tree: any range is O(log n) subtrees, each update is one root-to-leaf path. Store
the low-bit block at each index: any range is O(log n) aligned blocks, each update O(log n) again,
with less memory. Store the prefixes alone: any range is a difference of two prefixes, O(1) queries,
but only with inverses - and without them a range cannot be recovered from the prefixes at all.

## General implementation

`IRangeQuery<Element>` states the query half alone - `Count` and `Query(left, right)` inclusive at
both ends - and each configuration states its own decomposition and algebra. `SegmentTree<Element,
TOperation>` builds the full binary tree of halves and answers by recursing into the halves the range
meets; its lazy configuration adds range updates over an update operation and an action. `FenwickTree`
stores, at each index, the fold of the low-bit block the index ends; a query walks downward from
`right + 1` meeting aligned blocks, and a range combines a prefix with the inverse of another. `SparseTable`
stores every power-of-two block and answers a range with the two largest blocks covering it from each
end. `PrefixSums` stores the Count + 1 running totals and answers a range as
`Combine(TotalBefore(right + 1), Invert(TotalBefore(left)))`. The element type is the caller's: a sum
of `int` that needs `long` is constructed over `Addition<long>`.

## Specialization axes

Three axes vary across the configurations. The stored shape: the nodes of a binary tree over halves,
the low-bit blocks behind the Fenwick walks, every power-of-two block, or the prefixes alone. The
algebra's strength: an associative monoid, an abelian group with inverses, or an idempotent monoid
whose overlaps are harmless - and the algebra's strength is exactly what the stored shape can recover.
The update support: none (rebuild), point updates, or range updates through an action. What stays fixed
is the contract's question - one combined value over one inclusive range - and the decomposition
invariant: the selected partials cover the range, so the answer is always the fold of partial folds.

## Failure conditions

A non-associative operation compiles and runs: the query's decomposition groups elements differently
from the range's fold, so it returns a confidently wrong value with no error. An operation without a
real inverse does the same under `FenwickTree`, `RangeFenwickTree` and `PrefixSums`, where the range
is computed as a difference of totals. A non-idempotent operation under `SparseTable` counts the
overlapped middle twice. An out-of-range or reversed range is refused by every configuration before it
answers. A point overwrite handed to `FenwickTree.Add` as if it were a delta silently corrupts every
block that contains the index; the caller converts the overwrite into the delta it actually applies.
`SparseTable` and `PrefixSums` do not answer after a change - the caller rebuilds them, and forgetting
to do so reads stale aggregates.

## Deviations

`PrefixSums.Totals` hands the Count + 1 running totals to `BinarySearch` as a sequence view, which is
the same totals used for an unrelated question - met by bisection - and is sorted only when every term
moves the total one way. `MatrixPrefixSums` is the two-dimensional configuration over a matrix, where
the difference of four totals answers a submatrix rather than two of an array. `RangeFenwickTree` is
the range-update configuration with point queries, over the direct product of the algebra with itself;
its `IIntegerModule` constraint is stronger than the query half needs, because it also states the
update half. `RollingHash` is a rolling window rather than a stored index, and is excluded: it answers
substring questions, not range aggregates of a fixed sequence.

## Complexity

For n elements asked q queries and u updates: `SegmentTree` builds in O(n) and answers queries and
point updates in O(log n) each, with O(n) nodes; `FenwickTree` builds by n additions in O(n log n),
and answers and updates in O(log n) with O(n) storage; `RangeFenwickTree` answers and updates a range
in O(log n); `SparseTable` builds in O(n log n), answers in O(1) and has no update, so its amortized
cost includes a rebuild; `PrefixSums` builds in O(n) and answers in O(1), and an update is a rebuild.
The query's combination count is what each shape minimizes: O(log n) subtree folds, O(log n) block
folds, exactly two power-block folds, or exactly two prefix folds.

## Interview derivation

The path from a statement to the configuration is four questions. What is combined, and is the
combination associative with an identity? Does the algebra have inverses - can a prefix contribution
be removed again? Is it idempotent - may two partials overlap? Does the sequence change between
queries, and if so by point or range? The answers fix the shape: a group and no changes gives prefix
totals at O(1) a query; an idempotent algebra and no changes gives a sparse table; changes with a
monoid give a segment tree; changes with a group and cheap memory give a Fenwick tree. State the
algebra's laws explicitly, refuse the range checks at the boundary, and name what a query actually
combines - the count is the complexity the derivation promised. The library's type parameters add
only the compile-time machinery that inlines `Combine` and `Invert`; a minimal interview solution
drops them and keeps the shape.

## Specialization: Tree fold to Range aggregation

### The guarantee added

The tree is fixed and full: a binary tree over the halves of a fixed-length sequence, every range of
more than one element split at its midpoint (`IBinarySplit`, the arena's `SegmentRangeSplit`). A
node's result is the monoid's combination of its two children's results alone, and a leaf's result is
its element. So a node's fold stays valid until an element beneath it changes, and it can be kept.

### The state and operations removed

Folding any subtree whose result is kept. A query settles every node inside its range with the stored
result and every node outside it with the identity, and folds only the nodes that straddle one of the
range's two ends (`BinaryCutFold`, which stops at what its algebra settles). A point update refolds
only the path above the changed leaf, every node off the path settling with what it stores. The price
is state the tree fold never keeps: one result per node, and with range updates one pending tag.

### The proof obligation

`TOperation` must be associative with an identity (`IMonoid`), and the stored results must be kept in
step: every update recombines each node on its path, or defers to the node's children through a tag
whose composition (`ComposeUpdate`) folds two pending updates into one. Neither is checked at run time.

### What fails when the guarantee is false

A combination that is not associative answers a query according to where the midpoints happen to fall,
so two queries over the same elements can disagree, silently. A node left out of a recombination
answers its whole range with a stale result, and every query that settles on it is wrong.

### The complexity changed

The tree fold answers one question in O(n) and keeps nothing. The segment tree pays O(n) once to build
and O(n) memory (an arena of 4n slots), and then answers a query or a point update in O(log n): at most
two nodes straddle a range's ends on each level. A range update is O(log n) amortized with tags.

### The specialization mechanism

A representation chosen - every node's fold stored in the arena - with a capability it makes possible:
the fold can stop at any node whose answer it already holds.

### How each property is realized

By static policy and by the representation. The monoid and the range action are struct type
arguments; what each operation settles is its own `IBinaryCutAlgebra`, a struct the fold is
instantiated over; the split is encoded in the arena's index arithmetic, so no node stores its
children.

### The abstractions eliminated

The children view and the fold's result stack: two children come back as a pair, and `Combine` takes
two values rather than a span, so a fold over the arena is two straight-line calls per node it descends
into.

### The replaced contract

A tree fold over the segment tree's witnesses computing one range's monoid combination: `SegmentTree`
answers it through `IRangeQuery.Query`, and a point update through `IPointAssignRangeQuery.Update`, where
the general fold would refold the whole range each time.

### The dimensions bound and left open

Bound: the topology, to the full binary midpoint tree over a fixed-length sequence, and the algebra's
shape, to a monoid combining two children. Left open: the element type, the monoid, and the range action
(none, or one with tags). Eliminated: the children view, the fold's result stack and the general
recursion, replaced by `BinaryCutFold`.

### The resource change

Every node's result is kept, about 4n of them in the arena, in exchange for O(log n) queries and updates
where a fold per query would cost O(n).

## Specialization: Maintained fold to Range aggregation

### The guarantee added

The graph is one complete binary tree over a fixed number of leaves, only leaves have a value of their own,
and only those values change. Every vertex has one parent, so a change goes up a single path.

### The state and operations removed

The rows, the parents by slot, the kept order and the schedule. A place in the array gives the parent and
the two children by arithmetic, and going up from a leaf is already children first. What stays is the one
result for each vertex and the combining of two of them.

### The proof obligation

Combining must be associative with an identity (`IMonoid`), so that a query may put together the results of
subtrees that no vertex of the tree stands for. The maintained fold asks for no such law, because it only
answers for vertices.

### What fails when the guarantee is false

An operation that is not associative still keeps each vertex right and gives wrong answers for ranges that
are not one vertex. An added element does not fit the array, and the tree is built again.

### The complexity changed

An update stays O(log n), without the heap that orders the stale vertices and without the comparison that
could end a change early. New is the query: a maintained fold answers for a vertex, a segment tree for any
range, in O(log n).

### The specialization mechanism

A representation chosen: the shape of the graph is encoded in the places of an array.

### How each property is realized

By the arithmetic of the places in `BottomUpSegmentTree`, and by the split in the arena of `SegmentTree`.
The monoid is a struct type argument in both.

### The abstractions eliminated

The editable graph with its order, the repair and the schedule as choices, and the settling of one vertex
as a call between them.

### The replaced contract

`IMaintainedFold.ResultAt` at the root after `Refresh` of a leaf: `Update` of that leaf and `Query` over
all of them give the same.

### The dimensions bound and left open

Bound: the graph, to a complete binary tree of fixed size, and the algebra, to a monoid over two children.
Left open: the element, the monoid, and in `SegmentTree` an action on ranges.

### The resource change

From results, rows, parents and places for each vertex to about two results for each element. The other
way round it is `KeepChildTree` that puts such a tree over the children of one vertex.
