using DSAExperimentation.DataStructures;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// The consumer the lowest-common-ancestor contract is written for (program S): the number of edges between each of a
// list of node pairs in a tree (as LC 2846 and its relatives ask) - the two depths less twice their ancestor's -
// written once against ILowestCommonAncestors and run unchanged over the tour under any range minimum, the jump
// pointers and the climb.
/// <summary>Readings of a rooted tree that rely on the lowest-common-ancestor contract alone.</summary>
public static class AncestryReadings
{
    /// <summary>The number of edges on the path between each pair of nodes.</summary>
    /// <typeparam name="TAncestors">The lowest-common-ancestor queries over the tree.</typeparam>
    /// <param name="ancestors">The queries.</param>
    /// <param name="tour">The tree's pre-order tour, which the depths are read from.</param>
    /// <param name="pairs">The node pairs.</param>
    /// <returns>Each pair's distance, in the pairs' order.</returns>
    public static int[] DistancesOf<TAncestors>(TAncestors ancestors, PreOrderTour tour, IReadOnlyList<(int First, int Second)> pairs)
        where TAncestors : ILowestCommonAncestors
    {
        ArgumentNullException.ThrowIfNull(tour);
        ArgumentNullException.ThrowIfNull(pairs);
        var depth = TourDepths.Of(tour);

        return [.. pairs.Select(pair => depth[pair.First] + depth[pair.Second] - (AlgorithmConstants.DoublingFactor * depth[ancestors.Find(pair.First, pair.Second)]))];
    }
}
