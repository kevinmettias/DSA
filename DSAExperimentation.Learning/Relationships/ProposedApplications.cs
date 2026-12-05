using DSAExperimentation.LeetCode.Solutions.BeautifulArrangement;
using DSAExperimentation.LeetCode.Solutions.ClimbingStairs;
using DSAExperimentation.LeetCode.Solutions.CoinChange;
using DSAExperimentation.LeetCode.Solutions.CombinationSum;
using DSAExperimentation.LeetCode.Solutions.CombinationSumII;
using DSAExperimentation.LeetCode.Solutions.CombinationSumIV;
using DSAExperimentation.LeetCode.Solutions.DecodeWays;
using DSAExperimentation.LeetCode.Solutions.DesignGraphWithShortestPathCalculator;
using DSAExperimentation.LeetCode.Solutions.EditDistance;
using DSAExperimentation.LeetCode.Solutions.FindEdgesInShortestPaths;
using DSAExperimentation.LeetCode.Solutions.FindMinimumTimeToFinishAllJobs;
using DSAExperimentation.LeetCode.Solutions.FindMinimumTimeToReachLastRoomI;
using DSAExperimentation.LeetCode.Solutions.FindMinimumTimeToReachLastRoomII;
using DSAExperimentation.LeetCode.Solutions.ImplementTrie;
using DSAExperimentation.LeetCode.Solutions.NumberOfIslands;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The review's own example of potential applicability (the architecture review of 2026-12-04, its
// reduction discussion): Number of Islands is solvable by a maintained partition - union each land
// cell with its land neighbours and count the roots - where no strategy uses that concept. The row
// is Proposed, so the index presents it as an application the code could add, never as a solution it
// has; the concept page keeps it apart from the implemented problems.
internal static class ProposedApplications
{
    private const string IslandsSource =
        "DSAExperimentation.LeetCode.Solutions/NumberOfIslands/NumberOfIslandsSolution.cs";

    private const string BeautifulArrangementSource =
        "DSAExperimentation.LeetCode.Solutions/BeautifulArrangement/BeautifulArrangementSolution.cs";

    private const string ClimbingStairsSource =
        "DSAExperimentation.LeetCode.Solutions/ClimbingStairs/ClimbingStairsSolution.cs";

    private const string CoinChangeSource =
        "DSAExperimentation.LeetCode.Solutions/CoinChange/CoinChangeSolution.cs";

    private const string TrieSource =
        "DSAExperimentation.LeetCode.Solutions/ImplementTrie/ImplementTrieSolution.cs";

    private const string ShortestPathCalculatorSource =
        "DSAExperimentation.LeetCode.Solutions/DesignGraphWithShortestPathCalculator/"
        + "DesignGraphWithShortestPathCalculatorSolution.cs";

    private const string MinimumTimeToReachSource =
        "DSAExperimentation.LeetCode.Solutions/FindMinimumTimeToReachLastRoomI/FindMinimumTimeToReachLastRoomISolution.cs";

    private const string MinimumTimeToReachIIsource =
        "DSAExperimentation.LeetCode.Solutions/FindMinimumTimeToReachLastRoomII/FindMinimumTimeToReachLastRoomIISolution.cs";

    private const string EdgesInShortestPathsSource =
        "DSAExperimentation.LeetCode.Solutions/FindEdgesInShortestPaths/FindEdgesInShortestPathsSolution.cs";

    private const string CombinationSumSource =
        "DSAExperimentation.LeetCode.Solutions/CombinationSum/CombinationSumSolution.cs";

    private const string CombinationSumIISource =
        "DSAExperimentation.LeetCode.Solutions/CombinationSumII/CombinationSumIISolution.cs";

    private const string CombinationSumIVSource =
        "DSAExperimentation.LeetCode.Solutions/CombinationSumIV/CombinationSumIVSolution.cs";

    private const string EditDistanceSource =
        "DSAExperimentation.LeetCode.Solutions/EditDistance/EditDistanceSolution.cs";

    private const string DecodeWaysSource =
        "DSAExperimentation.LeetCode.Solutions/DecodeWays/DecodeWaysSolution.cs";

    private const string MinimumTimeToFinishJobsSource =
        "DSAExperimentation.LeetCode.Solutions/FindMinimumTimeToFinishAllJobs/FindMinimumTimeToFinishAllJobsSolution.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.ProposedReduction(
            typeof(NumberOfIslandsSolution),
            typeof(PartitionMaintenance),
            variation: null,
            IslandsSource),

        // The same question by direct traversal: every land cell of a component is reachable from the
        // next, so the count is the number of reachability components.
        Relationship.ProposedReduction(
            typeof(NumberOfIslandsSolution),
            typeof(ReachabilityComponents),
            variation: null,
            IslandsSource),

        // The canonical library questions the slice did not enroll: each is answerable by one of the
        // concepts, and no slice strategy uses it, so each is proposed rather than implemented.
        Relationship.ProposedReduction(
            typeof(BeautifulArrangementSolution),
            typeof(BacktrackingSearch),
            variation: null,
            BeautifulArrangementSource),
        Relationship.ProposedReduction(
            typeof(ClimbingStairsSolution),
            typeof(MemoizedRecurrence),
            variation: null,
            ClimbingStairsSource),
        Relationship.ProposedReduction(
            typeof(CoinChangeSolution),
            typeof(MemoizedRecurrence),
            variation: null,
            CoinChangeSource),
        Relationship.ProposedReduction(
            typeof(ImplementTrieSolution),
            typeof(PrefixKeyIndex),
            variation: null,
            TrieSource),

        // The weighted-search questions the slice did not enroll: each is a shortest-path computation
        // the frontier-exploration family names, and none has a strategy here.
        Relationship.ProposedReduction(
            typeof(DesignGraphWithShortestPathCalculatorSolution),
            typeof(ShortestPathRelaxation),
            variation: null,
            ShortestPathCalculatorSource),
        Relationship.ProposedReduction(
            typeof(FindMinimumTimeToReachLastRoomISolution),
            typeof(ShortestPathRelaxation),
            variation: null,
            MinimumTimeToReachSource),
        Relationship.ProposedReduction(
            typeof(FindMinimumTimeToReachLastRoomIISolution),
            typeof(ShortestPathRelaxation),
            variation: null,
            MinimumTimeToReachIIsource),
        Relationship.ProposedReduction(
            typeof(FindEdgesInShortestPathsSolution),
            typeof(ShortestPathRelaxation),
            variation: null,
            EdgesInShortestPathsSource),

        // The canonical combinations and DP questions: enumeration by constrained choice, or one
        // optimum summed over a dependency order, and one that prunes by bound.
        Relationship.ProposedReduction(
            typeof(CombinationSumSolution),
            typeof(BacktrackingSearch),
            variation: null,
            CombinationSumSource),
        Relationship.ProposedReduction(
            typeof(CombinationSumIISolution),
            typeof(BacktrackingSearch),
            variation: null,
            CombinationSumIISource),
        Relationship.ProposedReduction(
            typeof(CombinationSumIVSolution),
            typeof(MemoizedRecurrence),
            variation: null,
            CombinationSumIVSource),
        Relationship.ProposedReduction(
            typeof(EditDistanceSolution),
            typeof(MemoizedRecurrence),
            variation: null,
            EditDistanceSource),
        Relationship.ProposedReduction(
            typeof(DecodeWaysSolution),
            typeof(MemoizedRecurrence),
            variation: null,
            DecodeWaysSource),
        Relationship.ProposedReduction(
            typeof(FindMinimumTimeToFinishAllJobsSolution),
            typeof(BoundedOptimization),
            variation: null,
            MinimumTimeToFinishJobsSource),
    ];
}
