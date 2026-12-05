The state-space-optimization family is the finding of an optimum over a space of states when the
optimum of one state is built from the optima of its sub-states - optimal substructure - and the
sub-states recur across different paths through the space, so a state evaluated twice is work thrown
away. Study it from the general case outward: the memoized recurrence, which computes each state once
and remembers the result, in its dictionary, dense-array and ascending-tabulation evaluations; the
same optimization viewed as a shortest path, where the state graph's edges carry costs and a weighted
frontier search settles each state's least cost; and the bounded search, which prunes a space too
large to tabulate with an admissible estimate and an incumbent.

Read the three concepts in that order. The general concept states the recurrence, the well-foundedness
the evaluation needs and the caches' opposite bets; the weighted search shows the reduction of an
optimization to a search over the state graph; the bounded search shows the alternative reduction that
needs no recurrence at all, only an estimate and a threshold. The family shares the weighted concept
with frontier exploration, as the architecture's overlapping families intend.
