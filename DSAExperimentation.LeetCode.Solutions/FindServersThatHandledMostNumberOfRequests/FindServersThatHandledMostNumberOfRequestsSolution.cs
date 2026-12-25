using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.LeetCode.Solutions.FindServersThatHandledMostNumberOfRequests;

// LeetCode 1606. Find Servers That Handled Most Number of Requests: each request
// prefers the server at its own index modulo the server count, falls through to the
// next free server around the ring, and is dropped outright when every server is
// busy. Report the servers that handled the most requests.
//
// Both strategies simulate the same arrival sequence and differ only in how they
// answer "smallest free server index at or after `start`, wrapping": a walk around
// the ring, or a prefix-sum ceiling query.
[LeetCodeQuestion("find-servers-that-handled-most-number-of-requests", LeetCodeAnswerOrder.AnyOrder, Promise = typeof(FindServersThatHandledMostNumberOfRequestsPromise))]
internal static class FindServersThatHandledMostNumberOfRequestsSolution
{
    // A request that finds no free server is dropped, not queued.
    private const int NoFreeServer = -1;

    // The textbook answer: one `freeAt` timestamp per server, and a walk of up to
    // serverCount servers around the ring per request - O(n*k), BCL-only, the arm the
    // composed solution below has to justify itself against.
    public static int[] BusiestServersByLinearScanRing(int serverCount, int[] arrival, int[] load)
    {
        var freeAt = new int[serverCount];
        var handled = new int[serverCount];

        for (var i = 0; i < arrival.Length; i++)
        {
            var server = ScanRingForFreeServer(freeAt, serverCount, i % serverCount, arrival[i]);

            if (server == NoFreeServer)
            {
                continue;
            }

            freeAt[server] = arrival[i] + load[i];
            handled[server]++;
        }

        return BusiestServers(handled);
    }

    private static int ScanRingForFreeServer(int[] freeAt, int serverCount, int start, int arrivalTime)
    {
        for (var offset = 0; offset < serverCount; offset++)
        {
            var candidate = (start + offset) % serverCount;

            if (freeAt[candidate] <= arrivalTime)
            {
                return candidate;
            }
        }

        return NoFreeServer;
    }

    // Two repo primitives standing in for the textbook "TreeSet of free servers +
    // TreeSet of (endTime, server) busy servers" this problem is usually solved with.
    //
    // Busy servers: a Heap<(int End, int Server), MinHeapOrder<(int,int)>> ordered by
    // end time (KClosestPointsToOrigin precedent - ValueTuple's own IComparable
    // already orders by End first, Server second) - its root is always the next
    // server due to free.
    //
    // Free servers: a FenwickTree<int, Addition<int>> of 0/1 availability.
    // Finding the first free server at or after `start` reduces to "smallest index
    // whose availability prefix sum has grown past the count already seen before
    // start" - PrefixQuery is monotonic non-decreasing (deltas are only 0/1), so that
    // index is found by wrapping the tree in an IRandomAccessSequence<int> (Get(i) =
    // PrefixQuery(i)) and handing it to this repo's own BinarySearch.LowerBound
    // (CountOfSmallerNumbersAfterSelf/ExamRoom precedent for "wrap a repo structure
    // as a Sequence view, then search it"), instead of a linear scan around the ring.
    public static int[] BusiestServersByFenwickCeilingAndHeap(int serverCount, int[] arrival, int[] load)
    {
        var pool = new ServerPool(serverCount);

        for (var i = 0; i < arrival.Length; i++)
        {
            pool.DispatchRequest(i, arrival[i], load[i]);
        }

        return BusiestServers(pool.Handled);
    }

    // Smallest available server index >= start, wrapping to [0, start) when nothing
    // is free from start through the end of the ring.
    private static bool TryFindAvailableServer(
        FenwickTree<int, Addition<int>> availability, int serverCount, int start, out int server)
    {
        var totalAvailable = availability.PrefixQuery(serverCount - 1);

        if (totalAvailable == 0)
        {
            server = NoFreeServer;
            return false;
        }

        var beforeStart = start == 0 ? 0 : availability.PrefixQuery(start - 1);
        var threshold = beforeStart < totalAvailable ? NextRank(beforeStart) : 1;
        var sequence = new AvailabilityPrefixSequence(availability, serverCount);

        server = BinarySearch.LowerBound(sequence, threshold);
        return true;
    }

    private static int NextRank(int rank) => rank + 1;

    // LeetCode reports every server tied for the most requests, in ascending order.
    private static int[] BusiestServers(int[] handled)
    {
        var maxHandled = handled.Max();
        var busiest = new List<int>();

        for (var server = 0; server < handled.Length; server++)
        {
            if (handled[server] == maxHandled)
            {
                busiest.Add(server);
            }
        }

        return [.. busiest];
    }

    private sealed class ServerPool(int serverCount)
    {
        private readonly FenwickTree<int, Addition<int>> _availability =
            new(Enumerable.Repeat(1, serverCount).ToArray());
        private readonly Heap<(int End, int Server), MinHeapOrder<(int, int)>> _busy = new();

        public int[] Handled { get; } = new int[serverCount];

        public void DispatchRequest(int requestIndex, int arrivalTime, int load)
        {
            while (_busy.TryPeek(out var freed) && freed.End <= arrivalTime)
            {
                _busy.TryPop(out freed);
                _availability.Add(freed.Server, 1);
            }

            if (!TryFindAvailableServer(
                _availability, serverCount, requestIndex % serverCount, out var server))
            {
                return;
            }

            _availability.Add(server, -1);
            _busy.Push((arrivalTime + load, server));
            Handled[server]++;
        }
    }

    private readonly struct AvailabilityPrefixSequence(FenwickTree<int, Addition<int>> availability, int length)
        : IRandomAccessSequence<int>
    {
        public int Length => length;

        public int Get(int index) => availability.PrefixQuery(index);
    }
}
