using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.GameSearch;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Connect Four's strong play against the generic solver it improves on, every arm valuing the same
// position to the same depth with the same open-lines evaluation, so every arm answers alike and
// only the search differs (ARCHITECTURE 17.10):
// - plain negamax (Negamax.ValueToDepth), every move of every position within the depth;
// - alpha-beta trying moves in the game's order, columns left to right: the cutoff alone;
// - alpha-beta trying the centre first: the cutoff and Connect Four's move order;
// - iterative deepening with a transposition table over the centre-first order.
// The recursion is one (DepthLimitedSearch), with the cutoff, the order and the table as its
// axes, so each arm adds one thing to the one before. The positions are columns played from the
// empty board, three in the middle of a game and one the second player has already lost, where the
// search can stop as soon as it finds the first player's double threat.
// Its arms are generated from ConnectFourSearchConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the search strategy, the declared baseline marked so; this class keeps the position.
[ArmConfigurations(typeof(ConnectFourSearchConfigurations))]
public partial class ConnectFourSearchBenchmarks
{
    private BitboardGame<Gravity<ConnectFourBoard>> _game;
    private OpenLinesEvaluation _evaluation;
    private BitboardPosition _position;

    internal static readonly int[][] Openings =
    [
        [3, 3, 2, 4, 4, 2, 3, 5],
        [3, 2, 3, 3, 4, 4, 2, 5, 1, 0],
        [2, 3, 4, 3, 3, 2, 4, 4, 5, 1, 6, 0],
        [3, 3, 3, 3, 2, 2, 4],
    ];

    [Params(4, 6)]
    public int Depth { get; set; }

    [Params(0, 1, 2, 3)]
    public int Opening { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _game = new(MnkGame<ConnectFourBoard>.Board, MnkGame<ConnectFourBoard>.Lines);
        _evaluation = new(_game.WinningSets);
        _position = _game.Replay(Openings[Opening]);
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, ConnectFourSearchConfigurations.IConnectFourStrategy<TStrategy> =>
        TStrategy.Value(configuration, _game, _evaluation, _position, Depth);
}
