using DSAExperimentation.LeetCode.Solutions.BestTimeToBuyAndSellStockIII;
using DSAExperimentation.LeetCode.Solutions.ClimbingStairs;
using DSAExperimentation.LeetCode.Solutions.CoinChange;
using DSAExperimentation.LeetCode.Solutions.CountingWordsWithAGivenPrefix;
using DSAExperimentation.LeetCode.Solutions.DesignAddAndSearchWordsDataStructure;
using DSAExperimentation.LeetCode.Solutions.ExtraCharactersInAString;
using DSAExperimentation.LeetCode.Solutions.HouseRobberIII;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The curated applications beyond the two vertical slices (ARCHITECTURE 21.4): each strategy
// reduces to the concept whose computation it carries, through one of that concept's variations,
// so the concept pages for memoized recurrence, prefix key index and the binary-tree fold answer
// "which problems apply this computation and how".
internal static class CuratedProblemApplications
{
    private const string ClimbingStairsSource =
        "DSAExperimentation.LeetCode.Solutions/ClimbingStairs/ClimbingStairsSolution.cs";

    private const string CoinChangeSource =
        "DSAExperimentation.LeetCode.Solutions/CoinChange/CoinChangeSolution.cs";

    private const string StockIIISource =
        "DSAExperimentation.LeetCode.Solutions/BestTimeToBuyAndSellStockIII/BestTimeToBuyAndSellStockIIISolution.cs";

    private const string CountingWordsSource =
        "DSAExperimentation.LeetCode.Solutions/CountingWordsWithAGivenPrefix/CountingWordsWithAGivenPrefixSolution.cs";

    private const string ExtraCharactersSource =
        "DSAExperimentation.LeetCode.Solutions/ExtraCharactersInAString/ExtraCharactersInAStringSolution.cs";

    private const string WordDictionarySource =
        "DSAExperimentation.LeetCode.Solutions/DesignAddAndSearchWordsDataStructure/DesignAddAndSearchWordsDataStructureSolution.cs";

    private const string HouseRobberIIISource =
        "DSAExperimentation.LeetCode.Solutions/HouseRobberIII/HouseRobberIIISolution.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.ReducesTo(
            (typeof(ClimbingStairsSolution), nameof(ClimbingStairsSolution.CountWaysByMemoizedRecurrence)),
            typeof(MemoizedRecurrence),
            MemoizedRecurrence.DictionaryStates,
            ClimbingStairsSource),
        Relationship.ReducesTo(
            (typeof(ClimbingStairsSolution), nameof(ClimbingStairsSolution.CountWaysByIterativeRollingTotals)),
            typeof(MemoizedRecurrence),
            MemoizedRecurrence.RollingWindow,
            ClimbingStairsSource),

        Relationship.ReducesTo(
            (typeof(CoinChangeSolution), nameof(CoinChangeSolution.FewestCoinsByMemoization)),
            typeof(MemoizedRecurrence),
            MemoizedRecurrence.DictionaryStates,
            CoinChangeSource),
        Relationship.ReducesTo(
            (typeof(CoinChangeSolution), nameof(CoinChangeSolution.FewestCoinsByTabulation)),
            typeof(MemoizedRecurrence),
            MemoizedRecurrence.AscendingTabulation,
            CoinChangeSource),

        Relationship.ReducesTo(
            (typeof(BestTimeToBuyAndSellStockIIISolution),
                nameof(BestTimeToBuyAndSellStockIIISolution.MaxProfitByTransactionMemoization)),
            typeof(MemoizedRecurrence),
            MemoizedRecurrence.DictionaryStates,
            StockIIISource),

        Relationship.ReducesTo(
            (typeof(CountingWordsWithAGivenPrefixSolution),
                nameof(CountingWordsWithAGivenPrefixSolution.CountWordsWithPrefixByTriePerWord)),
            typeof(PrefixKeyIndex),
            PrefixKeyIndex.PackedSlots,
            CountingWordsSource),

        Relationship.ReducesTo(
            (typeof(ExtraCharactersInAStringSolution),
                nameof(ExtraCharactersInAStringSolution.MinExtraCharsByTriePrunedScan)),
            typeof(PrefixKeyIndex),
            PrefixKeyIndex.PackedSlots,
            ExtraCharactersSource),
        Relationship.ReducesTo(
            (typeof(ExtraCharactersInAStringSolution),
                nameof(ExtraCharactersInAStringSolution.MinExtraCharsByTriePrunedScan)),
            typeof(MemoizedRecurrence),
            MemoizedRecurrence.DictionaryStates,
            ExtraCharactersSource),

        Relationship.ReducesTo(
            (typeof(DesignAddAndSearchWordsDataStructureSolution),
                nameof(DesignAddAndSearchWordsDataStructureSolution.CreateByTrie)),
            typeof(PrefixKeyIndex),
            PrefixKeyIndex.PackedSlots,
            WordDictionarySource),

        Relationship.ReducesTo(
            (typeof(HouseRobberIIISolution), nameof(HouseRobberIIISolution.RobByTreeFoldAlgebra)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.IncludeExcludeOptimum,
            HouseRobberIIISource),
        Relationship.ReducesTo(
            (typeof(HouseRobberIIISolution), nameof(HouseRobberIIISolution.RobByRecursivePair)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.IncludeExcludeOptimum,
            HouseRobberIIISource),
    ];
}
