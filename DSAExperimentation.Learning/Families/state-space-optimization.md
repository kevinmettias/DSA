The state-space-optimization family is the finding of an optimum over a space of states when the
optimum of one state is built from the optima of its sub-states - optimal substructure - and the
sub-states recur across different paths through the space, so a state evaluated twice is work thrown
away. Study it from the general case outward: the memoized recurrence, which computes each state once
and remembers the result, in its dictionary and dense-array caches, and the same optimization viewed
as a shortest path, where the state graph's edges carry costs and a weighted frontier search settles
each state's least cost.

Read the two concepts in that order. The general concept states the recurrence, the well-foundedness
the evaluation needs and the two caches' opposite bets - pay per state reached or pay for the range;
the specialization shows the reduction of an optimization to a search over the state graph, whose
settle-once rule is the same what-is-computed-is-final argument in a weighted form. The family
shares that concept with frontier exploration, as the architecture's overlapping families intend.
