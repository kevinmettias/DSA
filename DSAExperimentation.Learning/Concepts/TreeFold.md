# Tree fold

## Definition

Combine each node with its children's results once unique ancestry is taken as a guarantee, so every
node is folded exactly once and nothing has to be remembered between visits. A tree has no shared
descendant and no cycle, so the recursion that folds the children already suffices; what the fold
computes is its algebra's choice - a height, a diameter, a size, or a verdict derived from its
children. The library implementation is `TreeFold`, constrained on `ITreeTopology`.

## Mathematical foundations

Unique ancestry says every reachable node but the root has exactly one parent; with acyclicity it
makes the reachable structure a rooted tree. A rooted tree's dependency relation is well-founded and,
unlike a DAG's, has exactly one path from the root to each node, so a node is reached once and a
bottom-up value exists by structural induction without any memo. The algebra's purity - `Combine` is
a function of the node and its children's results alone - makes that value unique and independent of
the order children are folded in. The recurrences the algebra may express are ordinary structural
ones: a height is one plus the tallest child's height, a size is one plus the children's sizes, a
diameter is the best path through the node or the best within a child. When a node's label combines
with its children's values through an associative operation with an identity, the monoid laws say
the grouping does not matter; the library's algebra also shows `Combine` the node, so it states
purity instead.

## Computational model

The objective is to compute an aggregate over the tree - to measure or to decide - with the root's
result the answer when the result is the whole answer. The state is the current node and the stack of
its children's finished results; there is no memo and no path set. The transitions are: fold each
child in the topology's child order, combine the node with the children's results, and return. The
evaluation policy is chosen from the evaluation strategy: recursive post-order by default, which
keeps state on the call stack, or an iterative breadth-first discovery followed by reverse-order
combination, which keeps it in collections instead. Termination is immediate from finiteness: the
recursion depth is the tree's height and every node is visited once.

## Preconditions

The caller supplies an `ITreeTopology` witness, which states unique ancestry and acyclicity as
type-level promises; the fold never checks them. The algebra is pure and total, and `TNode` is a
reference type. For the iterative evaluation the algebra must be pure, which is exactly the rule the
interface states: recursive and iterative orders differ, so only a pure `Combine` gives both the same
result. A stateful algebra keeps its state behind a reference, because the algebra is copied down the
recursion and a value field would be written into a copy.

## Invariants

The structural invariants are unique ancestry and acyclicity, promised by `ITreeTopology` and
verified, if at all, by a contract suite; there is no sharing to memoize and no cycle to detect. The
algorithmic invariant is that each node is combined exactly once, after all of its children and only
with their results, so its value is a function of its descendants. The recursion consumes no more
than the tree's height in call frames, and the result stack holds the open nodes' child results,
bounded by the number of children along the current path. The fold's own value never depends on the
evaluation strategy, because a pure `Combine` cannot observe the order.

## Derivation

Start from the DAG fold and remove the memo. Unique ancestry means no descendant is reached twice, so
a cache has nothing to reuse and its per-node lookup only costs time; the recursion alone folds the
tree in one visit per node. What remains to choose is how to compute it: recursion is the direct form
and matches the tree's shape, while a stack-safe form trades the call stack for a breadth-first
discovery and a reverse-order combination. The algebra decides what is computed, so the same traversal
yields a height, a size, a diameter, or a pair of them when two algebras are zipped. This is the tier
at which a hand-written binary-tree recursion and the library's generic fold are the same computation
with different amounts of machinery.

## General implementation

`TreeFold.Fold` returns `algebra.Empty` for a null root; otherwise it delegates to the evaluation
strategy's `Evaluate`. The strategy-parameterless overloads default to `RecursiveFoldEvaluation`,
which folds children in the topology's order, pushes each result, combines, and pops - its own
recursion rather than the memoizing tiers', because a memo policy is free only when the JIT inlines
it and it does not with a reference-type node. The `IFoldEvaluationStrategy` overloads accept
`IterativeFoldEvaluation`, which discovers nodes breadth-first and combines them in reverse discovery
order, so a deep tree cannot overflow the call stack. `TreeMetrics` builds the common algebras on this
tier - `Height`, `Size`, `Diameter`, and `HeightAndSize` through a `ZipFoldAlgebra` that runs two
algebras in one pass - and the LeetCode solutions call it rather than restating a traversal. Every
type argument is a struct witness, so each closing type is its own instantiation and `Combine` is a
direct inlined call.

## Specialization axes

What varies is the topology guarantee - none, acyclic, uniquely ancestral, or two-slot - and its
removal of state is what the specialization records state. At the tree tier there are two further
axes: the evaluation strategy, recursive or iterative, which changes how the result is computed and
not what it is; and the algebra, which changes the value entirely. The child order is a third, minor
axis, fixed by `NaturalChildOrder` unless a caller supplies another. This section names the axes; the
records on the page state what each guarantee removes and what proof obligation it adds.

## Failure conditions

If unique ancestry is false, a node reached by two paths is folded once per path, so a non-idempotent
or stateful algebra double-counts a shared subtree and the result is wrong, while the time grows with
the number of paths rather than the number of nodes - exponential in the worst case where the DAG fold
was linear. The recursive strategy's depth is the tree's height, so a pathologically deep tree can
overflow the call stack; `IterativeFoldEvaluation` avoids that at the cost of O(n) collections. An
algebra that is not pure can disagree between the recursive and iterative strategies, since they call
`Combine` in different orders. A null root yields `algebra.Empty`, which every algebra must define so
that the empty tree has a value.

## Deviations

An early-stopping application is a reduce, not a fold. Minimum Depth's breadth-first strategy walks
the tree level by level and stops at the first leaf, a single accumulator over a chosen linearization
with a stop rule; a fold's `Combine` is pure and has no way to stop, so the library expresses this as
`Reduce.Tree` in `BreadthFirstReduceOrder`, with a `StopsEarly` algebra, rather than as a `TreeFold`.
It still reads the same topology, and the page groups it under the level-order-first-leaf variation,
which names that breadth-first first-leaf computation. The library limit is the fold's lack of a stop
channel; the mathematical point is that reducing to one accumulator is a different operation from
folding the tree into its shape, even when both visit the same nodes.

## Complexity

For a tree of n nodes the fold costs O(n) time - each node and each child link is processed once - and
O(h) auxiliary state when each node's arity is bounded, as it is for the binary-tree tier: recursion
uses O(h) call frames and at most a bounded number of child results per open node. An arbitrary n-ary
tree's result stack is bounded by the child counts along the current path, at most n, so its
auxiliary state is O(n); the iterative strategy uses O(n) collections. Per node the work is
the child-order application and the inlined `Combine`. Under the slice problems' constraints:
Maximum Depth folds `n <= 10^4` nodes in O(n) with recursion depth at most n, returning the height in
nodes through `TreeMetrics.Height`; Diameter folds `n <= 10^4` nodes in O(n) through
`TreeMetrics.Diameter`, whose algebra scans each node's children once for the top two heights and the
largest child diameter, where the recompute-per-node reference on the binary-tree page takes
O(n^2) on a chain; Minimum Depth's breadth-first reduce enters each node down to the shallowest leaf
once and none below it - at most O(n) nodes - for `n <= 10^5`, stopping earlier than a full walk when
the shallowest leaf is not at the bottom.

## Interview derivation

Ask "what must a subtree report to its parent, and is that all the parent needs?" If the answer is a
fixed-size report - a height, a pair of numbers, a yes/no verdict - the tree folds: write the
post-order recursion returning that report, and the root's report is the answer. If the answer is an
extremum over all nodes as well as a report upward, either return both in one record or carry the
extremum in an accumulator, but keep the upward report compositional. Choose recursion for clarity and
an explicit stack or a level walk when the height could be large; a level-order walk that can stop
early is a reduce, not a fold. In an interview, state the structural assumption - each node one
parent - because it is what makes one visit per node correct, and note that the minimal solution
drops the generic algebra for a function returning the report directly.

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
only the recursion stack and the fold's own stack, so its auxiliary state is O(height) call frames
plus the open path's child results - O(height) when arity is bounded, at most n otherwise. If unique
ancestry is false, the tree fold's time degrades from O(V + E) to one visit per path.

### The specialization mechanism

A capability added - unique ancestry is promised by the topology - realized by a representation that is
chosen, the absence of a memo.

### How each property is realized

By a static policy: the ancestry guarantee is the struct type argument the caller names, and the memo's
removal is a different policy (`RecursiveFoldEvaluation`) handed to the same fold recursion.

### The abstractions eliminated

The `MemoizedFold` cache and its dictionary; the fold's memory is the recursion stack and its result
stack, nothing retained per node.

### The replaced contract

The DAG fold's result over a tree: on any `ITreeTopology`, `TreeFold.Fold` answers what `DagFold.Fold`
answers, under the same `IFoldAlgebra`.

### The dimensions bound and left open

Bound: the topology tier, from a DAG to a tree. Left open: the representation and identity, the child
order, the evaluation (recursive or iterative, `IFoldEvaluationStrategy`) and the algebra. Eliminated:
the memo, whose storage the DAG fold chose by overload.

### The resource change

The O(n) memo and its lookup per node leave; what remains is O(height) call frames and the open path's
child results.
