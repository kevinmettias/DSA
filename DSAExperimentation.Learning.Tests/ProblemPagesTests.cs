using DSAExperimentation.Learning.Concepts;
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

        Assert.Equal(expected.OrderBy(name => name, StringComparer.Ordinal).ToArray(), actual);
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
    public void Specializations_DoNotLeaveSemanticChainDetailsOnFactoryDefaults()
    {
        foreach (var entry in ProblemSpecializations.All)
        {
            var solution = entry.Solution.Name;

            Assert.False(string.IsNullOrWhiteSpace(entry.Representation), $"{solution} omits its representation.");
            Assert.False(string.IsNullOrWhiteSpace(entry.EvaluationStrategy), $"{solution} omits its evaluation strategy.");
            Assert.False(string.IsNullOrWhiteSpace(entry.EliminatedMachinery), $"{solution} omits its eliminated machinery.");
        }

        var source = Committed(Path.Combine("DSAExperimentation.Learning", "Model", "ProblemSpecialization.cs"));
        var masked = MaskNonCode(source);
        var helpers = OptionalSemanticHelpers(masked);
        Assert.NotEmpty(helpers);

        var (calls, violations) = PartialSemanticOverrides(masked, helpers);
        Assert.True(calls >= 100, $"Expected to inspect every specialization factory call, inspected {calls}.");
        Assert.True(
            violations.Count == 0,
            $"These specialization calls override only some semantic chain details and silently inherit the rest from factory defaults: {string.Join("; ", violations)}. Pass representation, evaluationStrategy, and eliminatedMachinery together.");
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

    private static readonly string[] SemanticParameters =
        ["representation", "evaluationStrategy", "eliminatedMachinery"];

    private static Dictionary<string, (string[] Parameters, HashSet<string> OptionalSemantic)> OptionalSemanticHelpers(
        string masked)
    {
        var helpers = new Dictionary<string, (string[], HashSet<string>)>(StringComparer.Ordinal);
        const string prefix = "private static ProblemSpecialization ";
        var search = 0;

        while (true)
        {
            var declaration = masked.IndexOf(prefix, search, StringComparison.Ordinal);
            if (declaration < 0)
            {
                break;
            }

            var nameStart = declaration + prefix.Length;
            var open = masked.IndexOf('(', nameStart);
            if (open < 0)
            {
                break;
            }

            var name = masked[nameStart..open].Trim();
            var close = FindClosing(masked, open);
            if (close < 0)
            {
                break;
            }

            var parameters = new List<string>();
            var optionalSemantic = new HashSet<string>(StringComparer.Ordinal);
            foreach (var parameter in SplitTopLevel(masked[(open + 1)..close]))
            {
                var equals = parameter.IndexOf('=');
                var declarationText = equals < 0 ? parameter : parameter[..equals];
                var tokens = declarationText.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length == 0)
                {
                    continue;
                }

                var parameterName = tokens[^1].TrimEnd('?');
                parameters.Add(parameterName);
                if (equals >= 0 && SemanticParameters.Contains(parameterName, StringComparer.Ordinal))
                {
                    optionalSemantic.Add(parameterName);
                }
            }

            if (optionalSemantic.Count > 0)
            {
                helpers[name] = (parameters.ToArray(), optionalSemantic);
            }

            search = close + 1;
        }

        return helpers;
    }

    private static (int Calls, List<string> Violations) PartialSemanticOverrides(
        string masked,
        Dictionary<string, (string[] Parameters, HashSet<string> OptionalSemantic)> helpers)
    {
        var calls = 0;
        var violations = new List<string>();

        foreach (var (name, signature) in helpers)
        {
            var search = 0;
            while (true)
            {
                var occurrence = masked.IndexOf(name, search, StringComparison.Ordinal);
                if (occurrence < 0)
                {
                    break;
                }

                search = occurrence + name.Length;
                if (occurrence > 0 && IsIdentifierChar(masked[occurrence - 1]))
                {
                    continue;
                }

                var open = occurrence + name.Length;
                while (open < masked.Length && char.IsWhiteSpace(masked[open]))
                {
                    open++;
                }

                if (open >= masked.Length || masked[open] != '(')
                {
                    continue;
                }

                const string helperPrefix = "private static ProblemSpecialization ";
                if (occurrence >= helperPrefix.Length
                    && string.CompareOrdinal(masked, occurrence - helperPrefix.Length, helperPrefix, 0, helperPrefix.Length) == 0)
                {
                    continue;
                }

                var close = FindClosing(masked, open);
                if (close < 0)
                {
                    continue;
                }

                calls++;
                var supplied = new HashSet<string>(StringComparer.Ordinal);
                var positional = 0;
                foreach (var argument in SplitTopLevel(masked[(open + 1)..close]))
                {
                    var trimmed = argument.Trim();
                    if (trimmed.Length == 0)
                    {
                        continue;
                    }

                    var colon = trimmed.IndexOf(':');
                    if (colon > 0 && IsIdentifier(trimmed[..colon]))
                    {
                        supplied.Add(trimmed[..colon]);
                        continue;
                    }

                    while (positional < signature.Parameters.Length && supplied.Contains(signature.Parameters[positional]))
                    {
                        positional++;
                    }

                    if (positional < signature.Parameters.Length)
                    {
                        supplied.Add(signature.Parameters[positional]);
                        positional++;
                    }
                }

                var present = signature.OptionalSemantic.Count(supplied.Contains);
                if (present == 0 || present == signature.OptionalSemantic.Count)
                {
                    continue;
                }

                var missing = string.Join(
                    ", ",
                    signature.OptionalSemantic
                        .Where(parameter => !supplied.Contains(parameter))
                        .OrderBy(parameter => parameter, StringComparer.Ordinal));
                var line = 1;
                for (var index = 0; index < occurrence; index++)
                {
                    if (masked[index] == '\n')
                    {
                        line++;
                    }
                }

                violations.Add($"{name} at line {line} (missing {missing})");
            }
        }

        return (calls, violations);
    }

    private static string MaskNonCode(string source)
    {
        var masked = source.ToCharArray();
        var index = 0;
        while (index < source.Length)
        {
            if (source[index] == '/' && index + 1 < source.Length && source[index + 1] == '/')
            {
                var end = source.IndexOf('\n', index);
                end = end < 0 ? source.Length : end;
                Blank(masked, index, end);
                index = end;
            }
            else if (source[index] == '/' && index + 1 < source.Length && source[index + 1] == '*')
            {
                var end = source.IndexOf("*/", index + 2, StringComparison.Ordinal);
                end = end < 0 ? source.Length : end + 2;
                Blank(masked, index, end);
                index = end;
            }
            else if (source[index] == '"')
            {
                var end = index + 1;
                while (end < source.Length)
                {
                    if (source[end] == '\\')
                    {
                        end += 2;
                        continue;
                    }

                    if (source[end] == '"')
                    {
                        end++;
                        break;
                    }

                    end++;
                }

                end = Math.Min(end, source.Length);
                Blank(masked, index, end);
                index = end;
            }
            else if (source[index] == '\'')
            {
                var end = index + 1;
                while (end < source.Length)
                {
                    if (source[end] == '\\')
                    {
                        end += 2;
                        continue;
                    }

                    if (source[end] == '\'')
                    {
                        end++;
                        break;
                    }

                    end++;
                }

                end = Math.Min(end, source.Length);
                Blank(masked, index, end);
                index = end;
            }
            else
            {
                index++;
            }
        }

        return new string(masked);
    }

    private static void Blank(char[] buffer, int start, int end)
    {
        for (var index = start; index < end && index < buffer.Length; index++)
        {
            if (buffer[index] is not ('\n' or '\r'))
            {
                buffer[index] = ' ';
            }
        }
    }

    private static int FindClosing(string masked, int openIndex)
    {
        var depth = 0;
        for (var index = openIndex; index < masked.Length; index++)
        {
            if (masked[index] == '(')
            {
                depth++;
            }
            else if (masked[index] == ')')
            {
                depth--;
                if (depth == 0)
                {
                    return index;
                }
            }
        }

        return -1;
    }

    private static IReadOnlyList<string> SplitTopLevel(string masked)
    {
        var parts = new List<string>();
        var depth = 0;
        var start = 0;
        for (var index = 0; index < masked.Length; index++)
        {
            var character = masked[index];
            if (character is '(' or '[' or '{')
            {
                depth++;
            }
            else if (character is ')' or ']' or '}')
            {
                depth--;
            }
            else if (character == ',' && depth == 0)
            {
                parts.Add(masked[start..index]);
                start = index + 1;
            }
        }

        parts.Add(masked[start..]);
        return parts;
    }

    private static bool IsIdentifier(string text) =>
        text.Length > 0 && !char.IsDigit(text[0]) && text.All(IsIdentifierChar);

    private static bool IsIdentifierChar(char character) =>
        char.IsLetterOrDigit(character) || character == '_';

    private static string Committed(string relativePath)
    {
        var path = Path.Combine(TestRepository.Root(), relativePath);

        return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
    }

    private static string Normalized(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
}
