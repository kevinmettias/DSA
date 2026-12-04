The recursive-decomposition family computes each node's result by combining its children's. Study the
four tiers in the order their guarantees narrow: the graph fold, which may share descendants and form
cycles and so memoizes and checks; the DAG fold, which trusts acyclicity and drops the check; the tree
fold, which trusts unique ancestry and drops the memo; and the binary-tree fold, which fixes each node
to two children.

Each tier is a specialization of the one before it, and the specialization records on their concept
pages state what the next guarantee removes. Read them in that order: the graph fold's page states the
invariant every application keeps, and each later page removes one thing the earlier one still had to
do. The family's problems group under the variations of the two tiers that have them, so the same
problem is met twice from a recursion written by hand and a call into the library's fold.
