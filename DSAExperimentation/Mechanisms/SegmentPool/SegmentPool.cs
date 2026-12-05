using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Mechanisms.SegmentPool;

// Variable-length workspaces carved from one buffer the caller provides: rent a segment of a length,
// work in its span, return it. The buffer is allocated once and never grows, so a program that needs
// many short-lived scratch spans of differing sizes - per request, per frame, per subproblem - pays for
// the memory once. Which free run a request takes is the contiguous allocator's selection rule, a type
// argument over IContiguousAllocator (its first consumer): first-fit is the cheaper choice, best-fit
// keeps larger runs whole for later large requests.
//
// The pool records which segments are out, so a span is only handed out for a live segment and a
// segment is only returned once: a stale or invented segment is refused rather than aliasing memory
// another renter holds.
/// <summary>Rents variable-length segments of one caller-provided buffer, managed by a contiguous allocator.</summary>
/// <typeparam name="Element">The buffer's element type.</typeparam>
/// <typeparam name="TAllocator">The contiguous allocator whose fit rule chooses each segment's start.</typeparam>
public sealed class SegmentPool<Element, TAllocator>
    where TAllocator : class, IContiguousAllocator
{
    private const string CapacityMessage = "The allocator's capacity must equal the buffer's length.";
    private const string FreeMessage = "The allocator must start with every position free.";
    private const string NotRentedMessage = "The segment is not one this pool has rented out.";

    private readonly Element[] _buffer;
    private readonly TAllocator _allocator;
    private readonly Dictionary<int, int> _lengthByStart = [];

    /// <summary>Creates a pool over a buffer and an allocator of the same capacity.</summary>
    /// <param name="buffer">The buffer every segment is a run of.</param>
    /// <param name="allocator">A contiguous allocator with every position free and a capacity equal to the buffer's length.</param>
    /// <exception cref="ArgumentException">The allocator's capacity differs from the buffer's length, or it already holds runs.</exception>
    public SegmentPool(Element[] buffer, TAllocator allocator)
    {
        if (allocator.Capacity != buffer.Length)
        {
            throw new ArgumentException(CapacityMessage, nameof(allocator));
        }

        if (allocator.FreeCount != allocator.Capacity)
        {
            throw new ArgumentException(FreeMessage, nameof(allocator));
        }

        _buffer = buffer;
        _allocator = allocator;
    }

    /// <summary>How many buffer positions no rented segment covers.</summary>
    public int FreeCount => _allocator.FreeCount;

    /// <summary>How many segments are rented out.</summary>
    public int RentedCount => _lengthByStart.Count;

    /// <summary>Rents a segment of a length, if a free run that long exists.</summary>
    /// <param name="length">The segment's length, at least 1.</param>
    /// <param name="segment">The rented segment, or the default segment when none was rented.</param>
    /// <returns>True when a segment was rented; false when no free run is long enough.</returns>
    public bool TryRent(int length, out PoolSegment segment)
    {
        if (!_allocator.TryAllocate(length, out var start))
        {
            segment = default;
            return false;
        }

        _lengthByStart[start] = length;
        segment = new PoolSegment(start, length);
        return true;
    }

    /// <summary>The span of the buffer a rented segment covers.</summary>
    /// <param name="segment">A segment this pool has rented out and not taken back.</param>
    /// <returns>The segment's span of the buffer.</returns>
    /// <exception cref="ArgumentException"><paramref name="segment"/> is not rented out by this pool.</exception>
    public Span<Element> SpanOf(PoolSegment segment)
        => IsRented(segment)
            ? _buffer.AsSpan(segment.Start, segment.Length)
            : throw new ArgumentException(NotRentedMessage, nameof(segment));

    /// <summary>Takes a rented segment back, freeing its run for later rentals.</summary>
    /// <param name="segment">The segment to return.</param>
    /// <returns>True when the segment was rented out and is now returned; false, changing nothing, otherwise.</returns>
    public bool Return(PoolSegment segment)
    {
        if (!IsRented(segment))
        {
            return false;
        }

        _lengthByStart.Remove(segment.Start);
        return _allocator.TryRelease(segment.Start, segment.Length);
    }

    private bool IsRented(PoolSegment segment)
        => _lengthByStart.TryGetValue(segment.Start, out var length) && length == segment.Length;
}
