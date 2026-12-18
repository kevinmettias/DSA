using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Benchmarks.Tests;

// What BenchmarkArmsTests cannot learn by reflection: the hand-written benchmarks whose arms answer
// correctly yet differently. Everything not listed here is held to exact agreement, so this list is
// the whole of the per-problem knowledge the generic check needs, and an entry is a claim about the
// problem statement or the harness that a reader can check against it. A generated catalog class
// needs no entry: its arms are held to one another in LeetCode's notation, by the order rule its
// solution's LeetCodeQuestion attribute states (CatalogArmAnswers).
internal static class ArmAgreement
{
    // LeetCode leaves the order of these answers unspecified, so arms agree when they return the same
    // elements in any order. MatrixCellsInDistanceOrder and SortCharactersByFrequency pin an order but
    // leave ties free, so for them this compares only the elements, and the order stays a property
    // their own tests check.
    public static IReadOnlySet<Type> UnorderedAnswers { get; } = new HashSet<Type>
    {
        typeof(AccountsMergeBenchmarks),
        typeof(CriticalConnectionsInANetworkBenchmarks),
        typeof(ErectTheFenceBenchmarks),
        typeof(FindModeInBinarySearchTreeBenchmarks),
        typeof(KClosestPointsToOriginBenchmarks),
        typeof(MatrixCellsInDistanceOrderBenchmarks),
        typeof(PalindromePairsBenchmarks),
        typeof(RemoveSubFoldersFromTheFilesystemBenchmarks),
        typeof(SingleNumberIIIBenchmarks),
        typeof(SortCharactersByFrequencyBenchmarks),
        typeof(SubsetsBenchmarks),
        typeof(ThreeSumBenchmarks),
        typeof(TopKFrequentElementsBenchmarks),
        typeof(UniqueBinarySearchTreesIIBenchmarks),
    };

    // Arms here answer differently by design, so the generic check only runs each one to completion. A family whose
    // arms are generated from its declarations states its reason there (phase 5, P5.3) and joins the classes listed.
    public static IReadOnlyDictionary<Type, string> IncomparableAnswers { get; } =
        ListedIncomparable().Concat(DeclaredIncomparable()).ToDictionary();

    private static Dictionary<Type, string> ListedIncomparable() => new()
    {
        [typeof(GenerateRandomPointInACircleBenchmarks)] = RandomDraw,
        [typeof(ImplementRand10UsingRand7Benchmarks)] = RandomDraw,
        [typeof(LinkedListRandomNodeBenchmarks)] = RandomDraw,
        [typeof(RandomFlipMatrixBenchmarks)] =
            "The problem asks for a random draw, and the arms map the same seeded draws onto the unflipped cells differently.",
        [typeof(RandomPickIndexBenchmarks)] = RandomDraw,
        [typeof(RandomPickWithBlacklistBenchmarks)] = RandomDraw,
        [typeof(RandomPickWithWeightBenchmarks)] =
            "The problem asks for a weighted random draw, and the alias-table arm draws a column and a ticket for each pick where the prefix-sum arms draw one ticket.",
        [typeof(ShuffleAnArrayBenchmarks)] = RandomDraw,
        [typeof(AllOneDataStructureBenchmarks)] =
            "GetMaxKey and GetMinKey may return any key at the extreme count, and the arms pick different keys from a tie.",
        [typeof(AllPossibleFullBinaryTreesBenchmarks)] =
            "LeetCode reads each tree on its own, and the memoized arm shares subtrees across trees the plain recursion builds afresh.",
        [typeof(DeleteNodeInABSTBenchmarks)] =
            "LeetCode accepts any valid BST without the key, and one arm rebuilds a balanced tree where the other deletes in place.",
        [typeof(InsertIntoABinarySearchTreeBenchmarks)] =
            "LeetCode accepts any valid tree, and each arm answers with the root of the different tree it builds.",
        [typeof(RateLimitPolicyBenchmarks)] =
            "The token bucket and the sliding window are two admission policies at one average rate, and they admit different requests from the same stream; the bucket and GCRA agree, which RateLimitPolicyBenchmarksTests holds.",
    };

    // Each declared family that states why its answers differ, keyed by its benchmark class.
    private static IEnumerable<KeyValuePair<Type, string>> DeclaredIncomparable() =>
        FamilyDeclarations.All
            .Where(family => family.Facts is { Incomparable: not null, Benchmark: not null })
            .Select(family => KeyValuePair.Create(
                typeof(ContiguousAllocatorBenchmarks).Assembly.GetTypes().Single(type => type.Name == family.Facts.Benchmark),
                family.Facts.Incomparable ?? string.Empty));

    private const string RandomDraw =
        "The problem asks for a random draw, and each arm consumes the seeded generator differently.";
}
