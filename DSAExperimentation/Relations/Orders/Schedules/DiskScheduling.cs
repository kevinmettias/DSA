namespace DSAExperimentation.Relations.Orders.Schedules;

/// <summary>Disk head scheduling orders: FCFS, SCAN, LOOK and C-SCAN.</summary>
public static class DiskScheduling
{
    /// <summary>First-come-first-served disk request order.</summary>
    /// <param name="requests">The request cylinders.</param>
    /// <returns>The request order.</returns>
    public static IReadOnlyList<int> FirstComeFirstServed(IReadOnlyList<int> requests) => [.. requests];

    /// <summary>SCAN/elevator order visiting requests while moving toward the end, then reversing.</summary>
    /// <param name="requests">The request cylinders.</param>
    /// <param name="head">The starting head position.</param>
    /// <param name="diskSize">The exclusive upper cylinder bound.</param>
    /// <param name="movingUp">True when moving toward higher cylinders first.</param>
    /// <returns>The visit order.</returns>
    public static IReadOnlyList<int> Scan(
        IReadOnlyList<int> requests,
        int head,
        int diskSize,
        bool movingUp)
    {
        var ordered = movingUp
            ? requests.Where(request => request >= head).Order().Concat(requests.Where(request => request < head).OrderDescending())
            : requests.Where(request => request <= head).OrderDescending().Concat(requests.Where(request => request > head).Order());
        return [.. ordered];
    }

    /// <summary>LOOK order without traveling to the physical disk ends.</summary>
    /// <param name="requests">The request cylinders.</param>
    /// <param name="head">The starting head position.</param>
    /// <param name="movingUp">True when moving toward higher cylinders first.</param>
    /// <returns>The visit order.</returns>
    public static IReadOnlyList<int> Look(IReadOnlyList<int> requests, int head, bool movingUp) =>
        movingUp
            ? [.. requests.Where(request => request >= head).Order().Concat(requests.Where(request => request < head).OrderDescending())]
            : [.. requests.Where(request => request <= head).OrderDescending().Concat(requests.Where(request => request > head).Order())];

    /// <summary>Circular SCAN order: serve upward, wrap to low end, and continue upward.</summary>
    /// <param name="requests">The request cylinders.</param>
    /// <param name="head">The starting head position.</param>
    /// <returns>The visit order.</returns>
    public static IReadOnlyList<int> CircularScan(IReadOnlyList<int> requests, int head) =>
        [.. requests.Where(request => request >= head).Order().Concat(requests.Where(request => request < head).Order())];
}
