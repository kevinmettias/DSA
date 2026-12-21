using DSAExperimentation.LeetCode.Solutions.AllPossibleFullBinaryTrees;
using DSAExperimentation.LeetCode.Solutions.BestTimeToBuyAndSellStockIII;
using DSAExperimentation.LeetCode.Solutions.CherryPickup;
using DSAExperimentation.LeetCode.Solutions.ClimbingStairs;
using DSAExperimentation.LeetCode.Solutions.ClimbingStairsII;
using DSAExperimentation.LeetCode.Solutions.CoinChange;
using DSAExperimentation.LeetCode.Solutions.CoinChangeII;
using DSAExperimentation.LeetCode.Solutions.CombinationSumIV;
using DSAExperimentation.LeetCode.Solutions.CountingWordsWithAGivenPrefix;
using DSAExperimentation.LeetCode.Solutions.DecodeWays;
using DSAExperimentation.LeetCode.Solutions.DesignAddAndSearchWordsDataStructure;
using DSAExperimentation.LeetCode.Solutions.DistinctSubsequences;
using DSAExperimentation.LeetCode.Solutions.EditDistance;
using DSAExperimentation.LeetCode.Solutions.ExtraCharactersInAString;
using DSAExperimentation.LeetCode.Solutions.FibonacciNumber;
using DSAExperimentation.LeetCode.Solutions.HouseRobberII;
using DSAExperimentation.LeetCode.Solutions.HouseRobberIII;
using DSAExperimentation.LeetCode.Solutions.HouseRobberV;
using DSAExperimentation.LeetCode.Solutions.TargetSum;

namespace DSAExperimentation.Learning.Model;

// The problems the learning index curates (ARCHITECTURE 21.4): the two vertical slices plus the
// problem families added beyond them - the memoized-recurrence problems and the trie-key problems
// here, alongside the fold series' House Robber III. A problem joins this set with curated
// strategy reductions to its computation; the strategies inside it come from StrategySet, never a
// hand list.
internal static class CuratedProblems
{
    internal static IReadOnlyList<Type> All { get; } =
    [
        .. SliceProblems.All,
        typeof(ClimbingStairsSolution),
        typeof(CoinChangeSolution),
        typeof(BestTimeToBuyAndSellStockIIISolution),
        typeof(CountingWordsWithAGivenPrefixSolution),
        typeof(ExtraCharactersInAStringSolution),
        typeof(DesignAddAndSearchWordsDataStructureSolution),
        typeof(HouseRobberIIISolution),
        typeof(AllPossibleFullBinaryTreesSolution),
        typeof(CherryPickupSolution),
        typeof(ClimbingStairsIISolution),
        typeof(CoinChangeIISolution),
        typeof(CombinationSumIVSolution),
        typeof(DecodeWaysSolution),
        typeof(DistinctSubsequencesSolution),
        typeof(EditDistanceSolution),
        typeof(FibonacciNumberSolution),
        typeof(HouseRobberIISolution),
        typeof(HouseRobberVSolution),
        typeof(TargetSumSolution),
    ];
}
