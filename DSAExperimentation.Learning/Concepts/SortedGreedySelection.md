# Sorted greedy selection

## Definition

Sort candidates by a weight, endpoint, difference or cost key and greedily accept those fitting the constraint.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Budgeted greedy selection, Interval-end greedy, Sorted difference greedy, Sorted pairing greedy, Sorted stride selection. Each preserves the stated state and transition relation over its input.

## Computational model

Process candidates in the sorted order and accept each one whose cost or compatibility permits.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

The exchange argument for the chosen ordering justifies every acceptance and rejection.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Budgeted greedy selection: candidates accumulate into a running capacity pool and each is accepted when its cost fits, spending that cost and carrying the surplus forward; Interval-end greedy: intervals are sorted by right endpoint and each earliest-ending compatible interval is kept or stabbed, leaving maximum room for later intervals; Sorted difference greedy: candidates are sorted by the extra cost of one option over the other, and the required quota goes to the most favorable differences; Sorted pairing greedy: both sides are sorted and a two-pointer greedy pairs the next compatible extreme, leaving no crossing pair that could improve the objective; Sorted stride selection: values are sorted ascending and every stride-th entry from a fixed offset is selected, because the exchange argument pins the winning indices

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n log n) time and O(n) space for the sorted candidates or heap.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
