using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Algorithms.Sequences.Selection;

// The k best elements a binary heap holds, read in place (program S, R4): the consumer the binary-heap
// contract is written for. A best-first walk of the heap's own tree: position 0 holds the best element;
// once a position's element is taken, its children become candidates, and an auxiliary queue ordered by
// TOrder on the element yields the next. Heap order makes it correct - every position's ancestors outrank
// or tie it, so the elements taken are the ones the heap would release first, ties aside. O(k log k) time
// and O(k) auxiliary space, and the heap is never changed, where popping k and pushing them back costs
// O(k log n) and rewrites it.
//
// It is written once, against ICompleteTreeHeap<Element, TOrder, BinaryHeapIndex> and nothing else, and
// runs unchanged over every heap declaring that contract - ComposedHeap and DaryHeap configured binary,
// BinaryHeap, Heap and the dedicated IntMinBinaryHeap - whatever machinery each keeps or has eliminated.
// A quaternary heap does not declare the binary instance, so the compiler refuses it.
/// <summary>Reads the k best elements of a binary heap, in release order, without changing it.</summary>
public static class HeapTreeSelection
{
    /// <summary>Returns the elements a binary heap would release first, in that order, leaving the heap unchanged.</summary>
    /// <param name="heap">The heap to read.</param>
    /// <param name="count">How many elements to read, at least 0; more than the heap holds reads them all.</param>
    /// <returns>The best <c>min(count, Count)</c> elements, best first.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="heap"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative.</exception>
    public static Element[] Best<THeap, Element, TOrder>(THeap heap, int count)
        where THeap : ICompleteTreeHeap<Element, TOrder, BinaryHeapIndex>
        where TOrder : struct, IHeapOrder<Element>
    {
        ArgumentNullException.ThrowIfNull(heap);
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var best = new Element[Math.Min(count, heap.Count)];
        var candidates = new Heap<Candidate<Element>, CandidateOrder<Element, TOrder>>();

        if (heap.Count > 0)
        {
            candidates.Push(new(heap.ElementAt(0), 0));
        }

        var filled = 0;

        while (filled < best.Length && candidates.TryPop(out var candidate))
        {
            best[filled++] = candidate.Value;
            OfferChildren<THeap, Element, TOrder>(heap, candidates, candidate.Position);
        }

        return best;
    }

    // A taken position's children, by the contract's own shape arithmetic, become candidates.
    private static void OfferChildren<THeap, Element, TOrder>(
        THeap heap, Heap<Candidate<Element>, CandidateOrder<Element, TOrder>> candidates, int position)
        where THeap : ICompleteTreeHeap<Element, TOrder, BinaryHeapIndex>
        where TOrder : struct, IHeapOrder<Element>
    {
        var shape = default(BinaryHeapIndex);
        var first = shape.FirstChild(position);
        var end = Math.Min(first + shape.BranchingFactor, heap.Count);

        for (var child = first; child < end; child++)
        {
            candidates.Push(new(heap.ElementAt(child), child));
        }
    }

    // An element and the position it was read from, so taking it can offer that position's children.
    private readonly record struct Candidate<Element>(Element Value, int Position);

    // Candidates rank as their elements do under the heap's own order.
    private readonly struct CandidateOrder<Element, TOrder> : IHeapOrder<Candidate<Element>>
        where TOrder : struct, IHeapOrder<Element>
    {
        public static bool HasPriority(Candidate<Element> candidate, Candidate<Element> incumbent) =>
            TOrder.HasPriority(candidate.Value, incumbent.Value);
    }
}
