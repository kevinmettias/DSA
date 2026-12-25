# Priority queue

## Definition

Hold a multiset of elements and release them one at a time, each release an element that no element still
held outranks under a fixed priority order. Elements arrive in any order and may arrive between releases,
so the queue never sorts the whole multiset; it keeps just enough order to answer "which is best now". The
library states the contract as `IPriorityQueue<Element, TOrder>` - push, peek, pop and a count - with the
order a static witness, `IHeapOrder`, so a minimum queue and a maximum queue are the same type over a
different argument.

## Mathematical foundations

The order is a strict weak order on priorities: `HasPriority(a, b)` is irreflexive and transitive, and
incomparability is transitive, so equal priorities form classes and any element of the best class is a
correct release. A heap realizes the queue as a complete tree in which no child outranks its parent -
the heap order - so by transitivity the root outranks or ties every element. The order is partial along
the tree's paths only: siblings and cousins stand in no fixed relation, which is the whole saving over a
sorted sequence. A complete tree of n positions has height `floor(log_d n)` for branching factor d, the
bound every path operation inherits.

## Computational model

The objective is to answer the best-element question after every update rather than once. The state is
the multiset arranged so the best is at a known place - the root of a heap, the lowest non-empty bucket
of a bucket queue, the root of a linked heap. The transitions are push (place the element where the
arrangement allows, then restore the order along one path), pop (remove the best, move a replacement into
its place, restore the order along one path) and peek (read the best). The evaluation policy is the
queue's: which element releases next is the order's choice, never the arrival order. Termination is the
caller's - the queue is a structure, not a run.

## Preconditions

The priority order must be a strict weak order that does not change while an element is held: an element
whose priority changes in place breaks the heap order at its position, which only a keyed queue can repair
(`IIndexedPriorityQueue`, by updating through the key). Priorities need no other structure for a heap; a
bucket queue additionally needs small non-negative integer priorities that never fall below the last one
released.

## Invariants

In a heap, every position's element is outranked or tied by its parent's, so the root holds a best
element. After a push the new element's path to the root is the only place the order can fail, and
sifting it up restores it; after a pop the root's replacement and its path to a leaf are the only place,
and sifting it down restores it. The count equals pushes minus releases. In a linked heap the same order
holds between each node and its children, and a meld links two roots so the outranked root becomes a
child.

## Derivation

Start from the best-element question asked after every change. Scanning an unordered list answers it in
O(n) per release; keeping the list sorted answers it in O(1) but pays O(n) per insertion. Neither uses the
fact that only the best is ever asked for. Demand order only along root-to-leaf paths: the root is then
the best, and an update disturbs one path, so restoring the order costs the path's length. Lay the tree
out level by level in an array and the paths become index arithmetic - parent at `(i - 1) / d`, children
from `d * i + 1` - with no pointers stored. Choosing d trades shorter paths against more children compared
per level; choosing linked nodes instead buys an O(1) meld of two queues.

## General implementation

`ComposedHeap<Element, TOrder, TTree, TStorage, TMaintenance>` composes the four dimensions a heap
varies along: the order (`IHeapOrder`), the complete tree's shape (`ICompleteTreeIndex` - binary or d-ary),
the storage (`IIndexedBuffer` - growable, fixed or segmented) and the maintenance that restores the order
(`IHeapMaintenance` - the swap, hole and bottom-up sifts and the general top-down walk), each a struct
type argument. `DaryHeap` is that composition with the maintenance bound to the swap sift. Beside the
array heaps sit the linked heaps (`PairingHeap`, `LeftistHeap`, `SkewHeap`), which add meld
(`IMeldablePriorityQueue`), and the keyed queues (`IndexedHeap`, `ComposedIndexedHeap`), which hold each key
once and change its priority in place (`IIndexedPriorityQueue`). One contract suite holds every
implementation to the queue's laws.

## Specialization axes

The order decides which element is best and is fixed by a type argument. The shape decides how many
children each position has, trading path length against comparisons per level. The storage decides where
positions live and whether capacity is bounded. The maintenance decides how a disturbed path is restored -
three writes per level, one, or the bottom-up sift's fewer comparisons. The representation decides
between an implicit array tree and linked nodes, and with it whether two queues can meld in O(1). Key
identity decides whether an element is held once and updated in place or pushed again and skipped when
stale.

## Failure conditions

An order that is not a strict weak order - one that is reflexive, or whose incomparability is not
transitive - can release an element some held element outranks, because the heap order no longer implies
the root is best. An element mutated while held corrupts the order silently. A fixed buffer that fills
refuses the next push. A bucket queue given a priority below its current bucket releases out of order.
Melding a queue with itself is refused rather than allowed to lose or relink its own elements.

## Deviations

The general implementation is generic over a heap's dimensions but not over representation: the linked
heaps are separate types, sharing the contract and the meld contract rather than one engine, because a
linked heap's merge has no array analogue. Dijkstra's lazy form uses any `IPriorityQueue` and skips stale
entries, where its decrease-key form needs the keyed contract; the two are different uses of a queue, not
two implementations of one, and neither replaces the other.

## Complexity

For an array heap of branching factor d holding n elements, peek is O(1), push O(log_d n) comparisons,
and pop O(d log_d n) comparisons, because each level of the descent compares the d children; building from
n elements is O(n) bottom-up. Space is n slots and no pointers. The pairing heap pushes and melds in O(1)
and pops in O(log n) amortized; the leftist and skew heaps do all three in O(log n), worst case and
amortized. A bucket queue over priorities within a window of width C pushes in O(1) and releases in O(1)
amortized over a monotone sweep of the window.

## Interview derivation

Asked for the k largest of a stream, a candidate who sorts everything pays O(n log n) and holds n
elements; noticing that only the k best ever matter, they keep a minimum queue of size k and evict its
root whenever a larger element arrives - O(n log k) time, O(k) space. Asked to merge k sorted lists, they
see that the next output is always one of k heads, so a queue of heads releases the merge in
O(n log k). Asked for shortest paths, they meet the queue as the frontier: pushing a fresh entry per
improvement needs any priority queue, lowering a held entry needs one keyed by vertex.
