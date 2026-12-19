# Strongly connected components

## Definition

The partition of a directed graph's vertices into classes of mutual reachability: two vertices share
a block exactly when each reaches the other. It is an equivalence relation - reflexivity by the empty
path, symmetry by the definition, transitivity by concatenating paths - and its classes are the
strongly connected components. The library computes them with Tarjan's algorithm, `StronglyConnectedComponents`, in one recursive depth-first pass that assigns each vertex a discovery index and a
low-link value, and pops a component whenever a vertex's low-link never dropped below its own
discovery index.

## Mathematical foundations

Mutual reachability is the intersection of a relation with its reverse: `u` and `v` share a class
when `u` reaches `v` and `v` reaches `u`. Unlike the undirected case, reachability alone is not
symmetric, so the components are the maximal sets on which the reachability preorder restricts to an
equivalence. Tarjan's low-link value is the least discovery index reachable from a vertex through tree
edges plus at most one back edge; a vertex whose low-link equals its discovery index is the root of a
component, and every vertex still on the traversal's stack above it belongs to the same component.
The algorithm needs only a successors relation - no acyclicity promise, since the whole point is
finding the cycles a DAG promise would rule out - and its one pass is O(V + E).

## Computational model

The objective is to find - to partition the vertices, or to order the components in reverse
topological order as a by-product. The state is a discovery-index map, a low-link map, the stack of
vertices currently in the traversal, the explicit root list and the accumulated components. The
transition is a depth-first visit: assign the discovery index, push the vertex, recurse into each
unvisited successor and fold the child's low-link back into the parent's after the call returns; on
return, if the vertex's low-link equals its discovery index, pop the stack down to it as one
component. The evaluation policy is the minimum of the vertex's own discovery index, its children's
low-links and the discovery index of any back edge's target. Termination is an exhausted root list;
every vertex belongs to exactly one component.

## Preconditions

The roots must include at least one representative of every component not reachable from another
listed root, or that component is silently absent from the result - the same self-discovering
precondition `ConnectedComponents` relies on. The adjacency must state the graph's direction: each
vertex's successors, not its predecessors. The vertex identity is `EqualityComparer<TVertex>.Default`:
a class vertex gets reference identity unless it overrides equality, and a value vertex gets value
identity without a box. The recursion's depth is the depth of the depth-first traversal, so a path
longer than the call stack permits needs an explicit-stack variant the library does not offer.

## Invariants

Every visited vertex has a discovery index and a low-link, and the low-link never exceeds the
discovery index. The stack holds exactly the vertices visited but not yet assigned to a component -
the vertices of the traversal's current call stack plus finished vertices whose component root has not
been reached yet - and it is a suffix of the traversal's stack order plus the earlier components'
unresolved vertices, which is what makes the pop-to-root correct. When a vertex is popped, every
vertex above it on the stack reaches it and is reached by it, so the popped set is one component; no
earlier-popped component can be reached from it, so the classes are the maximal ones.

## Derivation

The undirected component traversal fails for a digraph because reachability is one-way: a walk that
marks what it reaches from a root finds its reachable set, not its mutually reachable set. The strong
components are the classes of the relation's symmetric part, and one depth-first traversal can find
them because the order in which recursive calls finish is a reverse topological order of the
components: an edge between two components points from the later-finished to the earlier-finished. A
vertex's low-link records how far back up that order a path can reach, and a vertex whose low-link is
its own index is the component's root. Popping the stack to the root yields the component's members
exactly because everything above it on the stack is reachable from it and back.

## General implementation

`StronglyConnectedComponents` is one recursive depth-first pass. Its `TarjanState` bundles the
discovery-index and low-link maps, the on-stack set, the call stack and the components list, passed by
reference rather than as five parameters. The recursion is real C# recursion, not an explicit stack:
the traversal needs to fold a child's low-link into its parent's immediately after the child's call
returns, which the library's iterative walk engines - built for a per-visit hook, not a per-child
result - do not expose, and the SCC accumulation stack is plain bookkeeping rather than a
representation of the traversal. The adjacency arrives as a successors value and the roots as a
vertex universe, so a context-bearing graph or a value vertex reaches the same body.

## Specialization axes

The algorithm is stated for the directed graph alone; the axes a caller can vary are the presentation
of the adjacency - a value carrying its context, a static topology, a vertex universe - and the
identity of the vertex. A caller that wants components ordered topologically reads the order in which
the components pop, which Tarjan produces for free. The library deliberately does not offer a
two-pass Kosaraju variant: the one-pass low-link form is the same complexity with one traversal, and
a second configuration would exist only as a teaching contrast, which the concept page states rather
than the library implements.

## Failure conditions

A root list missing a component's representative silently omits that component - no error, a smaller
result. A directed adjacency handed in with its predecessors as successors finds the components of
the reversed graph, which is a different partition with no indication of the reversal. A recursion
deeper than the call stack permits overflows; Tarjan's form needs the depth of the longest
depth-first path, so a degenerate graph of long chains hits that limit. A caller that treats the
component's first-popped vertex as a stable representative across runs is fine within one run, but
the order itself is not guaranteed by the contract. Recursive descent over an already-visited vertex
that was popped - a vertex no longer on the stack - must use its low-link only if it is on the stack;
using a popped vertex's low-link instead of its discovery index corrupts the parent's low-link, the
classic Tarjan implementation error.

## Deviations

Kosaraju's algorithm is the alternative: one pass over the reversed graph to build a finish-order, a
second over the graph in that order to pop components - the same component partition, two passes,
and a conceptually simpler proof at the cost of storing the reversed adjacency. `ConnectedComponents`
is the undirected specialization, where reachability alone is the relation and one traversal per
component suffices. The condensation - the DAG of components with an edge where the graph has an
edge between them - is not a distinct algorithm here: Tarjan's pop order is a reverse topological
order of exactly that DAG, so a caller builds the condensation by following the components' order.

## Complexity

With V vertices and E edges, Tarjan's pass assigns each vertex one discovery index and folds each
edge once, so O(V + E) time. Space is O(V) for the two maps, the on-stack set, the stack and the
components, plus the recursion's O(V) worst-case depth. Kosaraju's alternative is the same
O(V + E) time with the reversed adjacency's memory added. The union-find alternative costs
O(E α(V)) but does not answer the directed question, which is why it cannot replace this pass.

## Interview derivation

The path from a statement to the concept is three questions. Is the graph directed, and is the
question reachability, mutual reachability, or a topological order? Are cycles possible - if not, the
components are the vertices and the DAG promise answers everything? Is one pass wanted, or is a
two-pass proof easier to state? Directed mutual reachability fixes one depth-first pass with a
discovery index, a low-link and an on-stack set: fold a child's low-link up, pop to a root whose
low-link is its own index, and read the component order backward for the condensation. Say the
low-link's definition - the least discovery index reachable through tree edges plus at most one back
edge - and the pop rule; those two sentences are the correctness argument. The library adds only the
type-parameter machinery that lets the same body serve any topology and vertex kind.

## Specialization: Equivalence partition to Strongly connected components

### The guarantee added

The partition is that of mutual reachability in a directed graph: two vertices share a block exactly
when each reaches the other. Reachability alone is not symmetric, so the classes are the maximal sets
on which the reachability preorder is an equivalence, computed in one recursive depth-first pass by
Tarjan's discovery indices, low-links and on-stack set; the pop order is a reverse topological order
of the condensation for free.

### The state and operations removed

The online merge operation, the caller's element identifiers and key map, and the parent, rank and
path-compression forest all leave. A discovery-index map, a low-link map, an on-stack set, the
component stack and the root list replace them; each vertex receives one index and each edge is
folded once.

### The proof obligation

The roots must include a representative of every component not reachable from another listed root,
and the adjacency must state the graph's direction - successors, not predecessors. Vertex identity
is the default equality comparer, and recursion depth is bounded by the longest depth-first path, as
the library offers no explicit-stack variant. None of these is checked.

### What fails when the guarantee is false

A root list missing a component's representative omits that component silently. A directed adjacency
handed in reversed finds the components of the reversed graph, a different partition with no
indication of the reversal. Recursion deeper than the call stack allows overflows. Treating a
popped vertex's low-link as if it were still on the stack, instead of its discovery index, corrupts
the parent's low-link - the classic Tarjan error - and the component's representative order is not
guaranteed across runs.

### The complexity changed

Union-find's O(E α(V)) answer is for maintained merges and does not decide directed mutual
reachability; Tarjan's one pass costs O(V + E) time and O(V) space for the discovery, low-link and
on-stack maps, the stack and the components, plus O(V) worst-case recursion depth. Kosaraju's
alternative is also O(V + E) but stores the reversed adjacency; the low-link form uses one traversal
and needs no acyclicity promise.

### The specialization mechanism

An algorithm replaced - online union over a forest becomes one recursive low-link depth-first pass -
with the directed adjacency as the representation and directed mutual reachability as the capability
added. The components pop in reverse topological order of the condensation as a by-product.

### How each property is realized

At run time through the discovery-index and low-link maps, the on-stack set and real C# recursion; by
a static policy through the successors witness and vertex type, with default equality for identity.
Direction of adjacency and root coverage remain the caller's preconditions, never checked.

### The abstractions eliminated

The caller-issued union operation, the parent/rank forest and path compression, and the keyed
identifier map; what remains is the directed adjacency and the traversal's index, low-link and stack
bookkeeping, with no reversed adjacency as Kosaraju needs.

### The replaced contract

Partition maintenance maintains a partition under merges and answers whether two elements share a
block. For a directed graph's vertices and edges given as adjacency, strongly connected components
returns the mutual-reachability classes and their reverse topological order, the partition the
reachability equivalence defines, without supporting incremental merges or undirected reachability.

### The dimensions bound and left open

Bound: the input to a fixed directed graph's adjacency, the computation to an offline one-pass
traversal, and the output to the mutual-reachability classes. Left open: the vertex type, identity
and topology witness, the root universe's presentation, and whether the caller reads the components
or their pop order (the condensation). Eliminated: online union operations, the id map and the
parent forest; no acyclicity promise is assumed.

### The resource change

O(V) space for discovery indices, low-links, the on-stack set, the component stack and the
components, plus O(V) recursion depth in the worst case, and O(V + E) time; no union-find forest or
keyed map, and no copy of the reversed adjacency.
