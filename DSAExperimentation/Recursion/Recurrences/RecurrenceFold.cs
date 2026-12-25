using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Recursion.Recurrences;

// The fold of an acyclic graph built from the memoized recurrence, where DagFold runs a recursion of its own. Both
// combine each vertex once. This one allocates an array of results per vertex and calls through an interface per
// edge; DagFold keeps the results on one stack and compiles the walk for its algebra. So DagFold is the one to use,
// and this is what it has to agree with.
/// <summary>Folds an acyclic graph by running the fold as a memoized recurrence.</summary>
public static class RecurrenceFold
{
    /// <summary>Folds everything reachable from a root, combining each vertex once.</summary>
    /// <typeparam name="TSuccessors">How a vertex's successors are found; they must reach no cycle.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The successors of one vertex.</typeparam>
    /// <typeparam name="TAlgebra">How a vertex's result follows from its successors' results.</typeparam>
    /// <typeparam name="TResult">The result type.</typeparam>
    /// <param name="successors">The successors.</param>
    /// <param name="root">The vertex whose result is wanted.</param>
    /// <param name="algebra">The algebra.</param>
    /// <returns>The root's result.</returns>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => Memoizer.Memoize(root, new FoldRecurrence<TSuccessors, TVertex, TChildren, TAlgebra, TResult>(successors, algebra));
}
