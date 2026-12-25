using DSAExperimentation.Products.Sequences.Deques;
using DSAExperimentation.Relations.Graphs.Properties;

namespace DSAExperimentation.Relations.Graphs.Searching;

// Least sum first without a priority queue, for edges that cost 0 or 1. The deque never holds more than two sums, that of
// the vertex just taken and one more, so a vertex as near as that one goes to the front and any other to the back, and the
// deque stays sorted. An entry carries the sum it was pushed with, so an old one is known by it.
/// <summary>Open vertices taken by least sum where every edge costs 0 or 1.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TDeque">The deque.</typeparam>
/// <typeparam name="TBest">Where the least sum of each vertex is kept.</typeparam>
/// <param name="deque">An empty deque.</param>
/// <param name="best">A map with no value set, which holds the answer afterwards.</param>
public struct DequeVertices<TVertex, TDeque, TBest>(TDeque deque, TBest best) : IOpenVertices<TVertex, int>
    where TVertex : notnull
    where TDeque : class, IDeque<(TVertex Vertex, int Distance)>
    where TBest : struct, IVertexMap<TVertex, int>
{
    private readonly TBest _best = best;

    // The sum of the vertex taken last.
    private int _nearest = 0;

    /// <inheritdoc/>
    public readonly bool Offer(TVertex vertex, int value)
    {
        if (_best.TryGetValue(vertex, out var known) && known <= value)
        {
            return false;
        }

        _best.Set(vertex, value);

        if (value == _nearest)
        {
            deque.PushFront((vertex, value));
        }
        else
        {
            deque.PushBack((vertex, value));
        }

        return true;
    }

    /// <inheritdoc/>
    public bool TryTake(out TVertex vertex, out int value)
    {
        while (deque.TryPopFront(out var entry))
        {
            if (_best.TryGetValue(entry.Vertex, out var least) && least == entry.Distance)
            {
                (vertex, value) = entry;
                _nearest = value;
                return true;
            }
        }

        (vertex, value) = (default!, default);
        return false;
    }
}
