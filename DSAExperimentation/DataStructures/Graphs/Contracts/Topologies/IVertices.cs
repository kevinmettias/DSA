namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// The instance-member counterpart of the topology's adjacency, for a whole-graph algorithm that
// must see every vertex rather than discover the set by walking. Like ISuccessors, the universe is
// a value carrying its own context - a board's dimensions, an array's length - so its count and its
// order cost nothing to state. The laws are the contract's: every index in [0, Count) names one
// vertex, and walking the indices reaches every vertex the topology has exactly once. Nothing here
// assumes an index is a vertex's identity - that stronger promise is IDenseVertices.
/// <summary>The vertices a topology has, as a value carrying whatever enumerating them needs.</summary>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
public interface IVertices<TVertex>
    where TVertex : notnull
{
    /// <summary>The number of vertices in the universe.</summary>
    int Count { get; }

    /// <summary>Returns the vertex at a 0-based position below <see cref="Count"/>.</summary>
    /// <param name="index">The position, from 0 to <see cref="Count"/> - 1.</param>
    /// <returns>The vertex at that position.</returns>
    TVertex VertexAt(int index);
}
