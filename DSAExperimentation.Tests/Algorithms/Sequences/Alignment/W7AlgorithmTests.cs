using DSAExperimentation.Algorithms.Graphs.Closure;
using DSAExperimentation.Algorithms.Graphs.Metrics;
using DSAExperimentation.Algorithms.Sequences.Alignment;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Alignment;

// W7 classic algorithm gaps: Needleman-Wunsch and Hirschberg agree on known alignment scores,
// matrix-chain gives the known 18,000 optimum, centrality matches simple path/cycle values, and
// transitive closure/reduction preserve reachability while dropping redundant edges.
public sealed class W7AlgorithmTests
{
    [Fact]
    public void AlignmentAndMatrixChain_MatchKnownDynamicAnswers()
    {
        Assert.Equal(2, SequenceAlignment.NeedlemanWunsch("AC", "AC"));
        Assert.Equal(-1, SequenceAlignment.NeedlemanWunsch("A", "B"));
        Assert.Equal(-3, SequenceAlignment.NeedlemanWunsch("ABC", ""));
        Assert.Equal(
            SequenceAlignment.NeedlemanWunsch("GATTACA", "GCATGCU"),
            SequenceAlignment.Hirschberg("GATTACA", "GCATGCU"));
        Assert.Equal(18000, SequenceAlignment.MatrixChain([10, 20, 30, 40]));
        Assert.Equal(4, SequenceAlignment.SmithWaterman("GATTACA", "TTAC"));
        Assert.Equal(0, SequenceAlignment.SmithWaterman("ABC", "XYZ"));
        Assert.Equal(3, SequenceAlignment.UnitCostEditDistance("kitten", "sitting"));
        Assert.Equal(2, SequenceAlignment.UnitCostEditDistance("flaw", "lawn"));

        var alignment = SequenceAlignment.HirschbergAlignment("AGTA", "ATA");
        Assert.Equal(2, alignment.Score);
        Assert.Equal(alignment.First.Length, alignment.Second.Length);
        Assert.Equal(4, alignment.First.Length);
        Assert.Equal(SequenceAlignment.NeedlemanWunsch("AGTA", "ATA"), alignment.Score);

        var larger = SequenceAlignment.HirschbergAlignment("GATTACA", "GCATGCU");
        Assert.Equal(SequenceAlignment.NeedlemanWunsch("GATTACA", "GCATGCU"), larger.Score);
        Assert.Equal(larger.First.Length, larger.Second.Length);
    }

    [Fact]
    public void Centrality_MatchesPathAndCycleValues()
    {
        (int First, int Second)[] path = [(0, 1), (1, 2)];
        var betweenness = Centrality.Betweenness(3, path);
        var closeness = Centrality.Closeness(3, path);

        Assert.Equal(0.0, betweenness[0], 9);
        Assert.Equal(1.0, betweenness[1], 9);
        Assert.Equal(0.0, betweenness[2], 9);
        Assert.Equal(1.0 / 3.0, closeness[0], 9);
        Assert.Equal(0.5, closeness[1], 9);
        Assert.Equal(1.0 / 3.0, closeness[2], 9);

        var rank = Centrality.PageRank(3, [(0, 1), (1, 2), (2, 0)], 0.85, 100);
        Assert.Equal(1.0, rank.Sum(), 9);
        Assert.All(rank, value => Assert.Equal(1.0 / 3.0, value, 4));
    }

    [Fact]
    public void ClosureAndReduction_PreserveReachabilityAndDropRedundantEdges()
    {
        (int From, int To)[] edges = [(0, 1), (1, 2), (0, 2)];
        var closure = TransitiveClosure.Closure(3, edges);
        var reduced = TransitiveClosure.Reduction(3, edges);
        var reducedClosure = TransitiveClosure.Closure(3, reduced);

        Assert.True(closure[0, 2]);
        Assert.True(closure[2, 0] == false);
        Assert.Equal(2, reduced.Count);
        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                Assert.Equal(closure[row, column], reducedClosure[row, column]);
            }
        }
    }
}
