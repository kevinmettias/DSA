namespace DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

// Meld as a substitution boundary (program S, S11; ARCHITECTURE 21.9 as revised): a priority queue that
// absorbs another of its own kind whole. S1 found meld on all three linked heaps under no contract and
// two names - PairingHeap's Meld in O(1), LeftistHeap's and SkewHeap's MergeWith in O(log n) along a
// right spine, worst-case and amortized - so the three could not be compared at the one operation that
// distinguishes them from the array heaps, and nothing held them to one meaning. Holding them to one
// found that they did not have one: merging a leftist or skew heap with itself emptied it, where the
// pairing heap refused.
//
// The meld partner is TSelf, the implementing type: melding needs the other queue's representation (a
// root to link), so a queue melds only with its own kind, which the self-referencing parameter states in
// the type rather than leaving to a cast.
//
// Laws: after Meld(other) this queue holds every element both held, so it releases their union in
// TOrder's order, and other is empty and usable; a null other is refused, and so is this queue itself,
// whose elements would otherwise be lost or linked to themselves.
/// <summary>A priority queue that absorbs another of its own kind, leaving it empty.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOrder">The static priority ordering.</typeparam>
/// <typeparam name="TSelf">The implementing type, the only kind it melds with.</typeparam>
public interface IMeldablePriorityQueue<Element, TOrder, TSelf> : IPriorityQueue<Element, TOrder>
    where TOrder : struct, IHeapOrder<Element>
    where TSelf : IMeldablePriorityQueue<Element, TOrder, TSelf>
{
    /// <summary>Moves every element of another queue into this one, leaving the other empty.</summary>
    /// <param name="other">The queue to absorb; not this one.</param>
    /// <exception cref="ArgumentNullException"><paramref name="other"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="other"/> is this queue.</exception>
    void Meld(TSelf other);
}
