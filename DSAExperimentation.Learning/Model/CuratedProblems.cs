using DSAExperimentation.LeetCode.Solutions.BestTimeToBuyAndSellStockIII;
using DSAExperimentation.LeetCode.Solutions.ClimbingStairs;
using DSAExperimentation.LeetCode.Solutions.CoinChange;
using DSAExperimentation.LeetCode.Solutions.CountingWordsWithAGivenPrefix;
using DSAExperimentation.LeetCode.Solutions.DesignAddAndSearchWordsDataStructure;
using DSAExperimentation.LeetCode.Solutions.ExtraCharactersInAString;
using DSAExperimentation.LeetCode.Solutions.HouseRobberIII;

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
    ];
}
