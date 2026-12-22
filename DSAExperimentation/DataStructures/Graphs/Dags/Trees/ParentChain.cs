using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// The walk from a vertex along a functional successor relation, ITrySuccessor: the starting vertex,
// then each successor in turn, until a vertex answers that it has no successor. Over IParentStep it
// is the walk from a vertex to its root. It is filed with the tree helpers in DataStructures, beside
// InOrderTraversal and PreOrderTour, because the structures whose operations it is - a Fenwick tree's
// update and prefix query - sit in this tier and may not read Algorithms/.
//
// O(the chain's length) calls to TryNext and Visit; it allocates nothing. The starting vertex is
// visited whether or not it has a successor, so a chain of one is the start alone. Termination is
// the step's promise: over IParentStep acyclicity is the caller's precondition, which
// FenwickQueryTreeParent and FenwickUpdateTreeParent realize construction-preserved by arithmetic
// (ARCHITECTURE.md §21.7).
/// <summary>Walks a functional successor chain from a vertex, threading an accumulator until the chain ends.</summary>
public static class ParentChain
{
    /// <summary>Threads an accumulator through a vertex and each successor after it, last first.</summary>
    /// <param name="start">The vertex the chain begins at, visited first.</param>
    /// <param name="step">The relation's successor step.</param>
    /// <param name="algebra">What each vertex of the chain does to the accumulator.</param>
    /// <param name="seed">The accumulator before the first vertex.</param>
    /// <returns>The accumulator after the chain's last vertex.</returns>
    public static TState Reduce<TVertex, TStep, TAlgebra, TState>(
        TVertex start, TStep step, TAlgebra algebra, TState seed)
        where TVertex : notnull
        where TStep : struct, ITrySuccessor<TVertex>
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
