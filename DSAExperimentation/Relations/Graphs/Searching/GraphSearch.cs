using DSAExperimentation.Relations.Graphs.Properties;

namespace DSAExperimentation.Relations.Graphs.Searching;

// Every search that spreads from its starts is this loop: take an open vertex, make its way longer by each edge that
// leaves it, and offer the result to the vertex at the other end. Breadth-first search, 0-1 search, Dijkstra, A*, the best
// path in a semiring, Prim's tree and the earliest arrival were eight copies of it. They differ in which open vertex comes
// next (IOpenVertices), in what one more edge does to a way (IWayExtension) and in when to stop (ISearchVisitor).
//
// The caller offers the starts, so there may be any number of them, each with a value of its own. What was found stays in
// the maps the caller gave the open vertices. A search over the same open vertices may be run again from another start, and
// then goes only where the earlier ones did not, which is how a forest is grown tree by tree.
//
// The loop asks no law of the values. Each collection of open vertices says when what it gives is final.
//
// Depth-first search is another loop. It needs the way back out of a vertex as well as the way in, and the open vertices
// have no such moment (DepthFirstWalk). Rounds over every edge are another one too (SemiringRelaxation): they are for
// weights under which no order of the vertices is right.
/// <summary>The search that spreads from its starts along the edges of a graph.</summary>
public static class GraphSearch
{
    /// <summary>Goes on from open vertices until none is left or the visitor ends the search.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TEdges">The view over one vertex's edges.</typeparam>
    /// <typeparam name="TEdgeData">What an edge carries.</typeparam>
    /// <typeparam name="TValue">What a way is worth.</typeparam>
    /// <typeparam name="TRelation">The graph, asked which edges leave a vertex.</typeparam>
    /// <typeparam name="TExtension">What one more edge does to a way.</typeparam>
    /// <typeparam name="TOpen">Which open vertex comes next.</typeparam>
    /// <typeparam name="TVisitor">What hears of each vertex and may end the search.</typeparam>
    /// <typeparam name="TPredecessors">Where the vertex before each one on its best way is written.</typeparam>
    /// <param name="relation">The graph.</param>
    /// <param name="extension">What one more edge does to a way.</param>
    /// <param name="open">The open vertices, with the starts already offered.</param>
    /// <param name="visitor">Hears of each vertex taken.</param>
    /// <param name="predecessors">Receives the vertex before each one on the best way found so far.</param>
    public static void Run<TVertex, TEdges, TEdgeData, TValue, TRelation, TExtension, TOpen, TVisitor, TPredecessors>(
        TRelation relation, TExtension extension, ref TOpen open, ref TVisitor visitor, TPredecessors predecessors)
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TEdgeData>
        where TRelation : struct, IWeightedSuccessors<TVertex, TEdges, TEdgeData>
        where TExtension : struct, IWayExtension<TValue, TEdgeData>
        where TOpen : struct, IOpenVertices<TVertex, TValue>
        where TVisitor : struct, ISearchVisitor<TVertex, TValue>
        where TPredecessors : struct, IVertexSink<TVertex, TVertex>
    {
        while (open.TryTake(out var vertex, out var value) && visitor.Visit(vertex, value))
        {
            GoOnFrom<TVertex, TEdges, TEdgeData, TValue, TRelation, TExtension, TOpen, TPredecessors>(
                vertex, value, relation, extension, ref open, predecessors);
        }
    }

    // One step of the search, for a caller that takes the vertices itself: a search from both ends chooses which side takes
    // the next one.
    /// <summary>Offers every vertex one edge away from the one just taken.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TEdges">The view over one vertex's edges.</typeparam>
    /// <typeparam name="TEdgeData">What an edge carries.</typeparam>
    /// <typeparam name="TValue">What a way is worth.</typeparam>
    /// <typeparam name="TRelation">The graph, asked which edges leave a vertex.</typeparam>
    /// <typeparam name="TExtension">What one more edge does to a way.</typeparam>
    /// <typeparam name="TOpen">Which open vertex comes next.</typeparam>
    /// <typeparam name="TPredecessors">Where the vertex before each one on its best way is written.</typeparam>
    /// <param name="vertex">The vertex just taken.</param>
    /// <param name="value">What its best way is worth.</param>
    /// <param name="relation">The graph.</param>
    /// <param name="extension">What one more edge does to a way.</param>
    /// <param name="open">The open vertices.</param>
    /// <param name="predecessors">Receives the vertex before each one on the best way found so far.</param>
    public static void GoOnFrom<TVertex, TEdges, TEdgeData, TValue, TRelation, TExtension, TOpen, TPredecessors>(
        TVertex vertex, TValue value, TRelation relation, TExtension extension, ref TOpen open, TPredecessors predecessors)
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TEdgeData>
        where TRelation : struct, IWeightedSuccessors<TVertex, TEdges, TEdgeData>
        where TExtension : struct, IWayExtension<TValue, TEdgeData>
        where TOpen : struct, IOpenVertices<TVertex, TValue>
        where TPredecessors : struct, IVertexSink<TVertex, TVertex>
    {
        var edges = relation.Successors(vertex);

        for (var i = 0; i < edges.Count; i++)
        {
            var (data, next) = edges.Get(i);

            if (extension.TryExtend(value, data, out var longer) && open.Offer(next, longer))
            {
                predecessors.Set(next, vertex);
            }
        }
    }
}
