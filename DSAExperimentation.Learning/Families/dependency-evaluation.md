The dependency-evaluation family computes a value for a node from the values of the nodes it depends
on, evaluating a shared descendant once. Study it from the general case outward: the graph fold, which
may meet shared descendants and cycles and so memoizes each node and reports a cycle, then the DAG
fold, which trusts acyclicity and keeps only the memo, and last the maintained fold, which keeps its
results while the graph changes and repairs the ones a change reaches.

The family is about evaluation order and sharing rather than about the shape of the input. What a
reader should carry away is which guarantee each tier leans on and what it lets that tier drop: the
cycle check leaves when the topology promises acyclicity, and nothing else changes until a later tier
also promises unique ancestry. The maintained fold leans on another promise, that every change is
reported, and drops the walk over everything a result is made from.
