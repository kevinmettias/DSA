using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Domain.Games.TakeAndBreak;
using DSAExperimentation.Transitions.Games;
using DSAExperimentation.Transitions.Games.OctalGames;
using DSAExperimentation.Transitions.Games.TakeAndBreak;

namespace DSAExperimentation.Tests.Transitions.Games.TakeAndBreak;

// Grundy's game's numbers are OEIS A002188 (0, 0, 0, 1, 0, 2, 1, 0, 2, 1, 0, 2, 1, 3, 2, ...), and to
// 100 they add up to 262 and never pass 7; Kayles (0.77) and Dawson's Kayles (0.07) as take-and-break
// codes have the octal codes' numbers; the hexadecimal 0.8 rises by one every three heaps, 0.FF
// numbers each heap by its size, and 4.0 with equal heaps allowed alternates from 2 on. Each sequence
// is also what a separate Python program found. A position's number is its heaps' nim-sum.
public sealed partial class TakeAndBreakHeapMovesTests
{
    private const int OctalHeaps = 150;

    [Fact]
    public void NumberOf_GrundysGame_IsOeisA002188() =>
        Assert.Equal(
            [0, 0, 0, 1, 0, 2, 1, 0, 2, 1, 0, 2, 1, 3, 2, 1, 3, 2, 4, 3, 0, 4, 3, 0, 4, 3, 0, 4, 1, 2, 3, 1, 2, 4, 1, 2, 4, 1, 2, 4, 1],
            Numbers(new HeapGrundyTable<TakeAndBreakHeapMoves<GrundysGame>>(40)));

    [Fact]
    public void NumberOf_GrundysGameToAHundred_AddsUpTo262AndNeverPassesSeven()
    {
        var numbers = Numbers(new HeapGrundyTable<TakeAndBreakHeapMoves<GrundysGame>>(100));

        Assert.Equal((262, 7), (numbers.Sum(), numbers.Max()));
    }

    [Fact]
    public void NumberOf_KaylesAsATakeAndBreakCode_IsTheOctalTables() =>
        Assert.Equal(Numbers(new HeapGrundyTable<OctalHeapMoves<Kayles>>(OctalHeaps)), Numbers(new HeapGrundyTable<TakeAndBreakHeapMoves<KaylesCode>>(OctalHeaps)));

    [Fact]
    public void NumberOf_DawsonsKaylesAsATakeAndBreakCode_IsTheOctalTables() =>
        Assert.Equal(Numbers(new HeapGrundyTable<OctalHeapMoves<DawsonsKayles>>(OctalHeaps)), Numbers(new HeapGrundyTable<TakeAndBreakHeapMoves<DawsonsKaylesCode>>(OctalHeaps)));

    [Fact]
    public void NumberOf_TakingOneToLeaveThree_RisesEveryThreeHeaps() =>
        Assert.Equal(
            [0, 0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 3, 3, 4, 4, 4, 5, 5, 5, 6, 6, 6, 7, 7, 7, 8, 8, 8, 9, 9, 9],
            Numbers(new HeapGrundyTable<TakeAndBreakHeapMoves<HexadecimalEight>>(30)));

    [Fact]
    public void NumberOf_TakingOneOrTwoLeavingAnyHeaps_IsEachHeapsSize() =>
        Assert.Equal(Enumerable.Range(0, 31), Numbers(new HeapGrundyTable<TakeAndBreakHeapMoves<TakeOneOrTwoLeavingAny>>(30)));

    [Fact]
    public void NumberOf_SplittingWithEqualHeapsAllowed_AlternatesFromTwo() =>
        Assert.Equal(
            [0, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1],
            Numbers(new HeapGrundyTable<TakeAndBreakHeapMoves<SplitIntoAnyTwo>>(20)));

    // Heaps of 5 and 3 in Grundy's game: 2 xor 1.
    [Fact]
    public void NumberOf_APosition_IsItsHeapsNimSum() =>
        Assert.Equal(3, new HeapGrundyTable<TakeAndBreakHeapMoves<GrundysGame>>(10).NumberOf([5, 3]));

    private static int[] Numbers<TRule>(HeapGrundyTable<TakeAndBreakHeapMoves<TRule>> table)
        where TRule : struct, ITakeAndBreakRule =>
        [.. Enumerable.Range(0, table.LargestHeap + 1).Select(table.NumberOf)];

    private static int[] Numbers<TCode>(HeapGrundyTable<OctalHeapMoves<TCode>> table)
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
