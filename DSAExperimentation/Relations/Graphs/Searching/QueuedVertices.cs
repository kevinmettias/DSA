using DSAExperimentation.Products.Sequences.Deques.Queues;
using DSAExperimentation.Relations.Graphs.Properties;

namespace DSAExperimentation.Relations.Graphs.Searching;

// First in, first out. The first way to a vertex is the one with the fewest edges, so it is kept and later ones are
// refused, whatever they are worth. Where every edge counts the same, that is also the best way.
/// <summary>Open vertices taken in the order they were reached.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">What a way to a vertex is worth.</typeparam>
/// <typeparam name="TQueue">The queue.</typeparam>
/// <typeparam name="TFirst">Where the value of the first way to each vertex is kept.</typeparam>
/// <param name="queue">An empty queue.</param>
/// <param name="first">A map with no value set, which holds the answer afterwards.</param>
public readonly struct QueuedVertices<TVertex, TValue, TQueue, TFirst>(TQueue queue, TFirst first)
    : IOpenVertices<TVertex, TValue>
    where TVertex : notnull
    where TQueue : class, IQueue<TVertex>
    where TFirst : struct, IVertexMap<TVertex, TValue>
{
    private readonly TFirst _first = first;

    /// <inheritdoc/>
    public bool Offer(TVertex vertex, TValue value)
    {
        if (_first.TryGetValue(vertex, out _))
        {
            return false;
        }

        _first.Set(vertex, value);
        queue.Enqueue(vertex);
        return true;
    }

    /// <inheritdoc/>
    public bool TryTake(out TVertex vertex, out TValue value)
    {
        value = default!;
        return queue.TryDequeue(out vertex) && _first.TryGetValue(vertex, out value!);
    }
}
