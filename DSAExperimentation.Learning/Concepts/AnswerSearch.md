# Answer search over an integer range

The smallest candidate in an integer interval at which a computed rule - a feasibility test that is
false below some point and true from there on - first holds, or one past the interval when it holds
for none. It is the specialization of [monotone boundary search](MonotoneBoundarySearch.md) that fixes
the ordered sequence to an integer interval and the predicate to a feasibility test computed for each
candidate. The library implementation is `MonotonePredicateSearch.FirstTrue`.

## Specialization: Monotone boundary search to Answer search over an integer range

### The guarantee added

No storage is guaranteed: the sequence is not stored at all, only its two integer bounds. What the
specialization adds is the caller's obligation that the feasibility rule is monotone across the
interval, which is what lets a bisection discard half of it.

### The state and operations removed

The stored sequence, its random-access witness, its indexing and its comparer all leave. A probe
computes a candidate from the two bounds and calls the rule on it; nothing is read from memory.

### The proof obligation

Feasibility must be monotone over the interval: false for every candidate below the boundary and true
for every candidate from it on, for `FirstTrue`. The search states this law through
`IMonotonePredicate` and never checks it.

### What fails when the guarantee is false

A feasibility rule that is not monotone lets the bisection discard the half that holds the boundary, so
the returned candidate is not the smallest feasible one - the answer the caller reads as optimal is
wrong while looking like an ordinary boundary.

### The complexity changed

Both formulations probe O(log(width)) candidates over a range of width `width`: the answer search
evaluates the rule on each candidate, the lower bound compares two elements per candidate. The search
counts match; the lower bound additionally needs O(n) storage the answer search does not.

### The kind of specialization

A representation chosen - an integer interval and a computed rule in place of a stored sorted array -
which widens the domain from a stored sequence to any feasibility question a caller can pose.

### How each property is realized

By a static policy: the rule is a struct type argument whose call inlines, and the integer type is a
type argument so `int` and `long` each close their own copy. Monotonicity is the caller's precondition,
stated in prose and never encoded.

### The abstractions eliminated

The stored sorted sequence, its random-access witness, its indexing and its comparer; what remains is
two integer bounds and a rule.
