# Linear sequence scan

## Definition

Scan a finite sequence once or twice while maintaining scalar running state.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Index transform mapping, Interval boundary sweep, Prefix-suffix extremum scan, Running minimum gain, Stable write compaction, Sweep extreme bound, Three-way partition, Triplet coordinate cap, Consecutive-distance accumulation, Positive-rise accumulation. Each preserves the stated state and transition relation over its input.

## Computational model

Maintain running extrema, counters, balances, partition pointers or prefix-derived scalars as each element is read.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

Each element is incorporated once and the running state reflects every preceding element of the processed prefix.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Index transform mapping: each index maps to a transformed index by a step or modulo rule, placing the source value at its destination; Interval boundary sweep: each element reaches to its last occurrence and the furthest end seen so far closes a partition boundary where it meets the scan index; Prefix-suffix extremum scan: left prefix maxima and right suffix minima identify the boundaries of the out-of-order window; Running minimum gain: a scan tracks the smallest earlier value and the best later gain over it in one pass; Stable write compaction: a read cursor scans every element while a write cursor compacts kept values into the prefix in place, preserving their order; Sweep extreme bound: sorting by one coordinate and maintaining a running extreme of the other decides which candidates stay visible; Three-way partition: bounded values are partitioned into three contiguous regions in one pass by swapping misplaced extremes inward while a scan cursor advances; Triplet coordinate cap: triplets whose coordinates do not exceed the target are scanned, combining coordinates with a running maximum toward the target; Consecutive-distance accumulation: absolute differences between consecutive entries, measured from an implicit leading zero, are summed to give total distance along the sequence; Positive-rise accumulation: positive differences between consecutive entries are summed independently, capturing each upward movement as a separate gain

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n) time and O(1) or O(indexable state) space.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
