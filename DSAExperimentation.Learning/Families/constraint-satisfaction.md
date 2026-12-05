The constraint-satisfaction family is the finding of assignments that meet a set of constraints by
extending a partial assignment and undoing an extension that leads nowhere. Study it from the
general case outward: the backtracking search over one shared mutable state, whose caller supplies
the legality test and the candidates, and its exact-cover specialization, where the constraints are
a 0/1 matrix each of whose primary columns must be met exactly once and whose search picks the
sparsest column to branch on.

Read the three concepts in that order. The general search states the choose/explore/unchoose loop,
the undo law and why the recursion's unwinding is the primitive's shape; the exact cover
specialization replaces the caller's legality test with the matrix's cover-and-restore, adds the
exact-once guarantee and the branch bound, and names the reductions that reach it; the rule concept
states the constraint a completed run is checked against - all-different, and the multiplicity limit
that contains it - with the checking strategy chosen from the element's capabilities. The family's
applications group under each concept's variations, each named for the computation or the capability
it uses.
