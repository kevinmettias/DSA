using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.DataStructures.Graphs.ShortestPaths;

// The bucket key of a search candidate: its integer priority, which agrees with ByPriorityOrder (lower
// priority first, the node ignored). With it a BucketQueue is a shortest-path frontier over non-negative
// integer weights - Dial's algorithm, with no change to the search.
/// <summary>The bucket key of a (node, priority) search candidate: its non-negative integer priority.</summary>
/// <typeparam name="TNode">The node type, ignored by the key.</typeparam>
public readonly struct PriorityBucketKey<TNode> : IBucketKey<(TNode Node, int Priority)>
{
    /// <summary>The candidate's priority.</summary>
    /// <param name="element">A candidate with a non-negative priority.</param>
    /// <returns>Its priority.</returns>
    public static int Key((TNode Node, int Priority) element) => element.Priority;
}
