using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.GameSearch;

// The bitboard game contract configurations (program S; phase 5): the mask-template game under free placement and the
// line-shifting game over Connect Four's board, each running BitboardGameContractTests. The hook type builds the game
// over a board of the shape.
/// <summary>The bitboard game contract family's configurations and their game hooks.</summary>
[Family(typeof(IBitboardGame<>), LawSuite = "BitboardGameContractTests")]
public static class BitboardGameContractsConfigurations
{
    /// <summary>The hooks a bitboard game configuration gives the contract suite.</summary>
    /// <typeparam name="TGame">The game type under test.</typeparam>
    /// <typeparam name="TState">The game's position type.</typeparam>
    /// <typeparam name="TShape">The game's board shape.</typeparam>
    public interface IBitboardGameHooks<TGame, TState, TShape>
        where TShape : struct, IMnkShape
        where TGame : struct, IBitboardGame<TState>
    {
        /// <summary>Builds the game on a board of the shape.</summary>
        /// <param name="board">The board.</param>
        /// <returns>The game on the board.</returns>
        static abstract TGame GameOn(BoardMask board);
    }

    /// <summary>The mask-template game under free placement.</summary>
    /// <returns>The game over the board.</returns>
    [Configuration("FreePlacement", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(BitboardPosition), typeof(ConnectFourBoard), typeof(FreePlacementHooks) })]
    public static BitboardGame<FreePlacement> FreePlacement() =>
        new(MnkGame<ConnectFourBoard>.Board, MnkGame<ConnectFourBoard>.Lines);

    /// <summary>The line-shifting game over Connect Four's board.</summary>
    /// <returns>The game over the board.</returns>
    [Configuration("InARow", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(Bitboard256Position), typeof(ConnectFourBoard), typeof(InARowHooks) })]
    public static InARowGame<ConnectFourBoard, KOrMore> InARow() => new(MnkGame<ConnectFourBoard>.Board);

    /// <summary>The free-placement hooks.</summary>
    public readonly struct FreePlacementHooks
        : IBitboardGameHooks<BitboardGame<FreePlacement>, BitboardPosition, ConnectFourBoard>
    {
        /// <inheritdoc/>
        public static BitboardGame<FreePlacement> GameOn(BoardMask board) =>
            new(board, MnkGame<ConnectFourBoard>.Lines);
    }

    /// <summary>The line-shifting hooks.</summary>
    public readonly struct InARowHooks
        : IBitboardGameHooks<InARowGame<ConnectFourBoard, KOrMore>, Bitboard256Position, ConnectFourBoard>
    {
        /// <inheritdoc/>
        public static InARowGame<ConnectFourBoard, KOrMore> GameOn(BoardMask board) => new(board);
    }
}
