# Binary heap

## Definition

The priority queue kept as a heap-ordered complete binary tree: every node has at most two children,
every level is full except possibly the last, whose nodes sit as far left as they can, and no child
outranks its parent. The concept is that shape and that order, not a memory layout. Its usual
realization lays the tree out level by level in one array, where a node's parent is `(i - 1) >> 1` and
its children are `2i + 1` and `2i + 2`, so the tree costs no pointers; linked nodes realize the same
tree. The library realizes it in arrays at two rungs: `BinaryHeap`, whose shape and sift are written for
two children while the storage and order stay open, and `Heap`, written by hand over its own array with
only the order open.

## Mathematical foundations

A complete binary tree of n nodes has height `floor(log2 n)`. Numbering its nodes in breadth-first order
gives `0 .. n - 1` with no gaps, the parent of node i being `floor((i - 1) / 2)` - a property of the shape,
which is why an array can hold it without gaps, not a requirement that it be held in one. The heap order
makes the root a best element by transitivity of the strict weak order. A sift restores the order along
one root-to-leaf path because nodes off the path keep their parent-child relations: moving an element up
past an outranked parent, or down past an outranking child, changes the order only between the two nodes
swapped.

## Computational model

The objective is the best-element question answered after every push and pop. The state is a complete
binary tree in heap order holding the n elements. Push attaches the element at the next position of the
last level, which keeps the tree complete, and sifts it up while it outranks its parent; pop moves the
element at the last position to the root, removes that position and sifts the element down while a child
outranks it, taking the first of two equal children; peek reads the root. How the next and last positions
are found is the realization's: in the array they are indexes n and n - 1, in linked nodes a walk from the
root along the binary digits of n. Each operation ends when the moved element stops where its parent
outranks or ties it and no child outranks it.

## Preconditions

The order must be a strict weak order fixed while elements are held, as for every priority queue. A
realization over storage the caller supplies must start from empty storage, which `BinaryHeap` checks: a
heap built over elements it did not place could violate the heap order from the start. A fixed buffer
bounds how many elements may be held.

## Invariants

The tree is complete, and every node other than the root is outranked or tied by its parent. During a sift
only the moving element's position can violate the order. In the array realization the prefix of length n
is exactly the held multiset and the parent of index `i > 0` is `(i - 1) >> 1`.

## Derivation

Take the general heap - order, shape, storage and maintenance each a type argument - and fix the shape to
two children. The d-ary index arithmetic becomes shifts, and the loop over a node's d children becomes two
comparisons with no loop at all. With the shape fixed, the swap sift can be written into the heap rather
than called through a maintenance witness, so the composition's two remaining abstractions in the hot path
are gone; the storage and the order can stay open, because both are struct type arguments the compiler
resolves per configuration. Fix the storage as well, over one concrete array, and the result is `Heap`:
the most specialized heap the library has along the shape, storage and maintenance axes, with the order
still open. No library heap eliminates the order; a dedicated minimum binary heap would.

## General implementation

`BinaryHeap<Element, TOrder, TStorage>` writes the binary shape and the swap sift directly, with
`HighestOf` choosing among a node and its two children, and leaves the storage (`IIndexedBuffer`) and the
order (`IHeapOrder`) open. `Heap<Element, TOrder>` additionally fixes the storage to its own array and
keeps the order open. Both answer `IPriorityQueue` and are held by its contract suite, and the
heap-maintenance tests show they release the same elements in the same order as every composed
configuration, ties included.

## Specialization axes

Three axes remain once the arity is bound: the representation, an implicit array tree or linked nodes; the
storage, where a fixed buffer bounds the heap and a segmented one avoids reallocation; and the order,
minimum, maximum or any strict weak order over the element. The maintenance is no longer an axis; it is the
swap sift written for two children. Key identity is outside this concept: a binary heap that changes a
key's priority in place is `IndexedHeap`, a keyed queue over the same arithmetic.

## Failure conditions

A non-empty starting buffer is refused rather than trusted. An order that is not a strict weak order, or
an element mutated while held, can leave a non-best element at the root, exactly as for any heap. A fixed
buffer refuses the push that would overflow it.

## Deviations

`BinaryHeap` keeps the storage and the order open; `Heap` fixes the storage and keeps the order open, so
neither eliminates every dimension, and the library has two binary rungs rather than one. The composed
heap over `BinaryHeapIndex` is a third, with the shape bound but the maintenance still a witness. They are
kept apart because the frontier experiments compare exactly these bindings, and none of them is the other
configured. Every library binary heap is an array realization; the only linked heap-ordered binary trees
are the leftist and skew heaps, which give up completeness to meld.

## Complexity

Peek is O(1); push is at most `floor(log2 n)` comparisons and swaps; pop is at most two comparisons per
level, `2 floor(log2 n)` in all. The array realization's space is the n elements and nothing else; a
linked one adds two or three links per node. Against the d-ary heap the binary heap has the longest paths
and the fewest comparisons per level, which for pops is the better trade at small d.

## Interview derivation

Asked to implement a priority queue from scratch, a candidate who reaches for a balanced tree pays
pointers and rotations for an order no one asks for; realizing only the minimum is ever read, they keep
order along paths only in a complete binary tree, then lay that tree out in an array, computing parent and
children by `(i - 1) / 2` and `2i + 1`. Push appends and sifts up, pop moves the last element to the root
and sifts down, each O(log n).

## Specialization: Priority queue to Binary heap

### The guarantee added

Every node of the complete tree has at most two children. In the array realization a node's relatives are
then at `(i - 1) >> 1`, `2i + 1` and `2i + 2`, computed by shifts, and a sift compares two children per
level.

### The state and operations removed

The shape witness and its calls, the maintenance witness and its calls, and the loop over a node's d
children: a level of the descent is two comparisons written out.

### The proof obligation

The binary arithmetic must name the same parent and children the d-ary arithmetic names at `d = 2`, and the
written sift must take the first of two equal children as the general sifts do; the heap-maintenance tests
check both, the binary heap leaving the composed binary heap's array after every operation.

### What fails when the guarantee is false

A shape with more than two children cannot be expressed: the binary arithmetic skips every child past the
second, so an element can sit above a child that outranks it and a pop releases a non-best element.

### The complexity changed

None asymptotically: push and pop stay O(log n). Per level the shape and maintenance calls and the child
loop go.

### The specialization mechanism

A parameter fixed - the arity, to two - and a component replaced: the maintenance witness by a sift
written for that arity.

### How each property is realized

By static policy for what stays open - the storage and the order are struct type arguments - and by
written code for what was bound: the shifts and the two-child comparison are in the heap's own methods.

### The abstractions eliminated

`ICompleteTreeIndex` and `IHeapMaintenance` leave the binary heap; `IIndexedBuffer` and `IHeapOrder`
remain. `Heap` eliminates the storage abstraction as well; the order remains in both.

### The replaced contract

`ComposedHeap` and `DaryHeap` configured over `BinaryHeapIndex`, under `IPriorityQueue` - only the binary
configurations, not every shape the general heap admits.

### The dimensions bound and left open

Bound: the shape, to two children; the maintenance, to the swap sift. Left open: the storage and the order.
Eliminated: the shape and maintenance witnesses and the per-level child loop.

### The resource change

None in storage - the same n array slots; per operation the witness calls and the child loop go. The
heap-sift experiment measures the dedicated sift against the general top-down walk over the same binary
array.
