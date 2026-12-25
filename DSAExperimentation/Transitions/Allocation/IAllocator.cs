namespace DSAExperimentation.Transitions.Allocation;

// The review's allocation family (the architecture review of 2026-12-04, its Mechanisms family)
// separates a resource allocator's axes: the universe it draws from (bounded or growable), the
// identity it hands out, the selection rule, the availability representation and the allocation unit.
// This contract states the relation those axes share: hand out an identity that is not currently
// held, and take a held one back. Either kind of universe refuses once every identity in it is held: a
// bounded one at its capacity, a growable one only at the end of its number type's range - so
// allocation is a Try for both. Which free identity is handed out is no part of this contract, and AllocatorLawTests
// holds every allocator to exactly this much;
// ISmallestFreeAllocator is the refinement that names it.
/// <summary>Hands out identities not currently held and takes held ones back.</summary>
/// <typeparam name="TNumber">The identity an allocation hands out.</typeparam>
public interface IAllocator<TNumber>
    where TNumber : notnull
{
    /// <summary>Hands out an identity not currently held, which is then held.</summary>
    /// <param name="number">The identity handed out when one is available; otherwise <c>default</c>.</param>
    /// <returns>true when an identity was handed out; false, changing nothing, when the universe is exhausted.</returns>
    bool TryAllocate(out TNumber number);

    /// <summary>Takes back a held identity, so a later allocation can hand it out again.</summary>
    /// <param name="number">The identity to take back.</param>
    /// <returns>true when the identity was held; false when it was released already or never handed out.</returns>
    bool TryRelease(TNumber number);
}
