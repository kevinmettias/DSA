# Comparison sorting

## Definition

Sort a finite sequence by a comparison or computed key and answer the question from the ordered traversal.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Computed-key ranking, Custom-order ranking, Divide-conquer merge sort, Divisibility rank selection, Flatten-sort-rebuild, Sorted adjacent gap scan, Sorted extreme pairing, Sorted half interleave, Sorted rank comparison, Sorted slope-run count, Sorted stride selection, Sorted swap selection, Sorted threshold boundary, Sweep extreme bound, Trimmed suffix ranking. Each preserves the stated state and transition relation over its input.

## Computational model

Build an ordered sequence with a comparison sort, then scan adjacent ranks, boundaries or extremes.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

The sorted order satisfies the comparator and each scan decision is based on monotone adjacent or rank relations.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Computed-key ranking: each candidate value's computed key determines its rank, with ties broken by the value's natural order; Custom-order ranking: values appearing in the custom order receive that index as priority rank, and remaining values sort after all of them by value; Divide-conquer merge sort: the array is split in halves, each half is sorted recursively, and the sorted halves are merged in linear time; Divisibility rank selection: values are ordered ascending and scanned to find the first prefix whose elements satisfy the divisibility requirement; Flatten-sort-rebuild: the structure is flattened into a value array, sorted, and rebuilt into the output structure; Sorted adjacent gap scan: values are sorted and consecutive entries are scanned for the largest gap between neighbours; Sorted extreme pairing: values are sorted and the two largest and two smallest entries are paired to maximize the product difference; Sorted half interleave: after sorting, filling alternating positions from the reversed lower and upper halves guarantees every wiggle inequality; Sorted rank comparison: a sorted copy gives the expected value at every rank, and a parallel scan counts positions whose original value differs; Sorted slope-run count: points sorted by x are scanned in triples and a new segment starts whenever cross-multiplied consecutive slopes differ; Sorted stride selection: values are sorted ascending and every stride-th entry from a fixed offset is selected, because the exchange argument pins the winning indices; Sorted swap selection: after sorting by value the best prefix is kept, and later unrepresented candidates swap out the weakest duplicate when the combined objective improves; Sorted threshold boundary: values sorted descending are scanned while the running ordinal stays within the current value, yielding the largest threshold statistic; Sweep extreme bound: sorting by one coordinate and maintaining a running extreme of the other decides which candidates stay visible; Trimmed suffix ranking: indices are ordered by comparing fixed-length trimmed suffixes of their number strings, and the k-th ranked index is returned

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n log n) time and O(n) or O(log n) auxiliary space depending on the sort.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
