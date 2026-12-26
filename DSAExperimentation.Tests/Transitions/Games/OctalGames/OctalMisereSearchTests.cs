using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Transitions.Games;
using DSAExperimentation.Transitions.Games.OctalGames;

namespace DSAExperimentation.Tests.Transitions.Games.OctalGames;

// Misère play searched over whole positions agrees with Bouton's closed form for misère Nim on every
// position of up to four heaps of at most 6. For Kayles and Dawson's Kayles, where no closed form is
// known, the losses are those a separate Python program found by its own search: a single row of
// Kayles is lost at 1, 4, 9, 12 and 20 up to 40, and 48 positions of up to three rows of at most 10;
// a single row of Dawson's Kayles at 2, 3, 7, 8, 12, 16, 17, 21, 22, 26, 30, 31, 35, 36 and 40, and 92
// positions of up to three rows (a row of one pin, which no throw takes, is won by the player who
// cannot move). A row of one pin shows misère and normal play differ in Kayles: the player to move
// takes it and wins under normal play, and loses under misère. A winning move leaves a loss.
public sealed partial class OctalMisereSearchTests
{
    private const int MostNimHeap = 6;
    private const int MostRows = 10;

    [Fact]
    public void IsWin_Nim_IsBoutonsMisereRule()
    {
        var search = new OctalMisereSearch<Nim>();

        foreach (var heaps in Positions(MostNimHeap, 4))
        {
            var noCounters = heaps.All(heap => heap == 0);

            Assert.Equal(noCounters || NimPlay.TryFindMisereWinningMove(heaps, out _), search.IsWin(heaps));
        }
    }

    [Fact]
    public void IsWin_KaylesSingleRows_AreLostAtTheRowsFound() =>
        Assert.Equal([1, 4, 9, 12, 20], SingleRowLosses(new OctalMisereSearch<Kayles>(), 40));

    [Fact]
    public void IsWin_DawsonsKaylesSingleRows_AreLostAtTheRowsFound() =>
        Assert.Equal([2, 3, 7, 8, 12, 16, 17, 21, 22, 26, 30, 31, 35, 36, 40], SingleRowLosses(new OctalMisereSearch<DawsonsKayles>(), 40));

    [Fact]
    public void IsWin_PositionsOfUpToThreeRows_AreLostAsOftenAsFound()
    {
        var kayles = new OctalMisereSearch<Kayles>();
        var dawsons = new OctalMisereSearch<DawsonsKayles>();
        var positions = SortedPositions(MostRows, 3).ToList();

        Assert.Equal(48, positions.Count(heaps => !kayles.IsWin(heaps)));
        Assert.Equal(92, positions.Count(heaps => !dawsons.IsWin(heaps)));
    }

    [Fact]
    public void IsWin_ASinglePin_IsLostUnderMisereThoughWonUnderNormalPlay()
    {
        Assert.False(new OctalMisereSearch<Kayles>().IsWin([1]));
        Assert.Equal(1, new HeapGrundyTable<OctalHeapMoves<Kayles>>(1).NumberOf(1));
    }

    [Fact]
    public void TryFindWinningMove_WonPositions_LeaveALoss()
    {
        var search = new OctalMisereSearch<Kayles>();

        foreach (var heaps in SortedPositions(8, 3).Where(heaps => search.IsWin(heaps)))
        {
            Assert.True(search.TryFindWinningMove(heaps, out var move));
            Assert.False(search.IsWin(After(heaps, move)));
        }
    }

    private static int[] SingleRowLosses<TCode>(OctalMisereSearch<TCode> search, int longest)
        where TCode : struct, IOctalCode =>
        [.. Enumerable.Range(1, longest).Where(row => !search.IsWin([row]))];

    // Every position of the given number of heaps, each from 0 to the most, as lists.
    private static IEnumerable<int[]> Positions(int most, int heaps) =>
        heaps == 0
            ? [[]]
            : Positions(most, heaps - 1).SelectMany(rest => Enumerable.Range(0, most + 1).Select(heap => (int[])[.. rest, heap]));

    // Every multiset of one to the given number of heaps, each from 1 to the most, smallest first.
    private static IEnumerable<int[]> SortedPositions(int most, int heaps) =>
        Enumerable.Range(1, heaps).SelectMany(count => Ascending(most, count, 1));

    private static IEnumerable<int[]> Ascending(int most, int count, int smallest) =>
        count == 0
            ? [[]]
            : Enumerable.Range(smallest, most - smallest + 1).SelectMany(first => Ascending(most, count - 1, first).Select(rest => (int[])[first, .. rest]));

    private static int[] After(int[] heaps, OctalMove move) =>
        [.. heaps.Where((_, place) => place != move.Heap), move.Option.Smaller, move.Option.Larger];
}
