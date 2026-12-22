# Suffix-extremum greedy cutting

## Definition

Choose cuts by tracking the extremum of each suffix and making the locally optimal greedy split.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Suffix extremum cut. Each preserves the stated state and transition relation over its input.

## Computational model

Precompute suffix extrema and scan forward choosing each cut from the best remaining suffix value.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

Each cut preserves the maximal number of valid blocks for the remaining suffix.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Suffix extremum cut: the extremum of each suffix determines the next greedy cut, taking the shortest prefix that attains it before continuing on the remainder

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n) time and O(n) space for suffix extrema.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
