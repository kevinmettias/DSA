namespace DSAExperimentation.Relations.Graphs.Searching;

/// <summary>What a vertex is ordered by among the open ones, the least first.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">What a way to a vertex is worth.</typeparam>
/// <typeparam name="TKey">What the order is by.</typeparam>
public interface ISearchKey<TVertex, TValue, TKey>
{
    /// <summary>The key of a vertex reached by a way of this value.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="value">What the way to it is worth.</param>
    /// <returns>The way's own value for a search in every direction, or a bound on the whole way through this vertex.</returns>
    TKey KeyOf(TVertex vertex, TValue value);
}
