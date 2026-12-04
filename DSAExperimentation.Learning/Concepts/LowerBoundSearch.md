# Lower bound over a sorted array

The leftmost index at which a target could be inserted without disturbing a sorted array's order: the
first index whose element is not less than the target, or the array's length when every element is
less. It is the specialization of [monotone boundary search](MonotoneBoundarySearch.md) that fixes the
ordered sequence to a stored sorted array and the predicate to a single comparison. The library
implementation is `BinarySearch.LowerBound`.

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

### The kind of specialization

A parameter fixed - the predicate becomes "not before the target" and the ordered sequence becomes the
array's indices - and a representation chosen, a stored array in place of an integer interval.

### How each property is realized

By a static policy and the representation: the sequence is a struct type argument, the comparison is
inlined per element type, and the sort order is the caller's precondition on the stored array.

### The abstractions eliminated

The `IMonotonePredicate` rule abstraction and the two-bound integer interval; what remains is a
random-access sequence witness and a comparer.
