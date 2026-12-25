namespace DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

// The offline question, one order for a finished graph, is TopologicalSort's. Here the graph goes on changing, and what is
// asked for is an order that is right again after each change. Taking an edge away never spoils an order, so only added
// edges are told.
//
// Law: after a call that returns true, and before any further edge is added, PlaceOf(to) is less than PlaceOf(from) for
// every edge. A call returns false exactly when the edges it was given closed a cycle.
/// <summary>Places for the vertices of a graph that grows, in which every vertex comes after all of its children.</summary>
public interface IOnlineOrder
{
    /// <summary>Gets the number of vertices that have a place.</summary>
    int Count { get; }

    /// <summary>Returns the place of a vertex.</summary>
    /// <param name="vertex">The vertex, from 0 to <see cref="Count"/> - 1.</param>
    /// <returns>Its place, from 0 on; no two vertices share one.</returns>
    int PlaceOf(int vertex);

    /// <summary>Gives the vertex numbered <see cref="Count"/> the last place, which is right for one that nothing reads.</summary>
    void Append();

    /// <summary>Makes the places right again after edges were added.</summary>
    /// <typeparam name="TRows">The graph.</typeparam>
    /// <typeparam name="TChildren">Its view of the children of a vertex.</typeparam>
    /// <typeparam name="TReaders">The graph with every edge turned round.</typeparam>
    /// <typeparam name="TParents">Its view of the parents of a vertex.</typeparam>
    /// <param name="added">The edges, each from a vertex to its child. The graph holds them already.</param>
    /// <param name="rows">The graph with those edges.</param>
    /// <param name="readers">The same graph turned round.</param>
    /// <returns><c>false</c> when they closed a cycle; every place is then what it was before.</returns>
    bool TryRestore<TRows, TChildren, TReaders, TParents>(
        ReadOnlySpan<(int From, int To)> added, TRows rows, TReaders readers)
        where TRows : struct, ISuccessors<int, TChildren>
        where TChildren : struct, IChildren<int>
        where TReaders : struct, ISuccessors<int, TParents>
        where TParents : struct, IChildren<int>;
}
