# Randomized sampling

## Definition

Draw, reject, shuffle or remap outcomes from a uniform random source so each valid result is equally likely.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Blacklist remap sampling, Circle rejection sampling, Fisher-Yates shuffle, Rejection-sampling uniform range, Reservoir sampling pick, Swap-remove grid flip. Each preserves the stated state and transition relation over its input.

## Computational model

Use rejection sampling, reservoir selection, Fisher-Yates swaps or interval remapping over the candidate domain.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

Each accepted outcome has equal probability and every rejected sample leaves the state distribution unchanged.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Blacklist remap sampling: blacklisted values are remapped above the allowed prefix so uniform draws from the reduced range avoid them, or rejection retries bad draws; Circle rejection sampling: points are drawn uniformly from the enclosing square and rejected until one falls inside the circle, or sampled directly by polar angle; Fisher-Yates shuffle: each position swaps with a uniformly chosen remaining position, producing every permutation with equal probability; Rejection-sampling uniform range: independent uniform draws are mapped into a target range and rejected when they fall in an incomplete rejection region; Reservoir sampling pick: a single pass keeps a candidate with probability one over the number of qualifying elements seen so far; Swap-remove grid flip: unchosen cells are tracked in an index array with swap-remove so each random flip chooses a uniform remaining cell

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

Expected constant time per selection with O(n) preprocessing for shuffle, reservoir or remapping structures.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
