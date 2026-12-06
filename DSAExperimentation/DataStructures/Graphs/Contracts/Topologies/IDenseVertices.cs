namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// A universe whose index is the vertex's own identity: VertexAt and IndexOf are inverses in both
// directions, VertexAt(IndexOf(v)) is v and IndexOf(VertexAt(i)) is i. That bijection is the whole
// extra promise, and it is what lets a visited set, a distance table or a matrix be an array with no
// entry per vertex. IndexOf of a vertex outside the universe is the caller's precondition, exactly
// as IGameGraph.IndexOf states it.
/// <summary>A vertex universe whose index is the vertex's own identity, so an index is a dense key.</summary>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
public interface IDenseVertices<TVertex> : IVertices<TVertex>
    where TVertex : notnull
{
    /// <summary>Returns a vertex's index, the inverse of <see cref="IVertices{TVertex}.VertexAt"/>.</summary>
    /// <param name="vertex">A vertex of the universe.</param>
    /// <returns>The vertex's index, from 0 to <see cref="IVertices{TVertex}.Count"/> - 1.</returns>
    int IndexOf(TVertex vertex);
}
