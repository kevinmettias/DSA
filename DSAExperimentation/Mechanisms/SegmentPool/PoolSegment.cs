namespace DSAExperimentation.Mechanisms.SegmentPool;

// A segment a pool rented out: where it starts in the pool's buffer and how long it is. It is the exact
// run the pool's contiguous allocator handed out, which is what the pool needs back to release it.
/// <summary>A run of a segment pool's buffer: its start and its length.</summary>
/// <param name="Start">The segment's first position in the buffer.</param>
/// <param name="Length">How many elements the segment spans.</param>
public readonly record struct PoolSegment(int Start, int Length);
