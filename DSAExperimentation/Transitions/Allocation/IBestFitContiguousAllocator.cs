namespace DSAExperimentation.Transitions.Allocation;

// Best fit as a contract of its own (the 2026-12-09 review, its finding on semantic exactness): the selection rule that
// keeps long free runs whole by taking the shortest one that suffices. See IFirstFitContiguousAllocator for why the rule
// is a named contract rather than a detail of each type.
//
// Law: TryAllocate takes the shortest free run at least the requested length long, the earliest start among runs of that
// length, and hands out its first identities.
/// <summary>A contiguous allocator that hands out the shortest free run long enough for each request.</summary>
public interface IBestFitContiguousAllocator : IContiguousAllocator;
