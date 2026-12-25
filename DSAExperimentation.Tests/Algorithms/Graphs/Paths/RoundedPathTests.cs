using System.Numerics;
using DSAExperimentation.Algorithms.Graphs.Paths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Tests.Algorithms.Graphs.Paths.Fixtures;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Values.Numbers;
using DoubleEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, double>;
using LongEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, long>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Paths;

// The closure and the relaxation where extending a path rounds. Both are held to exact distances of the same doubles
// (WeightlessCycles), on input that once broke them: no cycle is negative, and yet the closure's error passed 1e10 and
// the relaxation reported a negative cycle in every graph.
public sealed partial class RoundedPathTests
{
    private const int Seed = 2026;
    private const int GraphCount = 20;
    private const int VertexCount = 20;
    private const int ManyVertices = 40;
    private const int Tenths = 100;
    private const double PerTenth = 10;

    // The condition on cycles holds here, as the exact distances show, and is not enough: the edge must be refused.
    [Fact]
    public void Close_WhereExtendingRounds_RefusesAnEdgeThatImprovesAPath()
    {
        var weights = WeightlessCycles.Weights(new Random(Seed), VertexCount);
        var exact = WeightlessCycles.ExactDistances(weights);
        var matrix = (double[,])weights.Clone();

        Assert.All(Enumerable.Range(0, VertexCount), vertex => Assert.Equal(BigInteger.Zero, exact[vertex, vertex]));
        Assert.All(exact.Cast<BigInteger>(), distance => Assert.InRange(
            WeightlessCycles.Rounded(distance), -WeightlessCycles.Farthest, WeightlessCycles.Farthest));
        Assert.Throws<ArgumentException>(() => AlgebraicPathClosure.Close<FloatingMinPlus<double>, double>(matrix));
        Assert.Equal(weights, matrix);
    }

    // One edge is enough, wherever it stands, and each semiring decides by its own Add what improves a path.
    [Fact]
    public void Close_WhereExtendingRounds_ChecksEveryCell()
    {
        const double none = double.PositiveInfinity;

        Assert.Throws<ArgumentException>(() => AlgebraicPathClosure.Close<FloatingMinPlus<double>, double>(
            new[,] { { 0, 5, none }, { none, 0, 5 }, { none, none, -0.25 } }));
        Assert.Throws<ArgumentException>(() => AlgebraicPathClosure.Close<MaxTimes<double>, double>(
            new[,] { { 1, 0.5 }, { 1.5, 1 } }));
        Assert.Throws<ArgumentException>(() => AlgebraicPathClosure.Close<FloatingMinPlus<double>, double>(
            new[,] { { 0, double.NaN }, { none, 0 } }));
    }

    // An exact semiring keeps the weaker condition: an edge may improve a path as long as no cycle does.
    [Fact]
    public void Close_WhereExtendingIsExact_AcceptsAnEdgeThatImprovesAPath()
    {
        const int none = int.MaxValue;
        var matrix = new[,] { { 0, 4, none }, { none, 0, -2 }, { none, none, 0 } };

        AlgebraicPathClosure.Close<MinPlus<int>, int>(matrix);

        Assert.Equal(2, matrix[0, 2]);
    }

    // The bound: a path has at most n - 1 edges, and each addition is off by at most the unit roundoff of a sum that
    // only grows, so a distance is off by less than n units of itself.
    [Fact]
    public void Close_OverDoublesThatNeverImproveAPath_IsWithinTheRoundingOfOnePath()
    {
        var random = new Random(Seed);
        var weights = new double[ManyVertices, ManyVertices];

        for (var cell = 0; cell < ManyVertices * ManyVertices; cell++)
        {
            var (from, to) = Math.DivRem(cell, ManyVertices);
            weights[from, to] = from == to ? 0 : random.Next(Tenths) / PerTenth;
        }

        var exact = WeightlessCycles.ExactDistances(weights);

        AlgebraicPathClosure.Close<FloatingMinPlus<double>, double>(weights);

        for (var cell = 0; cell < ManyVertices * ManyVertices; cell++)
        {
            var (from, to) = Math.DivRem(cell, ManyVertices);
            var allowed = ManyVertices * RoundingError.Unit<double>() * WeightlessCycles.Rounded(exact[from, to]);
            Assert.InRange(WeightlessCycles.Error(weights[from, to], exact[from, to]), 0, allowed);
        }
    }

    // The relaxation accepts these graphs and finds the distances. What it must not do is prove a negative cycle that is
    // not there. A value is one walk added up from the source: n rounds over n vertices give it at most n² edges, and
    // the sums on the way stay under the farthest distance.
    [Fact]
    public void FromSource_WhereEveryCycleIsWorthNothing_NeverReportsOne()
    {
        const double allowed = VertexCount * VertexCount * WeightlessCycles.Farthest;
        var random = new Random(Seed);
        var outcomes = new List<RelaxationOutcome>();

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var weights = WeightlessCycles.Weights(random, VertexCount);
            var exact = WeightlessCycles.ExactDistances(weights);

            outcomes.Add(Relax(Edges(weights), out var best));

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.True(best.TryGetValue(vertex, out var found));
                Assert.InRange(WeightlessCycles.Error(found, exact[0, vertex]), 0, allowed * RoundingError.Unit<double>());
            }
        }

        Assert.DoesNotContain(RelaxationOutcome.CycleImproves, outcomes);
        Assert.Contains(RelaxationOutcome.Undecided, outcomes);
    }

    [Fact]
    public void FromSource_WithANegativeCycle_IsDecidedOnlyWhereExtendingIsExact()
    {
        Assert.Equal(RelaxationOutcome.Undecided, Relax([[(1.0, 1)], [(-2.0, 0)]], out _));
        Assert.Equal(RelaxationOutcome.CycleImproves, Relax([[(1L, 1)], [(-2L, 0)]], out _));
    }

    [Fact]
    public void FromSource_WithANegativeEdgeAndNoCycle_Settles()
    {
        Assert.Equal(RelaxationOutcome.Settled, Relax([[(4.5, 1)], [(-2.25, 2)], []], out var best));
        Assert.True(best.TryGetValue(2, out var distance));
        Assert.Equal(2.25, distance);
    }

    // The stated limit of Settled: next to 2^60 a double cannot show a gain of 1, so a cycle that gains 1 goes unseen.
    [Fact]
    public void FromSource_ACycleThatGainsLessThanTheRounding_SettlesOverDoubles()
    {
        const long far = 1L << 60;

        Assert.Equal(RelaxationOutcome.Settled, Relax([[((double)far, 1)], [(1.0, 2)], [(-2.0, 1)]], out _));
        Assert.Equal(RelaxationOutcome.CycleImproves, Relax([[(far, 1)], [(1L, 2)], [(-2L, 1)]], out _));
    }

    private static List<(double Weight, int Target)>[] Edges(double[,] weights) =>
        [.. Enumerable.Range(0, weights.GetLength(0)).Select(from => Enumerable.Range(0, weights.GetLength(0))
            .Where(to => to != from).Select(to => (weights[from, to], to)).ToList())];

    private static RelaxationOutcome Relax(
        List<(double Weight, int Target)>[] adjacency, out DenseVertexMap<int, double, ArrayVertices<int>> best) =>
        SemiringRelaxation.FromSource<FloatingMinPlus<double>, DoubleGraph, ArrayVertices<int>, int, DoubleEdges, double>(
            new(adjacency), Universe(adjacency.Length), 0, out best);

    private static RelaxationOutcome Relax(
        List<(long Weight, int Target)>[] adjacency, out DenseVertexMap<int, long, ArrayVertices<int>> best) =>
        SemiringRelaxation.FromSource<MinPlus<long>, LongGraph, ArrayVertices<int>, int, LongEdges, long>(
            new(adjacency), Universe(adjacency.Length), 0, out best);

    private static ArrayVertices<int> Universe(int count) => new([.. Enumerable.Range(0, count)]);

    private readonly struct DoubleGraph(List<(double Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, DoubleEdges, double>
    {
        public DoubleEdges Successors(int vertex) => new(adjacency[vertex]);
    }

    private readonly struct LongGraph(List<(long Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, LongEdges, long>
    {
        public LongEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
