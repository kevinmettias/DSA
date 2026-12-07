using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.OctalGames;
using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames;

// Bouton's closed forms against play itself: Negamax plays every small Nim position out under normal
// and misere play, with no use of the exclusive or, and the closed form must find a winning move
// exactly when the player to move wins, a legal one that leaves the opponent lost. Under normal play
// it must also make the move the table-driven OctalPlay makes.
public sealed partial class NimPlayTests
{
    private const int MostHeaps = 4;
    private const int LargestHeap = 5;

    [Fact]
    public void TryFindWinningMove_AgreesWithNormalPlayOverWholePositions()
    {
        var game = new OctalPosition<Nim>(misere: false);

        foreach (var heaps in HeapPositions.UpTo(MostHeaps, LargestHeap))
        {
            var won = Negamax.Value<OctalPosition<Nim>, ulong, int>(game, OctalPosition<Nim>.Pack(heaps)) > 0;

            Assert.Equal(won, NimPlay.TryFindWinningMove(heaps, out var move));

            if (won)
            {
                AssertLeavesALoss(game, heaps, move);
            }
        }
    }

    [Fact]
    public void TryFindWinningMove_MakesTheMoveTheTableFinds()
    {
        var table = new OctalGrundyTable<Nim>(LargestHeap);

        foreach (var heaps in HeapPositions.UpTo(MostHeaps, LargestHeap))
        {
            var won = OctalPlay<Nim>.TryFindWinningMove(heaps, table, out var expected);

            Assert.Equal(won, NimPlay.TryFindWinningMove(heaps, out var move));
            Assert.Equal(expected, move);
        }
    }

    [Fact]
    public void TryFindMisereWinningMove_AgreesWithMiserePlayOverWholePositions()
    {
        var game = new OctalPosition<Nim>(misere: true);

        foreach (var heaps in HeapPositions.UpTo(MostHeaps, LargestHeap).Where(heaps => heaps.Length > 0))
        {
            var won = Negamax.Value<OctalPosition<Nim>, ulong, int>(game, OctalPosition<Nim>.Pack(heaps)) > 0;

            Assert.Equal(won, NimPlay.TryFindMisereWinningMove(heaps, out var move));

            if (won)
            {
                AssertLeavesALoss(game, heaps, move);
            }
        }
    }

    [Fact]
    public void TryFindWinningMove_BoutonsExample_ShrinksTheThreeToOne()
    {
        // 3 XOR 4 XOR 5 is 2, and only the heap of three holds that bit: it shrinks to 3 XOR 2 = 1.
        Assert.True(NimPlay.TryFindWinningMove([3, 4, 5], out var move));
        Assert.Equal(new OctalMove(0, new OctalOption(2, 0, 1)), move);
    }

    [Theory]
    [InlineData(new[] { 1, 1, 1 }, false)]
    [InlineData(new[] { 1, 1 }, true)]
    [InlineData(new[] { 2, 2 }, false)]
    [InlineData(new[] { 1, 2, 3 }, false)]
    public void TryFindMisereWinningMove_EndgameAndMiddleGame(int[] heaps, bool won) =>
        Assert.Equal(won, NimPlay.TryFindMisereWinningMove(heaps, out _));

    [Fact]
    public void TryFindMisereWinningMove_OneLargeHeapBesideEvenSingles_ShrinksItToOne()
    {
        // Two singles beside a heap of four: shrink it to one, leaving three singles.
        Assert.True(NimPlay.TryFindMisereWinningMove([1, 4, 1], out var move));
        Assert.Equal(new OctalMove(1, new OctalOption(3, 0, 1)), move);
    }

    [Fact]
    public void TryFindMisereWinningMove_OneLargeHeapBesideOddSingles_TakesItWhole()
    {
        // One single beside a heap of four: take the whole heap, leaving the one.
        Assert.True(NimPlay.TryFindMisereWinningMove([4, 1], out var move));
        Assert.Equal(new OctalMove(0, new OctalOption(4, 0, 0)), move);
    }

    [Fact]
    public void TryFindMisereWinningMove_EvenSinglesOnly_TakesOne()
    {
        Assert.True(NimPlay.TryFindMisereWinningMove([1, 1, 1, 1], out var move));
        Assert.Equal(new OctalMove(0, new OctalOption(1, 0, 0)), move);
    }

    [Fact]
    public void TryFindMisereWinningMove_NoCounterLeft_HasNoMove()
    {
        Assert.False(NimPlay.TryFindMisereWinningMove([], out var move));
        Assert.Equal(default, move);
    }

    private static void AssertLeavesALoss(OctalPosition<Nim> game, int[] heaps, OctalMove move)
    {
        Assert.True(HeapPositions.IsLegal<Nim>(heaps, move));
        Assert.True(Negamax.Value<OctalPosition<Nim>, ulong, int>(game, OctalPosition<Nim>.Pack(HeapPositions.After(heaps, move))) < 0);
    }
}
