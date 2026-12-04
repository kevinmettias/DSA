# Tree fold

Combine each node with its children's results once unique ancestry is taken as trusted, so the memo of
the DAG fold leaves: every node has exactly one parent, and nothing is evaluated twice. What the fold
computes is its algebra's choice - a height, a diameter, or a breadth-first walk that ends at the first
leaf. The library implementation is `TreeFold`.

## Specialization: DAG fold to Tree fold

### The guarantee added

Unique ancestry: every reachable node but the root has exactly one parent, so no descendant is shared
between two paths. `ITreeTopology` states the guarantee.

### The state and operations removed

The completed-result memo of `MemoizedFold`, the dictionary that holds it and the lookup every node
performs before folding. With nothing shared, a node is folded at most once and the cache has nothing
to reuse.

### The proof obligation

The caller must supply an `ITreeTopology` witness. Unique ancestry is stated by the type argument and
never checked at run time.

### What fails when the guarantee is false

A node reached by two paths is folded once per path. A shared subtree is then recomputed, so a
non-idempotent or stateful algebra double-counts it and the result is wrong, while the cost grows with
the number of paths rather than the number of nodes - exponential in the worst case where the DAG fold
was linear.

### The complexity changed

For a genuine tree both are O(n) time. The DAG fold also needs O(n) auxiliary memo; the tree fold keeps
only the recursion stack and the fold's own stack, so its auxiliary state is O(height). If unique
ancestry is false, the tree fold's time degrades from O(V + E) to one visit per path.

### The kind of specialization

A capability added - unique ancestry is promised by the topology - realized by a representation that is
chosen, the absence of a memo.

### How each property is realized

By a static policy: the ancestry guarantee is the struct type argument the caller names, and the memo's
removal is a different policy (`RecursiveFoldEvaluation`) handed to the same fold recursion.

### The abstractions eliminated

The `MemoizedFold` cache and its dictionary; the fold's memory is the recursion stack and its result
stack, nothing retained per node.
