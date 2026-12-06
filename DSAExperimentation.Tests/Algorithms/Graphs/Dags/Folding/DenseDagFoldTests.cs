using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Dags.Folding;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.Tests.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Dags.Folding;

// DagFold over a dense universe memoizes into a DenseVertexMap instead of a dictionary; the property
// map is the only difference, so the result and the number of Combine calls must match the hashed
// fold. A ladder (i -> i + 1, i -> i + 2) shares nearly every vertex: the number of paths from 0 to the
// last rung is a Fibonacci number, reached only if each vertex is combined once and recalled after.
public sealed class DenseDagFoldTests
{
    private const int Rungs = 40;
    private const long PathsAcrossFortyRungs = 102_334_155;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, Rungs)]);

    [Fact]
    public void Fold_OverADenseUniverse_CountsTheLaddersPathsCombiningEachRungOnce()
    {
        var calls = new CallCount();

        var paths = DagFold.Fold<Ladder, ArrayVertices<int>, int, ListChildren<int>, PathCount, long>(
            default, Universe, 0, new PathCount(calls));

        Assert.Equal(PathsAcrossFortyRungs, paths);
        Assert.Equal(Rungs, calls.Value);
    }

    [Fact]
    public void Fold_OverADenseUniverse_AgreesWithTheHashedFold()
    {
        var denseCalls = new CallCount();
        var hashedCalls = new CallCount();

        var dense = DagFold.Fold<Ladder, ArrayVertices<int>, int, ListChildren<int>, PathCount, long>(
            default, Universe, 0, new PathCount(denseCalls));
        var hashed = DagFold.Fold<Ladder, int, ListChildren<int>, PathCount, long>(default, 0, new PathCount(hashedCalls));

        Assert.Equal(hashed, dense);
        Assert.Equal(hashedCalls.Value, denseCalls.Value);
    }

    private readonly struct Ladder : IDagSuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex)
            => new([.. new[] { vertex + 1, vertex + 2 }.Where(next => next < Rungs)]);
    }

    private sealed class CallCount
    {
        public int Value { get; set; }
    }

    // Paths from a rung to the last one: one at the last rung, otherwise the sum over its successors.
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
