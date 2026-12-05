using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.BaseballGame;

namespace DSAExperimentation.LeetCode.Solutions.Tests.BaseballGame;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. Every case
// the promise drops records an answer outside a 32-bit int, and every one it keeps records an answer
// inside it.
public sealed partial class BaseballGamePromiseTests
{
    public static TheoryData<string[], bool> Inputs =>
        new()
        {
            { ["5", "2", "C", "D", "+"], true },
            { ["1", "C"], true },
            { ["1000", "1000", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D", "D"], false },
            { ["C"], false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenTheAnswerAndEveryScoreFitAnInt(string[] operations, bool expected)
        => Assert.Equal(expected, BaseballGamePromise.IsKeptBy(operations));

    [Fact]
    public void IsKeptBy_CatalogCases_DropsExactlyTheCasesWhoseAnswerLeavesAnInt()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("baseball-game"),
            testCase => BaseballGamePromise.IsKeptBy(testCase.Input<string[]>(0)),
            3,
            testCase => CatalogPromiseAssertions.IsASignedInt(testCase.ExpectedOutput));
}
