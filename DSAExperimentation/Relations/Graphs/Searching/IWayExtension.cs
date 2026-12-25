namespace DSAExperimentation.Relations.Graphs.Searching;

// What a way is worth after one more edge. Shortest paths add, semirings multiply, a spanning tree keeps the last weight
// alone, and an arrival depends on when the walker leaves. A search that takes the best open vertex first is right when no
// extension improves a way, which is the condition on the weights that each of those states for itself.
/// <summary>What a way is worth when it is made longer by one edge.</summary>
/// <typeparam name="TValue">What a way is worth.</typeparam>
/// <typeparam name="TEdgeData">What an edge carries.</typeparam>
public interface IWayExtension<TValue, TEdgeData>
{
    /// <summary>Makes a way longer by an edge.</summary>
    /// <param name="way">What the way is worth so far.</param>
    /// <param name="edge">What the edge carries.</param>
    /// <param name="longer">What the longer way is worth.</param>
    /// <returns>False when this way cannot go over this edge.</returns>
    bool TryExtend(TValue way, TEdgeData edge, out TValue longer);
}
