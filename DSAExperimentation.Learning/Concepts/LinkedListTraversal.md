# Linked-list traversal

## Definition

A linked configuration is a rooted functional graph: its forward link is a unary partial successor
relation — every node names at most one successor, `Next`, or none at the end of the path — and the
node template `LinkedNode<,>` is the sequence identity. Traverse and rewire linked nodes through
traversal cursors, value copies, or source-to-clone maps. The forward relation is the graph-tier
`ITrySuccessor` capability, while the linked topology witnesses (`LinkedSuccessors`,
`DoublyLinkedPredecessors`, `RandomPointerSuccessors`) stay in `Sequences/Linked/` beside the node
they read rather than moving to a graph contract's folder.

## Mathematical foundations

A linked configuration is a rooted functional graph with a distinguished start: each node's forward
`Next` link is its unary successor, or its absence ends the walk, and the node itself is the sequence
identity. Because that successor relation has no branch, a walk from a start follows one path: it
either ends or enters a cycle, so acyclicity is a separate promise rather than part of the unary
successor relation. The graph-tier capability `ITrySuccessor<TVertex>` states the relation, and
`IParentStep<TVertex>` refines it when the path must be acyclic.

The concept covers the following concrete evaluation shapes: Adjacent node splice, Fast-slow midpoint, Gap-window pointers, Interleaved random-pointer clone, Length-aligned walk, Local-extremum index scan, Mirror-pointer scan, Paired-end sum scan, Pointer chunk split, Pointer relink compaction, Pointer reversal, Pointer ring rotation, Pointer stable grouping, Segment sum relink, Sorted merge selection, Sorted pointer insertion, Split-reverse-interleave. Each preserves the stated state and transition relation over its input.

## Computational model

Maintain one or more node cursors and rewrite next, previous or random links in a bounded number of passes.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

Every reachable node is visited and every rewired link points to the intended node or clone.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The linked topology witnesses remain with their node template in `Sequences/Linked/`: `LinkedSuccessors`
reads the forward link through both its `ISuccessors` child view and its `ITrySuccessor.TryNext` view,
`DoublyLinkedPredecessors` reads `Previous`, and `RandomPointerSuccessors` reads the forward and random
links together. Their location names what they read, not the tier of the contract they witness.

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Adjacent node splice: a walk over adjacent node pairs splices a computed node between them while preserving the original chain; Fast-slow midpoint: a fast pointer advances two steps for each slow pointer step, leaving the slow pointer at the midpoint when the fast one finishes; Gap-window pointers: two pointers separated by a fixed gap advance together, so when the leader reaches the end the trailer marks the indexed-from-end node; Interleaved random-pointer clone: each original node is cloned into a map or interleaved after its source so next and random references can be rewired in one pass; Length-aligned walk: list lengths are aligned by advancing the longer head, then two pointers advance in lockstep until they meet; Local-extremum index scan: a single list walk compares each node with its neighbours, recording positions of local extrema and the gap between consecutive ones; Mirror-pointer scan: two pointers close inward comparing mirrored characters, optionally retrying after skipping one side at the first mismatch; Paired-end sum scan: the list is materialized or drained from both ends so mirror positions are paired and their twin sums maximized; Pointer chunk split: a length pass derives part sizes and a pointer walk cuts the list at computed boundaries, giving leading parts the remainder nodes; Pointer relink compaction: a single pointer walk relinks references around removed nodes, or copies a successor's value before bypassing it, without reallocating nodes; Pointer reversal: a linked-list walk rewires each node's next pointer toward its predecessor or group head, reversing segments in place; Pointer ring rotation: the tail links back to the head to form a ring and the new tail's link is broken at the rotation cut; Pointer stable grouping: a single walk threads nodes onto separate links by predicate and concatenates the chains, preserving relative order inside each group; Segment sum relink: a pointer walk sums each run between delimiter nodes and relinks a single summed node in its place; Sorted merge selection: two sorted inputs are consumed in order by repeatedly selecting the smaller head for the output and splicing the remaining tail; Sorted pointer insertion: each incoming node is walked along a growing sorted chain to its insertion point and spliced after its predecessor; Split-reverse-interleave: the list splits at its midpoint, the second half is reversed in place, and the two halves interleave node by node

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n) time and O(1) or O(n) auxiliary space depending on whether a map or clone is materialized.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
