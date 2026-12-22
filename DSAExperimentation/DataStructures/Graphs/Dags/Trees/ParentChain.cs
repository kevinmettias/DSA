using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// The walk from a vertex to its root over an IParentStep: the starting vertex, then each parent in
// turn, until a vertex answers that it is a root. It is filed with the tree helpers in
// DataStructures, beside InOrderTraversal and PreOrderTour, because the structures whose operations it
// is - a Fenwick tree's update and prefix query - sit in this tier and may not read Algorithms/.
//
// O(the chain's length) calls to TryNext and Visit; it allocates nothing. The starting vertex is
// visited whether or not it has a parent, so a root's chain is the root alone. That termination is the
// step's promise: IParentStep states acyclicity as the caller's precondition, while FenwickQueryTreeParent and
// FenwickUpdateTreeParent realize it construction-preserved by arithmetic (ARCHITECTURE.md §21.7).
/// <summary>Walks from a vertex up its parent chain to the root of its tree.</summary>
public static class ParentChain
{
    /// <summary>Threads an accumulator through a vertex and each of its ancestors, root last.</summary>
    /// <param name="start">The vertex the chain begins at, visited first.</param>
    /// <param name="step">The forest's parent step.</param>
    /// <param name="algebra">What each vertex of the chain does to the accumulator.</param>
    /// <param name="seed">The accumulator before the first vertex.</param>
    /// <returns>The accumulator after the root.</returns>
    public static TState Reduce<TVertex, TStep, TAlgebra, TState>(
        TVertex start, TStep step, TAlgebra algebra, TState seed)
        where TVertex : notnull
        where TStep : struct, IParentStep<TVertex>
        where TAlgebra : struct, IChainAlgebra<TVertex, TState>
    {
        var vertex = start;
        var state = algebra.Visit(seed, vertex);

        while (step.TryNext(vertex, out vertex))
        {
            state = algebra.Visit(state, vertex);
        }

        return state;
    }
}
