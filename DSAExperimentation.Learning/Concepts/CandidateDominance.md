# Candidate dominance

## Definition

Keep only the candidates that can still answer a later query. Among candidates arriving in order,
an arriving candidate that is at least as extreme as a resident - and younger, so it stays in any
window at least as long - rules the resident out for good; the resident is dropped and the front of
what remains is the current extremum. A fixed-width sliding window's maximum or minimum is the
library's `MonotonicDeque` over an order witness, with `MaxWindowOrder` and `MinWindowOrder` as the
orders it closes over; a window bounded by the distance between its extrema is `MinMaxWindow`,
which keeps both fronts together.

## Mathematical foundations

For a total order on keys, call an arriving key `a` dominate a resident `r` when `a` is at least as
extreme as `r` (for the maximum, `a >= r`). Every resident still in the deque is older than every
arriving key, so a window that contains `r` also contains `a` for at least as long. If `a` is at
least as extreme, then any window in which `r` would answer has `a` in it too, and `a` answers:
`r` can never be the extremum again. Dropping `r` is therefore sound, and the keys that remain form a
sequence monotone in extremeness in arrival order, whose front is the extremum of all live entries.
A tie is dominated deliberately: among equal extrema the newest stays in the window longest, which
is why the witness's comparison is inclusive.

## Computational model

The objective is to find - the extremum of the current window - once per step of a stream, not to
sort the stream. The state is a deque of (position, key) entries. The transitions are a push, which
pops dominated entries from the back while the arriving key dominates them and then appends the
arriving entry, and an eviction, which drops front entries whose position has fallen out of the
window. The evaluation policy is the order witness's dominance comparison against the back. The
front of the deque is the window's extremum - the oldest live entry in a key-monotone sequence - and
reading it is a peek. Termination is per operation: both the push's back pops and the eviction's
front pops remove each entry at most once over the whole stream, so a sweep is amortized O(1) per
step even though one push can pop many entries.

## Preconditions

Positions must be pushed in non-decreasing order. That is what makes the front the oldest live entry
and lets an eviction stop at the first position still inside the window; the library states it as a
caller's precondition and never checks it. The keys must be totally ordered by the witness's
comparison: the dominance rule is a total order's, and a partial order (a candidate better in one
dimension and worse in another) is not expressible as this one front. The witness must include ties
in dominance, or the deque can hold several equal extrema and report an older one; the library's two
orders are inclusive, and a "keep ties" order would be a third witness. The window's bound must be a
position - a fixed width's index or a value's coordinate - that the caller advances with the window.

## Invariants

The stored keys are monotone in extremeness from back to front: each push pops the entries the
arriving key dominates, so no two stored keys are out of order. Every stored position lies inside
the current window after the eviction that precedes a query, so the front is a live candidate. The
front is the extremum of every live entry, because the evicted entries were each dominated by a
key that is still stored or by one that dominated it in turn - dominance is transitive, and the
front is where the chain ends. Each entry is appended once and popped at most once, from either
end, which is the amortized-cost invariant. In `MinMaxWindow` both deques receive every push and
every eviction, so they are empty together and report one window's two extrema.

## Derivation

A window's extremum can be rescanned per step: O(k) per query for a width-k window, O(nk) for the
stream. The rescans repeat work because the same candidate answers many consecutive windows; the
deque exists to reuse that. Observation: a candidate that is not the extremum now may become it
later only if every more-extreme candidate leaves the window first; a candidate an arriving key
dominates can never become it at all, because the dominating key is newer. So the deque keeps, in
arrival order, exactly the candidates that are not dominated by any later arrival - a monotone
sequence - and the extremum is its front. Eviction is the window moving past the front. Two such
deques, one per order, answer a window whose width is bounded by the distance between its extrema,
because that distance is a function of both.

## General implementation

`MonotonicDeque<Key, TOrder>` holds (position, key) entries in an unbounded `CircularBuffer`,
so both ends are O(1). `Push` compares the arriving key with the back through the order witness and
pops while the arriving key dominates, then appends. `EvictBefore(firstPosition)` pops the front
while its position is below the bound. `TryPeekFront` and `TryPopFront` read and remove the
extremum. The witness, `IWindowOrder<Key>`, is a static-abstract topology contract: the order is a
type argument, so the dominance comparison is inlined per key type and the deque has no branch on
which extremum it tracks. `MinMaxWindow<Key>` is a readonly struct over two deques, one under each
order, reporting keys alone - it exists for callers that compare the two fronts. The key beside its
position is stored rather than read back from the stream, so keys computed as the sweep goes
(`dp[i]`, `y - x`, a prefix difference) are covered.

## Specialization axes

The order is the family's one closed axis: the maximum order and the minimum order are the two
witnesses, and any other key of a total order is a projection of one of them rather than a new order.
On top of it vary the number of extrema kept - one front, or both fronts for a window bounded by
their distance - and the window's bound, a fixed width's position or a value's coordinate. What
stays fixed is the dominance rule, the monotone-sequence invariant and the amortized cost: each
candidate enters once and leaves at most once.

## Failure conditions

Positions pushed out of order break the eviction: the front may hold a position still inside the
window while a later entry has already slid out, or the eviction may stop early and leave a stale
front, and the deque silently reports a wrong extremum. Using the wrong order witness mirrors the
values. A partial order disguised as a total one - a key that is a projection, losing a dimension
that mattered - silently drops candidates that were not dominated in the caller's intended sense. A
caller that reads a key after its entry has been popped reads nothing; the deque's absence form
returns false rather than a default. A sweep that forgets to evict before querying reports an
extremum from outside the window, which is the case the window's bound exists to prevent.

## Deviations

The monotonic stack that solutions hand-write for next-greater-element is this concept with the
eviction removed: no window bound, so the front's pop order records the dominators, and the stack
holds the candidates until a larger one arrives. The Pareto frontier is the review's other family
member: under a partial order there is no single front and no one dominating candidate, so the
library keeps a set instead of a sequence - `ParetoFrontier` over an `IParetoOrder` witness, where a
candidate is refused when a resident dominates or equals it and, when admitted, removes every
resident it dominates; removal does not resurrect, so it serves insertion streams and skylines. A sliding maximum answered by
a heap is an alternative derivation - O(log n) per step instead of amortized O(1) - that avoids the
monotone invariant but cannot answer the paired-extrema window as cheaply. `MinMaxWindow` reports
keys alone because its callers only compare the two fronts; a caller that needs positions keeps a
`MonotonicDeque` of its own.

## Complexity

For a stream of n keys and a window of width k: `MonotonicDeque` costs amortized O(1) per push and
per eviction, because each entry is appended once and popped from one end at most once over the
sweep, and O(k) memory. `MinMaxWindow` doubles the constant, not the bound - every step reaches both
deques. A whole window sweep is O(n). The rescan reference costs O(k) per query and O(nk) per sweep,
which is the work the dominance rule removes; the heap alternative costs O(log k) per step and
O(k) memory.

## Interview derivation

The path from a statement to the concept is three questions. Is the query an extremum over the
current window rather than over the whole stream? Do candidates arrive in an order - indices,
positions - that the window's bound can compare? Is the comparison a total order, or does the
question keep candidates that trade dimensions? The answers fix the structure: a monotonic deque
when the order is total and the window is a position range, two deques when the window is bounded by
its extrema, a Pareto set when the order is partial. Say the dominance rule aloud - newer and at
least as extreme, ties included - and the two sentences that follow, why a dominated candidate can
never answer again and why each candidate enters and leaves once, are the invariant and the
amortized cost an interviewer is asking for. The library's witness type adds only the compile-time
machinery that inlines the comparison; a minimal solution keeps the same deque.
