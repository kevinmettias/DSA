# Frontier exploration

## Definition

Reach every state of a space, once, from a source, following a successors relation, by holding
discovered-but-unexpanded states in a frontier and expanding one state at a time. The frontier's
order is the policy: a queue explores in layers, a stack follows one path, a priority queue expands
the least key first. When the relation may revisit a state - a graph rather than a tree - a visited
guard keeps each state expanded once. The library states it as the walkers
`BreadthFirstTraversal`, `DepthFirstTraversal` and `DepthFirstSearch` over a closed topology or an
open successor relation, and as `ShortestPath`, the same loop over a priority frontier.

## Mathematical foundations

Let `R` be the least set containing the source and closed under the successors relation; exploration
computes exactly `R`. Without a visited guard on a cyclic relation the loop never ends; with it,
each state leaves the frontier at most once and every reachable state leaves exactly once. The
frontier discipline determines what discovery order means. With a queue, a state's discovery layer is
its least number of edges from the source, by induction on layers: every state at distance `d` is
discovered from a state at distance `d - 1` before any state at distance `d + 1` is expanded. With a
stack, discovery and finish times nest or separate exactly as recursion's do, so a postorder of the
exploration is a reverse topological order of the relation restricted to what it reaches. With a
priority queue whose keys never decrease along a path, the first removal of a state carries its
least key.

## Computational model

The objective is to reach - to visit every state reachable from the source, in the order the policy
names, not to count or optimize. The state is the frontier and the visited guard (the guard absent
when the topology promises a tree). The transition removes the frontier's next state by the policy,
reports it, and expands its successors, marking each unvisited successor and inserting it. The
evaluation policy is the frontier comparison - none for a queue or a stack, the key's order for a
priority queue - and an optional stop check: the reduce orders carry an algebra's `StopsEarly`, and
the weighted search stops when it settles a target. Termination is an empty frontier or a satisfied
stop check.

## Preconditions

The reachable set must be finite. `DepthFirstSearch` states it as a caller's law - successors must
produce a finite reachable set from the start - because an infinite one with no cycle has nothing
for the visited guard to catch, and the walk runs forever. A tree walk's tier must be a tree: the
`ITreeTopology` gate is what lets `BreadthFirstTraversal.Walk` omit the visited guard, so a caller
that lies to the compiler about acyclicity gets a walk that expands shared descendants repeatedly,
not an error. The priority frontier additionally needs its keys to be final on first removal:
non-negative edge weights for the weighted search, which the engine never checks. The successors
relation must be closed for a topology walk and may be an arbitrary function for the open walkers,
which are the same distinction the graph contracts draw.

## Invariants

The visited guard holds exactly the states already expanded, and a state enters the frontier only
when it is unvisited, so no state is expanded twice. On the tree tier the guard is absent and the
invariant is the topology's: a tree's unique ancestry means a state is reached from one predecessor
only. The frontier invariant is the policy's: its contents are discovered states not yet expanded,
and its order is the only thing the variation changes. In the weighted search a third invariant
holds: every unsettled state's key is an upper bound on its true distance, achieved by some path the
exploration has already found, and each relaxation lowers a key only to another valid upper bound.

## Derivation

A recursive walk over the successors visits a state, recurses into each successor, and stops at the
visited guard - the recursion's call stack is the frontier, and its discipline is depth order. The
recursion makes the frontier implicit; writing it explicitly is the move that generalizes the loop,
because the discipline then becomes a parameter. Swap the call stack for a queue and the walk
completes layers; swap it for a priority queue and the walk expands least keys. Each swap keeps the
same loop - remove, report, expand, mark - and changes only which discovered state is next. The
visited guard enters when the relation can revisit: recursion over a tree needs none, recursion over
a graph would loop, and marking on insertion is what makes the explicit loop safe.

## General implementation

`BreadthFirstTraversal` and `DepthFirstTraversal` walk a graph's adjacency through the closed
topology tiers. Their tree entry points are gated on `ITreeTopology` and keep no guard; their graph
entry points are the only path into a cyclic or shared topology and always track a visited set. The
walk is expressed as a reduce whose state is the caller's hook, so the same loop serves reporting,
collecting and early stopping through the reduce orders `BreadthFirstReduceOrder` and
`DepthFirstReduceOrder`. `DepthFirstSearch` walks an open successor function - a chess-move
generator, a lattice - with an explicit stack and an unconditional visited guard, because it never
receives a promise stronger than "arbitrary function". `ShortestPath` runs the same loop over a
priority frontier, deriving the queue's next state from accumulated distance and an optional
heuristic. The frontier itself is any configuration of the data structures' endpoint contracts: the
queue of a `CircularBuffer`, the stack of a `DynamicArray`, the `Heap` or a d-ary heap.

## Specialization axes

Three axes vary across the applications. The frontier's representation: a queue, a stack or a
priority queue, which is exactly the variation list. The relation's tier: a closed graph, DAG or tree
topology that the compiler gates, an open successor function, or the weighted adjacency of the
shortest-path engine. The guard: none on a trusted tree, a tracked set on a graph or open relation,
and in the weighted search a settled set beside the distance map. A fourth axis is the stop policy:
explore everything reachable, or stop at a target or at a first state satisfying a rule, which the
reduce algebra's `StopsEarly` and the weighted search's optional target express. What stays fixed is
the loop and the two invariants - each state expanded once, and the frontier holding exactly the
discovered-but-unexpanded states.

## Failure conditions

An infinite reachable set without a cycle makes the walk run forever, with no error: the guard never
fills and no stop check fires. A graph walked through the tree tier expands shared descendants
repeatedly and may never terminate on a cycle, because the tier gate trusted the caller. An
iterative walk that marks a state visited when it is pushed, rather than when it is expanded, closes
its own cheapest re-entry; the weighted engine therefore marks on settlement and lets a relaxed
state be pushed again, skipping the stale frontier entries when they pop - correctness is kept at
the cost of duplicate frontier entries. A priority frontier whose keys can decrease - negative edge
weights - returns confidently wrong distances. A stop check that does not match the loop's reporting
order stops at the wrong state; the reduce orders make the stop check a property of the algebra so
the pairing cannot drift silently.

## Deviations

`GridEarliestArrival` performs its own relaxation over a grid's cell mechanics rather than calling
`ShortestPath`, because the arrival time is a per-cell function of the step and the clock, not a
static edge weight. `DepthFirstSearch` is a walker rather than a `DepthFirstTraversal` because its
relation is open and has no topology tier to gate. `BreadthFirstReduceOrder` and
`DepthFirstReduceOrder` are the same exploration composed with a fold, so a caller that folds while
walking names one parameter - the order - rather than writing an exploration and a fold. The
weighted configurations separate Dijkstra from A* only by the heuristic: the zero heuristic is not a
different loop but the special case whose keys are real distances.

## Complexity

With a queue or a stack frontier and `V` reachable states and `E` explored successor edges, the walk
costs O(V + E) with O(1) frontier operations, and O(V) memory for the guard and frontier in the
worst case. With a priority frontier each push and pop costs O(log V), so the weighted search costs
O((V + E) log V) with a binary heap, and its frontier holds up to O(E) entries because a relaxed
state is re-pushed rather than decreased. A d-ary heap trades comparison count for sift depth in the
same bound; the cost of the successors' enumeration is the caller's and is paid once per expanded
state.

## Interview derivation

The path from a statement to the concept is four questions. Is the state space finite, and how are a
state's successors produced? Must each state be expanded once, or may a state be revisited? What
does the order of expansion need to make true - a layer's distance, a path's completion, a least
key? Does an edge carry a cost, and can a cheaper approach to a state be found after it is
discovered? The answers fix the loop: a frontier, a visited guard when the relation can revisit, and
the discipline - queue for layers, stack for paths, priority queue for least keys, with relaxation
when costs exist and the keys must be finalized. State the guard's marking point explicitly and
say why the order makes the promised property true; those two sentences are the correctness
argument an interviewer is asking for, and the library's walkers add only the compile-time
machinery that specializes the loop to the topology.
