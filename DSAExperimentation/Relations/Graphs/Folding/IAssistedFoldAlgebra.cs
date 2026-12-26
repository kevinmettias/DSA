namespace DSAExperimentation.Relations.Graphs.Folding;

// Some results do not follow from the same results one level below. Whether a tree is balanced does not follow from whether
// its two sides are: their heights are needed as well. The height is the help here. It is a fold of its own that knows
// nothing of balance, and this is the second fold, which may look at the helps of a vertex and of its children.
//
// A fold that ignores its help is an ordinary one, which is what ZipFoldAlgebra makes of its second half. One whose results
// are only gathered, never looked into, is GatheredShares. (The books call the pair of the two a zygomorphism.)
/// <summary>What a fold computes with the help of another fold's results.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="THelp">The result of the fold that helps.</typeparam>
/// <typeparam name="TResult">The result type.</typeparam>
public interface IAssistedFoldAlgebra<TVertex, THelp, TResult>
{
    /// <summary>Gets the result of folding nothing.</summary>
    TResult Empty { get; }

    /// <summary>Combines a vertex with the results of its children, as a pure function of what is given.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="help">The help worked out for the vertex.</param>
    /// <param name="childHelps">The helps worked out for its children, in child order.</param>
    /// <param name="children">The results of its children, in the same order.</param>
    /// <returns>The result of the vertex.</returns>
    TResult Combine(TVertex vertex, THelp help, ReadOnlySpan<THelp> childHelps, ReadOnlySpan<TResult> children);
}
