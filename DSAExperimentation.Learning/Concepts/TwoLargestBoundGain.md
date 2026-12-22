# Two-largest blocking-bound gain

## Definition

Scan for the two largest blocking bounds to compute the maximum gain after one removal.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Two-largest bound gain. Each preserves the stated state and transition relation over its input.

## Computational model

Track the largest two conflicting boundaries and combine their spans across the scan.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

The two retained boundary spans cover every conflicting pair and the maximum gain is evaluated once.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Two-largest bound gain: a right-endpoint sweep keeps the two largest blocking left bounds, counting valid subarrays against the maximum and removal gain against max minus second-max

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n) time and O(n) or O(1) space depending on the interval representation.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
