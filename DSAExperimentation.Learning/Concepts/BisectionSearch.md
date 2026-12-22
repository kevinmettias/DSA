# Binary search

## Definition

Find a target or boundary in a sorted sequence by repeatedly probing the midpoint of the surviving interval and discarding the half that cannot contain it.

## Mathematical foundations

Each probe compares the midpoint against the target and halves the number of candidate positions; after O(log n) probes at most one candidate remains.

## Computational model

Hold inclusive low and high bounds over the ordered sequence, compare the midpoint on each step, and discard the half that cannot contain the target.

## Preconditions

The sequence is sorted in the comparison order used by the probe, or the predicate is monotone over the index domain.

## Invariants

The target, when present, remains inside the surviving interval after every probe, and the interval shrinks by at least one position each step.

## Derivation

A linear scan spends O(n) comparisons; each midpoint comparison rules out half of the remaining candidates because the sequence is sorted, so the search reduces to O(log n) probes.

## General implementation

The strategy keeps low and high bounds and updates one bound from the midpoint comparison until the interval is empty or the target is found.

## Specialization axes

The variation records whether the midpoint probes a stored sorted array or computes a candidate over an implicit monotone range.

## Failure conditions

Unsorted input, an inconsistent comparison direction, or an overflow in midpoint arithmetic can discard the target or loop forever.

## Deviations

Strategy combinations that answer a computed feasibility predicate are recorded under monotone boundary search instead.

## Complexity

O(log n) time and O(1) auxiliary space.

## Interview derivation

State that sortedness lets one comparison discard half the candidates, write the interval update invariant, and verify the loop termination bound.
