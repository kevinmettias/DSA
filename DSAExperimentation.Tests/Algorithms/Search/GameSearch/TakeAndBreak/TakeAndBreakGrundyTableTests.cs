using DSAExperimentation.Algorithms.Search.GameSearch.OctalGames;
using DSAExperimentation.Algorithms.Search.GameSearch.TakeAndBreak;
using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Domain.Games.TakeAndBreak;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.TakeAndBreak;

// Grundy's game's numbers are OEIS A002188 (0, 0, 0, 1, 0, 2, 1, 0, 2, 1, 0, 2, 1, 3, 2, ...), and to
// 100 they add up to 262 and never pass 7; Kayles (0.77) and Dawson's Kayles (0.07) as take-and-break
// codes have OctalGrundyTable's numbers; the hexadecimal 0.8 rises by one every three heaps, 0.FF
// numbers each heap by its size, and 4.0 with equal heaps allowed alternates from 2 on. Each sequence
// is also what a separate Python program found. A position's number is its heaps' nim-sum.
public sealed partial class TakeAndBreakGrundyTableTests
{
    private const int OctalHeaps = 150;

    [Fact]
    public void NumberOf_GrundysGame_IsOeisA002188() =>
        Assert.Equal(
            [0, 0, 0, 1, 0, 2, 1, 0, 2, 1, 0, 2, 1, 3, 2, 1, 3, 2, 4, 3, 0, 4, 3, 0, 4, 3, 0, 4, 1, 2, 3, 1, 2, 4, 1, 2, 4, 1, 2, 4, 1],
            Numbers(new TakeAndBreakGrundyTable<GrundysGame>(40)));

    [Fact]
    public void NumberOf_GrundysGameToAHundred_AddsUpTo262AndNeverPassesSeven()
    {
        var numbers = Numbers(new TakeAndBreakGrundyTable<GrundysGame>(100));

        Assert.Equal((262, 7), (numbers.Sum(), numbers.Max()));
    }

    [Fact]
    public void NumberOf_KaylesAsATakeAndBreakCode_IsTheOctalTables() =>
        Assert.Equal(Numbers(new OctalGrundyTable<Kayles>(OctalHeaps)), Numbers(new TakeAndBreakGrundyTable<KaylesCode>(OctalHeaps)));

    [Fact]
    public void NumberOf_DawsonsKaylesAsATakeAndBreakCode_IsTheOctalTables() =>
        Assert.Equal(Numbers(new OctalGrundyTable<DawsonsKayles>(OctalHeaps)), Numbers(new TakeAndBreakGrundyTable<DawsonsKaylesCode>(OctalHeaps)));

    [Fact]
    public void NumberOf_TakingOneToLeaveThree_RisesEveryThreeHeaps() =>
        Assert.Equal(
            [0, 0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 3, 3, 4, 4, 4, 5, 5, 5, 6, 6, 6, 7, 7, 7, 8, 8, 8, 9, 9, 9],
            Numbers(new TakeAndBreakGrundyTable<HexadecimalEight>(30)));

    [Fact]
    public void NumberOf_TakingOneOrTwoLeavingAnyHeaps_IsEachHeapsSize() =>
        Assert.Equal(Enumerable.Range(0, 31), Numbers(new TakeAndBreakGrundyTable<TakeOneOrTwoLeavingAny>(30)));

    [Fact]
    public void NumberOf_SplittingWithEqualHeapsAllowed_AlternatesFromTwo() =>
        Assert.Equal(
            [0, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1],
            Numbers(new TakeAndBreakGrundyTable<SplitIntoAnyTwo>(20)));

    // Heaps of 5 and 3 in Grundy's game: 2 xor 1.
    [Fact]
    public void NumberOf_APosition_IsItsHeapsNimSum() =>
        Assert.Equal(3, new TakeAndBreakGrundyTable<GrundysGame>(10).NumberOf([5, 3]));

    private static int[] Numbers<TRule>(TakeAndBreakGrundyTable<TRule> table)
        where TRule : struct, ITakeAndBreakRule =>
        [.. Enumerable.Range(0, table.LargestHeap + 1).Select(table.NumberOf)];

    private static int[] Numbers<TCode>(OctalGrundyTable<TCode> table)
        where TCode : struct, IOctalCode =>
        [.. Enumerable.Range(0, table.LargestHeap + 1).Select(table.NumberOf)];

    private readonly struct KaylesCode : ITakeAndBreakRule
    {
        public static string Code => "0.77";

        public static bool HeapsLeftDiffer => false;
    }

    private readonly struct DawsonsKaylesCode : ITakeAndBreakRule
    {
        public static string Code => "0.07";

        public static bool HeapsLeftDiffer => false;
    }

    private readonly struct HexadecimalEight : ITakeAndBreakRule
    {
        public static string Code => "0.8";

        public static bool HeapsLeftDiffer => false;
    }

    private readonly struct TakeOneOrTwoLeavingAny : ITakeAndBreakRule
    {
        public static string Code => "0.FF";

        public static bool HeapsLeftDiffer => false;
    }

    private readonly struct SplitIntoAnyTwo : ITakeAndBreakRule
    {
        public static string Code => "4.0";

        public static bool HeapsLeftDiffer => false;
    }
}
