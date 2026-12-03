using DSAExperimentation.LeetCode.Solutions.ChalkboardXorGame;

namespace DSAExperimentation.LeetCode.Solutions.Tests.ChalkboardXorGame;

// Harness only. All three strategies are ChalkboardXorGameSolution's - the
// single-element and already-zero-xor boundaries, plus short boards of even and odd
// length, are stated once and replayed against each, so a failure names the strategy
// that broke rather than reporting a disagreement between an anonymous test helper
// and an anonymous benchmark arm. The closed form in particular was never asserted
// before: it existed only as a benchmark arm. LeetCode's published examples run in
// CatalogCaseTests.
public sealed partial class ChalkboardXorGameSolutionTests
{
    public static TheoryData<GameCase> Cases =>
        new()
        {
            { new GameCase(Nums: [0], AliceWins: true) },
            { new GameCase(Nums: [2], AliceWins: false) },
            { new GameCase(Nums: [1, 2], AliceWins: true) },
            { new GameCase(Nums: [3, 3, 3], AliceWins: false) },
            { new GameCase(Nums: [1, 2, 3, 4], AliceWins: true) },
        };

    // The widths at and past an int mask's wrap, and the last width an unsigned 64-bit
    // mask counts, each with the subset count it must give (P0.1-W2's regression).
    public static TheoryData<int, ulong> BoundCases =>
        new()
        {
            { 31, 2_147_483_648UL },
            { 32, 4_294_967_296UL },
            { 33, 8_589_934_592UL },
            { 63, 9_223_372_036_854_775_808UL },
        };

    [Theory]
    [MemberData(nameof(Cases))]
    public void CanAliceWinByBruteForceRecursion_Cases_ReturnsWhetherAliceWins(GameCase testCase) =>
        Assert.Equal(testCase.AliceWins, ChalkboardXorGameSolution.CanAliceWinByBruteForceRecursion(testCase.Nums));

    [Theory]
    [MemberData(nameof(Cases))]
    public void CanAliceWinByMemoizedRecursion_Cases_ReturnsWhetherAliceWins(GameCase testCase) =>
        Assert.Equal(testCase.AliceWins, ChalkboardXorGameSolution.CanAliceWinByMemoizedRecursion(testCase.Nums));

    [Theory]
    [MemberData(nameof(Cases))]
    public void CanAliceWinByXorParityFormula_Cases_ReturnsWhetherAliceWins(GameCase testCase) =>
        Assert.Equal(testCase.AliceWins, ChalkboardXorGameSolution.CanAliceWinByXorParityFormula(testCase.Nums));

    // Regression for the recursions' int mask, which wraps its bound at 31 and 32
    // elements: the unsigned 64-bit bound is a real subset count through 63 elements.
    [Theory]
    [MemberData(nameof(BoundCases))]
    public void SubsetMaskBound_WidthsAtAndPastAnIntMask_CountsEverySubset(int elementCount, ulong expected) =>
        Assert.Equal(expected, ChalkboardXorGameSolution.SubsetMaskBound(elementCount));

    [Fact]
    public void CanAliceWinByBruteForceRecursion_SixtyFourElements_Refuses() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ChalkboardXorGameSolution.CanAliceWinByBruteForceRecursion(new int[64]));

    [Fact]
    public void CanAliceWinByMemoizedRecursion_SixtyFourElements_Refuses() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ChalkboardXorGameSolution.CanAliceWinByMemoizedRecursion(new int[64]));

    // The closed form enumerates no subset, so the 63-element domain does not limit it.
    [Fact]
    public void CanAliceWinByXorParityFormula_SixtyFourElements_StillAnswers()
    {
        var nums = Enumerable.Range(1, 64).ToArray();

        Assert.True(ChalkboardXorGameSolution.CanAliceWinByXorParityFormula(nums));
    }

    // One case: the chalkboard and whether Alice wins from it. The win
    // flag is named at the row that states it, so a reader of `Cases` never has to
    // remember which position `false` sits in.
    public readonly record struct GameCase(int[] Nums, bool AliceWins);
}
