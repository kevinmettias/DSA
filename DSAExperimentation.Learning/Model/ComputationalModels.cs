using DSAExperimentation.Learning.Concepts;

namespace DSAExperimentation.Learning.Model;

// Connects the application model's shared computation chains to the mathematical model's concepts
// (ARCHITECTURE 21.4): every ProblemSpecialization names the computation it specializes, and this
// map names the concept pages where that computation's definition, laws, contracts, implementations,
// evidence and problems live. Keeping the map explicit makes a chain without a concept fail a test
// instead of silently becoming an unlinked label.
internal static class ComputationalModels
{
    private static readonly IReadOnlyDictionary<string, IReadOnlyList<Type>> BySharedComputation =
        new Dictionary<string, IReadOnlyList<Type>>(StringComparer.Ordinal)
        {
            ["Backtracking search over partial assignments with undo"] = [typeof(BacktrackingSearch)],
            ["Binary search over a monotone ordered domain"] = [typeof(BisectionSearch)],
            ["Binary-tree structural fold over linked binary nodes"] = [typeof(BinaryTreeFold)],
            ["Bounded integer arithmetic and enumeration"] = [typeof(BoundedIntegerArithmetic)],
            ["Candidate dominance on a sliding window over arrival order"] = [typeof(CandidateDominance)],
            ["Character-sequence scanning and parsing"] = [typeof(CharacterSequenceScanning)],
            ["Equivalence partition maintenance under unions and connectivity queries"] = [typeof(PartitionMaintenance)],
            ["Exact cover search over constraint columns"] = [typeof(ExactCoverSearch)],
            ["Exhaustive minimax and Grundy valuation of finite game positions"] = [typeof(AdversarialSearch)],
            ["Exponentiation by squaring and exponent decomposition"] = [typeof(MemoizedRecurrence)],
            ["Frontier exploration over reachable states with a visited guard"] = [typeof(FrontierExploration)],
            ["Geometric predicate and measurement over coordinates"] = [typeof(GeometricComputation)],
            ["Graph component decomposition over reachability equivalence classes"] =
                [typeof(ReachabilityComponents), typeof(MutualReachabilityComponents)],
            ["Halving-run elimination recurrence"] = [typeof(MemoizedRecurrence)],
            ["Hash-backed membership and frequency lookup"] = [typeof(HashBackedLookup)],
            ["Linear-time string matching and prefix/palindrome indexing"] = [typeof(SuffixTextIndex)],
            ["Linked-list traversal and pointer manipulation"] = [typeof(LinkedListTraversal)],
            ["Memoized recurrence over a subproblem state graph"] = [typeof(MemoizedRecurrence)],
            ["Modular combinatorial counting and factorial identities"] = [typeof(MemoizedRecurrence)],
            ["Monotone boundary search over a predicate-shaped ordered domain"] = [typeof(MonotoneBoundarySearch)],
            ["Monotonic-stack span resolution over arrival order"] = [typeof(CandidateDominance)],
            ["Nested window scanning with running state"] = [typeof(CandidateDominance)],
            ["Order-statistic queries over a maintained multiset"] = [typeof(OrderedSet)],
            ["Ordered-set membership and nearest-value queries over a dynamic set"] = [typeof(OrderedSet)],
            ["Pair cancellation over candidate values"] = [typeof(PairCancellation)],
            ["Prefix-difference range queries over group-valued sequences"] = [typeof(PrefixDifference)],
            ["Priority-ordered extraction over a dynamic candidate set"] = [typeof(PriorityQueue)],
            ["Randomized uniform sampling and permutation"] = [typeof(RandomizedSampling)],
            ["Range aggregation over dynamically updated sequences"] = [typeof(RangeAggregation)],
            ["Rooted binary-tree path traversal"] = [typeof(TreePathTraversal)],
            ["Rooted-tree structural fold over unique-ancestry nodes"] = [typeof(TreeFold)],
            ["Running prefix-state accumulation and difference scanning"] = [typeof(PrefixAccumulation)],
            ["Sequential state-machine simulation"] = [typeof(StateMachineSimulation)],
            ["Shortest-path relaxation over a non-negative weighted state graph"] = [typeof(ShortestPathRelaxation)],
            ["Single-pass sequence scan with running state"] = [typeof(LinearSequenceScan)],
            ["Sliding-window maintenance over contiguous segments"] = [typeof(SlidingWindowMaintenance)],
            ["Sorted greedy selection over candidates"] = [typeof(SortedGreedySelection)],
            ["Sorted two-pointer convergence over ordered candidates"] = [typeof(SortedTwoPointer)],
            ["Sorting and ordered traversal over a finite sequence"] = [typeof(ComparisonSorting)],
            ["Stack-based collision resolution"] = [typeof(StackCollisionResolution)],
            ["Stateful data-structure operation maintenance"] = [typeof(StatefulDataStructure)],
            ["Suffix indexing over one text or a collection of words"] = [typeof(SuffixTextIndex)],
            ["Suffix-extremum greedy cutting"] = [typeof(SuffixExtremumGreedy)],
            ["Trie-indexed prefix lookups over string keys"] = [typeof(PrefixKeyIndex)],
            ["Two-dimensional grid traversal and coordinate processing"] = [typeof(GridTraversal)],
            ["Two-largest blocking-bound gain scan"] = [typeof(TwoLargestBoundGain)],
        };

    internal static IReadOnlyList<Type> Of(string sharedComputation) =>
        BySharedComputation.TryGetValue(sharedComputation, out var concepts) ? concepts : [];

    internal static IReadOnlyCollection<string> SharedComputations => [.. BySharedComputation.Keys];
}
