using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// A tree's height in vertices and its size, read off a reduce: each entered node counts once, and
// the deepest entered depth plus one is the height. The same answer, in the same convention, as
// TreeMetrics.HeightAndSize's fold, so the reduce-tier arms of BinaryTreeRepresentationBenchmarks
// and its fold-tier arms are held to one value.
internal readonly struct HeightAndSizeReduceAlgebra<TVertex> : IReduceAlgebra<TVertex, (int Height, int Size)>
{
    public static (int Height, int Size) Seed => (0, 0);

    public static (int Height, int Size) Enter((int Height, int Size) state, TVertex node, int depth) =>
        (Math.Max(state.Height, depth + 1), state.Size + 1);
}
