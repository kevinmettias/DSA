using Queues = DSAExperimentation.Products.Sequences.Deques.Queues;
using DSAExperimentation.Relations.Graphs.Properties;

namespace DSAExperimentation.Relations.Graphs.Searching;

/// <summary>The search in which every edge counts one step: breadth first.</summary>
public static class FewestSteps
{
    /// <summary>Spreads from the starts, one step at a time, until every vertex is reached or the visitor ends it.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The view over one vertex's successors.</typeparam>
    /// <typeparam name="TSuccessors">The graph.</typeparam>
    /// <typeparam name="TSteps">Where the steps to each vertex are kept.</typeparam>
    /// <typeparam name="TVisitor">What hears of each vertex and may end the search.</typeparam>
    /// <typeparam name="TPredecessors">Where the vertex before each one is written.</typeparam>
    /// <param name="successors">The graph.</param>
    /// <param name="starts">Where the search begins, each no steps away.</param>
    /// <param name="steps">A map with no value set, which receives the fewest steps to each vertex reached.</param>
    /// <param name="visitor">Hears of each vertex, the nearest first.</param>
    /// <param name="predecessors">Receives the vertex before each one on a way with the fewest steps.</param>
    public static void From<TVertex, TChildren, TSuccessors, TSteps, TVisitor, TPredecessors>(
        TSuccessors successors, IEnumerable<TVertex> starts, TSteps steps, TVisitor visitor, TPredecessors predecessors)
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSuccessors : ISuccessors<TVertex, TChildren>
        where TSteps : struct, IVertexMap<TVertex, int>
        where TVisitor : struct, ISearchVisitor<TVertex, int>
        where TPredecessors : struct, IVertexSink<TVertex, TVertex>
    {
        var open = new QueuedVertices<TVertex, int, Queues.Queue<TVertex>, TSteps>(new(), steps);

        foreach (var start in starts)
        {
            open.Offer(start, 0);
        }

        GraphSearch.Run<
            TVertex, CountedStepEdges<TVertex, TChildren>, int, int, CountedSteps<TVertex, TChildren, TSuccessors>, WeightSum<int>,
            QueuedVertices<TVertex, int, Queues.Queue<TVertex>, TSteps>, TVisitor, TPredecessors>(
            new(successors), default, ref open, ref visitor, predecessors);
    }
}
