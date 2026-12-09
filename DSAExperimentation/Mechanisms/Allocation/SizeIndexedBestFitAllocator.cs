using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Mechanisms.Allocation;

// Best-fit by search instead of scan (program S; the general arm of contiguous allocation): every free run keyed by its
// length and then its start, packed into one long, in an injected IOrderStatisticSet - so the smallest run long enough,
// the earlier start on a tie, is the member at the rank of (length, 0), found by one RankOf and one Select. Merging on
// release needs no ordered index at all: boundary tags - the length of the free run starting at each identity and the
// start of the free run ending at each - find both neighbours in O(1).
//
// The bound is the injected set's (the 2026-12-09 review): a request costs one RankOf, one Select, one delete and at most
// one insert; a release at most two deletes and one insert, plus the O(1) tags. Over the order-statistic treap each is
// expected O(log runs), so a step is too; over the sorted array the searches are O(log runs) but each insert or delete
// shifts O(runs) elements, so a step is O(runs) - the run list's bound, which run 27 still measured it beating.
// The set must start empty, which the constructor checks. It must also order its members by long's own ascending order,
// shortest run first; a set built with another comparer breaks the search, and no member of the contract exposes the
// comparer, so that requirement stays a documented one the constructor cannot check.
/// <summary>Hands out the smallest free run long enough for a request, its free runs indexed by size in any order-statistic set.</summary>
/// <typeparam name="TBySize">The order-statistic set holding each free run's packed length and start, empty.</typeparam>
public sealed class SizeIndexedBestFitAllocator<TBySize> : IBestFitContiguousAllocator
    where TBySize : class, IOrderStatisticSet<long>
{
    private const int NoRun = -1;
    private const int StartBits = 32;
    private const string NotEmptyMessage = "The order-statistic set must start empty.";

    private readonly TBySize _freeBySize;
    private readonly int[] _freeLengthByStart;
    private readonly int[] _freeStartByLast;
    private readonly int[] _heldLengthByStart;

    /// <summary>The number of identities the universe holds.</summary>
    public int Capacity { get; }

    /// <summary>How many identities are currently free.</summary>
    public int FreeCount { get; private set; }

    /// <summary>Creates the allocator with every identity free, its free runs kept in an empty order-statistic set.</summary>
    /// <param name="capacity">How many identities the universe holds, at least 1.</param>
    /// <param name="freeBySize">The order-statistic set the free runs are indexed in, empty.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
    /// <exception cref="ArgumentException"><paramref name="freeBySize"/> is not empty.</exception>
    public SizeIndexedBestFitAllocator(int capacity, TBySize freeBySize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        ArgumentNullException.ThrowIfNull(freeBySize);

        if (freeBySize.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(freeBySize));
        }

        (_freeBySize, Capacity, FreeCount) = (freeBySize, capacity, capacity);
        (_freeLengthByStart, _freeStartByLast, _heldLengthByStart) = (new int[capacity], new int[capacity], new int[capacity]);
        Array.Fill(_freeStartByLast, NoRun);
        AddFree(0, capacity);
    }

    /// <summary>Hands out the smallest free run long enough for the request, the earlier start on a tie.</summary>
    /// <param name="length">How many consecutive identities the run must hold, at least 1.</param>
    /// <param name="start">The run's first identity when one is free; otherwise 0.</param>
    /// <returns>true when a run was handed out; false when no free run is long enough.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is below 1.</exception>
    public bool TryAllocate(int length, out int start)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);
        var shortest = KeyOf(length, 0);
        var rank = _freeBySize.RankOf(shortest);

        if (rank == _freeBySize.Count)
        {
            start = 0;
            return false;
        }

        var chosen = _freeBySize.Select(rank);
        start = Carve(chosen, length);
        return true;
    }

    // Holds the request's length off the front of the chosen free run and frees what is left of it.
    private int Carve(long chosen, int length)
    {
        var start = StartOf(chosen);
        var runLength = LengthOf(chosen);
        RemoveFree(start, runLength);

        if (runLength > length)
        {
            AddFree(start + length, runLength - length);
        }

        _heldLengthByStart[start] = length;
        FreeCount -= length;
        return start;
    }

    private static int StartOf(long key) => (int)(uint)key;

    private static int LengthOf(long key) => (int)(key >> StartBits);

    /// <summary>Takes back a run this allocator handed out, merging it with a free neighbour on either side.</summary>
    /// <param name="start">The run's first identity, as the allocation returned it.</param>
    /// <param name="length">The run's length, as it was requested.</param>
    /// <returns>true when the run was held; false when it was never handed out or is free already.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is below 1.</exception>
    public bool TryRelease(int start, int length)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);

        if (!IsHeldRun(start, length))
        {
            return false;
        }

        _heldLengthByStart[start] = 0;
        FreeCount += length;
        var (mergedStart, mergedEnd) = (MergedStart(start), MergedEnd(start + length));
        AddFree(mergedStart, mergedEnd - mergedStart);
        return true;
    }

    // A run this allocator handed out begins at the start with exactly this length.
    private bool IsHeldRun(int start, int length) => (uint)start < (uint)Capacity && _heldLengthByStart[start] == length;

    // The start of the free run ending just before the released one, taken out to merge; or the released start itself.
    private int MergedStart(int start)
    {
        if (start == 0 || _freeStartByLast[start - 1] == NoRun)
        {
            return start;
        }

        var before = _freeStartByLast[start - 1];
        RemoveFree(before, start - before);
        return before;
    }

    // The end of the free run starting just after the released one, taken out to merge; or the released end itself.
    private int MergedEnd(int end)
    {
        if (end == Capacity || _freeLengthByStart[end] == 0)
        {
            return end;
        }

        var after = _freeLengthByStart[end];
        RemoveFree(end, after);
        return end + after;
    }

    private static long KeyOf(int length, int start) => ((long)length << StartBits) | (uint)start;

    private void RemoveFree(int start, int length)
    {
        var key = KeyOf(length, start);
        _freeBySize.TryDelete(key);
        _freeLengthByStart[start] = 0;
        _freeStartByLast[start + length - 1] = NoRun;
    }

    private void AddFree(int start, int length)
    {
        var key = KeyOf(length, start);
        _freeBySize.Insert(key);
        _freeLengthByStart[start] = length;
        _freeStartByLast[start + length - 1] = start;
    }
}
