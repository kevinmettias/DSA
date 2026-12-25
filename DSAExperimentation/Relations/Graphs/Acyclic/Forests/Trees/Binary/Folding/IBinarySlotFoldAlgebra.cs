namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;

// What a binary slot fold computes (program S, S5): a node's result from its two child results by name -
// the left slot's and the right slot's - and the result an absent slot stands for. Where IFoldAlgebra
// receives a span of whichever children are present, compacted, this receives exactly two values in their
// positions, so an algebra can tell a lone left child from a lone right one, which the compacted span
// cannot (the binary-tree fold concept's failure condition).
/// <summary>A binary fold's algebra: a node's result from its left and right results, and an absent slot's result.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TResult">The result type.</typeparam>
public interface IBinarySlotFoldAlgebra<TVertex, TResult>
{
    /// <summary>Gets the result an absent slot stands for.</summary>
    static abstract TResult Empty { get; }

    /// <summary>Combines a node with its two child results.</summary>
    /// <param name="node">The node.</param>
    /// <param name="left">The left slot's result, or <see cref="Empty"/> when the slot is absent.</param>
    /// <param name="right">The right slot's result, or <see cref="Empty"/> when the slot is absent.</param>
    /// <returns>The node's result.</returns>
    static abstract TResult Combine(TVertex node, TResult left, TResult right);
}
