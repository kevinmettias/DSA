namespace DSAExperimentation.Relations.Graphs.Searching;

// A numbered set of vertices is known by its numbers, so the queue can be an array heap over them; a vertex can also be its
// own key, for a queue on property maps.
/// <summary>What an indexed queue knows a vertex by, and the vertex it means.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TKey">What the queue knows a vertex by.</typeparam>
public interface IFrontierKeying<TVertex, TKey>
    where TVertex : notnull
    where TKey : notnull
{
    /// <summary>The key of a vertex.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>A key that no other vertex has.</returns>
    TKey KeyOf(TVertex vertex);

    /// <summary>The vertex a key means.</summary>
    /// <param name="key">A key given by <see cref="KeyOf"/>.</param>
    /// <returns>The vertex it was given for.</returns>
    TVertex VertexOf(TKey key);
}
