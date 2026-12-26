using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Tests.Transitions.Games.OctalGames.Fixtures;
using DSAExperimentation.Transitions.Games;
using DSAExperimentation.Transitions.Games.OctalGames;

namespace DSAExperimentation.Tests.Transitions.Games.OctalGames;

// The known Grundy sequences: a Nim heap's number is its size, a take-one-to-three heap's is its size
// modulo four, and Kayles and Dawson's Kayles are held to OEIS A002186 and A002187 and to their
// periods, twelve from 71 counters on (Guy and Smith) and thirty-four from 53 on; Dawson's chess,
// 0.137, is Dawson's Kayles with every heap one counter shorter.
public sealed partial class OctalHeapMovesTests
{
    private const int LargestHeap = 400;
    private const int TakeAwayPeriod = 4;
    private const int KaylesPeriod = 12;
    private const int KaylesPeriodicFrom = 71;
    private const int DawsonsKaylesPeriod = 34;
    private const int DawsonsKaylesPeriodicFrom = 53;

    // OEIS A002186, heaps 0 to 23.
    private static readonly int[] KaylesNumbers = [0, 1, 2, 3, 1, 4, 3, 2, 1, 4, 2, 6, 4, 1, 2, 7, 1, 4, 3, 2, 1, 4, 6, 7];

    // OEIS A002187, heaps 0 to 23.
    private static readonly int[] DawsonsKaylesNumbers = [0, 0, 1, 1, 2, 0, 3, 1, 1, 0, 3, 3, 2, 2, 4, 0, 5, 2, 2, 3, 3, 0, 1, 1];

    [Fact]
    public void NumberOf_Nim_IsTheHeapsSize()
    {
        var table = new HeapGrundyTable<OctalHeapMoves<Nim>>(LargestHeap);

        Assert.All(Enumerable.Range(0, LargestHeap + 1), heap => Assert.Equal(heap, table.NumberOf(heap)));
    }

    [Fact]
    public void NumberOf_TakeUpToThree_IsTheHeapModuloFour()
    {
        var table = new HeapGrundyTable<OctalHeapMoves<TakeUpToThree>>(LargestHeap);

        Assert.All(
            Enumerable.Range(0, LargestHeap + 1),
            heap => Assert.Equal(heap % TakeAwayPeriod, table.NumberOf(heap)));
    }

    [Fact]
    public void NumberOf_Kayles_IsOeisA002186AndPeriodicFromSeventyOne() =>
        AssertSequence<Kayles>(KaylesNumbers, KaylesPeriod, KaylesPeriodicFrom);

    [Fact]
    public void NumberOf_DawsonsKayles_IsOeisA002187AndPeriodicFromFiftyThree() =>
        AssertSequence<DawsonsKayles>(DawsonsKaylesNumbers, DawsonsKaylesPeriod, DawsonsKaylesPeriodicFrom);

    [Fact]
    public void NumberOf_DawsonsChess_IsDawsonsKaylesOneCounterShorter()
    {
        var kayles = new HeapGrundyTable<OctalHeapMoves<DawsonsKayles>>(LargestHeap);
        var chess = new HeapGrundyTable<OctalHeapMoves<DawsonsChess>>(LargestHeap - 1);

        Assert.All(Enumerable.Range(0, LargestHeap), heap => Assert.Equal(kayles.NumberOf(heap + 1), chess.NumberOf(heap)));
    }

    [Fact]
    public void NumberOf_Position_IsTheExclusiveOrOfItsHeaps()
    {
        var table = new HeapGrundyTable<OctalHeapMoves<Kayles>>(KaylesNumbers.Length - 1);
        int[] heaps = [3, 5, 11];

        Assert.Equal(KaylesNumbers[3] ^ KaylesNumbers[5] ^ KaylesNumbers[11], table.NumberOf(heaps));
        Assert.Equal(0, table.NumberOf(ReadOnlySpan<int>.Empty));
    }

    [Fact]
    public void NumberOf_Option_IsTheExclusiveOrOfTheHeapsItLeaves()
    {
        var table = new HeapGrundyTable<OctalHeapMoves<Kayles>>(KaylesNumbers.Length - 1);

        Assert.Equal(KaylesNumbers[2] ^ KaylesNumbers[9], table.NumberOf([2, 9]));
        Assert.Equal(KaylesNumbers[7], table.NumberOf([0, 7]));
        Assert.Equal(0, table.NumberOf([0, 0]));
    }

    [Fact]
    public void LargestHeap_IsTheSizeTheTableWasFilledTo()
    {
        Assert.Equal(0, new HeapGrundyTable<OctalHeapMoves<Nim>>(0).LargestHeap);
        Assert.Equal(KaylesPeriod, new HeapGrundyTable<OctalHeapMoves<Kayles>>(KaylesPeriod).LargestHeap);
    }

    [Fact]
    public void Constructor_NegativeLargestHeap_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new HeapGrundyTable<OctalHeapMoves<Nim>>(-1));

    private static void AssertSequence<TCode>(int[] prefix, int period, int periodicFrom)
        where TCode : struct, IOctalCode
    {
        var table = new HeapGrundyTable<OctalHeapMoves<TCode>>(LargestHeap);

        Assert.Equal(prefix, Enumerable.Range(0, prefix.Length).Select(heap => table.NumberOf(heap)));
        Assert.All(
            Enumerable.Range(periodicFrom, LargestHeap - period - periodicFrom + 1),
            heap => Assert.Equal(table.NumberOf(heap), table.NumberOf(heap + period)));
        Assert.NotEqual(table.NumberOf(periodicFrom - 1), table.NumberOf(periodicFrom - 1 + period));
    }
}
