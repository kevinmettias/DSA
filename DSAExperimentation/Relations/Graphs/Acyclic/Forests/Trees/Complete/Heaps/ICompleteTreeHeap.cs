using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// A priority queue that promises its own topology (program S, R4; ARCHITECTURE 21.10's composite
// contracts): the held elements sit at the positions of a complete tree whose shape TTree's arithmetic
// names, in heap order, and a caller may read any position in place. IPriorityQueue compares heaps only by
// what they release; this compares them at the narrower boundary of the structure they keep, which is
// what a consumer needing more than the best element - the k best without popping, a check of the order -
// is written against. It is a structural guarantee, not an injected policy: the queue states its shape,
// no caller imposes it.
//
// The binary-heap contract is the closed instance over BinaryHeapIndex. It is deliberately not given a
// name of its own: C# cannot let ComposedHeap or DaryHeap implement an IBinaryHeap only when their shape
// argument is binary, so a named alias would need an adapter on every generic arm, where the closed
// constructed interface is the same boundary with none.
//
// Laws: the elements at positions 0 to Count - 1 are exactly the held multiset (the tree is complete);
// for every position p > 0, the element at p does not outrank the element at TTree's Parent(p) (heap
// order), so position 0 holds what TryPeek reads. Ties and the exact arrangement are not fixed, so heaps
// with different sifts satisfy it alike.
/// <summary>A priority queue whose elements sit, readable in place, at a complete tree's positions in heap order.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOrder">The static priority order.</typeparam>
/// <typeparam name="TTree">The complete tree's shape, whose arithmetic names each position's parent and children.</typeparam>
public interface ICompleteTreeHeap<Element, TOrder, TTree> : IPriorityQueue<Element, TOrder>
    where TOrder : struct, IHeapOrder<Element>
    where TTree : struct, ICompleteTreeIndex
{
    /// <summary>Reads the element at a position of the heap's complete tree, without changing anything.</summary>
    /// <param name="position">A level-order position, from 0 to <c>Count - 1</c>.</param>
    /// <returns>The element at that position.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="position"/> is negative or not below <c>Count</c>.</exception>
    Element ElementAt(int position);
}
