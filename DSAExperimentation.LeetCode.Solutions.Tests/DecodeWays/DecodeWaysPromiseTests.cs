using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.DecodeWays;

namespace DSAExperimentation.LeetCode.Solutions.Tests.DecodeWays;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. Every case
// the promise drops records a count past a signed 32-bit int, and every one it keeps records one
// that fits.
public sealed partial class DecodeWaysPromiseTests
{
    public static TheoryData<string, bool> Inputs =>
        new()
        {
            { "12", true },
            { "226", true },
            { "06", true },
            { new string('1', 50), false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenTheCountIsASignedInt(string digits, bool expected)
        => Assert.Equal(expected, DecodeWaysPromise.IsKeptBy(digits));

    [Fact]
    public void IsKeptBy_CatalogCases_KeepsExactlyTheCasesInsideTheStatedGuarantee()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("decode-ways"),
            testCase => DecodeWaysPromise.IsKeptBy(testCase.Input<string>(0)),
            36,
            testCase => testCase.Input<string>(0).Length is >= 1 and <= 100
                && CatalogPromiseAssertions.IsASignedInt(testCase.ExpectedOutput));
}
