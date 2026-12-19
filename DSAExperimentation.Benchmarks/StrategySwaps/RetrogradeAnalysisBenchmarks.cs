using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.GameSearch;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One take-away game valued twice: with the predecessors laid out by hand in two flat arrays, which
// is RetrogradeAnalysis's shipped form, and with each position's predecessors read from the shared
// ReversedSuccessors over the game's moves and its numbered positions. The game is built in setup,
// so the row is what the two reverse relations cost and nothing else.
// Its arms are generated from RetrogradeAnalysisConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the solve strategy, the declared baseline marked so; this class keeps the game.
[ArmConfigurations(typeof(RetrogradeAnalysisConfigurations))]
public partial class RetrogradeAnalysisBenchmarks
{
    private const int MostPerTurn = 3;

    private RetrogradeAnalysisConfigurations.TakeAwayGame _game;

    [Params(64, 512)]
    public int LargestPile { get; set; }

    [GlobalSetup]
    public void Setup() => _game = new RetrogradeAnalysisConfigurations.TakeAwayGame(MostPerTurn, LargestPile);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private SolvedGame Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, RetrogradeAnalysisConfigurations.IRetrogradeStrategy<TStrategy> =>
        TStrategy.Solve(configuration, _game);
}
