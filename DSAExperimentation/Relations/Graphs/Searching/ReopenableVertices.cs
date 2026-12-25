using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Searching;

// The least key first, where a vertex already taken opens again when a better way to it turns up. A* needs this when its
// estimate is never too large but not consistent: the first way taken to a vertex need not be its best one. An entry is old
// when its key is no longer the key of the vertex, so there is no settled set.
//
// The search ends when no way can improve for ever, as with weights that are not negative. HeapedVertices takes each vertex
// once, and is the one to use where the key never falls along a way.
/// <summary>Open vertices taken by least key, each again whenever a better way to it is found.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">What a way to a vertex is worth.</typeparam>
/// <typeparam name="TKey">What the queue is ordered by.</typeparam>
/// <typeparam name="TKeys">The key of each vertex, which must fall when the value improves.</typeparam>
/// <typeparam name="TBetter">Which of two ways to one vertex is better.</typeparam>
/// <typeparam name="TQueue">The priority queue.</typeparam>
/// <typeparam name="TBest">Where the best value of each vertex is kept.</typeparam>
/// <param name="queue">An empty priority queue.</param>
/// <param name="keys">The key of each vertex.</param>
/// <param name="best">A map with no value set, which holds the answer afterwards.</param>
public readonly struct ReopenableVertices<TVertex, TValue, TKey, TKeys, TBetter, TQueue, TBest>(
    TQueue queue, TKeys keys, TBest best) : IOpenVertices<TVertex, TValue>
    where TVertex : notnull
    where TKey : IComparable<TKey>
    where TKeys : struct, ISearchKey<TVertex, TValue, TKey>
    where TBetter : struct, IHeapOrder<TValue>
    where TQueue : class, IPriorityQueue<(TVertex Node, TKey Priority), ByPriorityOrder<TVertex, TKey>>
    where TBest : struct, IVertexMap<TVertex, TValue>
{
    private readonly TKeys _keys = keys;
    private readonly TBest _best = best;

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
            if (_best.TryGetValue(entry.Node, out value!) && entry.Priority.CompareTo(_keys.KeyOf(entry.Node, value)) == 0)
            {
                vertex = entry.Node;
                return true;
            }
        }

        (vertex, value) = (default!, default!);
        return false;
    }
}
