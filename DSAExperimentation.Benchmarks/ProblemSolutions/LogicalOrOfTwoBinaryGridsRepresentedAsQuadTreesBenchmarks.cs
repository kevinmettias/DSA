using DSAExperimentation.LeetCode.Solutions.ConstructQuadTree;
using DSAExperimentation.LeetCode.Solutions.LogicalOrOfTwoBinaryGridsRepresentedAsQuadTrees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;
using DSAExperimentation.Values;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: all four arms are
// LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesSolution's, the same methods
// LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesSolutionTests proves correct.
// grid1 splits top/bottom, grid2 splits left/right, so every top-level quadrant of
// the OR result is genuinely mixed and neither input tree nor the merged grid
// collapses trivially at the root - this is what lets DirectRecursiveMerge's
// output-sensitive cost (tracking the combined input node count, not the grid area)
// show a growing margin over the two materializing arms as Size grows while the two
// trees stay coarse.
public class LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesBenchmarks
{
    private QuadTreeNode _tree1 = null!;

    private QuadTreeNode _tree2 = null!;
    [Params(16, 128)]
    public int Size { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var grid1 = new int[Size][];
        var grid2 = new int[Size][];

        for (var row = 0; row < Size; row++)
        {
            grid1[row] = new int[Size];
            grid2[row] = new int[Size];

            for (var col = 0; col < Size; col++)
            {
                // grid1 splits top/bottom, grid2 splits left/right - every top-level
                // quadrant of the OR result is genuinely mixed, so neither input tree
                // nor the merged grid collapses trivially at the root.
                grid1[row][col] = IsTopHalf(row) ? 0 : 1;
                grid2[row][col] = IsLeftHalf(col) ? 0 : 1;
            }
        }

        _tree1 = ConstructQuadTreeSolution.BuildByBruteForceCellScan(grid1);
        _tree2 = ConstructQuadTreeSolution.BuildByBruteForceCellScan(grid2);
    }

    // A quad-tree region splits into 2x2 quadrants, so each dimension halves at every recursion
    // level - AlgorithmConstants.HalvingFactor, the shared divisor every middle-splitting call site
    // in the repo reads rather than holding a private copy of 2 under a name of its own.
    private bool IsTopHalf(int row) => row < Size / AlgorithmConstants.HalvingFactor;

    private bool IsLeftHalf(int col) => col < Size / AlgorithmConstants.HalvingFactor;

    [Benchmark]
    public QuadTreeNode BruteForceGridMaterialize() =>
        LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesSolution.OrByBruteForceGridMaterialize(_tree1, _tree2, Size);

    [Benchmark]
    public QuadTreeNode FenwickGridMaterialize() =>
        LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesSolution.OrByFenwickGridMaterialize(_tree1, _tree2, Size);

    [Benchmark(Baseline = true)]
    public QuadTreeNode DirectRecursiveMerge() =>
        LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesSolution.OrByDirectRecursiveMerge(_tree1, _tree2);

    [Benchmark]
    public QuadTreeNode ShortcutRecurrence() =>
        LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesSolution.OrByShortcutRecurrence(_tree1, _tree2);
}
