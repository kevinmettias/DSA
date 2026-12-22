using DSAExperimentation.DataStructures.Associative.Bitwise;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// W6 first slice: rank/select bit vector matches naive counts, wavelet-tree range counts match a
// dense baseline, rope concatenation/slicing preserves text, and hypergraph incidence tracks
// arbitrary vertex sets.
public sealed class W6StructuresTests
{
    [Fact]
    public void RankSelectBitVector_MatchesNaiveCounts()
    {
        bool[] bits = [true, false, true, true, false, false, true];
        var vector = new RankSelectBitVector(bits);

        Assert.Equal(3, vector.Rank1(4));
        Assert.Equal(0, vector.Select1(1));
        Assert.Equal(2, vector.Select1(2));
        Assert.Equal(3, vector.Select1(3));
        Assert.Equal(6, vector.Select1(4));
        Assert.Equal(-1, vector.Select1(5));
    }

    [Fact]
    public void WaveletTree_CountsLessThanMatchDenseBaseline()
    {
        int[] values = [3, 1, 4, 1, 5, 9, 2, 6];
        var tree = new WaveletTree(values, 0, 10);

        for (var left = 0; left < values.Length; left++)
        {
            for (var right = left + 1; right <= values.Length; right++)
            {
                for (var upper = 0; upper <= 10; upper++)
                {
                    var expected = values[left..right].Count(value => value < upper);
                    Assert.Equal(expected, tree.CountLessThan(left, right, upper));
                }
            }
        }
    }

    [Fact]
    public void Rope_ConcatSliceAndCharAccessMatchText()
    {
        var left = Rope.From("hello ");
        var right = Rope.From("world");
        var rope = Rope.Concat(left, right);

        Assert.Equal("hello world", rope.ToString());
        Assert.Equal(11, rope.Length);
        Assert.Equal('w', rope.CharAt(6));
        Assert.Equal("lo wo", rope.Slice(3, 5).ToString());
        Assert.Equal(string.Empty, Rope.Empty.ToString());
    }

    [Fact]
    public void Hypergraph_TracksIncidentEdges()
    {
        var graph = new Hypergraph<string>();
        var first = graph.AddEdge(["a", "b", "c"]);
        var second = graph.AddEdge(["b", "d"]);

        Assert.Equal(2, graph.EdgeCount);
        Assert.Equal(4, graph.VertexCount);
        Assert.Equal([first, second], graph.IncidentEdges("b"));
        Assert.Equal([first], graph.IncidentEdges("c"));
    }
}
