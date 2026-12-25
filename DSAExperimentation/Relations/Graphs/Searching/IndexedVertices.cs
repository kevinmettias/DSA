using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Searching;

// The best value first, over a queue that can improve what it holds. Each open vertex is in the queue once, at its best
// value so far, so the queue never holds more than one entry for each vertex and never gives an old one. The value goes
// into the map when the vertex is taken, so the map is also the set of the vertices taken.
/// <summary>Open vertices taken by best value, from a queue that holds each of them once.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">What a way to a vertex is worth.</typeparam>
/// <typeparam name="TKey">What the queue knows a vertex by.</typeparam>
/// <typeparam name="TKeying">A vertex as that, and back.</typeparam>
/// <typeparam name="TOrder">Which of two values is better.</typeparam>
/// <typeparam name="TQueue">The indexed priority queue.</typeparam>
/// <typeparam name="TBest">Where the value of each vertex taken is kept.</typeparam>
/// <param name="queue">An empty queue that accepts every vertex the search can reach.</param>
/// <param name="keying">A vertex as the queue knows it, and back.</param>
/// <param name="best">A map with no value set, which holds the answer afterwards.</param>
public readonly struct IndexedVertices<TVertex, TValue, TKey, TKeying, TOrder, TQueue, TBest>(
    TQueue queue, TKeying keying, TBest best) : IOpenVertices<TVertex, TValue>
    where TVertex : notnull
    where TKey : notnull
    where TKeying : struct, IFrontierKeying<TVertex, TKey>
    where TOrder : struct, IHeapOrder<TValue>
    where TQueue : class, IIndexedPriorityQueue<TKey, TValue, TOrder>
    where TBest : struct, IVertexMap<TVertex, TValue>
{
    private readonly TKeying _keying = keying;
    private readonly TBest _best = best;

    /// <inheritdoc/>
    public bool Offer(TVertex vertex, TValue value)
    {
        if (_best.TryGetValue(vertex, out _))
        {
            return false;
        }

        var key = _keying.KeyOf(vertex);

        if (!queue.Contains(key))
        {
            queue.Push(key, value);
            return true;
        }

        if (!TOrder.HasPriority(value, queue.PriorityOf(key)))
        {
            return false;
        }

        queue.Update(key, value);
        return true;
    }

    /// <inheritdoc/>
    public bool TryTake(out TVertex vertex, out TValue value)
    {
        if (!queue.TryPop(out var key, out value))
        {
            vertex = default!;
            return false;
        }

        vertex = _keying.VertexOf(key);
        _best.Set(vertex, value);
        return true;
    }
}
