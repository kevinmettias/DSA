# Running prefix accumulation

## Definition

Accumulate running prefix totals, balances or differences while scanning and match recorded prefix states.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Adjacent difference scan, Balance-deficit scan, Balance-depth scan, Balance-split scan, Depth-layer projection, Depth-parity projection, Parity-toggle accumulation, Prefix-suffix distinct fold, Prefix totals, Surplus-reset scan, Two-pass slope constraints. Each preserves the stated state and transition relation over its input.

## Computational model

Maintain a running prefix balance or total, comparing current state against earlier prefixes or boundary conditions.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

The running state equals the accumulated prefix effect and every recorded prefix state is matched over the scanned prefix.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

The search for stretches with a given total shows the steps, each with the property that allows it:

1. Look at every stretch and add it up: O(n^3).
2. Lengthen a stretch by one step instead of adding it up again, because addition is associative: O(n^2).
3. Write the total of a stretch as the later running total with the earlier one taken off, because steps have inverses. The stretches that end here are then the earlier places under one key.
4. Keep only what the places under one key are worth together, because that is all that is asked of them: one look per place instead of a search, O(n).
5. Multiply once by what the end of the stretch adds, because multiplication distributes over addition. With plus and times and one for each stretch this counts them; with maximum and plus and the place as a number it finds the longest.

`StretchSum` is the result, and its parts are what tells the problems apart:

| LeetCode | how steps add up | what a stretch is worth | the way |
|---|---|---|---|
| 560 | sum of integers | one, added | a line |
| 437 | sum of integers | one, added | down a tree |
| 523 | remainder of the sum | its length, the greatest | a line |
| 1124 | sum of ones and minus ones | its length, the greatest | a line |

On a line nothing is taken back. Down a tree a vertex is taken back when the walk leaves it, so that the ways of two children do not mix; `StretchesInTrees` adds that and nothing else.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Adjacent difference scan: positive rises between consecutive entries, measured from an implicit leading zero, count the subarray increments that must start at each boundary; Balance-deficit scan: a running open-minus-close balance tracks the maximum deficit below zero, which tells how many unmatched closers must be repaired to balance the string; Balance-depth scan: a running open-minus-close balance tracks current nesting depth, and its high-water mark is the deepest nesting reached; Balance-split scan: a running prefix total is compared with total minus prefix at each candidate position, so the balance of the two sides decides its validity; Depth-layer projection: characters whose running nesting depth lies beyond the outermost layer are projected into the result, stripping each primitive's outer pair; Depth-parity projection: characters are projected into two groups according to the parity of their nesting depth, so alternating levels split the maximum depth in half; Parity-toggle accumulation: a running swap-parity bit decides the sign of each contribution, accumulating one signed total instead of separate player totals; Prefix-suffix distinct fold: one pass records running distinct counts over every prefix while a second pass folds distinct suffix counts in to score each split; Prefix totals: one running total per position is stored once, so every range is the upper total with the lower total inverted out of it; Surplus-reset scan: a running surplus accumulates gains minus costs, and a negative surplus resets the candidate start past the deficit while total surplus decides feasibility; Two-pass slope constraints: a forward pass accumulates rises from left neighbors and a backward pass accumulates falls from right neighbors, with the larger requirement kept at each position

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n) time and O(n) or O(1) space depending on whether prefix states are stored.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
