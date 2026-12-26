using System.Reflection;
using System.Text.RegularExpressions;

using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Evidence;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The generated problem pages (ARCHITECTURE 21.4): the index read from the problem's end - each
// problem's strategies and the concepts each applies - regenerated from the code so a page that no
// longer matches fails, and one page's content checked against the curated facts it must name.
public sealed partial class ProblemPagesTests
{
    private static readonly Lazy<IReadOnlyList<GeneratedPage>> Pages = new(ProblemPages.Render);

    private static Type SearchInsertProblem =>
        SliceProblems.All.Single(problem => problem.Name.Contains("SearchInsertPosition", StringComparison.Ordinal));

    [Fact]
    public void GeneratedPages_MatchTheCode()
    {
        var stale = Pages.Value
            .Where(page => Normalized(Committed(page.RelativePath)) != Normalized(page.Content))
            .Select(page => page.RelativePath)
            .ToList();

        Assert.True(
            stale.Count == 0,
            $"These generated pages are stale: {string.Join(", ", stale)}. Refresh them with `{ProblemPages.RefreshCommand}`.");
    }

    [Fact]
    public void Render_WritesAPageForEveryCuratedProblemAndTheReadme()
    {
        Assert.Equal(CuratedProblems.All.Count + 1, Pages.Value.Count);
        Assert.Contains(Pages.Value, page => page.RelativePath == ProblemPages.ReadmePath);
    }

    [Fact]
    public void RelativePathOf_NamesThePageUnderGeneratedProblems() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Problems", "search-insert-position.md"),
            ProblemPages.RelativePathOf(SearchInsertProblem));

    [Fact]
    public void AProblemPage_NamesItsStrategiesAndTheConceptsTheyApply()
    {
        var page = Pages.Value.Single(page => page.RelativePath == ProblemPages.RelativePathOf(SearchInsertProblem));

        Assert.Contains("### SearchInsertByBinarySearchLowerBound", page.Content, StringComparison.Ordinal);
        Assert.Contains("### SearchInsertByLinearScan", page.Content, StringComparison.Ordinal);
        Assert.Contains("applies [Monotone boundary search](../Concepts/MonotoneBoundarySearch.md) / Explicit sorted sequence", page.Content, StringComparison.Ordinal);
        Assert.Contains("roles: Reference", page.Content, StringComparison.Ordinal);
    }

    [Fact]
    public void AFoldProblemPage_StatesItsSpecializationChain()
    {
        var problem = SliceProblems.All.Single(candidate => candidate.Name.Contains("MaximumDepthOfBinaryTree", StringComparison.Ordinal));
        var page = Pages.Value.Single(candidate => candidate.RelativePath == ProblemPages.RelativePathOf(problem));

        Assert.Contains("## Specialization chain", page.Content, StringComparison.Ordinal);
        Assert.Contains("- shared computation: Binary-tree structural fold over linked binary nodes", page.Content, StringComparison.Ordinal);
        Assert.Contains("- change from shared computation: Return height", page.Content, StringComparison.Ordinal);
        Assert.Contains("| Computational model | Dependency evaluation |", page.Content, StringComparison.Ordinal);
        Assert.Contains("| Algebra | Maximum child height plus one |", page.Content, StringComparison.Ordinal);
        Assert.Contains("| Complexity | O(n) time, O(h) auxiliary space |", page.Content, StringComparison.Ordinal);
    }

    [Fact]
    public void Specializations_ForNonDominanceFamilies_UseTheirActualComputationChains()
    {
        var byName = ProblemSpecializations.All.ToDictionary(entry => entry.Solution.Name, StringComparer.Ordinal);

        Assert.Equal("Two-dimensional grid traversal and coordinate processing", byName["RotateImageSolution"].SharedComputation);
        Assert.Equal("Stateful data-structure operation maintenance", byName["DesignCircularQueueSolution"].SharedComputation);
        Assert.Equal("Hash-backed membership and frequency lookup", byName["TwoSumSolution"].SharedComputation);
        Assert.Equal("Sorting and ordered traversal over a finite sequence", byName["SortAnArraySolution"].SharedComputation);
        Assert.Equal("Geometric predicate and measurement over coordinates", byName["CheckIfItIsAStraightLineSolution"].SharedComputation);
        Assert.Equal("Rooted binary-tree path traversal", byName["PathSumSolution"].SharedComputation);
        Assert.Equal("Randomized uniform sampling and permutation", byName["RandomPickIndexSolution"].SharedComputation);
        Assert.Equal("Character-sequence scanning and parsing", byName["ValidPalindromeSolution"].SharedComputation);
        Assert.Equal("Linked-list traversal and pointer manipulation", byName["MergeTwoSortedListsSolution"].SharedComputation);
        Assert.Equal("Bounded integer arithmetic and enumeration", byName["CountPrimesSolution"].SharedComputation);
        Assert.Equal("Sequential state-machine simulation", byName["BaseballGameSolution"].SharedComputation);
        Assert.Equal("Single-pass sequence scan with running state", byName["BestTimeToBuyAndSellStockSolution"].SharedComputation);
        Assert.Equal("Binary search over a monotone ordered domain", byName["BinarySearchAlgorithmSolution"].SharedComputation);
    }

    [Fact]
    public void Specializations_ForPrefixProblems_UseTheirActualAccumulationChains()
    {
        var byName = ProblemSpecializations.All.ToDictionary(entry => entry.Solution.Name, StringComparer.Ordinal);

        Assert.Equal("Bounded integer arithmetic and enumeration", byName["PowerOfTwoSolution"].SharedComputation);
        Assert.Equal("Binary representation with bitwise pattern test", byName["PowerOfTwoSolution"].Representation);
        Assert.Equal("Bounded integer arithmetic and enumeration", byName["NumberOf1BitsSolution"].SharedComputation);
        Assert.Equal("Bounded integer arithmetic and enumeration", byName["AddBinarySolution"].SharedComputation);
        Assert.Equal("Running prefix-state accumulation and difference scanning", byName["SubarraySumEqualsKSolution"].SharedComputation);
        Assert.Equal("Running prefix-state accumulation and difference scanning", byName["MinimumNumberOfSwapsToMakeTheStringBalancedSolution"].SharedComputation);
        Assert.Equal("Prefix-difference range queries over group-valued sequences", byName["RangeSumQueryImmutableSolution"].SharedComputation);
        Assert.Equal("Geometric predicate and measurement over coordinates", byName["MinimumTimeVisitingAllPointsSolution"].SharedComputation);
    }

    [Fact]
    public void Specializations_ForSuffixProblems_UseTheirActualStringChains()
    {
        var byName = ProblemSpecializations.All.ToDictionary(entry => entry.Solution.Name, StringComparer.Ordinal);

        Assert.Equal("Hash-backed membership and frequency lookup", byName["GroupAnagramsSolution"].SharedComputation);
        Assert.Equal("Hash-backed membership and frequency lookup", byName["ValidSudokuSolution"].SharedComputation);
        Assert.Equal("Bounded integer arithmetic and enumeration", byName["MultiplyStringsSolution"].SharedComputation);
        Assert.Equal("Bounded integer arithmetic and enumeration", byName["CountAnagramsSolution"].SharedComputation);
        Assert.Equal("Character-sequence scanning and parsing", byName["SolveTheEquationSolution"].SharedComputation);
        Assert.Equal("Character-sequence scanning and parsing", byName["BackspaceStringCompareSolution"].SharedComputation);
        Assert.Equal("Linear-time string matching and prefix/palindrome indexing", byName["LongestHappyPrefixSolution"].SharedComputation);
        Assert.Equal("Linear-time string matching and prefix/palindrome indexing", byName["PalindromicSubstringsSolution"].SharedComputation);
        Assert.Equal("Suffix indexing over one text or a collection of words", byName["LongestDuplicateSubstringSolution"].SharedComputation);
    }

    [Fact]
    public void Specializations_ForOtherOrderedAlgorithms_DoNotClaimSlidingWindowDominance()
    {
        var byName = ProblemSpecializations.All.ToDictionary(entry => entry.Solution.Name, StringComparer.Ordinal);

        Assert.Equal("Sorted two-pointer convergence over ordered candidates", byName["ThreeSumSolution"].SharedComputation);
        Assert.Equal("Pair cancellation over candidate values", byName["MajorityElementSolution"].SharedComputation);
        Assert.Equal("Stack-based collision resolution", byName["AsteroidCollisionSolution"].SharedComputation);
        Assert.Equal("Sorted greedy selection over candidates", byName["TwoCitySchedulingSolution"].SharedComputation);
        Assert.Equal("Monotonic-stack span resolution over arrival order", byName["DailyTemperaturesSolution"].SharedComputation);
        Assert.Equal("Suffix-extremum greedy cutting", byName["LexicographicallyMaximumMEXArraySolution"].SharedComputation);
        Assert.Equal("Two-largest blocking-bound gain scan", byName["MaximizeSubarraysAfterRemovingOneConflictingPairSolution"].SharedComputation);
    }

    [Fact]
    public void Specializations_UsingPrefixDifferenceChain_AreOnlyImmutableRangeQueries()
    {
        var expected = new[] { "RangeSumQuery2DImmutable", "RangeSumQueryImmutable" };
        var actual = ProblemSpecializations.All
            .Where(entry => entry.SharedComputation == "Prefix-difference range queries over group-valued sequences")
            .Select(entry => entry.Solution.Name.Replace("Solution", string.Empty, StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected.OrderBy(name => name, StringComparer.Ordinal).ToArray(), actual);
    }

    [Fact]
    public void Specializations_UsingPrefixScanChain_AreOnlyPrefixScanProblems()
    {
        var expected = new[]
        {
            "Candy", "ContinuousSubarraySum", "FindTheScoreDifferenceInAGame", "GasStation",
            "LongestWellPerformingInterval", "MakeArrayElementsEqualToZero",
            "MaximumNestingDepthOfTheParentheses", "MaximumNestingDepthOfTwoValidParenthesesStrings",
            "MaximizeCountOfDistinctPrimesAfterSplit", "MinimumAddToMakeParenthesesValid",
            "MinimumInsertionsToBalanceAParenthesesString", "MinimumNumberOfIncrementsOnSubarraysToFormTargetArray",
            "MinimumNumberOfSwapsToMakeTheStringBalanced", "MinimumOperationsToMakeArrayEqualToTarget",
            "ProductOfArrayExceptSelf", "ProductOfTheLastKNumbers", "RemoveOutermostParentheses",
            "RemoveZeroSumConsecutiveNodesFromLinkedList", "SortedGcdPairQueries",
            "StatisticsFromALargeSample", "SubarraySumEqualsK",
        };

        var actual = ProblemSpecializations.All
            .Where(entry => entry.SharedComputation == "Running prefix-state accumulation and difference scanning")
            .Select(entry => entry.Solution.Name.Replace("Solution", string.Empty, StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected.OrderBy(name => name, StringComparer.Ordinal).ToArray(), actual);
    }

    [Fact]
    public void Specializations_UsingSuffixIndexDefaults_AreOnlySuffixIndexProblems()
    {
        var suffixRepresentation = "Sorted suffix array with LCP, or reversed-word trie";
        var expected = new[]
        {
            "LastSubstringInLexicographicalOrder", "LongestCommonSuffixQueries",
            "LongestDuplicateSubstring", "OrderlyQueue", "ShortEncodingOfWords",
        };

        var actual = ProblemSpecializations.All
            .Where(entry => entry.Representation == suffixRepresentation)
            .Select(entry => entry.Solution.Name.Replace("Solution", string.Empty, StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        var actualByChain = ProblemSpecializations.All
            .Where(entry => entry.SharedComputation == "Suffix indexing over one text or a collection of words")
            .Select(entry => entry.Solution.Name.Replace("Solution", string.Empty, StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected.OrderBy(name => name, StringComparer.Ordinal).ToArray(), actual);
        Assert.Equal(expected.OrderBy(name => name, StringComparer.Ordinal).ToArray(), actualByChain);
    }

    [Fact]
    public void Specializations_ForNonTopDownMemoizedVariants_DoNotClaimTopDownMemoization()
    {
        var nonTopDownVariants = new HashSet<Variation>
        {
            MemoizedRecurrence.AscendingTabulation,
            MemoizedRecurrence.RollingWindow,
            MemoizedRecurrence.ExponentiationBySquaring,
            MemoizedRecurrence.DigitHornerExponentiation,
            MemoizedRecurrence.HalvingRunShrink,
        };
        var offenders = CuratedRelationships.All
            .Where(relationship => relationship.From.Kind == RelationshipEndKind.Strategy
                && relationship.Variation is { } variation
                && nonTopDownVariants.Contains(variation))
            .Select(relationship => relationship.From.Type)
            .Distinct()
            .Select(ProblemSpecializations.Of)
            .OfType<ProblemSpecialization>()
            .Where(entry => entry.InterviewImplementation == "Memoized recursive function")
            .Select(entry => entry.Solution.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            offenders.Length == 0,
            $"These problems use a bottom-up or closed-form memoized variant but claim top-down memoization: {string.Join(", ", offenders)}.");
    }

    [Fact]
    public void Specializations_UsingMonotoneDequeDefaults_AreOnlySlidingWindows()
    {
        var dequeRepresentation = "Deque of (position, key) candidates in monotone key order";
        var expected = new[]
        {
            "ConstrainedSubsequenceSum", "ContinuousSubarrays", "CountPartitionsWithMaxMinDifferenceAtMostK",
            "JumpGameVI", "LongestContinuousSubarrayWithAbsoluteDiffLessThanOrEqualToLimit",
            "MaximumSumOfMNonOverlappingSubarraysI", "MaximumSumOfMNonOverlappingSubarraysII",
            "MaxValueOfEquation", "ShortestSubarrayWithSumAtLeastK", "SlidingWindowMaximum",
        };

        var actual = ProblemSpecializations.All
            .Where(entry => entry.Representation == dequeRepresentation)
            .Select(entry => entry.Solution.Name.Replace("Solution", string.Empty, StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected.OrderBy(name => name, StringComparer.Ordinal).ToArray(), actual);
    }

    [Fact]
    public void Specializations_UsingCandidateDominanceChain_AreOnlySlidingWindowProblems()
    {
        var expected = new[]
        {
            "ConstrainedSubsequenceSum", "ContinuousSubarrays", "CountPartitionsWithMaxMinDifferenceAtMostK",
            "CountPrimeGapBalancedSubarrays", "DeliveringBoxesFromStorageToPorts", "JumpGameVI",
            "LongestContinuousSubarrayWithAbsoluteDiffLessThanOrEqualToLimit",
            "MaximumNumberOfRobotsWithinBudget", "MaximumSubarrayMinProduct",
            "MaximumSumOfMNonOverlappingSubarraysI", "MaximumSumOfMNonOverlappingSubarraysII",
            "MaxValueOfEquation", "ShortestSubarrayWithSumAtLeastK", "SlidingWindowMaximum",
        };

        var actual = ProblemSpecializations.All
            .Where(entry => entry.SharedComputation == "Candidate dominance on a sliding window over arrival order")
            .Select(entry => entry.Solution.Name.Replace("Solution", string.Empty, StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected.OrderBy(name => name, StringComparer.Ordinal).ToArray(), actual);
    }

    [Fact]
    public void Specializations_ForDominanceSuffixAndPrefixChains_MatchImplementationMarkers()
    {
        var markers = new Dictionary<string, string>
        {
            ["Candidate dominance on a sliding window over arrival order"] = @"Deque|Monotonic|SlidingWindow",
            ["Monotonic-stack span resolution over arrival order"] = @"Stack|Monotonic|NearestBoundary",
            ["Suffix indexing over one text or a collection of words"] = @"Suffix|Trie",
            ["Running prefix-state accumulation and difference scanning"] = @"Prefix|Balance|Depth|Debt|Diff|Parity|Counter|Cumulative",
            ["Prefix-difference range queries over group-valued sequences"] = @"Prefix|Difference|Fenwick",
        };
        var solutionFiles = Directory
            .EnumerateFiles(
                Path.Combine(TestRepository.Root(), "DSAExperimentation.LeetCode.Solutions"),
                "*.cs",
                SearchOption.AllDirectories)
            .GroupBy(Path.GetFileName, StringComparer.Ordinal)
            .ToDictionary(group => group.Key!, group => group.First(), StringComparer.Ordinal);
        var offenders = new List<string>();

        foreach (var entry in ProblemSpecializations.All.Where(entry => markers.ContainsKey(entry.SharedComputation)))
        {
            var fileName = entry.Solution.Name + ".cs";
            if (!solutionFiles.TryGetValue(fileName, out var path))
            {
                offenders.Add($"{entry.Solution.Name} has no solution source file named {fileName}.");
                continue;
            }

            var source = File.ReadAllText(path);
            if (!Regex.IsMatch(source, markers[entry.SharedComputation], RegexOptions.IgnoreCase))
            {
                offenders.Add(
                    $"{entry.Solution.Name} is recorded as '{entry.SharedComputation}' but its source matches no"
                    + $" implementation marker for that chain.");
            }
        }

        Assert.True(offenders.Count == 0, string.Join(Environment.NewLine, offenders));
    }

    [Fact]
    public void Specializations_DoNotUseMisappliedCandidateSuffixOrPrefixDefaults()
    {
        var dominanceMarkers = new[]
        {
            "Dominated-candidate eviction",
            "Candidates arrive in a fixed order with expiry as the window advances",
            "A newer candidate that is at least as extreme dominates older ones",
            "Deque of (position, key) candidates in monotone key order",
            "Push by popping dominated candidates from the back and evict expired indices from the front",
            "Per-window rescan, binary heap with lazy expiry, balanced tree",
            "Single-pass monotonic deque",
        };
        var suffixMarkers = new[]
        {
            "Sorted suffix array with LCP, or reversed-word trie",
            "Walk the query against the index or read the sorted suffix endpoint",
            "Suffix array construction or reversed trie",
            "Suffix indexing over one text or a collection of words",
        };
        var prefixMarkers = new[]
        {
            "Range aggregation via prefix totals",
            "Combine has inverses",
            "Build every running total once, answer each query from prefix totals",
            "One running total table and prefix subtraction",
        };
        var allowedDominance = new HashSet<string>(StringComparer.Ordinal)
        {
            "Candidate dominance on a sliding window over arrival order",
            "Monotonic-stack span resolution over arrival order",
            "Nested window scanning with running state",
        };
        var allowedSuffix = new HashSet<string>(StringComparer.Ordinal)
        {
            "Suffix indexing over one text or a collection of words",
            "Linear-time string matching and prefix/palindrome indexing",
            "Trie-indexed prefix lookups over string keys",
        };
        var allowedPrefix = new HashSet<string>(StringComparer.Ordinal)
        {
            "Prefix-difference range queries over group-valued sequences",
        };
        var findings = new List<string>();

        foreach (var entry in ProblemSpecializations.All)
        {
            var chainText = string.Join(
                '\n',
                entry.MathematicalOperation,
                entry.FurtherRestriction,
                entry.Representation,
                entry.EvaluationStrategy,
                entry.EliminatedMachinery,
                entry.InterviewImplementation,
                entry.Complexity,
                entry.ChangeFromSharedComputation);

            if (dominanceMarkers.Any(marker => chainText.Contains(marker, StringComparison.Ordinal))
                && !allowedDominance.Contains(entry.SharedComputation))
            {
                findings.Add($"{entry.Solution.Name} uses dominance chain defaults under '{entry.SharedComputation}'.");
            }

            if (suffixMarkers.Any(marker => chainText.Contains(marker, StringComparison.Ordinal))
                && !allowedSuffix.Contains(entry.SharedComputation))
            {
                findings.Add($"{entry.Solution.Name} uses suffix-index chain defaults under '{entry.SharedComputation}'.");
            }

            if (prefixMarkers.Any(marker => chainText.Contains(marker, StringComparison.Ordinal))
                && !allowedPrefix.Contains(entry.SharedComputation))
            {
                findings.Add($"{entry.Solution.Name} uses prefix-difference chain defaults under '{entry.SharedComputation}'.");
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void Specializations_DoNotLeaveSemanticChainDetailsOnFactoryDefaults()
    {
        foreach (var entry in ProblemSpecializations.All)
        {
            var solution = entry.Solution.Name;

            Assert.False(string.IsNullOrWhiteSpace(entry.Representation), $"{solution} omits its representation.");
            Assert.False(string.IsNullOrWhiteSpace(entry.EvaluationStrategy), $"{solution} omits its evaluation strategy.");
            Assert.False(string.IsNullOrWhiteSpace(entry.EliminatedMachinery), $"{solution} omits its eliminated machinery.");
        }

        var optionalFactories = typeof(ProblemSpecializations)
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Static)
            .Where(method => method.ReturnType == typeof(ProblemSpecialization))
            .Where(method => method.GetParameters().Any(parameter => parameter.IsOptional))
            .Select(method => method.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            optionalFactories.Length == 0,
            $"Specialization factory helpers must require every chain-detail argument instead of offering optional defaults: {string.Join(", ", optionalFactories)}. Add overloads so a partial semantic override cannot compile.");
    }

    [Fact]
    public void Specializations_ForTabulationAndExponentiation_UseTheirActualChains()
    {
        var byName = ProblemSpecializations.All.ToDictionary(entry => entry.Solution.Name, StringComparer.Ordinal);

        Assert.Equal("Iterative table-filling dynamic programming", byName["CoinChangeSolution"].InterviewImplementation);
        Assert.Equal("Iterative rolling-array dynamic programming", byName["ClimbingStairsSolution"].InterviewImplementation);
        Assert.Equal("Modular combinatorial counting and factorial identities", byName["PrimeArrangementsSolution"].SharedComputation);
        Assert.Equal("Modular combinatorial counting and factorial identities", byName["CountTheNumberOfArraysWithKMatchingAdjacentElementsSolution"].SharedComputation);
        Assert.Equal("Modular combinatorial counting and factorial identities", byName["DirectionAssignmentsWithExactlyKVisiblePeopleSolution"].SharedComputation);
        Assert.Equal("Exponentiation by squaring and exponent decomposition", byName["PowXnSolution"].SharedComputation);
        Assert.Equal("Halving-run elimination recurrence", byName["EliminationGameSolution"].SharedComputation);
        Assert.Equal("Factorial/binomial combinatorics with modular arithmetic", byName["PrimeArrangementsSolution"].InterviewImplementation);
        Assert.Equal("Prime sieve boolean table and modular factorial accumulator", byName["PrimeArrangementsSolution"].Representation);
        Assert.Equal("DP table over the 12 capped (l, e, t) letter-count states", byName["NumberOfStringsWhichCanBeRearrangedToContainSubstringSolution"].Representation);
        Assert.Equal("Iterative rolling-array dynamic programming", byName["ClimbingStairsSolution"].InterviewImplementation);
        Assert.Equal("Signed long exponent bits with running squared base and double result", byName["PowXnSolution"].Representation);
        Assert.Equal("Remaining length, step size, head offset, and direction parity flag", byName["EliminationGameSolution"].Representation);
    }

    [Fact]
    public void Specializations_ForBottomUpMemoizedProblems_DoNotClaimTopDownMemoization()
    {
        var byName = ProblemSpecializations.All.ToDictionary(entry => entry.Solution.Name, StringComparer.Ordinal);

        var frogJump = byName["FrogJumpSolution"];
        Assert.Equal("Iterative table-filling dynamic programming", frogJump.InterviewImplementation);
        Assert.Equal("Per-stone HashMap sets of reachable jump lengths populated in position order", frogJump.Representation);
        Assert.Equal("Seed stone zero with jump zero, then sweep stones forward marking each stone + jump ± 1 reachable by an existing jump", frogJump.EvaluationStrategy);
        Assert.Equal("Recursive branching over jump choices and repeated search for the same stone-and-jump state", frogJump.EliminatedMachinery);

        var constructString = byName["ConstructStringWithMinimumCostSolution"];
        Assert.Equal("Iterative table-filling dynamic programming", constructString.InterviewImplementation);
        Assert.Equal("Array dp over target prefix lengths with AhoCorasick match list", constructString.Representation);
        Assert.Equal("Initialize dp[0] = 0, scan matching words by start position, and relax dp[end] = min(dp[end], dp[start] + cost)", constructString.EvaluationStrategy);
        Assert.Equal("Recursive suffix search over word appends; brute-force substring comparison at every position", constructString.EliminatedMachinery);
    }

    [Fact]
    public void ProblemSpecializations_ModelTheFoldMemoizedTrieAndHeapSeries()
    {
        Assert.Equal(1105, ProblemSpecializations.All.Count);
        Assert.Contains(ProblemSpecializations.All, entry => entry.Solution.Name == "HouseRobberIIISolution"
            && entry.Algebra == "Include/exclude optimal values");
        Assert.Contains(ProblemSpecializations.All, entry => entry.Solution.Name == "CoinChangeSolution"
            && entry.SharedComputation == "Memoized recurrence over a subproblem state graph"
            && entry.MathematicalOperation == "Dynamic programming recurrence"
            && entry.EvaluationStrategy == "Initialize dp[0] = 0, fill amounts ascending taking the minimum over coins, and return dp[amount]"
            && entry.Complexity == "O(states × work per state) time, O(states) DP table");
        Assert.Contains(ProblemSpecializations.All, entry => entry.Solution.Name == "WordSearchIISolution"
            && entry.SharedComputation == "Trie-indexed prefix lookups over string keys"
            && entry.MathematicalOperation == "Trie path lookup");
        Assert.Contains(ProblemSpecializations.All, entry => entry.Solution.Name == "KthLargestElementSolution"
            && entry.SharedComputation == "Priority-ordered extraction over a dynamic candidate set"
            && entry.MathematicalOperation == "Greedy extraction"
            && entry.Complexity == "O(n log k) time, O(k) space"
            && entry.WhyTheStructureFits is not null
            && entry.AlternativesAndMismatches is not null);
        Assert.Equal(
            48,
            ProblemSpecializations.All.Count(entry => entry.SharedComputation == "Binary-tree structural fold over linked binary nodes"));
        Assert.Equal(
            37,
            ProblemSpecializations.All.Count(entry => entry.SharedComputation == "Priority-ordered extraction over a dynamic candidate set"));
        Assert.Equal(
            149,
            ProblemSpecializations.All.Count(entry => entry.SharedComputation == "Memoized recurrence over a subproblem state graph"));
        Assert.Equal(
            56,
            ProblemSpecializations.All.Count(entry => entry.SharedComputation == "Monotone boundary search over a predicate-shaped ordered domain"));
        Assert.Equal(
            27,
            ProblemSpecializations.All.Count(entry => entry.SharedComputation == "Sliding-window maintenance over contiguous segments"));
        Assert.Equal(
            51,
            ProblemSpecializations.All.Count(entry => entry.SharedComputation == "Backtracking search over partial assignments with undo"));
        Assert.Equal(
            84,
            ProblemSpecializations.All.Count(entry => entry.SharedComputation == "Frontier exploration over reachable states with a visited guard"));
    }

    [Fact]
    public void EverySpecializationChain_MapsToAConceptModelAndLinksIt()
    {
        var chains = ProblemSpecializations.All
            .Select(entry => entry.SharedComputation)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(chain => chain, StringComparer.Ordinal)
            .ToList();
        var mapped = ComputationalModels.SharedComputations.ToHashSet(StringComparer.Ordinal);
        var missing = chains.Where(chain => !mapped.Contains(chain)).ToList();
        var unused = mapped.Where(chain => !chains.Contains(chain, StringComparer.Ordinal)).ToList();
        var nonConcepts = mapped
            .SelectMany(ComputationalModels.Of)
            .Where(type => !ConceptSet.IsConcept(type))
            .Select(type => type.Name)
            .Distinct()
            .ToList();

        Assert.True(missing.Count == 0, $"Unmapped specialization chains: {string.Join(", ", missing)}.");
        Assert.True(unused.Count == 0, $"Computational model mappings for no chain: {string.Join(", ", unused)}.");
        Assert.True(nonConcepts.Count == 0, $"Computational models that are not concepts: {string.Join(", ", nonConcepts)}.");

        var pages = Pages.Value.ToDictionary(page => page.RelativePath, page => Normalized(page.Content), StringComparer.Ordinal);
        var readme = pages[ProblemPages.ReadmePath];

        foreach (var chain in chains)
        {
            Assert.Contains($"### {chain}\n\nComputational model: [", readme, StringComparison.Ordinal);
        }

        foreach (var page in Pages.Value.Where(page => page.RelativePath != ProblemPages.ReadmePath))
        {
            Assert.Contains("- computational model: [", Normalized(page.Content), StringComparison.Ordinal);
        }

        var conceptPages = ConceptPages.Render()
            .ToDictionary(page => page.RelativePath, page => page.Content, StringComparer.Ordinal);

        foreach (var entry in ProblemSpecializations.All)
        {
            var slug = ConceptApplications.SlugOf(entry.Solution);
            foreach (var model in ComputationalModels.Of(entry.SharedComputation))
            {
                Assert.Contains(
                    $"../Problems/{slug}.md",
                    conceptPages[ConceptPages.RelativePathOf(model)],
                    StringComparison.Ordinal);
            }
        }
    }

    [Fact]
    public void ProblemIndex_CoversEveryCuratedProblemWithAComputedSpecialization()
    {
        var specialized = ProblemSpecializations.All.Select(entry => entry.Solution).ToHashSet();
        var curated = CuratedProblems.All.ToHashSet();
        var pages = Pages.Value
            .Where(page => page.RelativePath != ProblemPages.ReadmePath)
            .ToList();

        Assert.Equal(1105, ProblemSpecializations.All.Count);
        Assert.Equal(1105, specialized.Count);
        Assert.Equal(1105, curated.Count);
        Assert.Equal(specialized, curated);
        Assert.Equal(1105, pages.Count);
    }

    [Fact]
    public void EveryProblemSpecialization_StatesWhyItsStructureFitsAndItsAlternatives()
    {
        var missing = ProblemSpecializations.All
            .Where(entry => string.IsNullOrWhiteSpace(entry.WhyTheStructureFits)
                || string.IsNullOrWhiteSpace(entry.AlternativesAndMismatches))
            .Select(entry => entry.Solution.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

        Assert.True(missing.Count == 0, $"Specializations missing explanations: {string.Join(", ", missing)}.");
    }

    [Fact]
    public void EveryProblemPage_StatesWhyItsStructureFitsAndItsAlternatives()
    {
        var requiredFragments = new[]
        {
            "## Constraints",
            "## Specialization chain",
            "- computational model: [",
            "- why the structure fits:",
            "- alternatives and mismatches:",
            "- minimal correct solution:",
            "- machinery eliminated:",
            "## Strategies",
            "## Required concepts",
            "## Evidence",
            "- correctness tests:",
            "- operation counts:",
            "- benchmark class: `",
            "- benchmark arms: `",
        };
        var missing = Pages.Value
            .Where(page => page.RelativePath != ProblemPages.ReadmePath)
            .Where(page => requiredFragments.Any(fragment => !page.Content.Contains(fragment, StringComparison.Ordinal)))
            .Select(page => page.RelativePath)
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();

        Assert.True(missing.Count == 0, $"Problem pages missing derivation summary: {string.Join(", ", missing)}.");
    }

    [Fact]
    public void ReachedConceptsWithoutDirectProblems_PointToRelatedConceptsWithProblems()
    {
        var findings = new List<string>();

        foreach (var page in ConceptPages.Render().Where(page => page.RelativePath.Contains($"{Path.DirectorySeparatorChar}Concepts{Path.DirectorySeparatorChar}", StringComparison.Ordinal)))
        {
            if (!Regex.IsMatch(page.Content, @"reached by [1-9]\d* enrolled strategies"))
            {
                continue;
            }

            if (!page.Content.Contains("## Problems\n\n- none", StringComparison.Ordinal)
                && !page.Content.Contains("## Problems\r\n\r\n- none", StringComparison.Ordinal))
            {
                continue;
            }

            if (!page.Content.Contains("problems are grouped under related concepts:", StringComparison.Ordinal))
            {
                findings.Add(page.RelativePath);
            }
        }

        Assert.True(findings.Count == 0, $"Reached concepts with no problem pointer: {string.Join(", ", findings)}.");
    }

    [Fact]
    public void EveryCuratedProblem_ResolvesToItsBenchmarkClass()
    {
        var map = ProblemBenchmarks.All;
        var missing = CuratedProblems.All.Where(problem => ProblemBenchmarks.Of(problem) is null).Select(problem => problem.Name).ToList();
        var duplicated = map.Values.GroupBy(type => type).Where(group => group.Count() > 1).Select(group => group.Key.Name).ToList();

        Assert.Equal(CuratedProblems.All.Count, map.Count);
        Assert.True(missing.Count == 0, $"Problems without benchmark classes: {string.Join(", ", missing)}.");
        Assert.True(duplicated.Count == 0, $"Benchmark classes shared by multiple problems: {string.Join(", ", duplicated)}.");
    }

    [Fact]
    public void AProblemEvidenceSection_NamesItsBenchmarkArmsAndWorkload()
    {
        var page = Pages.Value.Single(candidate =>
            candidate.RelativePath.EndsWith($"{Path.DirectorySeparatorChar}coin-change.md", StringComparison.Ordinal));

        Assert.Contains("- benchmark class: `DSAExperimentation.Benchmarks.ProblemSolutions.CoinChangeBenchmarks`", page.Content, StringComparison.Ordinal);
        Assert.Contains("- benchmark arms: `Tabulation` (baseline), `Memoized`, `LineWalk`.", page.Content, StringComparison.Ordinal);
        Assert.Contains("- workload dimensions: `Amount` (Int32): 200, 2000.", page.Content, StringComparison.Ordinal);
    }

    [Fact]
    public void EveryProblemPage_NamesItsResolvedBenchmarkClassArmsAndWorkload()
    {
        var pages = Pages.Value.ToDictionary(page => page.RelativePath, page => Normalized(page.Content), StringComparer.Ordinal);
        var findings = new List<string>();

        foreach (var solution in CuratedProblems.All)
        {
            var benchmarkType = ProblemBenchmarks.Of(solution)
                ?? throw new InvalidOperationException($"{solution.Name} has no benchmark class.");
            var benchmark = EvidenceModel.BenchmarkClassEvidenceOf(benchmarkType)
                ?? throw new InvalidOperationException($"{benchmarkType.Name} has no benchmark metadata.");
            var page = pages[ProblemPages.RelativePathOf(solution)];

            if (!page.Contains($"- benchmark class: `{benchmark.FullName}`", StringComparison.Ordinal))
            {
                findings.Add($"{solution.Name} does not name benchmark `{benchmark.FullName}`.");
            }

            foreach (var arm in benchmark.Arms)
            {
                var expected = $"`{arm.Name}`{(arm.Baseline ? " (baseline)" : string.Empty)}";
                if (!page.Contains(expected, StringComparison.Ordinal))
                {
                    findings.Add($"{solution.Name} omits benchmark arm {expected}.");
                }
            }

            foreach (var parameter in benchmark.Parameters)
            {
                var expected = $"`{parameter.Name}` ({parameter.Type}): {string.Join(", ", parameter.Values)}";
                if (!page.Contains(expected, StringComparison.Ordinal))
                {
                    findings.Add($"{solution.Name} omits workload dimension {expected}.");
                }
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void MemoizedRecurrenceAndPrefixKeyIndex_Pages_ListTheirCuratedProblems()
    {
        var pages = ConceptPages.Render()
            .ToDictionary(page => page.RelativePath, page => page.Content, StringComparer.Ordinal);
        var memoized = pages[ConceptPages.RelativePathOf(typeof(MemoizedRecurrence))];
        var trie = pages[ConceptPages.RelativePathOf(typeof(PrefixKeyIndex))];

        Assert.Contains("### Dictionary states", memoized, StringComparison.Ordinal);
        Assert.Contains("[Coin Change](../Problems/coin-change.md)", memoized, StringComparison.Ordinal);
        Assert.Contains("### Dense slots", trie, StringComparison.Ordinal);
        Assert.Contains("[Implement Trie (Prefix Tree)](../Problems/implement-trie-prefix-tree.md)", trie, StringComparison.Ordinal);
    }

    [Fact]
    public void AHeapProblemPage_StatesWhyTheStructureFitsAndItsAlternatives()
    {
        var page = Pages.Value.Single(candidate => candidate.RelativePath.EndsWith("ipo.md", StringComparison.Ordinal));

        Assert.Contains("## Specialization chain", page.Content, StringComparison.Ordinal);
        Assert.Contains("- shared computation: Priority-ordered extraction over a dynamic candidate set", page.Content, StringComparison.Ordinal);
        Assert.Contains("- why the structure fits: Capital only grows, so affordability is monotone", page.Content, StringComparison.Ordinal);
        Assert.Contains("- alternatives and mismatches: Projects sorted by capital once", page.Content, StringComparison.Ordinal);
        Assert.Contains("| Representation | Binary heap in an array |", page.Content, StringComparison.Ordinal);
        Assert.Contains("| Complexity | O((n + k) log n) time, O(n) space |", page.Content, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_PlacesEachPageUnderItsRelativePath()
    {
        var root = Directory.CreateTempSubdirectory("dsa-problem-pages-").FullName;

        try
        {
            ProblemPages.Write(root, [new GeneratedPage(Path.Combine("Generated", "example.md"), "body")]);

            Assert.Equal("body", File.ReadAllText(Path.Combine(root, "Generated", "example.md")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void ReadmePath_NamesTheGeneratedReadme() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Problems", "README.md"),
            ProblemPages.ReadmePath);

    // The problem index's own entries link straight to their pages; the link-integrity test resolves
    // them, and this fact pins the shape the README writes.
    [Fact]
    public void TheProblemReadme_LeadsWithTheSpecializationChains()
    {
        var content = Pages.Value.Single(page => page.RelativePath == ProblemPages.ReadmePath).Content;
        var chainsIndex = content.IndexOf("## Specialization chains", StringComparison.Ordinal);
        var problemsIndex = content.IndexOf("## Problems", StringComparison.Ordinal);

        Assert.True(chainsIndex >= 0 && problemsIndex > chainsIndex);
        Assert.Contains("### Priority-ordered extraction over a dynamic candidate set", content, StringComparison.Ordinal);
        Assert.Contains("[IPO](ipo.md) — Unlock newly affordable projects each round and take the most profitable", content, StringComparison.Ordinal);
        Assert.Contains("### Binary-tree structural fold over linked binary nodes", content, StringComparison.Ordinal);
        Assert.Contains("[Maximum Depth of Binary Tree](maximum-depth-of-binary-tree.md) — Return height", content, StringComparison.Ordinal);
    }

    [Fact]
    public void TheProblemReadme_GroupsProblemsByInitialLetter()
    {
        var content = Pages.Value.Single(page => page.RelativePath == ProblemPages.ReadmePath).Content;

        Assert.Contains("### A\n\n- [", content, StringComparison.Ordinal);
        Assert.Contains("### Z\n\n- [", content, StringComparison.Ordinal);
        Assert.True(content.IndexOf("### A\n", StringComparison.Ordinal) < content.IndexOf("### B\n", StringComparison.Ordinal));
    }

    [Fact]
    public void TheProblemReadme_LinksEveryProblemPage()
    {
        var content = Pages.Value.Single(page => page.RelativePath == ProblemPages.ReadmePath).Content;

        foreach (var problem in CuratedProblems.All)
        {
            var page = ProblemPages.RelativePathOf(problem);

            Assert.Contains($"]({Path.GetFileName(page)})", content, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void TheProblemReadme_NamesTheConceptsEachProblemTakes()
    {
        var content = Pages.Value.Single(page => page.RelativePath == ProblemPages.ReadmePath).Content;

        foreach (var problem in CuratedProblems.All)
        {
            var concepts = ProblemReductions.Of(problem).SelectMany(reduction => reduction.Concepts).Distinct();

            foreach (var concept in concepts)
            {
                Assert.Contains(
                    $"[{concept.Title}](../Concepts/{concept.Type.Name}.md) / {concept.Variation}",
                    content,
                    StringComparison.Ordinal);
            }
        }
    }

    // The problem index's direction for questions the slice does not carry: every proposed application
    // appears once per question, says it is not implemented, and links each concept that could apply.
    [Fact]
    public void TheProblemReadme_ListsEveryProposedApplication()
    {
        var content = Pages.Value.Single(page => page.RelativePath == ProblemPages.ReadmePath).Content;
        var proposed = CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.ReducesTo
                && relationship.Evidence == EvidenceClass.Proposed)
            .GroupBy(relationship => relationship.From.Type)
            .ToList();

        foreach (var question in proposed)
        {
            var slug = ConceptApplications.SlugOf(question.Key);

            Assert.Contains($"(`{slug}`) — not implemented; could apply", content, StringComparison.Ordinal);

            foreach (var relationship in question)
            {
                var concept = ConceptSet.InstanceOf(relationship.To.Type);

                Assert.Contains(
                    $"[{concept.Title}](../Concepts/{relationship.To.Type.Name}.md)",
                    content,
                    StringComparison.Ordinal);
            }
        }

        Assert.Equal(
            proposed.Count,
            content.Split('\n').Count(line => line.Contains("— not implemented; could apply", StringComparison.Ordinal)));
    }

    private static string Committed(string relativePath)
    {
        var path = Path.Combine(TestRepository.Root(), relativePath);

        return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
    }

    private static string Normalized(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
}
