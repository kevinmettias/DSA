The incremental-aggregation family is the answering of aggregate questions over contiguous parts of a
sequence by combining stored partial aggregates instead of reading the parts. Study it from the law
it rests on outward: the algebraic laws the operations must keep - association and identity, then an
inverse, a commuting order, an idempotent repeat or a distributive action - then range aggregation
over whichever law it needs, whose specializations differ in which partials they store, and its
specialization to a group, where one stored prefix total per position answers every range.

Read the first three concepts in that order. The general concept states the monoid's laws, the decomposition
a query performs and the rebuild an update performs; the specialization shows how little of that
survives once inverses exist - the tree leaves, and a range becomes one combination with an inverse.
The maintained fold is the same idea without the sequence: partial results over any graph without
cycles, of which a segment tree is the complete binary tree.
The family's applications group under the general concept's variations, each named for the shape of
the partials it stores.
