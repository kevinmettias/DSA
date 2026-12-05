# Sliding-window maintenance

## Definition

Sweep one sequence with a window held between two edges, advancing the right edge on every item and
the left edge only when the window's condition forces it, and answer from the windows the sweep
settled on: the longest feasible one, the shortest, or how many exist. The condition is a caller's -
all values distinct, at most k distinct, a sum within a limit - and the library states the sweeps as
`SlidingWindowSearch.Longest`, `Shortest` and `Count` over `SlidingWindowSteps`, which bundles a
mutable window state with its add, remove and feasibility test.

## Mathematical foundations

The sweeps rest on a monotonicity law that differs by question. For the longest window and the count,
feasibility must be preserved by shrinking: every subwindow of a feasible window is feasible, as "all
distinct", "at most k distinct" and "a sum at most a limit" satisfy. For the shortest window the law
is the opposite - feasibility preserved by growing, as "a sum at least a target" satisfies over
positive items - because that sweep advances the left edge while the window is feasible and must know
that no infeasible window it skipped becomes feasible at a later right. Under either law, the feasible
left edges for one right form a contiguous run, which is what lets one monotone left edge serve every
right: once the window at a left is infeasible (or feasible, for the shortest), no smaller left can
be reconsidered.

## Computational model

The objective is to find - a window's bounds, or how many windows exist - not to list the windows.
The state is the caller's mutable summary of the window's contents and the two edges. The transitions
are the right edge's advance (one item added), and the left edge's advance repeated until the window
is feasible (longest, count) or infeasible (shortest), each removal exactly undoing one add. The
evaluation policy is the caller's feasibility test and, for the longest and shortest forms, the
window's length. Termination is the sequence's end; every item enters the window once and leaves it
at most once, so the sweep takes O(n) window steps whatever the condition costs per step.

## Preconditions

The feasibility condition must satisfy the monotonicity law its sweep states; neither the library nor
the caller checks it, the same unchecked-precondition shape as a sorted sequence for binary search.
`RemoveLeft` must exactly undo `AddRight` for the same item, or the state drifts from the window's
contents with no error. The caller's state must be a reference the steps mutate: the bundled state is
passed through the steps by reference, and a struct state would be copied apart from the caller's.
An empty sequence is legal and reports no window; a window's bounds are only meaningful when the
result's `Found` is true.

## Invariants

The window between the edges is always the caller's state: `AddRight` has been applied once for every
item at or left of the right edge and not removed, and `RemoveLeft` once for every item left of the
left edge. The left edge never decreases, so no window is examined twice. For the longest and count
forms, the window after the shrink is feasible and the one just before it - one item larger - was
infeasible; under shrinking-preserves-feasibility that makes it the largest feasible window ending at
that right. For the shortest form, the last window recorded at a right is feasible and the next shrink
made it infeasible, making it the smallest feasible window ending there under the opposite law.

## Derivation

Trying every window costs O(n^2) feasibility tests. The reuse is that the feasible left edges for a
right form a contiguous run, so one monotone left edge can carry every right: advancing it is never
undone, and each item is added and removed once. Which way to advance it follows from the question.
To find the longest feasible window, grow the right edge and shrink only while the window is
infeasible, so the window is the longest feasible ending at that right; take the best. To find the
shortest, shrink while the window is feasible, recording each, so the last window before infeasibility
is the shortest ending there. To count, note that after the longest form's shrink the window [left,
right] is feasible and every larger left's window is feasible too under the same law, so the right
contributes right - left + 1 windows.

## General implementation

`SlidingWindowSearch.Longest` adds the arriving item, removes from the left while the window is
infeasible, and keeps the longest feasible window. `Shortest` adds, then records and removes while the
window is feasible, keeping the shortest recorded. `Count` adds, removes while infeasible, then adds
`right - left + 1` - the run of feasible lefts under the shrinking-preserves law. `SlidingWindowSteps`
carries the caller's state and the three delegates as `BacktrackingSteps` carries a backtracking
search's, and `SlidingWindowResult` reports the bounds or none, its `Length` reading zero when no
window was feasible. The state's contents are unconstrained - a count map for the distinct
conditions, an integer for the sum conditions - so one engine serves every window question the caller
can state.

## Specialization axes

Three axes. The question: the longest feasible window, the shortest, or the count - each with its own
monotonicity law and sweep. The condition: a window's contents summarized by a set, a count map, a
sum, or any caller state under an add/remove pair. The direction of the law: shrinking preserves
feasibility for the longest and counting forms, growing preserves it for the shortest. What stays fixed
is the two-edge sweep, the once-in-once-out cost and the result shape; a condition violating the
stated law silently returns a wrong window or count.

## Failure conditions

A condition that violates its sweep's law returns a wrong answer with no error: a "sum at least a
target" condition used with `Longest` (which needs shrinking to preserve feasibility) is not monotone
in the required direction, so a feasible window may be cut away and the reported window is short; the
same condition with positive items is correct under `Shortest`. A `RemoveLeft` that does not exactly
undo its `AddRight` corrupts the state silently. A struct window state is copied into the steps and
the caller never sees the mutations. Reading the result's bounds without `Found` reads a default
window. A condition whose feasibility test throws on an empty window is called only between the
edges, but a caller's add ordering assumption - adding before removing in one step - is respected by
every sweep.

## Deviations

`MonotoneBoundarySearch` is the family's other search: a predicate on a single ordered domain,
bisected, rather than a window over a sequence; binary search and the window sweep share the
boundary-maintenance idea but not a body. A sliding window's extremum, maintained with dominance
rather than a feasibility test, is `CandidateDominance`'s monotone deque - a different question about
the same window (its maximum, not its validity). The two-pointer techniques that do not keep a
window's contents - merging from both ends, partitioning - are sweeps without state and are not
variations here. A fixed-width window's extremum is the candidate-dominance family's
`PairedExtrema` form when both ends are needed.

## Complexity

With `n` items and `c` the caller's cost of one add or remove plus the feasibility test, each item
enters once and leaves at most once, so every sweep costs O(n (c + 1)) - linear in the sequence for
constant-time state operations - and O(1) library memory beyond the caller's state. The enumeration
reference costs O(n^2) feasibility tests. The longest and shortest forms hold one window's state at a
time; the count form accumulates a long and compares nothing.

## Interview derivation

The path from a statement to the concept is four questions. Does the question range over contiguous
parts of one sequence, not a subsequence? Is the window's validity monotone in its size or contents,
in the direction the question needs - adding items can never repair an invalid window, or can never
break a valid one? Can a window's summary - distinct set, count map, sum - be updated in constant
amortized work as items enter and leave? Is the answer the longest, the shortest, or the number of
windows? The answers fix the sweep: two edges, a monotone left, and the shrink direction that turns
the law into the answer. Say the law aloud and the direction it must hold in; that sentence is the
proof an interviewer is asking for, and the library adds only the delegates that let one loop carry
any window's state.
