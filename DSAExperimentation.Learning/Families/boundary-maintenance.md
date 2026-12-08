The boundary-maintenance family is the search for the least candidate at which a condition that is
false on an initial segment and true on the rest first holds, and, beside it, the keeping of a window
over one sequence inside which a condition holds. Study it from the general case outward: the monotone
boundary search over any ordered domain; the ordered set, the sorted domain kept searchable through
insertions and deletions, a contract that balanced search trees realize, as skip lists and B-trees do;
the specialization to a stored sorted array, which
both the general search and a set that has stopped changing reach; its specialization to a computed rule
over an integer interval; and the sliding window that maintains a feasible window between two edges.

Read the five concepts in that order. The searches state the bisection and its invariant, with the
specializations fixing the domain or the rule; the ordered set states what keeping that domain under
updates must answer and what any comparison-based realization must pay, and what a set that stops
changing gives back; the window concept keeps a boundary of a
different kind - both edges move, and the monotonicity law that lets the left edge never be
reconsidered is the concept's core, differing between the longest, shortest and counting questions.
The family's problems group under each concept's variations, so a reader meets each variation beside
the rule or the sweep it names.
