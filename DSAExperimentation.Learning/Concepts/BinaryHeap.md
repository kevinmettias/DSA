# Binary heap

## Definition

The priority queue once each position of the complete tree has at most two children, laid out level by
level in one array: a position's parent is `(i - 1) >> 1` and its children are `2i + 1` and `2i + 2`, so
the tree costs no pointers and every path operation is shifts and comparisons. It is the queue a
hand-written heap implements and the one most frontiers use. The library has it at two rungs:
`BinaryHeap`, whose shape and sift are written for two children while the storage and order stay open,
and `Heap`, written by hand over its own array.

## Mathematical foundations

A complete binary tree of n positions has height `floor(log2 n)`, and its positions in breadth-first order
are exactly the indices `0 .. n - 1`, which is why the array needs no gaps. The heap order - no child
outranks its parent - makes the root a best element by transitivity of the strict weak order. A sift
restores the order along one root-to-leaf path because elements off the path keep their parent-child
relations: moving an element up past an outranked parent, or down past an outranking child, changes the
order only between the two positions swapped.

## Computational model

The objective is the best-element question answered after every push and pop. The state is the array
prefix holding the n elements in heap order. Push appends the element and sifts it up while it outranks
its parent; pop moves the last element to the root and sifts it down while a child outranks it, taking the
first of two equal children; peek reads index zero. The evaluation policy is the order's. Each operation
ends when the moved element stops at a position its parent outranks or ties and no child outranks.

## Preconditions

The order must be a strict weak order fixed while elements are held, as for every priority queue. The
storage must start empty, which `BinaryHeap` checks: a heap built over elements it did not place could
violate the heap order from the start. A fixed buffer bounds how many elements may be held.

## Invariants

For every position `i > 0`, the element at `(i - 1) >> 1` outranks or ties the element at `i`. Between
operations the array prefix of length n is exactly the held multiset. During a sift only the moving
element's position can violate the order.

## Derivation

Take the general heap - order, shape, storage and maintenance each a type argument - and fix the shape to
two children. The d-ary index arithmetic becomes shifts, and the loop over a position's d children becomes
two comparisons with no loop at all. With the shape fixed, the swap sift can be written into the heap
rather than called through a maintenance witness, so the composition's two remaining abstractions in the
hot path are gone; the storage and the order can stay open, because both are struct type arguments the
compiler resolves per configuration. Fix those too, over one concrete array, and the result is the fully
hand-written heap.

## General implementation

`BinaryHeap<Element, TOrder, TStorage>` writes the binary shape and the swap sift directly, with
`HighestOf` choosing among a position and its two children, and leaves the storage (`IIndexedBuffer`) and
the order (`IHeapOrder`) open. `Heap<Element, TOrder>` additionally fixes the storage to its own array. Both
answer `IPriorityQueue` and are held by its contract suite, and the heap-maintenance tests show they release
the same elements in the same order as every composed configuration, ties included.

## Specialization axes

Two axes remain once the arity is bound: the storage, where a fixed buffer bounds the heap and a segmented
one avoids reallocation, and the order, minimum, maximum or any strict weak order over the element. The
maintenance is no longer an axis; it is the swap sift written for two children. Key identity is outside
this concept: a binary heap that changes a key's priority in place is `IndexedHeap`, a keyed queue over
the same arithmetic.

## Failure conditions

A non-empty starting buffer is refused rather than trusted. An order that is not a strict weak order, or
an element mutated while held, can leave a non-best element at the root, exactly as for any heap. A fixed
buffer refuses the push that would overflow it.

## Deviations

`BinaryHeap` keeps storage and order open where `Heap` fixes both, so the library has two binary rungs
rather than one; the composed heap over `BinaryHeapIndex` is a third, with the shape bound but the
maintenance still a witness. They are kept apart because the frontier experiments compare exactly these
bindings, and none of them is the other configured.

## Complexity

Peek is O(1); push is at most `floor(log2 n)` comparisons and swaps; pop is at most two comparisons per
level, `2 floor(log2 n)` in all. Space is the n elements and nothing else. Against the d-ary heap the
binary heap has the longest paths and the fewest comparisons per level, which for pops is the better
trade at small d.

## Interview derivation

Asked to implement a priority queue from scratch, a candidate who reaches for a balanced tree pays
pointers and rotations for an order no one asks for; realizing only the minimum is ever read, they keep
order along paths only, lay the complete tree out in an array, and compute parent and children by
`(i - 1) / 2` and `2i + 1`. Push appends and sifts up, pop moves the last element to the root and sifts
down, each O(log n).

## Specialization: Priority queue to Binary heap

### The guarantee added

Every position of the complete tree has at most two children, at `2i + 1` and `2i + 2`, so a position's
relatives are computed by shifts and a sift compares two children per level.

### The state and operations removed

The shape witness and its calls, the maintenance witness and its calls, and the loop over a position's d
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

### The kind of specialization

A parameter fixed - the arity, to two - and a component replaced: the maintenance witness by a sift
written for that arity.

### How each property is realized

By static policy for what stays open - the storage and the order are struct type arguments - and by
written code for what was bound: the shifts and the two-child comparison are in the heap's own methods.

### The abstractions eliminated

`ICompleteTreeIndex` and `IHeapMaintenance` leave the binary heap; `IIndexedBuffer` and `IHeapOrder`
remain. `Heap` eliminates the storage abstraction as well.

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
