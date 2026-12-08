# Ordered set

## Definition

Keep a set of distinct values under a total order through insertions and deletions, and answer whether a
value is held and which held values are least and greatest, each by comparisons along one root-to-leaf path
of a search tree. It is the sorted domain of the boundary searches made dynamic: where a sorted array is
searched by bisection and rebuilt on every change, an ordered set changes in place and stays searchable.
The library states it as `IOrderedSet` - insert, membership and the two extremes - refined by
`IRemovableOrderedSet` (delete) and `IOrderStatisticSet` (select and rank).

## Mathematical foundations

A binary search tree keeps every value in a node's left subtree less than the node's and every value in
its right subtree greater, so an in-order walk reads the set sorted and a search for a value decides left
or right at each node from one comparison. The order must be total and strict on the distinct values held,
so equal values are one value. A tree of height h answers a search in at most h + 1 comparisons; balance
keeps h at O(log n) - an AVL tree by bounding every node's height difference by one, which bounds the
height by about `1.44 log2 n`, a treap by random priorities in heap order, which makes the expected height
O(log n), a red-black tree by its colour rules, which bound the height by `2 log2 (n + 1)`.

## Computational model

The objective is to answer membership and extremum questions after every update. The state is the tree,
its nodes linked by left and right children, with whatever each balance scheme stores - a height, a
priority, a colour, and for order statistics a subtree size. Insert descends to an empty position by
comparisons and attaches a node, then repairs balance on the way back; delete removes the node or its
in-order successor and repairs the same way; membership descends without changing anything; the extremes
follow the leftmost and rightmost spines. Each operation ends at a leaf, a found node or an empty position.

## Preconditions

The comparer must be a strict total order on the values that does not change while they are held, and
every operation must use the same one: a value inserted under one order and searched under another is
looked for down the wrong side. Values must not be mutated in a way that moves them in the order while
they sit in the tree.

## Invariants

For every node, the values in its left subtree are less than its value and those in its right subtree
greater, under the set's comparer. Each scheme keeps its balance invariant - the AVL tree's height
difference of at most one, the treap's heap order on priorities, the left-leaning red-black tree's colour
rules - and an order-statistic tree keeps each node's size equal to its subtree's count. Rotations, the
shared repair, preserve the in-order sequence and so the search-tree invariant.

## Derivation

Start from a sorted array: membership by bisection is O(log n), but an insertion shifts O(n) elements.
Replace the array by a tree whose in-order walk is the sorted sequence: a comparison still halves the
candidates at each node, and an insertion only attaches a leaf. A tree built in sorted order degenerates
to a path, so add a balance rule that bounds the height and repair it with rotations, which change the
shape without changing the order. Augment each node with its subtree's size and the k-th value is found
by comparing k with the left subtree's size on the way down.

## General implementation

The search trees satisfy the contracts at their level: `BinarySearchTree`, `AvlTree` and `Treap` are
removable ordered sets, `LeftLeaningRedBlackTree` is an insert-only ordered set, and `OrderStatisticTreap`
answers select and rank as well. The balanced trees share `BinaryTreeRotations`, and every tree answers the
extremes through `SearchTreeExtremes`. The order is a dimension of `AvlTree<TValue, TComparer>`, whose comparer is a struct
type argument - `NaturalOrderComparer` compiles the value's own comparison inline, `RuntimeComparer` carries
a comparer object - while the other trees take a comparer object. One contract suite holds every tree to a
sorted-set model under random inserts, deletes and lookups, extremes included.

## Specialization axes

The balance scheme decides how height is bounded and what each node stores - nothing, a height, a random
priority or a colour - and with it whether the bound is worst-case or expected. The order decides which
side each comparison takes and whether it compiles inline or is called through an object. The augmentation
decides which questions beyond membership the tree answers, such as rank and selection from subtree sizes.
Deletion support decides between the insert-only and the removable contracts.

## Failure conditions

A comparer that is not a strict total order, or one that changes while values are held, sends searches
down the wrong side and reports held values missing. A plain search tree fed sorted input degrades to a
path, so its operations become O(n) and a recursive delete can overflow the stack. An augmentation not
refreshed after a rotation reports wrong ranks while membership still works.

## Deviations

The left-leaning red-black tree is insert-only in the library, so it satisfies `IOrderedSet` and not the
removable contract. The trees take the order as a comparer object except the AVL tree, which takes it as a
type argument; the AVL tree represents the family for that dimension until measurement shows whether the
others should follow. A hash set answers membership in expected O(1) without answering order at all, which
is why it is not an ordered set.

## Complexity

With n values held, a balanced tree answers membership, insert, delete and the extremes in O(log n)
comparisons - worst case for the AVL and red-black trees, expected for the treap - and select and rank in
O(log n) when augmented with sizes. Space is n nodes with two links each plus the scheme's field. A plain
search tree is O(h) per operation, O(n) in the worst case.

## Interview derivation

Asked to keep a stream's values and answer "is x present, and what is the smallest so far", a candidate who
re-sorts a list on each insertion pays O(n log n) per insert; noticing that only order along one path is
needed per question, they reach for a balanced search tree - in C#, `SortedSet<T>` - and answer each in
O(log n). Asked once the stream ends to answer many such questions, they realize the tree's balancing is
no longer earning anything: an in-order walk into a sorted array and a bisection per question does the same
with contiguous memory.
