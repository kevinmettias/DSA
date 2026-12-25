# Ordered set

## Definition

Keep a set of distinct values under a total order through insertions and deletions, and answer whether a
value is held and which held values are least and greatest. It is the sorted domain of the boundary
searches made dynamic: where a sorted array is searched by bisection and rebuilt on every change, an
ordered set changes and stays searchable. The concept is the contract, not a structure: balanced search
trees are one family of realizations, skip lists and B-trees others. The library states it as
`IOrderedSet` - insert, membership and the two extremes - refined by `IRemovableOrderedSet` (delete) and
`IOrderStatisticSet` (select and rank), and realizes it with five search trees and a skip list.

## Mathematical foundations

The held values form a finite subset of a totally ordered universe, so they have one sorted sequence, and
membership, the extremes, a value's rank and the k-th smallest are all defined by the order alone. The
order must be total and strict on the distinct values held, so equal values are one value. In the
comparison model a membership question over n values needs at least `log2 (n + 1)` comparisons in the
worst case: an unsuccessful search must tell apart the n + 1 gaps around the values, and each comparison
splits the gaps still possible into at most two groups, its equal outcome only ending a successful search.
So every comparison-based realization pays a logarithmic number of comparisons per question at best. A
binary search tree meets the bound by keeping every value of a node's left subtree less than the node's
and every value of its right subtree greater, and balance keeps its height O(log n) - an AVL tree by
bounding every node's height difference by one (height about `1.44 log2 n`), a treap by random priorities
in heap order (expected O(log n)), a red-black tree by its colour rules (at most `2 log2 (n + 1)`). A skip
list meets it in expectation with towers of random height, a B-tree with nodes of many keys.

## Computational model

The objective is to answer membership and extremum questions after every update. The state is the set of
held values; insert adds a value not held, delete removes one, membership and the extremes read the set
without changing it. A realization chooses how that state is kept: a search tree as nodes linked by left
and right children, with whatever its balance scheme stores - a height, a priority, a colour, and for
order statistics a subtree size. There insert descends to an empty position by comparisons and attaches a
node, then repairs balance on the way back; delete removes the node or its in-order successor and repairs
the same way; membership descends without changing anything; the extremes follow the leftmost and
rightmost spines.

## Preconditions

The comparer must be a strict total order on the values that does not change while they are held, and
every operation must use the same one: a value inserted under one order and searched under another is
looked for in the wrong place. Values must not be mutated in a way that moves them in the order while they
are held.

## Invariants

The held values are distinct under the set's comparer, and the set's answers follow its order. Each
realization keeps an invariant that lets it answer quickly: a search tree keeps every left-subtree value
less than its node's and every right-subtree value greater, plus its balance invariant - the AVL tree's
height difference of at most one, the treap's heap order on priorities, the left-leaning red-black tree's
colour rules - and an order-statistic tree keeps each node's size equal to its subtree's count. Rotations,
the trees' shared repair, preserve the in-order sequence and so the search-tree invariant.

## Derivation

Start from a sorted array: membership by bisection is O(log n), but an insertion shifts O(n) elements.
What the questions need is only that the sorted order be recoverable along a short path of comparisons,
not that it be contiguous. A search tree realizes that: its in-order walk is the sorted sequence, a
comparison still halves the candidates at each node, and an insertion only attaches a leaf. A tree built
in sorted order degenerates to a path, so add a balance rule that bounds the height and repair it with
rotations, which change the shape without changing the order. Augment each node with its subtree's size
and the k-th value is found by comparing k with the left subtree's size on the way down. A skip list
reaches the same bound by sampling levels of a sorted linked list instead.

## General implementation

The search trees satisfy the contracts at their level: `BinarySearchTree`, `AvlTree`, `Treap` and
`LeftLeaningRedBlackTree` are removable ordered sets, and `OrderStatisticTreap` and
`OrderStatisticLeftLeaningRedBlackTree` answer select and rank as well. Every tree finds, ranks and selects
through `SearchTreeDescent` and answers the extremes through `SearchTreeExtremes`. The balanced trees share
`BinaryTreeRotations`, and a tree that also keeps sizes shares every step with the one that does not: the
treaps link through `PriorityLinks` and the red-black trees through `LeftLeaningLinks`, each told what a
node keeps about its subtree. The order is a dimension of `AvlTree<TValue, TComparer>`, whose
comparer is a struct type argument - `NaturalOrderComparer` compiles the value's own comparison inline,
`RuntimeComparer` carries a comparer object - while the other trees take a comparer object. One contract
suite holds every tree to a sorted-set model under random inserts, deletes and lookups, extremes included,
and holds `SkipList` - a sorted linked list whose nodes stand in random express lanes, balanced by random
heights rather than by restructuring - to the same model under the removable contract.

## Specialization axes

The realization decides the representation: a linked search tree, a skip list, a block-structured B-tree,
or a sorted array once the set stops changing. Within the search trees, the balance scheme decides how
height is bounded and what each node stores - nothing, a height, a random priority or a colour - and with
it whether the bound is worst-case or expected. The order decides which way each comparison sends a search
and whether it compiles inline or is called through an object. The augmentation decides which questions
beyond membership the realization answers, such as rank and selection from subtree sizes.

## Failure conditions

A comparer that is not a strict total order, or one that changes while values are held, sends searches the
wrong way and reports held values missing. A plain search tree fed sorted input degrades to a path, so its
operations become O(n) and a recursive delete can overflow the stack. An augmentation not refreshed after
a rotation reports wrong ranks while membership still works.

## Deviations

Beside the search trees the library has one realization that is not a tree, `SkipList`, held by the
same contract suite - the evidence that the contract does not depend on a tree; a B-tree would be another
realization under the same contracts, not another concept. The trees take
the order as a comparer object except the AVL tree, which takes it as a type argument; the AVL tree
represents the family for that dimension until measurement shows whether the others should follow. A hash
set answers membership in expected O(1) without answering order at all, which is why it is not an ordered
set.

## Complexity

With n values held, every comparison-based realization needs at least `log2 (n + 1)` comparisons per
membership question in the worst case. A balanced tree answers membership, insert, delete and the extremes
in O(log n) comparisons - worst case for the AVL and red-black trees, expected for the treap - and select
and rank in O(log n) when augmented with sizes; space is n nodes with two links each plus the scheme's
field. A skip list matches it in expectation; a sorted array answers questions in O(log n) but pays O(n)
per update. A plain search tree is O(h) per operation, O(n) in the worst case.

## Interview derivation

Asked to keep a stream's values and answer "is x present, and what is the smallest so far", a candidate
who re-sorts a list on each insertion pays O(n log n) per insert; noticing that each question needs only a
short path of comparisons, not a fully sorted list, they reach for an ordered set - in C#, `SortedSet<T>`,
a red-black tree - and answer each in O(log n). Asked once the stream ends to answer many such questions,
they realize the dynamic structure is no longer earning anything: an in-order walk into a sorted array and
a bisection per question does the same with contiguous memory.