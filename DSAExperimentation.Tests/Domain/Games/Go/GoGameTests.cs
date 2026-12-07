using DSAExperimentation.Domain.Games.Go;
using static DSAExperimentation.Tests.Domain.Games.Go.GoBoardTests;

namespace DSAExperimentation.Tests.Domain.Games.Go;

// Moves as the rules decide them: a capture, a stone played into no liberties that is legal because
// it captures, suicide refused under simple ko and allowed under Tromp-Taylor (where removing a lone
// stone would repeat the board, so superko refuses it too), the classic ko refusing the immediate
// recapture under both rule sets and allowing it after a threat elsewhere, a position from earlier in
// the game refused only by superko, and two passes ending the game.
public sealed partial class GoGameTests
{
    [Fact]
    public void TryPlay_TakingTheLastLiberty_CapturesTheGroup()
    {
        var state = At(Diagram("OX...", ".....", ".....", ".....", "....."), GoStone.Black);

        Assert.True(GoGame<TrompTaylorRules>.TryPlay(state, 5, out var next));
        Assert.Equal(GoStone.Empty, next.Board.StoneAt(0));
        Assert.Equal(GoStone.White, next.ToMove);
    }

    [Fact]
    public void TryPlay_IntoNoLibertiesWhileCapturing_IsLegal()
    {
        // Black's stone on 1 has no liberty of its own, White on 0, 2 and 6, but it takes the last
        // liberty of White's corner stone, whose capture gives it one. Without Black's stone on 5 the
        // corner stone keeps a liberty, and the same move is suicide.
        var capturing = At(Diagram("O.O..", "XO...", ".....", ".....", "....."), GoStone.Black);
        var notCapturing = At(Diagram("O.O..", ".O...", ".....", ".....", "....."), GoStone.Black);

        Assert.True(GoGame<SimpleKoRules>.TryPlay(capturing, 1, out var next));
        Assert.Equal(GoStone.Empty, next.Board.StoneAt(0));
        Assert.False(GoGame<SimpleKoRules>.TryPlay(notCapturing, 1, out _));
    }

    [Fact]
    public void TryPlay_MultiStoneSuicide_IsAllowedOnlyUnderTrompTaylor()
    {
        // Black's two stones on 0 and 1 have one liberty, 2, which White surrounds; Black filling it
        // leaves the three without liberty.
        var state = At(Diagram("XX.O.", "OOO..", ".....", ".....", "....."), GoStone.Black);

        Assert.False(GoGame<SimpleKoRules>.TryPlay(state, 2, out _));
        Assert.True(GoGame<TrompTaylorRules>.TryPlay(state, 2, out var next));
        Assert.All([0, 1, 2], point => Assert.Equal(GoStone.Empty, next.Board.StoneAt(point)));
    }

    [Fact]
    public void TryPlay_LoneStoneSuicide_RepeatsTheBoardSoSuperkoRefusesIt()
    {
        var state = At(Diagram(".O...", "O....", ".....", ".....", "....."), GoStone.Black);

        Assert.False(GoGame<TrompTaylorRules>.TryPlay(state, 0, out _));
    }

    [Fact]
    public void TryPlay_TheKoRecapture_IsRefusedAtOnceAndAllowedAfterAThreat()
    {
        var ko = At(Diagram(".XO..", "XO.O.", ".XO..", ".....", "....."), GoStone.Black);

        Assert.True(GoGame<SimpleKoRules>.TryPlay(ko, 7, out var taken));
        Assert.False(GoGame<SimpleKoRules>.TryPlay(taken, 6, out _));
        Assert.False(GoGame<TrompTaylorRules>.TryPlay(TrompTaylorKo(ko), 6, out _));

        Assert.True(GoGame<SimpleKoRules>.TryPlay(taken, 24, out var threat));
        Assert.True(GoGame<SimpleKoRules>.TryPlay(threat, 23, out var answer));
        Assert.True(GoGame<SimpleKoRules>.TryPlay(answer, 6, out var retaken));
        Assert.Equal(GoStone.Empty, retaken.Board.StoneAt(7));
    }

    [Fact]
    public void TryPlay_AnEarlierPosition_IsRefusedBySuperko() =>
        Assert.False(GoGame<TrompTaylorRules>.TryPlay(CenterAlreadySeen(), 4, out _));

    [Fact]
    public void TryPlay_AnEarlierPosition_IsAllowedBySimpleKo() =>
        Assert.True(GoGame<SimpleKoRules>.TryPlay(CenterAlreadySeen(), 4, out _));

    // An empty 3x3 board whose game has already seen a black stone in the center, but not just now.
    private static GoGameState CenterAlreadySeen()
    {
        var board = new GoBoard(3);
        return new GoGameState(board, GoStone.Black, null, [board, board.With(4, GoStone.Black)], 0);
    }

    [Fact]
    public void TryPlay_AnOccupiedPoint_IsRefused() =>
        Assert.False(GoGame<TrompTaylorRules>.TryPlay(At(Diagram("X..", "...", "..."), GoStone.White), 0, out _));

    [Fact]
    public void Pass_TwiceInARow_EndsTheGame()
    {
        var state = GoGame<TrompTaylorRules>.Pass(GoGame<TrompTaylorRules>.Start(9));

        Assert.False(state.IsOver);
        Assert.Equal(GoStone.White, state.ToMove);
        Assert.True(GoGame<TrompTaylorRules>.Pass(state).IsOver);
        Assert.False(GoGame<TrompTaylorRules>.TryPlay(GoGame<TrompTaylorRules>.Pass(state), 0, out _));
    }

    private static GoGameState At(GoBoard board, GoStone toMove) => new(board, toMove, null, [board], 0);

    // The same position with Tromp-Taylor's memory: the ko capture already made, both boards seen.
    private static GoGameState TrompTaylorKo(GoGameState ko)
    {
        GoGame<TrompTaylorRules>.TryPlay(ko, 7, out var taken);
        return taken;
    }
}
