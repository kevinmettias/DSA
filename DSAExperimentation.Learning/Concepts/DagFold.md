# DAG fold

## Definition

The graph fold once the topology's acyclicity is taken as a guarantee rather than checked. A node
may still be reached along several paths, so a shared descendant is folded once and its result
reused, but no node is reachable from itself, so nothing has to detect a cycle. The library
implementation is `DagFold`, constrained on `IDagTopology`.

## Mathematical foundations

Acyclicity is the statement that the child relation has no cycle: there is no sequence of edges from
a node back to itself, so its transitive closure is a strict partial order. On a finite set it is
equivalent to the existence of a bottom-up (reverse topological) order, in which every node comes
after all of its descendants, so a bottom-up
evaluation is defined for every node - this is the well-foundedness the graph tier must discover and
this tier is told. Sharing is a separate fact: two paths from the root may reach one node, and
because a node's value is a pure function of its descendants alone, the value computed along either
path is the same, which is what makes computing it once sound. The memo is not part of the
mathematics; it is the representation of the observation that the subgraph below a shared node is one
value.

## Computational model

The objective is to compute an aggregate whose recurrence is bottom-up, as in the graph fold. The
state is the current node, the result stack, and the completed-result memo; there is no in-progress
ledger and no abort flag that can become true. The transitions are: recall a completed node and
return its result; open the node, which always succeeds; fold each child in order; combine; close by
storing the result. The evaluation policy is post-order recursion in the topology's child order.
Termination follows from acyclicity and finiteness: a descending chain cannot revisit a node, so the
recursion depth is bounded by the longest path.

## Preconditions

The caller supplies an `IDagTopology` witness, which states acyclicity as a type-level promise; the
fold never checks it at run time. The algebra is pure and total, and node identity is reference
identity as in the graph tier. Because a shared node's value is reused, an algebra must not depend on
which path reached a node - it cannot, since `Combine` sees only the node and its children's results.
A stateful algebra keeps its state behind a reference, since the algebra is copied down the recursion.

## Invariants

The structural invariant is acyclicity, promised by `IDagTopology` and verified, if at all, by a
contract suite rather than by this fold; unique ancestry is not promised, so sharing is expected.
The algorithmic invariants are the memo's: it holds exactly the nodes fully folded, each with the
result of its whole subgraph, a node in it is never reopened, and every stored result was computed
from children that were already stored. There is no in-progress state to keep consistent, because the
guarantee makes meeting an open node impossible. The fold's value at a node remains a function of its
descendants' values, and a shared descendant contributes its one computed value to every parent.

## Derivation

Begin from the graph fold's two defences and remove what the guarantee makes unnecessary. Acyclicity
means an in-progress node can never be met again, so the path set, the membership test on open and
close, and the cycle-abort branch all leave. With no abort possible, the result channel collapses
from `TryFold`'s boolean-and-out to a plain `Fold` that returns the value. Sharing is untouched by the
guarantee, so the completed memo and its lookup stay: dropping them would recompute every shared
descendant once per path. What remains is the graph fold's shared recursion handed a memo policy that
only remembers completed results.

## General implementation

`DagFold.Fold` returns `algebra.Empty` for a null root; otherwise it hands `FoldRecursion.Visit` a
`MemoizedFold` - a readonly struct over one completed dictionary - and the default `FoldStack`.
`MemoizedFold` reports `Aborted` as the constant false, recalls with a dictionary lookup, accepts
every open, and stores each result on close, so the abort check after each child folds away in the
instantiation. The recursion, the result stack and the static dispatch are the graph tier's, shared
unchanged; the only difference between the two entry points is the policy the recursion receives.
`DagFold.FoldIteratively` hands the same policy to `FoldIteration.Visit`, the recursion with its stack
made explicit: a frame per open vertex holding its ordered children, the next child and where its
children's results begin, so the walk makes the recursion's calls in the recursion's order while its
memory beyond the memo is a frame array and the result stack rather than the call stack.

## Specialization axes

One axis distinguishes this tier from the graph fold: the acyclicity guarantee, which is fixed by the
type argument and removes the cycle defence. A second is the algebra, which decides what value the
fold computes and is shared with every tier. A third is the topology's child representation, which
decides what a node's children are but not what the fold must remember. The specialization records on
the page state the guarantee added, the state removed and the proof obligation; this section names
only the axes.

## Failure conditions

If the acyclicity promise is false, a node on a cycle re-enters itself with no in-progress set to stop
it, so the recursion either never terminates or overflows the stack. This is the documented cost of
trusting the guarantee, and the graph tier is the fallback for a caller who cannot vouch for it. A
`Combine` that is not pure makes the fold's value depend on how it was computed, though this tier has
two evaluation strategies that call it in the same order, so the dependence stays invisible between
them. The memo grows with the number of distinct reachable nodes; under `Fold` the call stack grows
with the longest path, so a deep DAG can overflow it just as a deep tree can, while `FoldIteratively`
grows a frame array instead.

## Deviations

The DAG fold is not made iterative the way the tree fold is: reverse breadth-first discovery order is a
valid combine order only for a tree, because a DAG edge may skip a level. Its iterative form instead
replays the recursion's depth-first post-order with an explicit frame stack, which is a topological
order of what it reaches, so no separate sort is built. The tier is also reachable only through an `IDagTopology` witness: a caller with a
structure it believes acyclic but cannot express at the type level must use the graph tier and pay
for the check, or introduce a witness type. No slice problem reduces to this tier directly; its
sharing-and-trust shape is exercised by the tier comparison rather than by a problem.

## Complexity

For a finite DAG the fold costs O(V + E) time and O(V + E) auxiliary memory: each distinct node is
opened and closed once, each child link is read once, the memo holds at most one entry per distinct
node, and the result stack at most one entry per child link of an open node; the call stack adds
O(longest path). Per node the work is a memo lookup and a memo insert, both
dictionary operations, plus the inlined `Combine`; there is no path-set insert or cycle test, which is
the constant-factor saving over the graph tier. Compared with the tree tier, the difference is the
memo's O(V) memory, which pays for the sharing the tree tier forbids. No problem in the slices
reduces to this tier directly, so no problem-specific bound is stated here; the page's problems
section is empty for that reason.

## Interview derivation

The question is "is the graph guaranteed acyclic, and can it share a node between two paths?" If the
caller can honestly answer yes to acyclicity - because the data model enforces it, not because the
input happens to look that way - the solution needs only a memo of finished nodes and a post-order
recursion, with no cycle detection and no success flag. If acyclicity cannot be guaranteed, the honest
solution adds the in-progress set and a boolean result, which is the graph tier. Recognizing the
difference is the point: a memo handles sharing, a path set handles cycles, and a guarantee supplied
by the caller lets a solution drop the machinery it does not need. A minimal interview answer names
which guarantee it assumes and why the input supplies it.

## Specialization: Graph fold to DAG fold

### The guarantee added

The topology is acyclic: no node is reachable from itself. `IDagTopology` states the guarantee, so the
fold need not discover a cycle.

### The state and operations removed

The in-progress set that `CycleCheckedFold` keeps to recognize a node still on the current path, its
membership test on every open and close, and the `TryFold` true-or-false channel that reports a cycle.
The completed-result memo stays, because a DAG still shares descendants.

### The proof obligation

The caller must supply an `IDagTopology` witness. Acyclicity is stated by the type argument and never
checked at run time.

### What fails when the guarantee is false

A node on a cycle re-enters itself with no in-progress set to stop it, so the recursion either never
terminates or overflows the stack. `DagFold` documents that `CheckedFold` is the fallback for a
structure whose acyclicity the caller cannot vouch for.

### The complexity changed

No asymptotic change: both fold each reachable node once for O(V + E) time and O(V) memo. Per node the
DAG fold saves an in-progress insertion and removal and an abort check, a constant-factor reduction in
the state it maintains.

### The specialization mechanism

A capability added - acyclicity is promised by the topology - which is a parameter fixed to the
`IDagTopology` witness.

### How each property is realized

By a static policy: the acyclicity is encoded in the struct type argument the caller names, chosen at
compile time, with no run-time check.

### The abstractions eliminated

The `CycleCheckedFold` cycle-detection policy, its separate in-progress ledger, and the `TryFold`
success-or-failure result channel.

### The replaced contract

The checked fold's result over an acyclic topology: on any `IDagTopology`, `DagFold.Fold` answers what
`CheckedFold.TryFold` answers when it reports no cycle, under the same `IFoldAlgebra`.

### The dimensions bound and left open

Bound: the topology tier, from any graph to a DAG. Left open: the representation and identity (a static
topology or a value successor witness), the child order, the algebra, and the memo's storage (hashed, or
dense over a universe, by overload). Evaluation is recursive on both sides, so it is neither bound nor
open here.

### The resource change

The in-progress set and its insert and remove per node leave - O(V) less auxiliary state - and so does
the success-or-failure channel; the memo of completed results, O(V), stays.
