using DSAExperimentation.LeetCode.Harness;
using Xunit.Abstractions;

namespace DSAExperimentation.LeetCode.Solutions.Tests;

// Every strategy of every solution that names its LeetCode question, run over every case the LeetCode
// catalog holds for that question, with each run's verdict stated (ARCHITECTURE 17.13, 21.5): judged
// against the recorded output or the question's answer check, differential against the other eligible
// strategies where no oracle exists, execution-only where there is nothing to compare, not applicable for
// a case the strategy's declared domain refuses, skipped for the promise or the strategy's own reach, or
// failed. It is the one test those strategies need for LeetCode's cases. A solution's own
// <Problem>SolutionTests keeps only what the catalog cannot state, such as an
// input outside the question's promise, and LeetCodeStrategyCoverageTests counts a strategy run here as
// named only when at least one of its cases was judged. A failure lists the strategy, the case, the
// recorded output and the answer, or the groups of strategies that disagreed.
//
// The same run holds a strategy to leaving its inputs as it read them: one that neither carries
// RewritesInputAttribute nor answers in place may not change an input, by value or by relinking a node,
// and a failure names the strategy, the case and the input.
public sealed partial class CatalogCaseTests(ITestOutputHelper output)
{
    // How many failures a test lists before it stops.
    private const int MostListed = 5;

    public static TheoryData<string, string> EnrolledStrategies
    {
        get
        {
            var rows = new TheoryData<string, string>();

            foreach (var solution in CatalogStrategy.EnrolledSolutions())
            {
                foreach (var strategy in CatalogStrategy.Of(solution))
                {
                    rows.Add(solution.Name, strategy.Name);
                }
            }

            return rows;
        }
    }

    // The theory below has one row per enrolled strategy, so a discovery that found none would report it
    // green while checking nothing.
    [Fact]
    public void EnrolledStrategies_AfterDiscovery_AreFound() => Assert.NotEmpty(EnrolledStrategies);

    [Theory]
    [MemberData(nameof(EnrolledStrategies))]
    public void Strategy_EveryCatalogCase_HasOneVerdictAndNoFailure(string solutionName, string strategyName)
    {
        var solution = CatalogStrategy.EnrolledSolutions().Single(type => type.Name == solutionName);
        var verification = CatalogVerification.For(solution);
        var verdicts = verification.VerdictsOf(strategyName);
        var counts = verification.CountsOf(strategyName);

        output.WriteLine(
            $"{solutionName}.{strategyName}: "
            + string.Join(", ", counts.OrderBy(pair => pair.Key).Select(pair => $"{pair.Key} {pair.Value}")));

        var failed = verdicts
            .Where(verdict => verdict.IsFailed)
            .Select(verdict => verdict.Detail!)
            .Take(MostListed)
            .ToList();
        var rewritten = verification.InputChangesOf(strategyName).Take(MostListed).ToList();

        Assert.Equal(verdicts.Count, counts.Values.Sum());
        Assert.True(failed.Count == 0, string.Join(Environment.NewLine, failed));
        Assert.True(rewritten.Count == 0, string.Join(Environment.NewLine, rewritten));
    }

    // The corpus check: every case of every enrolled strategy lands in exactly one class, and the totals
    // per class are what the item records in its commit.
    [Fact]
    public void Corpus_EveryCaseLandsInOneClass()
    {
        var totals = new Dictionary<CatalogVerdictKind, int>();

        foreach (var solution in CatalogStrategy.EnrolledSolutions())
        {
            var verification = CatalogVerification.For(solution);

            foreach (var strategy in CatalogStrategy.Of(solution))
            {
                var verdicts = verification.VerdictsOf(strategy.Name);

                Assert.Equal(verdicts.Count, verification.CountsOf(strategy.Name).Values.Sum());

                foreach (var verdict in verdicts)
                {
                    totals[verdict.Kind] = totals.GetValueOrDefault(verdict.Kind) + 1;
                }
            }
        }

        output.WriteLine(string.Join(", ", totals.OrderBy(pair => pair.Key).Select(pair => $"{pair.Key} {pair.Value}")));
        Assert.NotEmpty(totals);
    }

    // P1.8-W2: a case a restricted strategy's declared domain refuses is reported not applicable, never
    // judged, executed or compared. The seven restricted strategies account for the 58 strategy-case rows
    // P0.1-W6a's evidence marks applicability; Find Polygon's brute force refuses no catalog case, since
    // its 63-element bound lies past every input LC 2971 holds.
    [Fact]
    public void RestrictedStrategies_ReportTheirDomainRefusedCasesNotApplicable()
    {
        var expected = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["ChalkboardXorGameSolution.CanAliceWinByBruteForceRecursion"] = 1,
            ["ChalkboardXorGameSolution.CanAliceWinByMemoizedRecursion"] = 1,
            ["CountKReducibleNumbersLessThanNSolution.CountKReducibleNumbersByBruteForce"] = 26,
            ["CountTheNumberOfSquareFreeSubsetsSolution.CountByBruteForce"] = 2,
            ["FindPolygonWithTheLargestPerimeterSolution.LargestPerimeterByBruteForceSubsets"] = 0,
            ["LongestBinarySubsequenceLessThanOrEqualToKSolution.LongestSubsequenceBySubsetEnumeration"] = 22,
            ["RectangleOverlapSolution.IsOverlappingByUnitGridIntersectionScan"] = 6,
        };
        var actual = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var solution in CatalogStrategy.EnrolledSolutions())
        {
            var verification = CatalogVerification.For(solution);

            foreach (var strategy in CatalogStrategy.Of(solution).Where(strategy => strategy.Domain is not null))
            {
                actual[$"{solution.Name}.{strategy.Name}"] =
                    verification.CountsOf(strategy.Name).GetValueOrDefault(CatalogVerdictKind.NotApplicable);
            }
        }

        Assert.Equal(expected.Count, actual.Count);
        Assert.All(expected, pair => Assert.Equal(pair.Value, actual[pair.Key]));
        Assert.Equal(58, actual.Values.Sum());
    }
}
