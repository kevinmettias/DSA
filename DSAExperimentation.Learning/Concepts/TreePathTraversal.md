# Tree path traversal

## Definition

Traverse root-to-node paths of a binary tree to sum, compare or report path information.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Ancestor-path directions, Root-path sum search. Each preserves the stated state and transition relation over its input.

## Computational model

Carry the remaining target or path state down recursive calls and combine or record results at nodes.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

Every root-to-node path is visited once and carried state is restored when unwinding.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Ancestor-path directions: root-to-node paths locate the lowest common ancestor, and directions from start up to it then down to destination form the route; Root-path sum search: a depth-first walk carries the remaining target sum from the root and accepts a leaf whose path sum reaches zero

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n) time and O(h) recursion or path space.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
