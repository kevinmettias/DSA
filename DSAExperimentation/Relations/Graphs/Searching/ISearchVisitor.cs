namespace DSAExperimentation.Relations.Graphs.Searching;

/// <summary>What is told each vertex a search takes, and says whether to go on.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">What a way to a vertex is worth.</typeparam>
public interface ISearchVisitor<TVertex, TValue>
{
    /// <summary>Hears of a vertex before the search goes on from it.</summary>
    /// <param name="vertex">The vertex just taken.</param>
    /// <param name="value">What its best way is worth.</param>
    /// <returns>False to end the search here, without going on from this vertex.</returns>
    bool Visit(TVertex vertex, TValue value);
}
