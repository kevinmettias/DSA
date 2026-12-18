# Answer search over an integer range

The smallest candidate in an integer interval at which a computed rule - a feasibility test that is
false below some point and true from there on - first holds, or one past the interval when it holds
for none. It is the specialization of [monotone boundary search](MonotoneBoundarySearch.md) that fixes
the ordered sequence to an integer interval and the predicate to a feasibility test computed for each
candidate. The library implementation is `MonotonePredicateSearch.FirstTrue`.

## Definition

The smallest candidate in an integer interval at which a rule computed for each candidate first
holds, the rule being false below that point and true from there on - or one past the interval when
it holds for none. The domain is named by two integers and the predicate is the caller's
`IMonotonePredicate`; the library's walk is `MonotonePredicateSearch.FirstTrue`, with `LastTrue` as
its mirror.

## Mathematical foundations

An integer interval is totally ordered and finite, so a predicate that changes value at most once,
from false to true, has a well-defined least true candidate: the true set is a final segment and the
answer is its least element. When the segment is empty the walk answers `high + 1`, one past the
domain. `LastTrue` seeks the first failing candidate and steps back, which under the mirrored
predicate is the same search. Composing the rule with an algorithm - a feasibility test that itself
sums or greps the input - keeps the mathematics identical and changes only what one probe costs.

## Computational model

The objective is to find - the boundary - over candidates no sequence stores. The state is the
half-open integer window `[first, pastLast)`. The transition probes `mid = first + (pastLast - first)
/ 2` and asks the rule; a satisfied rule moves `pastLast` down, a failing one moves `first` up past
`mid`. The evaluation policy is one rule call per probe, where the rule is the caller's
`IsSatisfiedBy`. Termination is the empty window; `first` is the boundary, and `FirstTrue` answers
`high + 1` when no candidate in the interval holds.

## Preconditions

The rule must be monotone - false then true - the caller's unchecked law; a non-monotone rule
returns a confident, wrong candidate. The range must be representable in the integer type: `high`
below the type's maximum so `high + 1` can report "none", `low` at most `high + 1`, and the width
inside the type; `MonotonePredicateSearch` validates these and refuses a range that cannot hold its
own answer. A caller whose range reaches the type's maximum states it in a wider type - First Bad
Version uses `long` because `n` may be `int.MaxValue`.

## Invariants

Every candidate below `first` fails the rule and every candidate at or above `pastLast` satisfies
it, so the boundary - if the interval holds one - always lies inside the window. The invariant holds
vacuously at the full interval and is renewed by monotonicity after each probe: a satisfied `mid`
makes everything above it satisfied, a failing one makes everything below fail. The window strictly
shrinks, so the loop terminates with `first` equal to the least candidate not excluded.

## Derivation

A linear scan evaluates the rule in candidate order until the first success: O(n) probes, correct
under monotonicity. Monotonicity licenses the halving: a probe that holds rules out every larger
candidate as the first true one, and a probe that fails rules out every smaller one. Bisecting spends
O(log W) probes over W candidates. The domain's representation is irrelevant to the search - only
"compute a midpoint and ask" is needed - so an integer interval and a computed rule are enough, and
an expensive rule simply makes each probe costlier without changing the count.

## General implementation

`MonotonePredicateSearch.FirstTrue` right-opens the window as `[low, high + 1)`, keeps `first` and
`pastLast`, probes the overflow-safe midpoint and returns `first`. `LastTrue` is the mirror walk
seeking the first failing candidate and stepping back one. Both are generic over the integer type
and the rule type - a struct `IMonotonePredicate<Integer>` - so each integer width and each rule
compile into their own loop with the rule call inlined, and every midpoint is
`first + (pastLast - first) / 2`.

## Specialization axes

Two axes. The rule's source: a comparison computed from the input, or a feasibility test that is
itself an algorithm over the input - Koko Eating Bananas sums a division per candidate, Capacity To
Ship accumulates a greedy load, Split Array Largest Sum runs a greedy split - which changes a probe's
cost, never the search. The integer width: `int` when the bound fits, `long` when it does not, each
closing its own copy of the walk. What stays fixed is the half-open window, the midpoint and the
"none" answer one past the top.

## Failure conditions

A rule that is not monotone returns a wrong boundary with no error: the bisection can discard the half
that holds it. A range the integer type cannot hold is refused rather than wrapped - `high` at the
maximum, a `low` above `high + 1`, or a width that overflows all throw. An empty interval (`low >
high`) is legal and answers `high + 1`, so a caller treating "no candidate" as impossible misreads
the contract. Computing the midpoint as `(low + high) / 2` overflows a large range; the library's form
cannot.

## Deviations

The stored-sequence specialization is the lower bound over a sorted array, where the rule is one
comparison and the domain a witness. A linear scan in a solution is the reference arm for the same
problems. Sqrt(x)'s Newton iteration computes the same boundary without bisection - a mathematical
alternative written as its own strategy - and is discussed with the general concept. The three
feasibility problems evaluate a pass per probe, which is the computed-rule variation at its natural
cost rather than a departure.

## Complexity

For W candidates, the walk makes O(log W) probes - O(log n) over `n` array elements or O(log(max
pile)) over a numeric range - with O(1) auxiliary state. A probe costs one rule evaluation: a
comparison, a sum over the input, or a greedy pass, so the composed cases cost O(n log (range)) and
the comparison cases O(log n).

## Interview derivation

The path from a statement to the concept is four questions. Is there a candidate set with an order
and a yes/no rule on it? Is the rule monotone - false for every candidate below some point and true
from there, or the reverse? Can one test at a midpoint rule out a whole half? Does the range fit the
integer type, including one past the top? The answers fix the interval, the rule and the half-open
bisection with its "none" answer. Say the monotonicity assumption aloud and that the answer is a
boundary rather than a found element; those sentences are the interview's proof sketch.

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

### The specialization mechanism

A representation chosen - an integer interval and a computed rule in place of a stored sorted array -
which widens the domain from a stored sequence to any feasibility question a caller can pose.

### How each property is realized

By a static policy: the rule is a struct type argument whose call inlines, and the integer type is a
type argument so `int` and `long` each close their own copy. Monotonicity is the caller's precondition,
stated in prose and never encoded.

### The abstractions eliminated

The stored sorted sequence, its random-access witness, its indexing and its comparer; what remains is
two integer bounds and a rule.

### The replaced contract

The monotone boundary search over a stored sorted sequence: where no sequence is stored, the answer search
finds the same boundary of a monotone feasibility rule over an integer interval.

### The dimensions bound and left open

Bound: the domain, to an integer interval given by its two bounds. Left open: the feasibility rule, the
caller's monotone predicate. Eliminated: the stored sequence, its random-access witness, its indexing and
its comparer.

### The resource change

No storage at all - the sequence is never materialized - and O(log(range)) rule evaluations, each as
costly as the caller's rule.
