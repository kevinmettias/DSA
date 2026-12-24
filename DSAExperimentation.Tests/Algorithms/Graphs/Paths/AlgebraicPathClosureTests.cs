using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Algebra.ExtendedReal;
using DSAExperimentation.Algorithms.Graphs.Paths;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Paths;

// One closure, three path problems, each held to an independent reference on random small graphs: over
// or-and the closure is reachability by search, over max-min the widest path by enumerating every simple
// path, over min-plus the shortest path by Bellman-Ford relaxation.
public sealed class AlgebraicPathClosureTests
{
    private const int VertexCount = 7;
    private const int GraphCount = 40;
    private const int EdgePercent = 25;
    private const int Percent = 100;
    private const int MaxWeight = 9;
    private const int Seed = 2026;

    [Fact]
    public void Close_OverOrAnd_IsReachability()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var edges = RandomEdges(random);
            var matrix = Matrix<BooleanSemiring, bool>(edges, (_, _) => true);

            AlgebraicPathClosure.Close<BooleanSemiring, bool>(matrix);

            for (var from = 0; from < VertexCount; from++)
            {
                var reached = Reachable(edges, from);
                for (var to = 0; to < VertexCount; to++)
                {
                    Assert.Equal(reached.Contains(to), matrix[from, to]);
                }
            }
        }
    }

    [Fact]
    public void Close_OverMaxMin_IsTheWidestPath()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var edges = RandomEdges(random);
            var matrix = Matrix<MaxMin<int>, int>(edges, (from, to) => edges[(from, to)]);

            AlgebraicPathClosure.Close<MaxMin<int>, int>(matrix);

            for (var from = 0; from < VertexCount; from++)
            {
                for (var to = 0; to < VertexCount; to++)
                {
                    Assert.Equal(WidestBySimplePaths(edges, from, to), matrix[from, to]);
                }
            }
        }
    }

    [Fact]
    public void Close_OverMinPlus_IsTheShortestPath()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var edges = RandomEdges(random);
            var matrix = Matrix<MinPlus<int>, int>(edges, (from, to) => edges[(from, to)]);

            AlgebraicPathClosure.Close<MinPlus<int>, int>(matrix);

            for (var from = 0; from < VertexCount; from++)
            {
                var reference = BellmanFord(edges, from);
                for (var to = 0; to < VertexCount; to++)
                {
                    Assert.Equal(reference[to], matrix[from, to]);
                }
            }
        }
    }

    // The checked realization closes to the same shortest paths wherever no sum leaves the type: on these
    // small weights it and the saturating one agree everywhere.
    [Fact]
    public void Close_OverCheckedMinPlus_AgreesWithMinPlusWhereSumsFit()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var edges = RandomEdges(random);
            var saturating = Matrix<MinPlus<int>, int>(edges, (from, to) => edges[(from, to)]);
            var checkedMatrix = Matrix<CheckedMinPlus<int>, int>(edges, (from, to) => edges[(from, to)]);

            AlgebraicPathClosure.Close<MinPlus<int>, int>(saturating);
            AlgebraicPathClosure.Close<CheckedMinPlus<int>, int>(checkedMatrix);

            Assert.Equal(saturating, checkedMatrix);
        }
    }

    // A path whose length the type cannot hold: the saturating closure reads it as unreachable, the
    // checked closure refuses it.
    [Fact]
    public void Close_OverCheckedMinPlus_RefusesAPathTooLongForTheType()
    {
        var saturating = Chain(MinPlus<int>.Zero);
        AlgebraicPathClosure.Close<MinPlus<int>, int>(saturating);

        Assert.Equal(MinPlus<int>.Zero, saturating[0, 2]);
        Assert.Throws<OverflowException>(() => AlgebraicPathClosure.Close<CheckedMinPlus<int>, int>(Chain(CheckedMinPlus<int>.Zero)));
    }

    // Three vertices in a line, 0 to 1 at one less than the maximum and 1 to 2 at ten.
    private static int[,] Chain(int unreachable) => new[,]
    {
        { 0, int.MaxValue - 1, unreachable },
        { unreachable, 0, 10 },
        { unreachable, unreachable, 0 },
    };

    // The floating realization closes to the shortest paths, and every unreached pair holds its one
    // zero, positive infinity.
    [Fact]
    public void Close_OverFloatingMinPlus_IsTheShortestPath()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var edges = RandomEdges(random);
            var matrix = Matrix<FloatingMinPlus<double>, double>(edges, (from, to) => edges[(from, to)]);

            AlgebraicPathClosure.Close<FloatingMinPlus<double>, double>(matrix);

            for (var from = 0; from < VertexCount; from++)
            {
                var reference = BellmanFord(edges, from);
                for (var to = 0; to < VertexCount; to++)
                {
                    var expected = reference[to] == int.MaxValue ? FloatingMinPlus<double>.Zero : reference[to];
                    Assert.Equal(expected, matrix[from, to]);
                }
            }
        }
    }

    // A path whose length overflows the type reads as unreachable: the cell keeps the floating
    // realization's one zero. (Under MinPlus over double the closure's Add keeps the seeded MaxValue
    // over the infinite sum, so its second infinity shows only in a search that seeds nothing:
    // SemiringPathSearchTests.)
    [Fact]
    public void Close_OverFloatingMinPlus_AnOverflowingPathIsItsOneZero()
    {
        var floating = new[,]
        {
            { 0, 1e308, FloatingMinPlus<double>.Zero },
            { FloatingMinPlus<double>.Zero, 0, 1e308 },
            { FloatingMinPlus<double>.Zero, FloatingMinPlus<double>.Zero, 0 },
        };

        AlgebraicPathClosure.Close<FloatingMinPlus<double>, double>(floating);

        Assert.Equal(FloatingMinPlus<double>.Zero, floating[0, 2]);
        Assert.Equal(1e308, floating[0, 1]);
    }

    // The exact realization closes to the shortest paths, its +∞ standing for every unreached pair.
    [Fact]
    public void Close_OverExtendedMinPlus_IsTheShortestPath()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var edges = RandomEdges(random);
            var matrix = Matrix<ExtendedMinPlus<int>, AffinelyExtendedReal<int>>(edges, (from, to) => new(edges[(from, to)]));

            AlgebraicPathClosure.Close<ExtendedMinPlus<int>, AffinelyExtendedReal<int>>(matrix);

            for (var from = 0; from < VertexCount; from++)
            {
                var reference = BellmanFord(edges, from);
                for (var to = 0; to < VertexCount; to++)
                {
                    var expected = reference[to] == int.MaxValue ? ExtendedMinPlus<int>.Zero : new(reference[to]);
                    Assert.Equal(expected, matrix[from, to]);
                }
            }
        }
    }

    // A path exactly as long as the type's maximum: the exact closure keeps it, the saturating one reads
    // it as unreachable and the checked one refuses it.
    [Fact]
    public void Close_OverExtendedMinPlus_KeepsAPathAsLongAsTheTypesMaximum()
    {
        var unreachable = ExtendedMinPlus<int>.Zero;
        var exact = new[,]
        {
            { new(0), new(int.MaxValue - 10), unreachable },
            { unreachable, new(0), new AffinelyExtendedReal<int>(10) },
            { unreachable, unreachable, new(0) },
        };
        var saturating = MaximumChain(MinPlus<int>.Zero);

        AlgebraicPathClosure.Close<ExtendedMinPlus<int>, AffinelyExtendedReal<int>>(exact);
        AlgebraicPathClosure.Close<MinPlus<int>, int>(saturating);

        Assert.Equal(new AffinelyExtendedReal<int>(int.MaxValue), exact[0, 2]);
        Assert.Equal(MinPlus<int>.Zero, saturating[0, 2]);
        Assert.Throws<OverflowException>(() => AlgebraicPathClosure.Close<CheckedMinPlus<int>, int>(MaximumChain(CheckedMinPlus<int>.Zero)));
    }

    // Three vertices in a line whose path is exactly the maximum: 0 to 1 at ten less, 1 to 2 at ten.
    private static int[,] MaximumChain(int unreachable) => new[,]
    {
        { 0, int.MaxValue - 10, unreachable },
        { unreachable, 0, 10 },
        { unreachable, unreachable, 0 },
    };

    [Fact]
    public void Close_NonSquareMatrix_Throws()
        => Assert.Throws<ArgumentException>(() => AlgebraicPathClosure.Close<BooleanSemiring, bool>(new bool[2, 3]));

    private static Element[,] Matrix<TSemiring, Element>(Dictionary<(int, int), int> edges, Func<int, int, Element> value)
        where TSemiring : struct, IIdempotentSemiring<Element>
    {
        var matrix = new Element[VertexCount, VertexCount];

        for (var from = 0; from < VertexCount; from++)
        {
            for (var to = 0; to < VertexCount; to++)
            {
                matrix[from, to] = from == to ? TSemiring.One : edges.ContainsKey((from, to)) ? value(from, to) : TSemiring.Zero;
            }
        }

        return matrix;
    }

    private static Dictionary<(int From, int To), int> RandomEdges(Random random)
    {
        var edges = new Dictionary<(int From, int To), int>();

        for (var from = 0; from < VertexCount; from++)
        {
            for (var to = 0; to < VertexCount; to++)
            {
                if (from != to && random.Next(Percent) < EdgePercent)
                {
                    edges[(from, to)] = random.Next(1, MaxWeight + 1);
                }
            }
        }

        return edges;
    }

    private static HashSet<int> Reachable(Dictionary<(int From, int To), int> edges, int from)
    {
        var reached = new HashSet<int> { from };
        var pending = new Stack<int>([from]);

        while (pending.TryPop(out var vertex))
        {
            foreach (var ((source, target), _) in edges)
            {
                if (source == vertex && reached.Add(target))
                {
                    pending.Push(target);
                }
            }
        }

        return reached;
    }

    // The widest capacity over every simple path; the empty path's is unlimited, no path's is MinValue.
    private static int WidestBySimplePaths(Dictionary<(int From, int To), int> edges, int from, int to)
    {
        if (from == to)
        {
            return int.MaxValue;
        }

        var best = int.MinValue;
        var onPath = new HashSet<int> { from };

        void Extend(int vertex, int capacity)
        {
            foreach (var ((source, target), weight) in edges)
            {
                if (source != vertex || onPath.Contains(target))
                {
                    continue;
                }

                var through = Math.Min(capacity, weight);
                if (target == to)
                {
                    best = Math.Max(best, through);
                    continue;
                }

                onPath.Add(target);
                Extend(target, through);
                onPath.Remove(target);
            }
        }

        Extend(from, int.MaxValue);
        return best;
    }

    private static int[] BellmanFord(Dictionary<(int From, int To), int> edges, int from)
    {
        var distance = Enumerable.Repeat(int.MaxValue, VertexCount).ToArray();
        distance[from] = 0;

        for (var round = 0; round < VertexCount; round++)
        {
            foreach (var ((source, target), weight) in edges)
            {
                if (distance[source] != int.MaxValue && distance[source] + weight < distance[target])
                {
                    distance[target] = distance[source] + weight;
                }
            }
        }

        return distance;
    }
}
