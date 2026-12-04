# Monotone boundary search

Find the leftmost position at which a predicate that is false up to some point and true from there on
flips, over an ordered sequence. The sequence may be a sorted array read in place, a range of integers
derived from the input, or a feasibility test run per candidate. The search keeps the invariant that
the boundary stays inside the remaining interval, which each probe halves. The library forms are
`BinarySearch.LowerBound` over an array and `MonotonePredicateSearch.FirstTrue` over a predicate.
