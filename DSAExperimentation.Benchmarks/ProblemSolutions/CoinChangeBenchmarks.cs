using DSAExperimentation.LeetCode.Solutions.CoinChange;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: all arms are CoinChangeSolution's, the same methods
// CatalogCaseTests proves correct.
public class CoinChangeBenchmarks
{
    private static readonly int[] Coins = [1, 5, 10, 25];

    [Params(200, 2_000)]
    public int Amount { get; set; }

    [Benchmark(Baseline = true)]
    public int Tabulation() => CoinChangeSolution.FewestCoinsByTabulation(Coins, Amount);

    [Benchmark]
    public int Memoized() => CoinChangeSolution.FewestCoinsByMemoization(Coins, Amount);

    [Benchmark]
    public int LineWalk() => CoinChangeSolution.FewestCoinsByLineWalk(Coins, Amount);
}
