# Geometric computation

## Definition

Evaluate distance, orientation, intersection, area, coverage or movement predicates over integer coordinates.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Axis-interval overlap check, Candidate-circle dart sweep, Circle-rectangle distance check, Convex-hull monotone chain, Cross-product collinearity check, Diagonal-group area scan, Diagonal-pair area scan, Directional queen reach, Distance-signature check, Inclusion-exclusion area, Lattice-circle enumeration, Line-of-sight move check, Manhattan-transform pairing, Pairwise Manhattan sum, Point-diagonal rectangle scan, Rectangle-coverage validation, Side-length classification, Slope-frequency scan, Sorted pair-square scan, Sorted polygon perimeter scan, Sorted triangle triple scan, Sweep-line area bisection, Sweep-line union area, Triangle angle computation, Triangle spread extremum, Triple coordinate area enumeration, Consecutive-distance accumulation. Each preserves the stated state and transition relation over its input.

## Computational model

Enumerate points, pairs or intervals and apply closed-form distance, cross-product, slope or sweep-line comparisons.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

Coordinate predicates use exact integer arithmetic and each counted region or event is included once.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Axis-interval overlap check: each rectangle's projections onto both axes are compared as intervals to decide whether their interiors overlap; Candidate-circle dart sweep: candidate dartboards are placed through pairs of darts and each candidate's contained darts are counted to keep the maximum; Circle-rectangle distance check: the nearest point of the rectangle to the circle's center is clamped from coordinates and its distance is compared to the radius; Convex-hull monotone chain: points sorted by coordinates form lower and upper hulls by popping while the cross product turns clockwise; Cross-product collinearity check: an anchored direction vector's cross product with each remaining point's vector is tested for zero to decide collinearity; Diagonal-group area scan: point pairs are grouped by shared midpoint and diagonal length, and orthogonal diagonals form rectangles whose minimum area is tracked; Diagonal-pair area scan: pairs of points sharing an x-coordinate suggest rectangle diagonals, and a lookup confirms the other two corners to minimize area; Directional queen reach: eight ray directions radiate from the king, and the first queen encountered on each ray is the only attacker along that direction; Distance-signature check: all pairwise squared distances between four points are compared against the pattern of four equal sides and two equal diagonals; Inclusion-exclusion area: two rectangle areas are summed and the area of their axis-aligned overlap is subtracted once; Lattice-circle enumeration: integer grid points within bounded circle radii are enumerated by bounding boxes and deduplicated in a set; Line-of-sight move check: the queen is tested for one-move capture along rook or bishop sight lines, with a single blocking piece checked between them; Manhattan-transform pairing: points are transformed into u and v coordinates where Manhattan distance becomes a maximum, and sorted sweeps find the closest pair; Pairwise Manhattan sum: coordinate differences are summed over all position pairs by closed-form row and column contributions; Point-diagonal rectangle scan: point pairs are treated as rectangle diagonals and a corner lookup confirms whether the other two corners exist; Rectangle-coverage validation: rectangle areas sum to the bounding rectangle's area and corner parity toggling must leave only the four outer corners; Side-length classification: sorted side lengths are checked for the triangle inequality and equalities to classify the triangle by its angles and sides; Slope-frequency scan: for each anchor point reduced slope keys are tallied in a map, and the largest collinear count is the maximum anchor frequency; Sorted pair-square scan: rectangle pairs are sorted and pruned to intersect, taking the smaller side of each overlapping pair as the largest square side; Sorted polygon perimeter scan: side lengths are sorted ascending and a running sum confirms each candidate side against the polygon inequality; Sorted triangle triple scan: side lengths are sorted descending and consecutive triples are tested against the triangle inequality to find the largest perimeter; Sweep-line area bisection: squares are swept by x to compute covered width as a function of y, and binary search finds the horizontal line halving total area; Sweep-line union area: rectangle edge events are swept by x-coordinate while an active y-interval union measures covered height between consecutive events; Triangle angle computation: valid side lengths form a triangle and the law of cosines or supplementary angle identities compute its interior angles; Triangle spread extremum: coordinate extremes by row or column bound the base and height, and their product gives the maximum triangle area; Triple coordinate area enumeration: point triples are enumerated and their cross-product area is compared to keep the largest triangle area; Consecutive-distance accumulation: absolute differences between consecutive entries, measured from an implicit leading zero, are summed to give total distance along the sequence

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n), O(n log n) after sorting or bounded coordinate enumeration depending on the sweep and bounding boxes.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
