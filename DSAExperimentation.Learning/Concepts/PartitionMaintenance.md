# Equivalence partition

## Definition

Maintain a partition of elements into blocks under merges, and answer whether two elements share a
block. A merge unions two blocks; a query asks for the block's canonical name, a representative that
every element of the block answers. The library's configurations are `DisjointSet` over dense ids the
caller assigns before any query, and `KeyedDisjointSet<Key>` over arbitrary keys, which maps each key
to a dense id once. Both rest on a forest of parent pointers whose roots are representatives.

## Mathematical foundations

A partition is an equivalence relation: reflexive, symmetric and transitive. A sequence of merges
generates the least equivalence relation containing every merged pair - the transitive closure of the
merges - and a correct structure reports exactly that relation at every point. The representative is
a canonical name, not an identity: which element names a block may change when two blocks merge, and
only the reported equivalence is guaranteed. The parent-pointer forest keeps the relation by making
every element a node whose parent chain ends at its block's root; a merge redirects one root at the
other, which unions the two blocks and nothing else. Union by rank bounds the trees' height, and path
compression makes every query's walk shorter for the next one, together giving the inverse-Ackermann
amortized bound.

## Computational model

The objective is to maintain and answer - to keep the partition current under merges rather than
recompute it. The state is the forest's parent array (or the keyed version's dictionary and id map)
and the ranks. The transitions are a query, which walks parents to the root and flattens the walk, and
a merge, which finds both roots and links the shallower tree under the deeper. The evaluation policy
is the parent comparison at each walk step and the rank comparison at a link. Termination is a root: a
node whose parent is itself, which names its block. The answer to a query is the root found, and two
queries answer "same block" by comparing roots.

## Preconditions

Ids must be the dense integers 0 to Count - 1, assigned by the caller before any query or merge; the
library checks each access against the bounds and throws on an out-of-range id, but nothing verifies
that the caller's assignment is consistent. The keyed configuration adds no precondition of its own:
a key enters the partition the first time it is named, by being mapped to the next dense id. Both
configurations are one-shot structures over their element universe - they do not enumerate blocks and
do not delete elements from a block - so a caller needing the block members keeps them beside the
forest.

## Invariants

Every root's parent is itself; every element reaches exactly one root by following parents; two
elements share a block exactly when their walks end at the same root. The parent array is a forest -
no cycles - because a merge only ever redirects a root, never an interior node, and the two roots it
joins are distinct roots. Path compression rewrites parents to the root it just found, which leaves
each element's block unchanged and only shortens later walks. A merge may change which root names a
block, but not which elements share one. Union by rank keeps the tree's height logarithmic if
compression is ever omitted; with both, the amortized cost is near constant.

## Derivation

The direct representation of a partition is a label per element, and a merge relabels every element
of one block - O(n) per merge, O(nm) for a merge sequence. The forest premise: represent each block
by a rooted tree and let the label be the root, so a merge redirects one root instead of relabeling
members. Two observations then recover the cost. First, a query need not know the root's rank - it
can walk to it and flatten the walk for free as it returns (path compression). Second, the link can
choose its direction by rank, keeping every tree shallow without trusting the compression. The
deterministic bound with both is the inverse Ackermann function, which is at most a small constant
for any size representable here.

## General implementation

`DisjointSet` wraps a `DisjointSetForest` - an array of parents and ranks with O(1) indexed access -
and its `Find` walks to the root while compressing the path, and its `Union` links the two roots by
rank. `MergeInto` is the variant that links the second root under the first without consulting rank,
which stays correct but pays an O(log n) amortized bound; the choice of linking policy is hardcoded
rather than injected, because union by rank, union by size and naive linking never change the reported
partition - only the cost - so a policy witness could not be caught by a correctness test.
`KeyedDisjointSet<Key>` holds the dense forest beside a dictionary from key to id and a reverse list
from id to the key that names the block, so a query can return the representative's key. Ids are
dense and never renumbered.

## Specialization axes

Two things vary, and neither changes the reported partition. The identity: dense ids the caller
assigns, which make every walk an indexed array access, or arbitrary keys, which are mapped to dense
ids once and then walked as ids. The merge shape: `Union`, which links by rank, or `MergeInto`, which
links a named direction and pays the logarithmic bound. What stays fixed is the equivalence relation,
the representative-as-name convention and the query-and-merge interface; a linking policy is a
performance choice, not a semantic one, which is why it is not a witness axis.

## Failure conditions

An id outside [0, Count) is refused with an exception, but an id that was never assigned by the
caller is not detectably wrong - it merely names an element the caller did not mean. A caller that
treats a representative as a stable identifier across merges is misreading the contract: a later
merge can choose the other root as the representative. A caller that enumerates a block by scanning
all ids and comparing representatives pays O(n) per block and defeats the structure's point; the
library does not enumerate blocks for that reason. `MergeInto` silently costs the logarithmic bound
when used in a long chain, with no error and no failing test to flag it. A forest queried after a
merge it did not perform reports the old partition, which is the caller's sequencing error, not the
structure's.

## Deviations

`ConnectedComponents` computes the same partition offline by one multi-root traversal of an
undirected graph, with no unions at all: the edges are the merges, and the traversal visits each
component once. `StronglyConnectedComponents` computes a partition by mutual reachability in a
directed graph, which no sequence of unions expresses - Tarjan's low-link traversal finds the classes
in one pass. `BipartiteCheck` is a decision about a 2-colouring, not an equivalence relation, even
though it also walks components; a bipartite graph's colour classes are not the partition of its
vertices any union-find maintains.

## Complexity

With n elements: a `Find` and a `Union` cost O(α(n)) amortized, where α is the inverse Ackermann
function - at most 4 for any n representable in practice - when both path compression and
union-by-rank apply. `MergeInto` costs O(log n) amortized because the resulting tree can be taller.
The forest uses 2n integers; `KeyedDisjointSet` adds the dictionary and the reverse key list, O(n)
entries. Construction is O(n). The naive relabel-every-member merge is O(n) per merge, which is the
cost the forest removes.

## Interview derivation

The path from a statement to the concept is three questions. Are the questions about membership in a
block that only ever grows by merging - never splitting, never deleting? Are the elements known in
advance and identifiable by dense indices or keys? Do queries and merges interleave, so the
partition must be maintained rather than computed once? When all three hold, state a forest of parent
pointers, a query that walks to the root and flattens, and a merge that links roots by rank; the
bounds are the inverse-Ackermann pair, and the representative's instability across merges is worth
saying aloud. If the merges are a graph's edges and the question is a single offline partition, the
traversal specialization is cheaper; if the graph is directed and the question is mutual reachability,
the low-link traversal is the one. The library adds only the identity mapping and the bounds-checked
array access a compiler can specialize; a minimal solution keeps the same forest.
