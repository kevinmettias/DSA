# Tree fold

Combine each node with its children's results once unique ancestry is taken as trusted, so the memo of
the DAG fold leaves: every node has exactly one parent, and nothing is evaluated twice. What the fold
computes is its algebra's choice - a height, a diameter, or a breadth-first walk that ends at the first
leaf. The library implementation is `TreeFold`.
