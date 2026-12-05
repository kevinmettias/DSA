using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.DistinctSubsequences;

namespace DSAExperimentation.LeetCode.Solutions.Tests.DistinctSubsequences;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. Every case
// the promise drops records a count past a signed 32-bit int, and every one it keeps records one
// that fits.
public sealed partial class DistinctSubsequencesPromiseTests
{
    public static TheoryData<string, string, bool> Inputs =>
        new()
        {
            { "rabbbit", "rabbit", true },
            { "babgbag", "bag", true },
            { new string('z', 158), new string('z', 10), false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenTheCountIsASignedInt(string source, string target, bool expected)
        => Assert.Equal(expected, DistinctSubsequencesPromise.IsKeptBy(new SourceText(source), new TargetPattern(target)));

    [Fact]
    public void IsKeptBy_CatalogCases_KeepsExactlyTheCasesInsideTheStatedGuarantee()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("distinct-subsequences"),
            testCase => DistinctSubsequencesPromise.IsKeptBy(
                new SourceText(testCase.Input<string>(0)), new TargetPattern(testCase.Input<string>(1))),
            4,
            testCase => IsWithinStatedBounds(testCase.Input<string>(0), testCase.Input<string>(1))
                && CatalogPromiseAssertions.IsASignedInt(testCase.ExpectedOutput));

    // The statement's "1 <= s.length, t.length <= 1000".
    private static bool IsWithinStatedBounds(string source, string target) =>
        source.Length is >= 1 and <= 1000 && target.Length is >= 1 and <= 1000;
}
