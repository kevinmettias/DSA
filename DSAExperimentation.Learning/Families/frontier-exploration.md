The frontier-exploration family is the reaching of every state of a space, once, from a source,
through a successors relation, by holding discovered states in a frontier and expanding one at a
time. Study it from the general case outward: frontier exploration, whose specializations differ in
the frontier's order; the priority queue that a best-first frontier keeps, and its specialization to a
binary heap; and the specialization to weighted edges, where each state's frontier key is the least
cost found to it so far.

Read the four concepts in that order. The general concept states the loop, the visited invariant and
what each frontier order makes true - a layer, a path, a least key; the priority queue states what a
least-key frontier must answer after every change and how a heap keeps order along paths only; the
binary heap shows what binding the arity to two removes; the weighted search adds the relaxation and
the guarantee the non-negative weights buy, that a state's first removal carries its final cost. The
family's applications group under the concepts' variations, each named for the frontier or the queue
it keeps.
