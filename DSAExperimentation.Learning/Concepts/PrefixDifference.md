# Prefix difference

The range aggregate answered as a difference of two prefix totals: with inverses, the fold of
`[left, right]` is the fold of `[0, right]` combined with the inverse of the fold of `[0, left)`.
It is the specialization of [range aggregation](RangeAggregation.md) that fixes the algebra to a group
and the stored shape to the prefixes alone. The library implementation is `PrefixSums`.

## Definition

The range aggregate of a fixed sequence answered as a difference of two stored prefix totals: with
inverses, the fold of `[left, right]` is the fold of `[0, right]` combined with the inverse of the
fold of `[0, left)`. `PrefixSums` builds the Count + 1 running totals once - `TotalBefore(0)` is the
identity - and answers any inclusive range in O(1), with no tree and no decomposition.

## Mathematical foundations

A group has an identity, associativity, and an inverse for every element. Write `T(k)` for the fold of
the first `k` values. The identity `T(right + 1) = T(left) * fold(left..right)` holds by association
- the whole prefix splits at `left` - and combining both sides with `Invert(T(left))` gives the range
as `T(right + 1) * Invert(T(left))`. The inverse is what makes a prefix total removable; without one,
a range cannot be recovered from prefixes at all, which is exactly why this specialization's algebra
is stronger than range aggregation's monoid.

## Computational model

The objective is to answer - one combined value per inclusive range - with the sequence fixed at
construction. The state is the `Count + 1` running totals and the algebra's type. The transitions
are: build, one combination per element; query, one inversion of the lower total and one combination
with the upper total. The evaluation policy is the algebra's `Combine` and `Invert`, inlined per
element type. Termination is immediate - a query is two reads, an inversion and a combination - and
there is no update: a change to the sequence is a rebuild.

## Preconditions

The operation must be a group, stated as `IAbelianGroup<Element>`: associative with an identity and a
true inverse, and commutative for the library's stated form. The library does not check it; an
operation without a real inverse compiles and returns a wrong range for every `left` above zero. The
sequence is fixed at construction, so a caller that changes an element rebuilds the totals. The
element type is the caller's choice of overflow range - an `int` sum that needs `long` is constructed
over `Addition<long>` before the totals are built.

## Invariants

`_totals[end]` equals the fold of the first `end` values, and the totals array holds exactly Count + 1
entries, so `TotalBefore(0)` is the identity and `TotalBefore(Count)` the whole sequence. A query's
answer is the fold of the inclusive range because it is the whole prefix with the lower prefix's
contribution undone, which associativity and the inverse's law together license. No update
re-establishes anything, because none exists; the array is immutable after construction.

## Derivation

The direct range answer folds the range's elements: O(length) per query. Storing partials is the
range-aggregation premise; the group's inverse makes the prefixes enough - no tree, no block
decomposition - because any prefix contribution can be undone. One running pass builds every total,
and a query is the upper total combined with the lower's inversion. The price is the update: a tree
configuration rebuilds a path in O(log n), while prefixes rebuild the whole tail, and a range update
through an action has no prefix form at all.

## General implementation

`PrefixSums<Element, TOperation>` builds the Count + 1 totals in one pass in its constructor;
`TotalBefore(end)` answers the prefix fold - the exclusive end is what the name says, so the
off-by-one a hand-written `prefix[i + 1]` loop hides is read at the call site - and `Query(left,
right)` answers the inclusive range as `Combine(TotalBefore(right + 1), Invert(TotalBefore(left)))`.
`Totals` hands the running totals to `BinarySearch` as a sequence view, sorted when every term moves
the total one way - the prefix-array idiom the solutions wrote by hand, named once.

## Specialization axes

The algebra: any abelian group the caller instantiates - `Addition` and `BitwiseXor` ship - with the
element width chosen for overflow, not by the structure. The view: the totals themselves are exposed
for a caller that wants monotonic prefix search, otherwise the range query is the whole surface. The
shape: `MatrixPrefixSums` is the two-dimensional configuration, where four totals answer a submatrix.
What stays fixed is the prefix storage, the O(1) query and the absence of an update.

## Failure conditions

An operation without a real inverse returns a wrong range silently for every nontrivial left bound,
including the common mistake of reaching for a commutative monoid whose "inverse" only looks like
one. A range outside the sequence, or one whose left exceeds its right, is refused with
`ArgumentOutOfRangeException`; a `TotalBefore` end outside `[0, Count]` likewise. Sums that overflow
the element type wrap or throw by the type's own rules, which is why the caller widens before
construction. A sequence changed after construction keeps answering the old totals, a caller's
sequencing error.

## Deviations

`FenwickTree` is the same range query when the sequence changes: it stores low-bit-aligned block
aggregates, pays O(log n) per query and update, and needs only an abelian group as well.
`SegmentTree` answers the same ranges under a monoid, with no inverse, by combining O(log n)
subtree folds. `SparseTable` trades O(n log n) preparation for O(1) queries when the algebra is
idempotent. The prefix difference exists in the solutions as dozens of hand-written `prefix[i + 1] =
prefix[i] + nums[i]` arrays; this type is that idiom, stated once and tested.

## Complexity

Building costs O(n) combinations and O(n) storage; a range query is O(1) - two reads, one inversion,
one combination - and a prefix query the same. A point update is a rebuild, O(n), and a range update
has no prefix form. For `n` elements and `q` queries with no changes, the total is O(n + q), which is
the workload this configuration is for.

## Interview derivation

The path from a statement to the concept is four questions. Is the sequence fixed while many ranges
are asked? Is the combined operation associative with an identity - and does it have an inverse for
every element? Is the answer a difference of prefixes, or does it need a tree because the operation
has no inverse? Does the element width hold the sums? Fixed and invertible fix the prefix totals: one
build pass, and each range as the upper total combined with the inverted lower. Say why the inverse
is what makes a prefix removable and name the overflow widening as the caller's choice; those
sentences are the argument, and the library adds only the generic algebra and the named "before"
boundary.

## Specialization: Range aggregation to Prefix difference

### The guarantee added

Every range is answered in one inversion and one combination, from two stored totals, with no
decomposition of the range and no path into any tree.

### The state and operations removed

The tree of partial aggregates leaves: what remains is one running total per prefix, Count + 1 of
them, built by one combination per element. The query's selection of O(log n) partials and the update
path that rebuilt them both leave as well, because there is no update: the sequence is fixed at
construction, and a change is a rebuild.

### The proof obligation

The operation must be a group: associative, with an identity, and with an inverse for every element,
which the library states as `IAbelianGroup`. The proof is one equation - the fold of `[left, right]`
combined with the fold of `[0, left)` equals the fold of `[0, right + 1]` - and it holds precisely
because the inverse undoes the prefix contribution. The library does not check it.

### What fails when the guarantee is false

An operation with no real inverse still compiles and runs: `Combine(TotalBefore(right + 1),
Invert(TotalBefore(left)))` returns a value that is neither the range's fold nor any other derived
quantity, silently, for every range whose left index is not zero. The build itself is correct; only
the answers are wrong.

### The complexity changed

The tree configurations answer a query in O(log n) combinations; the prefix totals answer it in one
inversion and one combination, O(1), after an O(n) build. The price is on the other side: a point
update, O(log n) in the tree configurations, is an O(n) rebuild here, and range updates through an
action have no prefix form at all.

### The specialization mechanism

An algebra strengthened from a monoid to a group, and a representation fixed to the running totals -
a parameter fixed and a representation chosen, in the same sense as the boundary family's lower
bound.

### How each property is realized

By the static algebra type: `PrefixSums<Element, TOperation>` constrains `TOperation` to
`IAbelianGroup<Element>`, so the combinations and the inversion are static calls the JIT inlines, and
the totals array is typed by the caller's choice of element - `Addition<long>` where `Addition<int>`
would overflow. `TotalBefore(0)` is the identity, and the contract refuses an end outside `[0, Count]`.

### The abstractions eliminated

The tree, its node shape, and the query's decomposition; what remains is the algebra, the totals
array, and the two indexes a range names.

### The replaced contract

`IRangeQuery` over a sequence that never changes: `PrefixSums` answers every range the segment tree, the
Fenwick tree or the sparse table answers for a fixed sequence, under an abelian group.

### The dimensions bound and left open

Bound: the algebra, strengthened from a monoid to an abelian group, and the workload, to no updates.
Left open: the element type and the group. Eliminated: the tree, its decomposition of a range, and the
update path.

### The resource change

Count + 1 running totals in place of a tree's partial aggregates, a linear build, and an O(1) query - an
inversion and a combination - at the cost of all updates.
