# Lower bound over a sorted array

The leftmost index at which a target could be inserted without disturbing a sorted array's order: the
first index whose element is not less than the target, or the array's length when every element is
less. It is the specialization of [monotone boundary search](MonotoneBoundarySearch.md) that fixes the
ordered sequence to a stored sorted array and the predicate to a single comparison. The library
implementation is `BinarySearch.LowerBound`.

## Definition

The leftmost index of a stored array at which a target could be inserted without disturbing the
array's ascending order - the first index whose element is not less than the target, or the array's
length when every element is less. It is separately a boundary: the array's indices are the ordered
domain and the comparison against the target is the monotone predicate, fixed once instead of left
to the caller.

## Mathematical foundations

Let the array be sorted ascending under a comparer and let `P(i)` be `compare(a[i], target) >= 0`.
Because the array is sorted, `P` is monotone: if it holds at `i` it holds at every `j > i`, by the
order's transitivity. Its boundary is the least index whose element is not less than the target,
which is exactly where the target can be inserted to keep the order - the lower bound. Ties collect
there: with duplicates, the boundary is the first occurrence. Flipping the comparison to
`compare(a[i], target) > 0` gives the upper bound, one past the run of equals, so two boundaries
delimit the run.

## Computational model

The objective is to find - the boundary index - not to return an element. The state is one half-open
window `[first, pastLast)` of indices the search has not ruled out. The transition probes the
midpoint `mid = first + (pastLast - first) / 2`, compares `a[mid]` with the target, and moves
`pastLast` to `mid` when the element is not less or `first` past `mid` otherwise. The evaluation
policy is one comparison per probe. Termination is the empty window, and `first` is then the
boundary - the array's length when every element is smaller.

## Preconditions

The array must be sorted ascending under the comparer handed to the search, the caller's unchecked
law in the same shape as any sortedness precondition; an unsorted array returns a confident, wrong
index. The sequence witness must answer `Get` in O(1): a witness whose access is linear makes the
search O(n log n) while looking logarithmic. The comparer must be a total order consistent between
whatever sorted the array and the search - a culture-aware comparer used on ordinal input, or the
reverse, bisects an order the array does not have.

## Invariants

Every index below `first` holds an element less than the target, and every index at or above
`pastLast` holds one not less; the boundary, if the array holds any element not less, therefore lies
inside the window. The invariant holds vacuously over the full array and is renewed after each probe
by the array's order: a rule that holds at `mid` makes everything above it hold, and one that fails
makes everything below fail. The window strictly shrinks every probe, so the loop terminates.

## Derivation

A linear scan compares in order until the first element not less than the target: correct, O(n)
comparisons. The array's order makes that scan's predicate monotone, so a single comparison at the
midpoint rules out an entire half, and bisecting the surviving half spends O(log n) comparisons while
keeping the boundary. The lower bound is this bisection with `a[i] >= target`; the upper bound is it
with `a[i] > target`; the two together answer "where would the target go" and "which run of equals
starts and ends where". The midpoint is computed as `first + (pastLast - first) / 2` so no sum
overflows.

## General implementation

`BinarySearch.LowerBound` walks a half-open window over an `IRandomAccessSequence<T>` witness,
returns `low` - the array's length for an all-smaller array - and leaves duplicates' first index as
the answer. `UpperBound` is the same walk with "not after the target" as the test, and `Find` is the
same overflow-safe midpoint in a closed window for exact membership. The sequence witness is a struct
type parameter, so each stored representation's `Get` inlines into the loop, and the comparer is the
caller's `IComparer<T>`, the same total order the sort used.

## Specialization axes

Three axes. Which boundary: the lower bound, the upper bound, or exact membership, each a comparison
choice over one walk. The stored representation: whichever random-access witness the caller holds,
since the search reads through the contract and never the array itself. The comparer: the order the
array was sorted under, which the answer is only meaningful against. What stays fixed is the
half-open window, the overflow-safe midpoint and the O(log n) comparison count.

## Failure conditions

An unsorted array silently returns a wrong insertion point or the array's length for a target that is
present. A comparer mismatched with the sort's order bisects an order the data does not have, with the
same silent wrongness. A witness with linear `Get` turns the logarithmic count into a quadratic-looking
cost while the comparison count stays logarithmic. A caller reading `Length` from a sequence being
mutated during the search reads a boundary for a different array.

## Deviations

`MonotonePredicateSearch` is the same bisection with the domain left to the caller - an integer
interval and a computed rule - which is what an answer search over generated candidates needs. A
linear scan in a solution is the reference arm the boundary slice benchmarks against the library, and
a hash set answers membership in expected O(1) without answering order at all. The two problems of
the boundary slice that search a stored array - Search Insert Position and Find First and Last
Position - reduce here through the library or through their own scans.

## Complexity

With `n` stored elements, a lower or upper bound costs O(log n) comparisons and O(1) auxiliary state,
one random-access read and one comparison per probe; exact membership is the same. Sorting, if the
caller has not, is the O(n log n) cost the search assumes away.

## Interview derivation

The path from a statement to the concept is four questions. Is the input a stored, random-access,
sorted sequence? Is the comparison a total order known to the caller? Which boundary is wanted - the
first place the target fits, the last, or the run of equals? How should an all-smaller array report?
The answers fix one half-open bisection with an overflow-safe midpoint and the chosen comparison. Say
why the predicate is monotone - the array's order - and that the answer is an index, not an element;
those two sentences are the interview's argument.

## Specialization: Monotone boundary search to Lower bound over a sorted array

### The guarantee added

The searched sequence is stored and sorted, so the rule "the element at the midpoint is not less than
the target" is monotone by the array's order rather than by an argument the caller supplies.

### The state and operations removed

The probe no longer calls a predicate: it reads an element and compares it, so the caller's
`IMonotonePredicate` rule and the two-bound integer interval both leave. The search reads a random-access
sequence witness and a comparer in their place.

### The proof obligation

The array must be sorted ascending by the comparer used: for all `i < j`, `compare(Get(i), Get(j))` is
at most zero. `BinarySearch` states this as a precondition and never checks it.

### What fails when the guarantee is false

The rule stops being monotone, so a bisection can discard the half that holds the answer. The result is
then a wrong insertion point, or the array's length when the target is in fact present.

### The complexity changed

Both searches probe O(log n) candidates: the lower bound compares two stored elements per probe, the
predicate search calls the caller's rule per probe. The count is the same; the probe's work changes
from a virtual call into a comparison the witness inlines.

### The specialization mechanism

A parameter fixed - the predicate becomes "not before the target" and the ordered sequence becomes the
array's indices - and a representation chosen, a stored array in place of an integer interval.

### How each property is realized

By a static policy and the representation: the sequence is a struct type argument, the comparison is
inlined per element type, and the sort order is the caller's precondition on the stored array.

### The abstractions eliminated

The `IMonotonePredicate` rule abstraction and the two-bound integer interval; what remains is a
random-access sequence witness and a comparer.

### The replaced contract

The monotone boundary search over an integer interval: where the predicate is "the element at the probe
is not less than the target" over a sorted array, the lower bound answers the same boundary.

### The dimensions bound and left open

Bound: the predicate, to a comparison with the target, and the domain, to a stored array's indices. Left
open: the sequence witness, the comparer and the element type. Eliminated: the predicate abstraction and
the two-bound integer interval.

### The resource change

No predicate call per probe - an element read and a comparison instead - and no change in the O(log n)
probes or the O(1) auxiliary state.

## Specialization: Ordered set to Lower bound over a sorted array

### The guarantee added

The set stops changing once it is built, so its sorted order can be laid out once in a contiguous array and
every later question asked of that array.

### The state and operations removed

Insert and delete, and whatever a dynamic realization keeps to support them - in the library's search
trees the nodes, their two links each and the balance field (height, priority or colour), and every
rotation; what remains is one array and the bisection.

### The proof obligation

The array must hold exactly the set's values in the set's order, which an in-order walk of a valid search
tree produces, and every search must use the comparer the set was ordered under.

### What fails when the guarantee is false

A value inserted after the array is built is missing from every answer, and one deleted is still reported;
an insertion into the array itself costs O(n) shifts, the cost the tree existed to avoid.

### The complexity changed

A question stays O(log n) comparisons, but the build becomes one O(n) walk where the tree's was
O(n log n) insertions, and updates are no longer supported at all.

### The specialization mechanism

A guarantee added - no updates after construction - that lets the representation change, from a dynamic
realization (the library's linked balanced trees) to an implicit sorted sequence.

### How each property is realized

By construction: the in-order walk realizes the order once, and the bisection's half-open window and
overflow-safe midpoint realize the search; no balance scheme or comparer object is needed beyond the one
comparison per probe.

### The abstractions eliminated

The removable and order-statistic contracts and, from the search-tree realizations, the node type, the
balance scheme and its rotations; what remains is a random-access sequence and the comparison.

### The replaced contract

`IOrderedSet`'s membership and its lower-bound reading over a set that no longer changes - not the
removable contract, whose deletions the array cannot answer cheaply.

### The dimensions bound and left open

Bound: mutability, to none; the representation, to a sorted array. Left open: the comparer and the
element type. Eliminated: the balance scheme, the node layout and the augmentation.

### The resource change

From the search trees' n nodes with two links and a balance field each to n contiguous values; no
allocation per value. The
closest-nodes experiment measures a flattened tree bisected per query against a rescan per query; the
per-query tree descent it lacks is the arm the measurement round adds.
