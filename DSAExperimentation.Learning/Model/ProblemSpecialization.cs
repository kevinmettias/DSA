using DSAExperimentation.LeetCode.Solutions.AllPossibleFullBinaryTrees;
using DSAExperimentation.LeetCode.Solutions.BalancedBinaryTree;
using DSAExperimentation.LeetCode.Solutions.BestTimeToBuyAndSellStockIII;
using DSAExperimentation.LeetCode.Solutions.BinaryTreeMaximumPathSum;
using DSAExperimentation.LeetCode.Solutions.CherryPickup;
using DSAExperimentation.LeetCode.Solutions.ClimbingStairs;
using DSAExperimentation.LeetCode.Solutions.ClimbingStairsII;
using DSAExperimentation.LeetCode.Solutions.CoinChange;
using DSAExperimentation.LeetCode.Solutions.CoinChangeII;
using DSAExperimentation.LeetCode.Solutions.CombinationSumIV;
using DSAExperimentation.LeetCode.Solutions.DecodeWays;
using DSAExperimentation.LeetCode.Solutions.DesignAddAndSearchWordsDataStructure;
using DSAExperimentation.LeetCode.Solutions.DiameterOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.DistinctSubsequences;
using DSAExperimentation.LeetCode.Solutions.EditDistance;
using DSAExperimentation.LeetCode.Solutions.ExtraCharactersInAString;
using DSAExperimentation.LeetCode.Solutions.FibonacciNumber;
using DSAExperimentation.LeetCode.Solutions.HouseRobberII;
using DSAExperimentation.LeetCode.Solutions.HouseRobberIII;
using DSAExperimentation.LeetCode.Solutions.HouseRobberV;
using DSAExperimentation.LeetCode.Solutions.CountingWordsWithAGivenPrefix;
using DSAExperimentation.LeetCode.Solutions.LongestWordInDictionary;
using DSAExperimentation.LeetCode.Solutions.MaximumDepthOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.MinimumDepthOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.ReplaceWords;
using DSAExperimentation.LeetCode.Solutions.StreamOfCharacters;
using DSAExperimentation.LeetCode.Solutions.SumOfPrefixScoresOfStrings;
using DSAExperimentation.LeetCode.Solutions.TargetSum;
using DSAExperimentation.LeetCode.Solutions.WordBreak;
using DSAExperimentation.LeetCode.Solutions.WordSearchII;

namespace DSAExperimentation.Learning.Model;

// A problem as a specialization of one computation (ARCHITECTURE 21.4): the shared chain levels -
// computational model, mathematical operation, structural restriction, further restriction,
// representation, evaluation strategy, eliminated machinery, interview implementation and
// complexity - are stated once for the computation, and each problem records its algebra and the
// single change it makes from the shared computation. The fold series is the first chain modeled;
// the structure is the pattern every major family's problems can take.
internal sealed record SpecializationStage(string Level, string Value);

internal sealed record ProblemSpecialization(
    Type Solution,
    string SharedComputation,
    string ComputationalModel,
    string MathematicalOperation,
    string StructuralRestriction,
    string FurtherRestriction,
    string Algebra,
    string Representation,
    string EvaluationStrategy,
    string EliminatedMachinery,
    string InterviewImplementation,
    string Complexity,
    string ChangeFromSharedComputation)
{
    internal IReadOnlyList<SpecializationStage> Stages =>
    [
        new("Computational model", ComputationalModel),
        new("Mathematical operation", MathematicalOperation),
        new("Structural restriction", StructuralRestriction),
        new("Further restriction", FurtherRestriction),
        new("Algebra", Algebra),
        new("Representation", Representation),
        new("Evaluation strategy", EvaluationStrategy),
        new("Eliminated machinery", EliminatedMachinery),
        new("Interview implementation", InterviewImplementation),
        new("Complexity", Complexity),
    ];
}

internal static class ProblemSpecializations
{
    private const string BinaryTreeFoldOnLinkedNodes =
        "Binary-tree structural fold over linked binary nodes";
    private const string MemoizedRecurrenceOnStateSpace =
        "Memoized recurrence over a subproblem state graph";
    private const string PrefixKeyIndexChain =
        "Trie-indexed prefix lookups over string keys";

    private const string ComputationalModel = "Dependency evaluation";
    private const string MathematicalOperation = "Structural fold";
    private const string StructuralRestriction = "Rooted acyclic tree";
    private const string FurtherRestriction = "Binary arity";
    private const string Representation = "Linked binary nodes";
    private const string EvaluationStrategy = "Post-order recursion";
    private const string EliminatedMachinery = "Memo table, cycle guard, generic child enumeration";
    private const string InterviewImplementation = "Direct recursive function";
    private const string Complexity = "O(n) time, O(h) auxiliary space";

    internal static IReadOnlyList<ProblemSpecialization> All { get; } =
    [
        Entry(
            typeof(MaximumDepthOfBinaryTreeSolution),
            "Maximum child height plus one",
            "Return height"),
        Entry(
            typeof(MinimumDepthOfBinaryTreeSolution),
            "Missing-child semantics and minimum combine",
            "Change missing-child semantics and combine operation"),
        Entry(
            typeof(BalancedBinaryTreeSolution),
            "Height plus balance predicate",
            "Add a balance predicate"),
        Entry(
            typeof(DiameterOfBinaryTreeSolution),
            "Height and best diameter",
            "Return height and best diameter"),
        Entry(
            typeof(BinaryTreeMaximumPathSumSolution),
            "Weighted gain and best path",
            "Return weighted gain and best path"),
        Entry(
            typeof(HouseRobberIIISolution),
            "Include/exclude optimal values",
            "Return include/exclude optimal values"),
        MemoizedEntry(
            typeof(ClimbingStairsSolution),
            "ways(step) = ways(step - 1) + ways(step - 2)",
            "Count paths with base one at zero and one"),
        MemoizedEntry(
            typeof(CoinChangeSolution),
            "fewest(amount) = 1 + min over coins <= amount of fewest(amount - coin)",
            "Minimize coin count to zero"),
        MemoizedEntry(
            typeof(BestTimeToBuyAndSellStockIIISolution),
            "profit(day, holding, transactionsLeft) = max of skip, buy and sell",
            "Cap completed transactions at two"),
        MemoizedEntry(
            typeof(ExtraCharactersInAStringSolution),
            "leftover(start) = min(1 + leftover(start + 1), leftover(end) for words starting at start)",
            "Minimize leftover characters from each start"),
        MemoizedEntry(
            typeof(AllPossibleFullBinaryTreesSolution),
            "trees(nodes) = combine every split of the remaining nodes into left and right",
            "Enumerate all full binary trees per node count"),
        MemoizedEntry(
            typeof(CherryPickupSolution),
            "cherries(row, leftColumn, rightColumn) = cell value plus best next row pair",
            "Maximize two walkers' cherries toward the origin"),
        MemoizedEntry(
            typeof(ClimbingStairsIISolution),
            "minCost(step) = cost(step) + min(minCost(step - 1), minCost(step - 2))",
            "Minimize paid cost to climb"),
        MemoizedEntry(
            typeof(CoinChangeIISolution),
            "combinations(amount, coinIndex) = without this coin + with this coin",
            "Count order-independent coin combinations"),
        MemoizedEntry(
            typeof(CombinationSumIVSolution),
            "combinations(target) = sum over nums <= target of combinations(target - num)",
            "Count ordered combinations reaching target"),
        MemoizedEntry(
            typeof(DecodeWaysSolution),
            "decodings(position) = one-digit term + valid two-digit term",
            "Count decodings of a digit string"),
        MemoizedEntry(
            typeof(DistinctSubsequencesSolution),
            "ways(source, target) = matching-letter terms plus skip source",
            "Count distinct subsequence embeddings"),
        MemoizedEntry(
            typeof(EditDistanceSolution),
            "distance(i, j) = min of delete, insert and replace over prefixes",
            "Minimize edit operations between prefixes"),
        MemoizedEntry(
            typeof(FibonacciNumberSolution),
            "fib(n) = fib(n - 1) + fib(n - 2)",
            "Return a Fibonacci number"),
        MemoizedEntry(
            typeof(HouseRobberIISolution),
            "rob(ring) = max of two linear ranges excluding one endpoint",
            "Handle circular adjacency by two linear passes"),
        MemoizedEntry(
            typeof(HouseRobberVSolution),
            "maxAmount(index, previousColor) = max over a different colour from previous",
            "Avoid taking equal-coloured adjacent houses"),
        MemoizedEntry(
            typeof(TargetSumSolution),
            "ways(index, sum) = ways(next, sum + value) + ways(next, sum - value)",
            "Count sign assignments reaching target"),
        MemoizedEntry(
            typeof(WordBreakSolution),
            "segmentable(start) = any dictionary word prefix with segmentable(remainder)",
            "Decide whether a string splits into dictionary words"),
        TrieEntry(
            typeof(CountingWordsWithAGivenPrefixSolution),
            "count words whose trie path has the requested prefix",
            "Count matches over each inserted word"),
        TrieEntry(
            typeof(DesignAddAndSearchWordsDataStructureSolution),
            "wildcard letter branches over the node's children",
            "Support '.' wildcard search over a trie"),
        TrieEntry(
            typeof(ReplaceWordsSolution),
            "shortest dictionary root along a sentence word path",
            "Replace each word by its trie root"),
        TrieEntry(
            typeof(WordSearchIISolution),
            "word ends discovered along board paths",
            "Carry a trie through grid backtracking"),
        TrieEntry(
            typeof(LongestWordInDictionarySolution),
            "path whose every prefix is itself a word",
            "Pick the longest word built one letter at a time"),
        TrieEntry(
            typeof(StreamOfCharactersSolution),
            "suffix match while walking the reversed trie",
            "Query the newest letter against reversed words"),
        TrieEntry(
            typeof(SumOfPrefixScoresOfStringsSolution),
            "sum of counts along each word's prefix path",
            "Sum prefix scores by counting visits per node"),
    ];

    internal static ProblemSpecialization? Of(Type solutionType) =>
        All.FirstOrDefault(specialization => specialization.Solution == solutionType);

    private static ProblemSpecialization Entry(Type solutionType, string algebra, string change) =>
        new(
            solutionType,
            BinaryTreeFoldOnLinkedNodes,
            ComputationalModel,
            MathematicalOperation,
            StructuralRestriction,
            FurtherRestriction,
            algebra,
            Representation,
            EvaluationStrategy,
            EliminatedMachinery,
            InterviewImplementation,
            Complexity,
            change);

    private static ProblemSpecialization MemoizedEntry(Type solutionType, string algebra, string change) =>
        new(
            solutionType,
            MemoizedRecurrenceOnStateSpace,
            ComputationalModel,
            "Memoized recurrence",
            "Well-founded dependency DAG",
            "Finite subproblem state space",
            algebra,
            "Caller state keys and memo cache",
            "Top-down memoized recursion",
            "Repeated subproblem evaluation",
            "Memoized recursive function",
            "O(states × work per state) time, O(states) memo",
            change);

    private static ProblemSpecialization TrieEntry(Type solutionType, string algebra, string change) =>
        new(
            solutionType,
            PrefixKeyIndexChain,
            "Prefix-key indexing",
            "Trie path lookup",
            "Finite alphabet",
            "One letter per edge",
            algebra,
            "Trie nodes with letter-indexed child stores",
            "Walk the key or pattern down the trie",
            "Repeated string prefix scans",
            "Direct trie insertion and lookup",
            "O(total key length) build, O(pattern length) lookup",
            change);
}
