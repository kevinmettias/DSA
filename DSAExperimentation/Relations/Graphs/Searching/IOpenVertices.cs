namespace DSAExperimentation.Relations.Graphs.Searching;

// The vertices a search has reached and not yet gone on from. This is where searches differ. First in, first out gives
// the fewest steps; least value first gives the least sum; a deque is enough where a step costs 0 or 1. The collection
// also knows what each vertex is worth so far, because it alone can say whether a new way improves on the last one.
//
// Laws. TryTake gives a vertex at most once, and its value is then the last one an Offer accepted for it. An Offer of a
// vertex already taken changes nothing that TryTake will give.
/// <summary>The vertices a search has reached and has yet to go on from.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">What a way to a vertex is worth.</typeparam>
public interface IOpenVertices<TVertex, TValue>
    where TVertex : notnull
{
    /// <summary>Offers a way to a vertex.</summary>
    /// <param name="vertex">The vertex the way ends at.</param>
    /// <param name="value">What the way is worth.</param>
    /// <returns>True when it is the best way to the vertex so far, and the vertex is now open with this value.</returns>
    bool Offer(TVertex vertex, TValue value);

    /// <summary>Takes the vertex to go on from next.</summary>
    /// <param name="vertex">The vertex, with no better way left to find when the search's conditions hold.</param>
    /// <param name="value">What its best way is worth.</param>
    /// <returns>False when no vertex is open.</returns>
    bool TryTake(out TVertex vertex, out TValue value);
}
