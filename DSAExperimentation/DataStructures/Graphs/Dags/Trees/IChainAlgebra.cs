namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// What a walk up a parent chain does at each vertex: one accumulator threaded from the starting
// vertex to the root, in that order. A reduce rather than a fold - the chain is a path, so the order
// is the only one there is, and a step may write through what the algebra holds, as a Fenwick
// update writes each node it passes.
//
// An instance member on a struct type argument, like IFoldAlgebra's: a runtime value the step needs,
// such as the array it reads, is a field of the algebra handed to the walk, and each algebra is its
// own JIT instantiation, so Visit is a direct, inlinable call.
/// <summary>What a walk up a parent chain computes at each vertex it passes.</summary>
/// <typeparam name="TVertex">A vertex of the forest.</typeparam>
/// <typeparam name="TState">The accumulator threaded along the chain.</typeparam>
public interface IChainAlgebra<TVertex, TState>
{
    /// <summary>Takes one vertex of the chain into the accumulator.</summary>
    /// <param name="state">The accumulator after the vertices below this one.</param>
    /// <param name="vertex">The vertex being passed.</param>
    /// <returns>The accumulator after this vertex.</returns>
    TState Visit(TState state, TVertex vertex);
}
