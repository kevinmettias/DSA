using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Properties;

// The sparse set (the review of cc92615f, item 4): over arrays full of garbage it still answers as a set
// model under random adds, removes and clears; its members read in dense order are exactly the model's;
// a clear empties it without touching the arrays; copies share one set; and an array shorter than the
// universe is refused.
public sealed class SparseDenseVertexSetTests
{
    private const int VertexCount = 50;
    private const int Operations = 3000;
    private const int Seed = 2026;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void OverGarbageArrays_AnswersAsASetModel_AndListsExactlyItsMembers()
    {
        var random = new Random(Seed);
        var dense = Enumerable.Range(0, VertexCount).Select(_ => random.Next(-5, VertexCount + 5)).ToArray();
        var sparse = Enumerable.Range(0, VertexCount).Select(_ => random.Next(-5, VertexCount + 5)).ToArray();
        var set = new SparseDenseVertexSet<int, ArrayVertices<int>>(Universe, dense, sparse);
        var model = new HashSet<int>();

        for (var operation = 0; operation < Operations; operation++)
        {
            var vertex = random.Next(VertexCount);

            switch (random.Next(20))
            {
                case 0:
                    set.Clear();
                    model.Clear();
                    break;
                case < 9:
                    Assert.Equal(model.Add(vertex), set.Add(vertex));
                    break;
                case < 15:
                    Assert.Equal(model.Remove(vertex), set.Remove(vertex));
                    break;
                default:
                    Assert.Equal(model.Contains(vertex), set.Contains(vertex));
                    break;
            }

            Assert.Equal(model.Count, set.Count);
        }

        Assert.Equal(model.Order(), Enumerable.Range(0, set.Count).Select(set.MemberAt).Order());
    }

    [Fact]
    public void Clear_EmptiesTheSetWithoutTouchingTheArrays()
    {
        var dense = new int[VertexCount];
        var sparse = new int[VertexCount];
        var set = new SparseDenseVertexSet<int, ArrayVertices<int>>(Universe, dense, sparse);

        foreach (var vertex in new[] { 3, 7, 11 })
        {
            set.Add(vertex);
        }

        var before = (dense.ToArray(), sparse.ToArray());
        set.Clear();

        Assert.Equal(0, set.Count);
        Assert.False(set.Contains(7));
        Assert.Equal(before.Item1, dense);
        Assert.Equal(before.Item2, sparse);
    }

    [Fact]
    public void Copies_ShareOneSet()
    {
        var set = new SparseDenseVertexSet<int, ArrayVertices<int>>(Universe);
        var copy = set;

        set.Add(9);
        copy.Add(4);

        Assert.True(copy.Contains(9));
        Assert.True(set.Contains(4));
        Assert.Equal(2, set.Count);
    }

    [Fact]
    public void AnArrayShorterThanTheUniverse_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new SparseDenseVertexSet<int, ArrayVertices<int>>(Universe, new int[VertexCount], new int[VertexCount - 1]));
}
