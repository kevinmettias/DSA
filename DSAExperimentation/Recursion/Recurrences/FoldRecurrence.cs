using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Recursion.Recurrences;

// Any fold, stated as a recurrence: a vertex's result is the algebra's, over the results of its successors, asked
// for in their order. It is the case of a recurrence whose sub-states are known before any of them is asked for.
//
// Once a fold is a recurrence, every evaluator of recurrences evaluates it: Memoizer on demand, DenseMemoizer into
// an array, Tabulation with no recursion at all when each vertex's successors are numbered below it, and
// RollingTabulation keeping only a window of results. None of those had to be written for folds.
//
// It asks only for successors, not for a DAG: the evaluator is what a cycle breaks, and Memoizer says so.
/// <summary>A fold over a vertex's successors, as a recurrence over the vertices.</summary>
/// <typeparam name="TSuccessors">How a vertex's successors are found.</typeparam>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TChildren">The successors of one vertex.</typeparam>
/// <typeparam name="TAlgebra">How a vertex's result follows from its successors' results.</typeparam>
/// <typeparam name="TResult">The result type.</typeparam>
/// <param name="successors">The successors.</param>
/// <param name="algebra">The algebra.</param>
public sealed class FoldRecurrence<TSuccessors, TVertex, TChildren, TAlgebra, TResult>(
    TSuccessors successors, TAlgebra algebra) : IRecurrence<TVertex, TResult>
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TVertex : notnull
    where TChildren : struct, IChildren<TVertex>
    where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
{
    /// <inheritdoc/>
    public TResult Replay(TVertex state, IRecurrence<TVertex, TResult> rest)
    {
        var children = successors.Successors(state);
        var results = new TResult[children.Count];

        for (var index = 0; index < results.Length; index++)
        {
            results[index] = rest.Replay(children.Get(index), rest);
        }

        return algebra.Combine(state, results);
    }
}
