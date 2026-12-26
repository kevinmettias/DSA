namespace DSAExperimentation.Relations.Graphs.Folding;

/// <summary>What one vertex adds to a total over a tree, read off the results of a fold.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="THelp">The result of the fold that is read.</typeparam>
/// <typeparam name="TShare">What is added up.</typeparam>
public interface IVertexShare<TVertex, THelp, TShare>
{
    /// <summary>Works out what a vertex adds, as a pure function of what is given.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="help">The fold's result at the vertex.</param>
    /// <param name="childHelps">The fold's results at its children, in child order.</param>
    /// <returns>The vertex's share of the total.</returns>
    TShare Of(TVertex vertex, THelp help, ReadOnlySpan<THelp> childHelps);
}
