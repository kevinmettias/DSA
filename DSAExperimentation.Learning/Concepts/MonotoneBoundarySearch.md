# Monotone boundary search

## Definition

Find the first candidate at which a condition that is false on an initial segment and true on the
rest flips from false to true, over a domain that has an order. "First" is well defined on an ordered
set: the answer is the least candidate the condition holds for, or one past the domain when it holds
for none. The domain may be an array read through its indices, a range of integers named only by its
two ends, or any candidate set a caller can enumerate by a midpoint. The library's two forms are
`BinarySearch.LowerBound`, over a stored random-access sequence, and `MonotonePredicateSearch.FirstTrue`,
over an integer interval and a caller-supplied rule.

## Mathematical foundations

Let the domain be totally ordered and let `P` be a predicate that changes value at most once, from
false to true. The set `{x : P(x)}` is then a final segment - upward closed - and its least element
is the boundary the search returns; `FirstTrue` answers `high + 1` when that segment is empty. For a
sequence `a` sorted ascending under a comparer, the predicate `P(i) = (a[i] >= target)` is monotone:
if `a[i] >= target` then `a[j] >= target` for every `j > i`, by transitivity of the order. Its
boundary is the least index whose element is not less than the target, which is exactly the lower
bound - the position at which the target can be inserted without disturbing the order. The lower
bound over a stored sequence and the first true of a monotone predicate are therefore two
formulations of one computation, which ARCHITECTURE 21.4 records as an equivalence. Bisection needs
no more than monotonicity: `P(mid)` true puts the boundary at or below `mid` (every candidate above
is true, but the least true one is not above), and `P(mid)` false puts it strictly above.

## Computational model

The objective is to find - specifically, to minimize a feasible candidate - not to count or
enumerate. The state is one interval `[first, pastLast)` of candidates the search has not ruled out.
The transition is a probe at the midpoint `mid = first + (pastLast - first) / 2`: a rule that holds
moves `pastLast` down to `mid`, and a rule that fails moves `first` up to `mid + 1`. The evaluation
policy is one rule evaluation per probe, where the rule is a stored-element comparison for the lower
bound and the caller's `IMonotonePredicate.IsSatisfiedBy` for the answer search. Termination is the
empty interval `first == pastLast`; the value of `first` then is the boundary, or for `FirstTrue`
with no true candidate, `high + 1`.

## Preconditions

The domain is totally ordered and the predicate is monotone on it: false then true for `FirstTrue`
and the mirror image for `LastTrue`. Neither library form checks this; both state it as a caller's
precondition. `BinarySearch` additionally needs a random-access sequence - `Get` in O(1), since a
witness with O(n) `Get` would silently cost O(n log n) - sorted ascending by the comparer it is
handed. `MonotonePredicateSearch` needs the range representable in its integer type: `high` below the
type's maximum so that `high + 1` can report "no candidate holds", `low` at most `high + 1`, and the
width `high - low + 1` inside the type. A caller whose range reaches the type's maximum states it in
a wider type; First Bad Version uses `long` because LeetCode's `n` may be `int.MaxValue`.

## Invariants

The structural invariant is the input's, not a type's here: a sorted sequence stays sorted while it
is searched, and the library only reads it. The algorithmic invariant is the one bisection
maintains: every candidate below `first` fails the rule, and every candidate at or above `pastLast`
satisfies it, so the boundary, if any, always lies inside `[first, pastLast)`. It holds vacuously at
the full initial range and is renewed after each probe by monotonicity: `P(mid)` true makes
everything at or above `mid` true, and `P(mid)` false makes everything at or below `mid` false. The
loop stops only when the interval is empty, at which point `first` is the least candidate not
excluded - the boundary.

## Derivation

A linear scan tests candidates in order until the first success; it is correct precisely because the
predicate is monotone, and it costs O(n) rule evaluations. Monotonicity makes a stronger move
possible: one evaluation at a midpoint rules out an entire half. If the rule holds at `mid`, no
candidate above it can be the first true one; if it fails, every candidate below fails with it.
Bisecting the surviving half spends O(log n) probes and still keeps a boundary whenever one existed.
The lower bound is this search with the predicate fixed to `a[i] >= target`; the answer search is it
with the predicate left to the caller and the stored sequence replaced by an integer interval.
Composing a feasibility test that is itself an algorithm - LC 410's greedy split - is the same search
again with a more expensive probe.

## General implementation

`BinarySearch.LowerBound` walks a half-open index window `[0, Length)`: it computes
`mid = low + (high - low) / 2`, compares `sequence.Get(mid)` with the target, and moves `low` past an
element that is before the target or `high` down to one that is not, returning `low`. An all-smaller
sequence therefore yields `Length`, and a run of duplicates yields its first index.
`UpperBound` is the same walk with "not after the target" as its test, and `Find` is the same
overflow-safe midpoint in a closed window. `MonotonePredicateSearch.FirstTrue` right-opens the window
as `[low, high + 1)`, keeps `first` and `pastLast`, and probes `first + (pastLast - first) / 2`;
`LastTrue` is the same walk seeking the first failing candidate and stepping back one. Both classes
are generic over a struct type parameter - the sequence witness, or the `IMonotonePredicate<Integer>`
rule - so each closing type is its own JIT instantiation and the comparison or rule call is direct
and inlinable, with no delegate or interface dispatch. `MonotonePredicateSearch` is generic over the
integer type as well, so `int` and `long` ranges each close their own copy, and every midpoint is
computed as `first + (pastLast - first) / 2` so it cannot overflow.

## Specialization axes

Three things vary across the applications, and each changes what a probe costs. The first is the
representation of the ordered domain: a stored sequence read through a random-access witness, an
integer interval named only by its two bounds, or a derived range such as the capacities or limits a
feasibility question is posed over. The second is the predicate: a comparison against a stored
element, a rule computed from the input for each candidate, or a rule that is itself an algorithm run
per candidate. The third is the integer width: `int` when the candidate bound fits, `long` when it
does not. What stays fixed is the bisection and its invariant; the specialization records on the page
state what each fixing removes from the general form.

## Failure conditions

A predicate that is not monotone returns a confident, wrong boundary instead of an error: the
bisection can discard the half that holds the true boundary, and no later probe recovers it. An
unsorted sequence handed to a lower bound fails the same way, since its predicate is monotone only
under the order. A range the integer type cannot hold is refused rather than wrapped:
`MonotonePredicateSearch` validates that `high` is below the type's maximum, that `low` is no more
than `high + 1`, and that the width fits, and throws `ArgumentOutOfRangeException` otherwise. An
empty interval (`low > high`) is legal and answers `high + 1` for `FirstTrue`, so a caller treating
"no candidate" as impossible is misreading the contract, not the search. Computing a midpoint as
`(low + high) / 2` would overflow a large `int` range; both library forms use
`low + (high - low) / 2` instead.

## Deviations

Several applications reach the same boundary without bisecting it, and their reduction is by the
question rather than by the algorithm. Sqrt(x)'s Newton iteration starts at an upper guess and
replaces it by the average of the guess and the quotient; the AM-GM inequality makes the guess fall
to the floor of the root and stop there, so it computes the same floor boundary with no candidate
interval halved. It is a mathematical alternative, written as its own strategy rather than as a
`MonotonePredicateSearch`. Find First and Last Position runs the search twice - once for the lower
bound and once for the upper, whose predicate is "element greater than the target" - so two monotone
boundaries delimit one run of equals. First Bad Version models LeetCode's oracle as a threshold
rather than a live judge and states its range in `long`; both are representation limits, not
mathematical ones. The three feasibility problems evaluate a linear pass per probe, which is the
computed-feasibility variation's cost rather than a departure from the structure, and the composed
one evaluates a greedy split inside the probe.

## Complexity

The general cost is O(log W) rule evaluations for a domain of W candidates - O(log n) probes over n
array elements - with O(1) auxiliary state, where one evaluation costs one comparison in the lower
bound and one run of the caller's rule in the answer search. Under the slice problems' constraints:
Search Insert Position searches `n <= 10^4` elements and Find First and Last Position `n <= 10^5`,
each in O(log n) comparisons with O(1) extra, their linear-scan references taking O(n) comparisons;
Sqrt(x) probes at most `min(x, 46341) + 1` candidates of `x <= 2^31 - 1`, so O(log 46342) steps, each
one multiplication of a candidate widened to `long`, and its Newton reference is not a bisection and
is not held to that probe count; First Bad Version asks its oracle O(log n) times for
`1 <= n <= 2^31 - 1`; Koko Eating Bananas costs O(n log(max pile)) - O(log(max pile)) probes, each
summing ceil(pile / speed) over O(n) piles - for `n <= 10^4` and `piles[i] <= 10^9`; Capacity To
Ship costs O(n log(sum)) with one O(n) greedy load per probe for `n <= 5 * 10^4` and
`weights[i] <= 500`; Split Array Largest Sum costs O(n log(sum)) with one O(n) greedy split per probe
for `n <= 1000` and `nums[i] <= 10^6`.

## Interview derivation

The path from a statement to the concept is three questions. Is there a candidate set with an order
and a yes/no condition on it? Is the condition monotone - false for every candidate below some point
and true from there on, or the reverse? Can one test at a midpoint rule out a whole half? When all
three hold, name the range's two ends and the rule, bisect the half-open interval, and return the
meeting point; the boundary, not a found element, is the answer. State the range explicitly,
including the "none holds" answer one past the top, compute `low + (high - low) / 2` to avoid
overflow, and say why monotonicity is the assumption the loop rests on. A stored sorted array is the
special case where the rule is one comparison, so the same shape answers both "where does this
belong" and "what is the least feasible value"; the library form adds only the type-parameter
machinery a compiler needs to inline the rule, which a minimal interview solution drops.
