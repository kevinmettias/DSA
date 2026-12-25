namespace DSAExperimentation.Transitions.Allocation;

// First fit as a contract of its own (the 2026-12-09 review, its finding on semantic exactness): IContiguousAllocator
// leaves the selection rule to the strategy, and the rule changes the start a request returns, so a consumer that
// relies on the start - a layout replayed exactly, a test against a model - asks for the rule it relies on. The
// contiguous law suite reads its model's rule from this contract and IBestFitContiguousAllocator.
//
// Law: TryAllocate takes the free run with the earliest start among those at least the requested length long, and hands
// out its first identities.
/// <summary>A contiguous allocator that hands out the earliest free run long enough for each request.</summary>
public interface IFirstFitContiguousAllocator : IContiguousAllocator;
