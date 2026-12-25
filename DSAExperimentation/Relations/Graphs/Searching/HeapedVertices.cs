using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Searching;

// The least key first, over any priority queue. The queue cannot lower a key, so a vertex is pushed again each time a
// better way to it is found, and the settled set skips the old copies: the first copy taken has the least key. The queue can
// therefore grow to one entry for each edge. IndexedVertices keeps one for each vertex and needs a queue that can lower it.
//
// What is taken is final when no extension lowers a key. For a key with an estimate in it, that is what makes the estimate
// consistent. When an extension does lower one, a vertex is still taken once, so the search ends and may be wrong.
/// <summary>Open vertices taken by least key, from a queue that may hold a vertex more than once.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">What a way to a vertex is worth.</typeparam>
/// <typeparam name="TKey">What the queue is ordered by.</typeparam>
/// <typeparam name="TKeys">The key of each vertex.</typeparam>
/// <typeparam name="TBetter">Which of two ways to one vertex is better.</typeparam>
/// <typeparam name="TQueue">The priority queue.</typeparam>
/// <typeparam name="TBest">Where the best value of each vertex is kept.</typeparam>
/// <typeparam name="TSettled">Which vertices were taken.</typeparam>
/// <param name="queue">An empty priority queue.</param>
/// <param name="keys">The key of each vertex.</param>
/// <param name="best">A map with no value set, which holds the answer afterwards.</param>
/// <param name="settled">An empty set.</param>
public readonly struct HeapedVertices<TVertex, TValue, TKey, TKeys, TBetter, TQueue, TBest, TSettled>(
    TQueue queue, TKeys keys, TBest best, TSettled settled) : IOpenVertices<TVertex, TValue>
    where TVertex : notnull
    where TKey : IComparable<TKey>
    where TKeys : struct, ISearchKey<TVertex, TValue, TKey>
    where TBetter : struct, IHeapOrder<TValue>
    where TQueue : class, IPriorityQueue<(TVertex Node, TKey Priority), ByPriorityOrder<TVertex, TKey>>
    where TBest : struct, IVertexMap<TVertex, TValue>
    where TSettled : struct, IVertexSet<TVertex>
{
    private readonly TKeys _keys = keys;
    private readonly TBest _best = best;
    private readonly TSettled _settled = settled;

    /// <inheritdoc/>
    public bool Offer(TVertex vertex, TValue value)
    {
        if (_best.TryGetValue(vertex, out var known) && !TBetter.HasPriority(value, known))
        {
            return false;
        }

        _best.Set(vertex, value);
        queue.Push((vertex, _keys.KeyOf(vertex, value)));
        return true;
    }

    /// <inheritdoc/>
    public bool TryTake(out TVertex vertex, out TValue value)
    {
        while (queue.TryPop(out var entry))
        {
            // Every vertex pushed has a value, so a settled one always answers here.
            if (_settled.Add(entry.Node) && _best.TryGetValue(entry.Node, out value!))
            {
                vertex = entry.Node;
                return true;
            }
        }

        (vertex, value) = (default!, default!);
        return false;
    }
}
