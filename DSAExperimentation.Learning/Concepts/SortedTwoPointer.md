# Sorted two-pointer convergence

## Definition

Converge left and right cursors over a sorted sequence to enumerate or optimize compatible pairs or triples.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Sorted two-pointer convergence. Each preserves the stated state and transition relation over its input.

## Computational model

Move a pointer inward based on the comparison between the current pair or triple and the target.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

The pointer movement discards only candidates that cannot form a valid or improving answer.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Sorted two-pointer convergence: after sorting and fixing one index, a left and right pointer converge inward by comparing the pair sum against the target

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n^2) time for triplets or O(n) for pairs after sorting, with O(1) extra space beyond the input.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
