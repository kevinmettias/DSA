# Graph fold

## Definition

Compute one value per node of a structure that may share descendants and may hold cycles, combining
each node with its children's already-folded results. A shared descendant is combined once and its
result reused; reaching a node that is still on the current recursion path is a cycle, not another
visit, and the fold reports that it could not produce a value rather than returning one. The library
implementation is `CheckedFold`, whose `TryFold` memoizes each node and returns false when a cycle is
reachable from the root.

## Mathematical foundations

A fold is defined by a recursion over a relation: a node's value is a function of its children's
values. The recursion has a unique solution on a finite structure when that relation is
well-founded - no infinite descending chain of dependencies - which acyclicity supplies; the value
of each node then follows by structural induction bottom-up. A cycle breaks well-foundedness: the
node's value would depend on itself, and nothing in general satisfies that equation, so the only
honest answer is to report that no fold exists rather than to invent a fixed point. The algebra's
`Combine` is required to be pure - a function of the node and its children's results alone - because
purity is what makes the value independent of visit order. When a node's own contribution combines
with its children's values through an associative operation with an identity, the monoid laws say
the grouping of the children's values does not matter and a missing child contributes nothing; the library's
algebra generalizes that by also showing `Combine` the node, so it states purity instead of
associativity, and a null root folds to `Empty` because there is no node to combine.

## Computational model

The objective is to compute - to optimize, count or measure - an aggregate whose recurrence is
bottom-up, so the root's result is the whole answer when the algebra's result is the answer. The
state is the current node, the stack of its children's finished results, a memo of completed node
results, and a ledger of the nodes on the current path. The transitions are: recall a completed node
and return its result; open a node by recording it as in-progress (a node already in progress is a
cycle and aborts); fold each child in the topology's child order; combine the node with the children's
results; close it by removing it from the path and storing its result. The evaluation policy is
post-order recursion in the supplied child order. Termination follows from acyclicity: over the
reachable subgraph each node is opened at most once and is closed exactly once, and the in-progress
check cuts a path the moment it would repeat a node.

## Preconditions

The caller supplies an `IGraphTopology` witness that returns each node's adjacent children; the fold
assumes nothing about cycles or sharing, which is why it defends against both at run time. The
algebra is pure and total on the nodes, and its `Combine` sees a child-result span that is valid only
for the one call. Node identity is reference identity: `TNode` is a reference type and the memo is
keyed by the node object, so the same value held in two objects is two nodes. A stateful algebra must
keep its state behind a reference it holds, since the algebra is copied down the recursion and a value
field would be written into a copy.

## Invariants

The structural invariants are the caller's: `IGraphTopology` promises neither acyclicity nor unique
ancestry, so a node may be shared and may be on a cycle. The algorithmic invariants are what the
memo and the path ledger maintain. The completed memo holds exactly the nodes fully folded, each with
the result of its whole subgraph; the in-progress ledger holds exactly the nodes on the current
recursion path. Every completed result was computed from the results of its children, each of which
was completed first or was found in progress and aborted the walk. A node in the completed memo is
never opened again. The fold's own invariant, from ARCHITECTURE 21.7, is that a node's value is a
function of its descendants' values: `Combine` never sees a visit order, a sibling's timing, or
anything about how the result was computed.

## Derivation

Start from the bottom-up recurrence: a node's value depends on its children's, so a post-order
recursion computes it. On a tree that is enough. On a graph with sharing, naive recursion recomputes
a shared descendant once per path to it, which is exponential in the worst case, so a memo of
completed results makes it linear: that is `MemoizedFold`. A cycle still recurses forever, so the
walk also records the nodes on the current path, and meeting one of them is the cycle that aborts:
that is `CycleCheckedFold`. The graph fold is the general tier that carries both defences. Adding a
guarantee removes machinery: a promised acyclicity removes the path check, and promised unique
ancestry removes the memo too. The graph tier keeps both because an external caller reaches for it
precisely when it cannot vouch for either.

## General implementation

`CheckedFold.TryFold` returns `algebra.Empty` and true for a null root; otherwise it builds a
`CycleCheckedFold` ledger - a completed dictionary, an in-progress set and a cycle flag - and calls
`FoldRecursion.Visit`, returning whether the walk finished without aborting. `FoldRecursion.Visit` is
the one recursion the graph and DAG tiers share: recall, open, fold each child in order, check the
abort flag after each child, combine, close. It returns the result rather than a success flag because
the JIT never inlines a recursion into itself, so a flag-and-out signature would tax every call; the
cycle instead travels through the policy. `FoldStack` keeps the open nodes' child results on one
array, so `Combine` reads a span and no array is allocated per node, and an aborted walk pops the
stack back to where the node's children began. Every tier is generic over struct type parameters, so
each closing type is its own instantiation and the algebra's `Combine` is a direct call; with a
reference-type node the recursion is shared generic code, so the memo-policy calls go through a
runtime lookup, which the dictionaries' own work keeps small.

## Specialization axes

What varies is the topology guarantee and what the recursion is allowed to remember. With no
guarantee the fold keeps both the memo and the in-progress path; a promised acyclicity keeps only the
memo, because a shared descendant still occurs; promised unique ancestry keeps neither, because
nothing is ever met twice; and a promised two-slot child shape changes what a node's children are.
The algebra is a second axis - it decides what value the fold computes - and, on the tree tier, the
evaluation strategy (recursive or iterative) is a third. The specialization records on the page state
each step's guarantee, the state it removes and the proof obligation it adds; this section states
only the axes.

## Failure conditions

A reachable cycle makes `TryFold` return false with the result set to the algebra's empty value, which
means nothing; the walk unwinds at once, so no later sibling is visited and nothing on the cyclic path
is combined. The caller reads the boolean, not the result, when it is false. A `Combine` that is not
pure can make the fold's value depend on evaluation order, since a different strategy calls `Combine`
in a different order; an algebra whose state is a value field loses it to the copy threaded down the
recursion. A very deep acyclic graph overflows the call stack under `TryFold`; `TryFoldIteratively`
replays the same depth-first walk over an explicit frame stack, meeting a cycle where the recursion
would, so depth costs a frame array instead. The memo and the path set each grow with the number of
reachable nodes, so memory is O(V).

## Deviations

The graph tier offers no throwing `Fold` that returns a value directly: whether the structure is
cyclic is exactly what a caller of this tier does not know, so the success channel cannot be presumed
away - a library choice rather than a mathematical limit. Its stack-safe evaluation is not the tree
tier's: the reverse breadth-first order that strategy relies on is valid only for a tree, since a DAG
edge can skip a level, so the iterative form replays the depth-first post-order instead. The larger
deviation is mathematical: a
cycle whose algebra has a well-defined least fixed point could in principle be folded to that fixed
point, and the library deliberately does not attempt it, treating a cycle as failure. An application
that needs a value under a cycle must state the fixed-point iteration itself, outside this fold.

## Complexity

For a finite reachable subgraph the fold costs O(V + E) time and O(V + E) auxiliary memory: each of
the V distinct nodes is opened and closed once, each of the E child links is read once, the memo and
the in-progress set each hold at most V entries, and the result stack holds at most one entry per
child link of an open node, so at most E - a shared child's result is pushed once for each open
parent that folds it. The call stack adds O(longest path). Per node the constant work is
a memo lookup, an in-progress insert and remove, and a memo insert; with a reference-type node those
go through shared generic code rather than inlined calls, a constant factor the work itself
dominates. No slice problem reduces to this tier directly - the page's problems section is empty -
because the five slice problems reduce to the tree and binary-tree tiers; their costs under their
problem constraints are stated on those concepts' pages, and this tier's cost is the general bound
above.

## Interview derivation

The path to the concept starts with "does a node's answer depend only on its children's answers?"
When it does, a post-order recursion computes it; write the recurrence before writing code. The next
question is what the input can do: if a node can be reached by two paths, plain recursion repeats
work, so memoize completed results; if a node can be on a cycle, also track the current path and
report a cycle instead of looping. In a minimal solution these are one dictionary and one set held
outside the recursion, checked at entry and updated at exit, and a boolean result telling the caller
whether the answer is meaningful. State which of the two defences the problem needs and why, and note
that a pure combine function is what lets the same answer be computed by any visit order; the library
form adds only the generic algebra and the shared recursion that keeps it allocation-free.
