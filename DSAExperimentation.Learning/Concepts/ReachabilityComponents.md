# Connected components

## Definition

The partition of an undirected graph's vertices into components, where two vertices share a block
exactly when a path joins them. The edges are the only merges: a component is the reachability class
of its vertices, and the number of components is the number of classes. The library computes it
offline - `ConnectedComponents.Count` and its reduce form - by one multi-root traversal that carries
a single visited set across all the walks, so a vertex reached from an earlier root is skipped when it
later turns up as its own root.

## Mathematical foundations

Reachability in an undirected graph is an equivalence relation: every vertex reaches itself by the
empty path, symmetry is the symmetry of the adjacency (the walk's premise is that the caller stores
it symmetrically), and transitivity is path concatenation. Its classes are the connected components,
and the standard theorem is that a graph is connected exactly when one root's traversal reaches every
vertex. The multi-root traversal computes the classes because each root with an unvisited marker
starts one class, and the visited set is the union of the classes already discovered. Which order the
traversal uses - depth-first or breadth-first - never changes the classes, only the order inside
them, which is why the algorithm takes the order as a parameter.

## Computational model

The objective is to count or enumerate - the components, not a path. The state is one visited set
carried across roots, and the traversal's frontier while a component is being explored. The
transition takes the next root, tests whether it is already visited, and if not starts a traversal
that marks every vertex reachable from it, which is exactly one component. The evaluation policy is
the visited-set test before a root and the adjacency test during the walk. Termination is an exhausted
root list; the sum of the walks' visits is the vertex set, each vertex once.

## Preconditions

The adjacency must be symmetric - the graph undirected, stored as each vertex's successors - because
the traversal follows successors only and a directed-only adjacency would reach one side of an edge
without the other. The roots must include at least one representative of every component, or a
component whose vertices all lie outside the root list is never visited and silently absent from the
count. The vertex universe must be enumerable if the reduce form is used to visit every component.
None of these is checked: they are the caller's laws, the same shape as a sorted sequence's order
precondition.

## Invariants

The visited set holds exactly the vertices already assigned to a component, and a root is skipped
exactly when it lies in an earlier component - which is what stops the double count the multi-root
overload exists to prevent. Within one component's walk the frontier invariant is the exploration
loop's: every discovered vertex is reachable from the root and every reachable vertex is eventually
discovered. Across roots the classes are disjoint by construction, since a visited vertex never
starts a new walk. The count is the number of walks that started, not the number of roots.

## Derivation

The component of one vertex can be found by any traversal: walk from it, mark what is reached. To
find all components, repeat the walk from every vertex that is still unmarked; each repeat discovers
one component. The loop is correct because the classes partition the vertex set and the visited set
is their union; it is efficient only if the visited set is shared across repeats - a fresh guard per
walk would let a vertex be counted twice, once when reached from an earlier root and once as a root
itself. That sharing is the only thing the multi-root form adds to the single-root traversal, and it
is why this algorithm cannot be expressed by calling a single-root walk per vertex.

## General implementation

`ConnectedComponents.Count` walks the vertex universe carrying one `HashSet<TVertex>` across the
roots, starting a walk at each unvisited root and counting one component per walk. The adjacency
arrives as a successors value, so a graph that carries its context or whose vertices are values
reaches the same body, and the traversal's order is a type parameter - depth-first and breadth-first
give the same count. The reduce form hands each component to a reduction, so a caller can add
component sizes, minimum labels or any other per-component aggregate without a second traversal. The
vertex identity is `EqualityComparer<TVertex>.Default`, so a class vertex gets reference identity
unless it overrides equality and a value vertex gets value identity without a box.

## Specialization axes

The order is the one axis, and it changes nothing about the answer: depth-first and breadth-first
both count the same components in the same set. The identity varies with the vertex type - reference
or value - which changes the visited set's cost, not its meaning. The roots' presentation varies
between the reduce form's enumerable universe and the static overloads' hand-built successors. What
stays fixed is the relation, the shared visited set and the one-walk-per-component rule; a caller
that wants the classes themselves, not their count, reduces with a per-component aggregate or reads
the visited set's representative.

## Failure conditions

A directed adjacency walked as undirected reaches only the successors side of each edge, so the
component count silently differs from the true strongly connected or weakly connected count. A root
list that omits a component's vertices makes that component invisible: no error, a smaller count. A
fresh visited set per root double-counts every component with more than one vertex, the exact defect
the multi-root overload prevents. A vertex whose equality is broken - a mutable class hash keyed on
mutable state - corrupts the visited set's membership silently, the standard dictionary-key hazard.

## Deviations

`DisjointSet` computes the same partition online: iterate the edges and union each edge's ends, then
read the representatives. That configuration pays a union per edge and is the right one when the
graph is presented as an edge stream or when the partition is merged incrementally; the traversal
form pays one visit per vertex and is the right one when the graph is stored as adjacency and the
partition is wanted once. `StronglyConnectedComponents` is the directed counterpart, where
reachability is no longer symmetric and a single traversal must follow the graph's direction.
`BipartiteCheck` walks the same components but decides 2-colourability, which is not a partition
question.

## Complexity

With V vertices and E adjacency entries, the traversal visits each vertex once and each adjacency
entry once, so O(V + E) time and O(V) space for the visited set (plus the frontier's O(V) worst
case). The root scan adds O(V) for the visited-set test per root, which is included in the bound. The
union-find alternative costs O(E α(V)) time and O(V) space; it wins when the graph arrives as an edge
stream, and the traversal wins when it is already adjacency.

## Interview derivation

The path from a statement to the concept is three questions. Is the graph undirected in the sense
that reachability is symmetric, or does the statement's direction matter? Is the question the classes
themselves, their count, or an aggregate per class? Does the graph arrive as adjacency or as an edge
stream? Undirected adjacency and a per-class question fix the multi-root traversal: one visited set
shared across roots, one walk per unvisited root, the order free. An edge stream fixes union-find: a
union per edge, then a representative per vertex. Say why the single visited set is the loop's whole
correctness - a fresh guard double-counts - and why the symmetry precondition is unchecked; those
sentences are the interview's answer, and the library adds only the type-parameter machinery that
lets the same body serve any topology and vertex kind.
