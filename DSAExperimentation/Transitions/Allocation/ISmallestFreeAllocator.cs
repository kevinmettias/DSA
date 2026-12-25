namespace DSAExperimentation.Transitions.Allocation;

// The smallest-free rule as a contract of its own (the 2026-12-09 review, its finding on semantic exactness): IAllocator
// promises an identity not held, while the smallest-free law suite, AllocationReadings and the agreement of the
// allocation benchmark's arms all rely on which one - the least. A consumer that needs that answer, such as a seat
// manager handing out the lowest free seat or a slot allocator keeping an arena packed at its low end, asks for this
// contract; one that needs any free identity asks for IAllocator, which every arm here states as well.
//
// Law: TryAllocate hands out the least identity of the universe not currently held, and refuses, changing nothing, only
// once every identity of the universe is held. The universe is the allocator's own: from its first number through
// int.MaxValue for the growable arms, 0 through capacity - 1 for BoundedAllocator.
/// <summary>An allocator that always hands out the least identity of its universe not currently held.</summary>
public interface ISmallestFreeAllocator : IAllocator<int>;
