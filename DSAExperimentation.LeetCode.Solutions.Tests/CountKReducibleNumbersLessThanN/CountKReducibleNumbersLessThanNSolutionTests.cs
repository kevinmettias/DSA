using DSAExperimentation.LeetCode.Solutions.CountKReducibleNumbersLessThanN;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CountKReducibleNumbersLessThanN;

// Harness only: both strategies are CountKReducibleNumbersLessThanNSolution's.
// CatalogCaseTests runs them over the cases their reach keeps; these hold the
// brute force to LeetCode's examples and pin its declared domain (P0.1-W5), which
// the catalog's reach-kept cases never reach.
public sealed partial class CountKReducibleNumbersLessThanNSolutionTests
{
    public static TheoryData<string, int, int> Examples =>
        new()
        {
            // LeetCode's first example: the one- and two-step chains in [1, 7).
            { "111", 1, 3 },
            // LeetCode's second example.
            { "1000", 2, 6 },
            // LeetCode's third example: no x lies in [1, 1).
            { "1", 3, 0 },
        };

    // The string lengths past the brute force's domain: 64 digits with no leading
    // zero is 2^63, which Convert.ToInt64 reads as a negative number, and the longer
    // ones overflow it.
    public static TheoryData<int> LengthsPastTheDomain =>
        new()
        {
            { 64 },
            { 65 },
            { 67 },
        };

    [Theory]
    [MemberData(nameof(Examples))]
    public void CountKReducibleNumbersByBruteForce_LeetCodeExamples_ReturnsExpectedCount(
        string binaryDigits, int maxSteps, int expected)
    {
        var actual = CountKReducibleNumbersLessThanNSolution.CountKReducibleNumbersByBruteForce(
            binaryDigits, maxSteps);

        Assert.Equal(expected, actual);
    }

    // 63 digits is the largest non-negative value a long holds, and the domain's
    // accepted boundary.
    [Fact]
    public void ParseBinaryDigits_SixtyThreeDigits_ReturnsTheLargestNonNegativeValue() =>
        Assert.Equal(long.MaxValue, CountKReducibleNumbersLessThanNSolution.ParseBinaryDigits(new string('1', 63)));

    [Theory]
    [MemberData(nameof(LengthsPastTheDomain))]
    public void ParseBinaryDigits_LengthPastTheDomain_Refuses(int length) =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CountKReducibleNumbersLessThanNSolution.ParseBinaryDigits($"1{new string('0', length - 1)}"));

    [Fact]
    public void CountKReducibleNumbersByBruteForce_LengthPastTheDomain_Refuses() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CountKReducibleNumbersLessThanNSolution.CountKReducibleNumbersByBruteForce(
                $"1{new string('0', 63)}", maxSteps: 3));
}
