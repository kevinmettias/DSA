# Shortest-path relaxation

## Definition

Frontier exploration over edges that carry a cost, where each state carries the least cost found to
it so far and an expansion tightens its successors' costs whenever a cheaper approach is found. The
frontier is a priority queue whose key is that cost - or, for A*, the cost plus an estimate of what
remains - so the state expanded next is the cheapest. The first time a state leaves the frontier,
its cost is final when every edge weight is non-negative and the estimate is consistent. The
library's engine is `ShortestPath`: `Dijkstra` is the zero-heuristic configuration and `AStar` takes
a heuristic and an optional target.

## Mathematical foundations

Let `d(v)` be the least cost of a path from the source to `v`, and let `dist(v)` be the least cost
found so far. A relaxation of edge `(u, w, v)` sets `dist(v)` to `min(dist(v), dist(u) + w)`, so
`dist(v)` is always the cost of some real path - an upper bound on `d(v)`. Dijkstra's correctness
rests on non-negative weights: suppose `u` is the unsettled state with the least key. Every path to
`u` goes through some unsettled state `x` first, with `dist(x) >= key(u)`; the prefix to `x` already
costs at least `d(x)`, and the remaining edge weights are non-negative, so no such path is cheaper
than `key(u)`. Hence `key(u) == d(u)` and settling it is safe. A* replaces the key with `f(v) = g(v)
+ h(v)` where `g` is the accumulated cost and `h` estimates the rest; a consistent heuristic -
`h(u) <= w + h(v)` on every edge and `h(target) = 0` - makes `f` non-decreasing along any path, so
the same settle-once argument holds without reopening settled states. ZeroHeuristic is the special
case whose keys are real distances, which is exactly Dijkstra.

## Computational model

The objective is to minimize - to find the least cost from the source to every reachable state, or
to one target. The state is a distance map, a settled set, and a priority frontier of candidates; a caller that
needs the path rather than its length asks for a predecessor map, the vertex each state was last
relaxed from, and `ShortestPath.Path` walks that map back into the chain from source to target.
The transition pops the least key; if the state is settled the entry is stale and is skipped,
otherwise the state is settled and each outgoing edge is relaxed, inserting a candidate whenever it
improves a known cost. The evaluation policy is the edge weight added to the popped state's cost,
plus the heuristic's estimate for A*'s key. Termination is an empty frontier when exploring
everything, or the target's settlement when a target is named. The priority queue has no
decrease-key, so a relaxed state is pushed again and its stale entries are skipped on pop.

## Preconditions

Every edge weight must be non-negative. The engine does not check it: with a negative edge, a state
already settled can still have a cheaper path through the edge, and the search returns a confidently
wrong distance. A* additionally needs its heuristic consistent - not merely admissible - because the
engine settles a state once and never reopens it; the library's `IPathHeuristic` states consistency,
and every heuristic in the codebase is consistent. The weight type must be a numeric type that
supports comparison and addition without overflow, and the topology must be able to enumerate each
state's outgoing edges with their weights. A named target must be a state of the space; a target
never reached leaves the exploration completing every reachable state instead.

## Invariants

`dist(v)` for every reachable state is the cost of an actual path, so it is never below the true
distance, and each relaxation only ever lowers it to another path's cost. The settled set holds
exactly the states whose cost is final, and a settled state is never relaxed again to a lower cost
when the weights are non-negative. The frontier holds candidates, possibly several per state; only
the least key is popped, and a stale entry is recognized by its state already being settled. When a
permissive-weight configuration is composed, the frontier's order is the only thing that changes -
the relaxation invariant is the same.

## Derivation

Unit-weight frontier exploration computes least edge counts because a queue expands states in
non-decreasing distance. Give edges costs and a queue no longer orders states by distance; the fix is
to let the frontier be ordered by the accumulated cost itself, which is a priority queue. A state's
first discovery is then not necessarily its cheapest, so discovery alone cannot mark it settled:
the state must be allowed back into the frontier when a cheaper approach is found, which is the
relaxation. With non-negative weights, a state popped at the least key cannot be improved later, so
settling once is safe and the duplicate frontier entries are harmless. A* is the same derivation with
one more observation: the order that matters is the order of complete-path estimates, so adding a
consistent estimate to every key preserves the settle-once argument while directing the search
toward the target.

## General implementation

`ShortestPath` is one `Explore` core: it seeds the frontier with the source at cost zero, then
repeats - pop the least entry, settle the state, relax its outgoing edges - until the frontier is
empty or the target settles. `Traverse` and `RelaxNeighbors` carry the loop; `SearchState` bundles
the queue, the distance map and the settled set. The heuristic is a struct type parameter with a
`ZeroHeuristic` configuration, so Dijkstra is the same code with a different instantiation, not a
separate algorithm. The frontier is any `IPriorityQueue` ordered by `ByPriorityOrder`, so the
binary `Heap` is the default and a d-ary heap or another witness composes in unchanged. The
weighted adjacency arrives as an `IEdgeTopology` value, so a weighted topology that carries its
context reaches the same body, and grid searches with per-cell mechanics use
`GridEarliestArrival` instead.

## Specialization axes

Three axes vary. The heuristic: zero for Dijkstra, a geometric estimate - Manhattan for a grid,
Chebyshev for eight-way movement, Hamming for a letter space - for A*. The target: none, exploring
every reachable state's distance, or one state to stop at, which turns the full distance map into a
single answer. The frontier's representation: the binary heap, a d-ary heap with fewer levels and
more comparisons per sift, or any other priority-queue witness. What stays fixed is the relaxation,
the settle-once rule and the non-negativity precondition; the variations change how much of the space
is opened before the answer is known, never which answer is correct.

## Failure conditions

A negative edge weight returns a wrong distance silently; a graph with negative edges and no
negative cycle needs an iterative alternative, not this engine. An inconsistent heuristic - one whose
estimate can overstep the edge weight plus the next estimate - can make a state settle at a
non-optimal distance; an admissible but inconsistent heuristic is not enough, because the engine
never reopens a settled state. A weight type that overflows turns a larger cost into a smaller one
and silently reorders the frontier. A distance map read after the search contains only reachable
states; a caller that treats an absent entry as zero reads a different question's answer. A target
that is never reached leaves the search exploring everything - correct, but not what a caller
asking only about the target intended to pay.

## Deviations

`GridEarliestArrival` computes cell arrival as a function of the step and the clock rather than of a
static edge weight, so it performs its own relaxation instead of calling `ShortestPath`.
`BellmanFord` is the alternative for graphs with negative edges: it relaxes every edge in passes
rather than expanding a frontier in key order, which is why it needs no non-negativity and pays a
worse bound. `AllPairsShortestPaths` runs the search from every source when the graph is sparse, or
a dense distance matrix algorithm when it is not, so the frontier's cost is multiplied by the number
of sources. The zero-heuristic configuration is not a departure: it is the specialization record's
base case.

## Complexity

With `V` reachable states and `E` outgoing edges, the binary-heap configuration costs
O((V + E) log V) time - one push per relaxation and one pop per frontier entry - and O(V + E) memory
in the worst case, since a state may sit in the frontier more than once. A d-ary heap keeps the same
bound with a different constant. A* never exceeds that bound and explores fewer states when the
estimate is informative, but its worst case is the same. The distance addition costs one numeric
operation per relaxation; the heuristic one estimate per push. The returned-map configurations pay
O(V) memory for the map regardless of the frontier.

## Interview derivation

The path from a statement to the concept is four questions. Do the edges carry a cost, or is every
step equal? Are the costs non-negative? Is one target asked for, or every state's distance? Is a
lower-bound estimate of what remains available - and is it consistent? The answers fix the loop:
priority frontier keyed by accumulated cost (or cost plus estimate), relaxation on each expanded
state's edges, settle-once with stale entries skipped, and a target to stop at when one is asked
for. State the precondition - non-negative weights, and consistency when a heuristic directs the
search - and the exchange argument for why the first pop is final; those two statements are the
proof an interviewer is listening for. The library's engine adds only the type-parameter machinery
that specializes the loop to the topology and inlines the weight operations.

## Specialization: Frontier exploration to Shortest-path relaxation

### The guarantee added

Edges carry costs and each state carries the least cost found to it so far. With non-negative
weights, a state's first removal from the frontier has its final least cost; A* keeps that guarantee
when its estimate is consistent. The frontier's key is the accumulated cost, or the cost plus the
estimate for A*.

### The state and operations removed

The caller-chosen frontier discipline of plain exploration is fixed to least-key order, and
discovery-on-insert marking leaves: a state settled at its least cost is never revisited, a state
whose cost is lowered is pushed again, and stale entries are skipped when they pop. The distance
map, settled set and relaxation step replace the boolean visited guard and the arbitrary queue or
stack order.

### The proof obligation

Every edge weight must be non-negative, and an A* estimate must be consistent: `h(u) <= w + h(v)`
for every edge and `h(target) = 0`. The weight type must compare and add without overflow, and the
topology must enumerate each state's outgoing edges with their weights. `ShortestPath` states these
preconditions and never checks them.

### What fails when the guarantee is false

A negative edge can improve a state already settled, so the returned distance is confidently wrong;
an admissible but inconsistent estimate can settle a state at a non-optimal cost because the engine
never reopens it; an overflow makes a larger cost look smaller and reorders the frontier. A target
that is never reached completes the whole reachable search instead of stopping early.

### The complexity changed

Plain exploration costs O(V + E) with O(1) frontier operations and O(V) memory for the frontier and
guard. The weighted search with a binary heap costs O((V + E) log V) time, O(E) frontier entries in
the worst case because relaxed states are re-pushed rather than decreased, and O(V) memory for the
distance map and settled set. A* has the same worst-case bound and explores fewer states when its
estimate is informative.

### The specialization mechanism

A capability added - weighted edges and the relaxation and settle-once steps - with a parameter
fixed: the frontier's policy becomes least accumulated cost (plus an estimate), and the guard
becomes a settled set beside the distance map.

### How each property is realized

At run time for the relaxation and stale-entry checks; by a static policy for the weight and
heuristic types and the priority order; non-negativity and consistency stay the caller's
precondition, never checked. The zero heuristic realizes Dijkstra as the same engine, and a named
target stops the exploration when that state settles.

### The abstractions eliminated

The arbitrary frontier-order parameter over unit edges, the boolean discovery-on-insert guard, and
any decrease-key operation: the settled set and distance map carry finality, and duplicate frontier
entries are skipped instead.

### The replaced contract

Frontier exploration over a unit-weight relation, which answers reachability and discovery order:
the weighted refinement answers least cost from the source to every reachable state, or to one
target, by relaxing edges whose weights are non-negative; Dijkstra is the zero-heuristic
configuration and A* the consistent-heuristic one.

### The dimensions bound and left open

Bound: the frontier's policy to least key, the guard to a distance map with a settled set, and the
relation to weighted edges. Left open: the weighted topology and vertex identity, the weight type,
the priority-queue implementation, the heuristic and whether a target stops the search. Eliminated:
the arbitrary frontier order and discovery-on-insert marking.

### The resource change

The distance map and settled set add O(V) state beyond the guard; the frontier can hold O(E)
entries because relaxation re-pushes rather than decreases; each frontier operation costs O(log V)
instead of O(1). A* can save states explored, and the predecessor map for a path adds O(V).

## Specialization: Memoized recurrence to Shortest-path relaxation

### The guarantee added

None - this is an alternative implementation, not a refinement. Both compute the same optimum
over a state space: the least cost from a source over a weighted transition graph, or the same
optimum as a state's result built from its sub-states' results by a recurrence. Neither concept's
guarantee implies the other's; the caller chooses by the space's shape.

### The state and operations removed

Nothing common is removed: the alternatives keep different working state. The recurrence keeps a
memo cache keyed by state and evaluates sub-states on demand through a call stack; the weighted
search keeps a distance map, a settled set and a priority frontier and relaxes edges when a state
settles. Neither replaces the other's machinery.

### The proof obligation

The recurrence needs optimal substructure, overlapping subproblems and a well-founded acyclic
sub-state dependency graph. The weighted search needs non-negative edge weights (and a consistent
estimate for A*), a finite reachable graph and addition without overflow across its weight type.
The two obligations are different; satisfying one does not satisfy the other.

### What fails when the guarantee is false

A cyclic recurrence overflows the forward recursion, where the weighted search can settle a graph
with cycles when its weights are non-negative. A negative edge breaks the settle-once guarantee of
Dijkstra while an acyclic recurrence over the same optimization may still be well-founded; an
overflowing weight type silently reorders the frontier, and a non-total recurrence returns its
result type's default. Choosing an alternative whose precondition the space lacks gives a confident
wrong answer or a stack overflow.

### The complexity changed

The recurrence costs O(S · W) time for S reached states and W work per state, with O(S) cache space
(dictionary or dense range) and O(depth) call stack, reaching only demand-driven states. The
weighted search with a binary heap costs O((V + E) log V) over the reachable graph's V states and E
edges, with O(V) distance and settled state and up to O(E) frontier entries; A* explores fewer
states with an informative consistent estimate. The recurrence pays no per-edge priority-queue cost;
the search handles cycles and weighted edges the recurrence's dependency form does not state.

### The specialization mechanism

An alternative reduction of one optimization: dynamic programming over a state's sub-state
dependencies, evaluated once per state by a memoized engine, versus best-first relaxation over
weighted transitions from a source, settling each state once. Neither is built on the other; they
share the state-space optimization concept and not code.

### How each property is realized

The recurrence realizes once-per-state by a runtime dictionary or dense array cache with static
type parameters for state and result, its acyclicity a caller precondition; the weighted search
realizes settle-once by the settled set and the key order of a static heap type, its
non-negativity a caller precondition and its graph reached through a successors value with weights.

### The abstractions eliminated

Nothing common is eliminated because the two are alternatives; each avoids the other's machinery.
The recurrence avoids an explicit weighted graph, priority frontier and settled set; the weighted
search avoids a sub-state recurrence object and a memo cache keyed by state. Whichever is chosen,
the other's auxiliary structures are absent.

### The replaced contract

Memoized recurrence answers a start state's result over its sub-state dependency graph; shortest
path relaxation answers the least cost to each reachable state, or to one target, over non-negative
weighted edges. Where one optimization can be stated both ways - a state's optimum as a recurrence
or as the cost of the best path - the two answer the same optimum, and neither contract replaces
the other.

### The dimensions bound and left open

Bound: none - the record states an alternative implementation, so all dimensions remain the
implementations' own. Left open: how the state space is presented (sub-state recurrence or
weighted adjacency), the state and weight types, the cache's representation, the priority queue,
the heuristic and whether a target stops the search. Eliminated: each alternative's own machinery
from the other.

### The resource change

The recurrence allocates O(S) cache entries and O(depth) recursion frames with no edge or frontier
storage; the weighted search allocates O(V) distance and settled storage plus a frontier of up to
O(E) entries and no memo of sub-state results. The choice trades recursion and memo for a priority
frontier and distance map over the same optimization.
