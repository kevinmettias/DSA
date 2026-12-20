# Binary-tree fold

## Definition

The tree fold once each node has at most two named child positions, so a node combines a left result
and a right result by name. Constraining a rooted tree to that shape is a mathematical refinement of
the general rooted tree; whether the two positions are represented by fields, array indices or labeled
graph edges is a separate representation decision. It is the shape a hand-written `BinaryTreeNode`
recursion occupies: a height is one plus the taller child, a verdict is the conjunction over both
subtrees, and a best path either passes through the node or lies within one child. The library reaches
it by folding with `TreeFold` over `BinaryTreeTopology`, which presents a node's present slots left
before right.

## Mathematical foundations

A binary tree is a rooted tree in which each node has at most two children and the two slots are
ordered. The fold is the tree tier's structural recursion restricted to that shape, so unique ancestry
and acyclicity make each node's value well-defined by structural induction. The recurrences are the
mathematics of the shape: the height `h(v) = 1 + max(h(left), h(right))` with a missing side counting
as zero; the diameter through `v` is `h(left) + h(right)` in edges, and the tree's diameter is the
largest of it and the children's diameters; balance holds when both subtrees are balanced and their
heights differ by at most one; and the maximum downward gain is `value(v) + max(0, gain(left),
gain(right))`, the clamp to zero because a negative branch is never worth extending. Each is a
composition of the children's reports alone, which is what makes it a fold.

## Computational model

The objective is to optimize an extremum or decide a verdict over the tree, with the root's result the
answer when the report is the whole answer; some applications also keep an extremum over all nodes
beside the upward report. The state is the current node and the two child reports, held on the
recursion or result stack. The transitions are: fold the left child, fold the right child, combine the
node with the two reports in left-then-right order, return. The evaluation policy is post-order
recursion. Termination is the tree's finiteness, with the recursion depth equal to its height.

## Preconditions

The topology is `ITreeTopology`, which promises unique ancestry and acyclicity; `BinaryTreeTopology`
presents each node's non-null `Left` and `Right` through `BinaryTreeChildren`. `BinarySlotFold.Fold`
is written against `IBinaryChildSlotsSource`, which promises only access to two positional slots, not
a tree: acyclicity and unique ancestry are the caller's trusted precondition, and a cyclic graph whose
vertices satisfy the slot interface overflows the recursion (a validated `IBinaryTree` or
`ITreeTopology` is the stronger composite guarantee where available). The algebra is pure and
its result type is fixed before the traversal. A caller that needs to tell a lone left child from a
lone right child cannot do so through this view: `BinaryTreeChildren` compacts missing slots, so a
node with only a right child hands `Combine` one child result exactly as a left-only node does. An
in-order computation, which needs slot identity, is deliberately not expressed over this view.

## Invariants

The structural invariants are unique ancestry, acyclicity, and at most two ordered child slots per
node, promised by the topology. The algorithmic invariant is that a node's report is a function of its
two subtrees' reports alone, computed after both and in left-then-right order; nothing about the rest
of the tree is visible to `Combine`. When an application carries a second aggregate - the best path
seen anywhere, not just at the root - the invariant becomes a pair: the upward report is a function of
the children's reports, and the global extremum is the maximum over the two children's extrema and the
candidate at this node. That the global part is never returned upward is what keeps the report
compositional.

## Derivation

Start from the tree fold and fix the child view to two named slots. The algebra then reads two reports
rather than an arbitrary list, which is the shape of a hand-written recursion: `Height` returns one
plus the taller child, `Balanced` returns a height or a marker once either subtree is unbalanced, and
`Diameter` returns a height beside the best path through the node. The recurrences are derived by
asking what a parent needs from a child: a height for the parent's own height, a balanced flag for the
verdict, or a downward gain the parent may extend. A path that bends through the node cannot be
extended by the parent, so an application needing it keeps it outside the upward report, while one
whose report is a pair can return it - which is why diameter is a fold and the maximum path sum's bent
path is not the root's value.

## General implementation

Two forms. `BinarySlotFold.Fold` (since program S's S5) reads a node's two slots through
`IBinaryChildSlots` - any binary representation a slots source reaches - and hands an
`IBinarySlotFoldAlgebra` the left and right results by name, an absent slot standing for the algebra's
empty value, so it keeps the slot identity the compacted form loses. And `TreeFold.Fold` instantiated
with `BinaryTreeTopology<T>` and `BinaryTreeChildren<T>` is this tier too, and `BinaryTreeTopology.GetChildren` returns the present
slots left before right. A solution either writes the recursion against `BinaryTreeNode.Left` and
`.Right` directly, which is the hand-written form, or calls `TreeMetrics` - `Height`, `Diameter` - which
are `TreeFold`s over the same topology. `BinaryTreeChildren` computes its count and its indexed child
on demand from the two fields, compacting null slots, so the generic n-ary traversal machinery never
special-cases a missing child; the price is the lost slot identity described under Preconditions. Every
type argument is a struct witness, so the closing type is its own instantiation and `Combine` inlines.

## Specialization axes

The step from a general rooted tree to a binary tree is a mathematical refinement: at most two named
child positions is an additional guarantee, not merely a representation choice. How those positions are
represented - fields, array indices or labeled graph edges through a slots source - is the separate
representation axis. Within the shape, the algebra is the axis that matters - height, balanced verdict,
shortest leaf, bent-path product, or diameter - and each is a different composition of the same two
reports. A third axis is whether the application is written as a hand-written `BinaryTreeNode`
recursion or as a `TreeFold`/`TreeMetrics` call, which changes the machinery and not the recurrence.
The page's related-concepts section records the refinement; this section names only what varies.

## Failure conditions

An algebra that relies on slot position when one side is missing reads the compaction wrong: a lone
right child arrives at index zero, so a combination that expects it at index one silently uses the
wrong case - the reason an in-order walk keeps its own recursion. A marker convention must not collide
with a legitimate result: the balanced strategy's `-1` is safe because heights are non-negative, and
the maximum path sum's `int.MinValue` seed is safe because the path sum lies within the constraints'
range (at least `-3 * 10^7` for `n <= 3 * 10^4` and `value >= -1000`), so it can never equal a real
answer. Recursion depth is the tree's height, so a maximally skewed tree at a problem's node bound is
the limit case for stack space. A missing topology witness means the tier cannot be named at all.

## Deviations

Maximum path sum does not require a deviation from the fold. Generalizing the algebra's result type to a
product report removes the apparent need for external mutable state:

    Report:
        BestDownwardGain
        BestPathAnywhere

    DownwardGain =
        value + max(0, left.DownwardGain, right.DownwardGain)

    BestPathAnywhere =
        max(
            left.BestPathAnywhere,
            right.BestPathAnywhere,
            value
                + max(0, left.DownwardGain)
                + max(0, right.DownwardGain)
        )

The empty report is `(0, int.MinValue)`, so a missing side contributes no path and no gain. The root's
`BestPathAnywhere` is the answer, and the recurrence is a pure product fold just as diameter's
`(height, best path)` report is. The composed strategy `MaxPathSumByProductFold` runs that report
through `TreeFold`; the interview strategy `MaxPathSumByGainRecursion` keeps a running `ref best`
instead, which is an implementation choice for that loop, not a mathematical necessity. The two reference
strategies outside this variation deviate from the single pass: the top-down balance check and the
per-node height recomputation derive their answers without the fold and pay a higher cost for it.

## Complexity

For a binary tree of n nodes the fold costs O(n) time and O(h) auxiliary state, where h is the height:
each node's report is combined from its two children's once, and recursion uses O(h) frames plus a
bounded number of results per open node. Under the slice problems' constraints: Maximum Depth folds
`n <= 10^4` nodes in O(n) with depth at most n; Balanced's bottom-up recursion is O(n) over
`n <= 5000`, while the top-down reference re-measures each subtree once per ancestor, O(n log n) on a
balanced tree and O(n^2) on a chain; Minimum Depth's recursion is O(n) over `n <= 10^5` and may descend
the long side of a one-child node before reaching the shallow leaf, so its depth can reach n; Maximum
Path Sum folds `n <= 3 * 10^4` nodes in O(n) with one constant-time combine per node; Diameter's
recompute-per-node reference costs O(n^2) on a chain (every node re-measures both subtrees) and
O(n log n) on a balanced tree, for `n <= 10^4`, where the fold on the tree page is O(n).

## Interview derivation

Ask "what does a subtree need to report upward, and is that enough for the parent?" For height it is
one integer; for balance it is a height plus a verdict, which can be a marker; for diameter it is a
height plus the best path within the subtree; for maximum path sum it is a product of the best
downward gain and the best path anywhere in the subtree. Write the post-order recursion returning
exactly that report, with a missing child contributing the identity (zero height and no path). A
running mutable accumulator alongside the recursion is an implementation choice that avoids widening
the result type, not a mathematical requirement: the product report carries the global part to the
root and keeps the fold pure. The minimal solution drops the generic algebra and writes the recursion
over `Left` and `Right` directly, but the reasoning is the same: the report is what makes one visit
per node correct, and the shape of the report decides whether the answer is at the root or beside it.

## Specialization: Tree fold to Binary-tree fold

### The guarantee added

Every node has at most two children, each in a named position, left or right (`IBinaryChildSlots`), so a
node's result can be stated from exactly two child results.

### The state and operations removed

The children view and its compaction of absent slots, the span the general algebra receives, and the
fold's stack of child results: a node's two results come back as two values.

### The proof obligation

The slots source must answer each vertex's two positions truthfully - `HasChildIn` true exactly for an
occupied slot - which every implementer of the slot contract is held to by its contract suite; the
algebra's empty value must be what an absent subtree contributes.

### What fails when the guarantee is false

A node with more than two children cannot be stated through two slots, so the fold never sees the extra
ones; and an algebra whose empty value is not neutral for its combination reports a wrong result for every
node with a missing side.

### The complexity changed

None asymptotically: each node is folded once, O(n) time, with one recursion frame per level, O(height).
Per node the span, its length test and the result-stack writes go.

### The specialization mechanism

A mathematical refinement binds arity to at most two named child positions; how those positions are
represented through a slots source - fields, array indices or labeled graph edges - is the separate
representation decision.

### How each property is realized

By static policy: the slots source and the algebra are struct type arguments, and the two positions are
constants, so each call is direct.

### The abstractions eliminated

The children view, the span-shaped `IFoldAlgebra`, and the evaluation strategy's result stack; what
remains is the slots source and the two-argument algebra.

### The replaced contract

`TreeFold.Fold` over a binary topology, for every algebra the two-slot form can state - which includes
those the compacted form cannot, such as an algebra that tells a lone left child from a lone right one.

### The dimensions bound and left open

Bound: the arity, to two named positions. Left open: the representation, through the slots source (linked
nodes, value vertices), and the algebra. Eliminated: the child order (left precedes right by position),
the evaluation strategy (recursive only) and the children view.

### The resource change

No result stack and no span per node; the recursion depth is the tree's height, as for the recursive tree
fold.
