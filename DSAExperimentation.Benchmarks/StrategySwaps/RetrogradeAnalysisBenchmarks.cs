using DSAExperimentation.Domain.Mathematics.GameTheory;
using DSAExperimentation.Algorithms.Search.GameSearch;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One take-away game valued twice: with the predecessors laid out by hand in two flat arrays, which
// is RetrogradeAnalysis's shipped form, and with each position's predecessors read from the shared
// ReversedSuccessors over the game's moves and its numbered positions. The game is built in setup,
// so the row is what the two reverse relations cost and nothing else.
public class RetrogradeAnalysisBenchmarks
{
    private const int MostPerTurn = 3;

    private TakeAwayGame _game;

    [Params(64, 512)]
    public int LargestPile { get; set; }

    [GlobalSetup]
    public void Setup() => _game = new TakeAwayGame(MostPerTurn, LargestPile);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public SolvedGame HandLaidPredecessors() => RetrogradeAnalysis.Solve<TakeAwayGame, int>(_game);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public SolvedGame ReversedSuccessors() => RetrogradeAnalysis.SolveByPredecessors<TakeAwayGame, int>(_game);

    // A pile of stones where a turn takes one to `most`, under normal play: a position is the pile,
    // numbered by its size, so the game's own numbering is the dense identity the view indexes by.
    private readonly struct TakeAwayGame(int most, int largestPile) : IGameGraph<int>
    {
        int IGameGraph<int>.PositionCount => largestPile + 1;

        int IGameGraph<int>.PositionAt(int index) => index;

        int IGameGraph<int>.IndexOf(int position) => position;

        int ITransition<int>.MoveCount(int position) => Math.Min(position, most);

        int ITransition<int>.Next(int position, int move) => position - (move + 1);

        GameOutcome IGameGraph<int>.OutcomeWhenOver(int position) => GameOutcome.Loss;
    }
}
