using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Folding;

// CheckedFold over a dense universe keeps its memo and recursion path in a DenseVertexMap and a
// DenseVertexSet; the property maps are the only difference, so it must answer as the hashed fold does
// on both sides of the tier's law: a shared, acyclic graph folds with each vertex combined once, and a
// cycle is reported rather than folded.
public sealed class DenseCheckedFoldTests
{
    private const int VertexCount = 30;
    private const long PathsAcrossThirtyRungs = 832_040;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void TryFold_DenseOverASharedAcyclicGraph_AgreesWithTheHashedFold()
    {
        var denseCalls = new CallCount();
        var hashedCalls = new CallCount();

        var denseFolded = CheckedFold.TryFold<Ladder, ArrayVertices<int>, int, ListChildren<int>, PathCount, long>(
            default, Universe, 0, new PathCount(denseCalls), out var dense);
        var hashedFolded = CheckedFold.TryFold<Ladder, int, ListChildren<int>, PathCount, long>(
            default, 0, new PathCount(hashedCalls), out var hashed);

        Assert.True(denseFolded);
        Assert.True(hashedFolded);
        Assert.Equal(PathsAcrossThirtyRungs, dense);
        Assert.Equal(hashed, dense);
        Assert.Equal(VertexCount, denseCalls.Value);
        Assert.Equal(hashedCalls.Value, denseCalls.Value);
    }

    [Fact]
    public void TryFold_DenseOverACycle_ReportsItAsTheHashedFoldDoes()
    {
        var calls = new CallCount();

        Assert.False(CheckedFold.TryFold<Ring, ArrayVertices<int>, int, ListChildren<int>, PathCount, long>(
            default, Universe, 0, new PathCount(calls), out _));
        Assert.False(CheckedFold.TryFold<Ring, int, ListChildren<int>, PathCount, long>(
            default, 0, new PathCount(calls), out _));
    }

    private readonly struct Ladder : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex)
            => new([.. new[] { vertex + 1, vertex + 2 }.Where(next => next < VertexCount)]);
    }

    private readonly struct Ring : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new([(vertex + 1) % VertexCount]);
    }

    private sealed class CallCount
    {
        public int Value { get; set; }
    }

    private readonly struct PathCount(CallCount calls) : IFoldAlgebra<int, long>
    {
        public long Empty => 0;

        public long Combine(int node, ReadOnlySpan<long> children)
        {
            calls.Value++;

            if (children.IsEmpty)
            {
                return 1;
            }

            var total = 0L;
            foreach (var child in children)
            {
                total += child;
            }

            return total;
        }
    }
}
