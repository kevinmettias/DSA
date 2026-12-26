using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The fold held to its rule over a tree written out by hand - ranges [Lo, Hi] halved at the midpoint
// down to single positions - so no structure's arithmetic stands between the test and the fold:
// children combine left before right, a settled vertex is never entered and nothing below it is
// visited, Enter runs before a vertex's children are offered, and a leaf left unsettled throws.
public sealed class BinaryCutFoldTests
{
    private static readonly Span Whole = new(0, 7);

    [Fact]
    public void Fold_SettlingOnlyLeaves_CombinesEveryLeafLeftToRight()
        => Assert.Equal("01234567", Fold(Whole, cut: null, new List<string>()));

    [Fact]
    public void Fold_SettledVertex_IsNeitherEnteredNorDescendedInto()
    {
        var events = new List<string>();

        var result = Fold(Whole, cut: new Span(4, 7), events);

        Assert.Equal("0123[4-7]", result);
        Assert.DoesNotContain(events, e => e.StartsWith("enter 4-", StringComparison.Ordinal) || e.StartsWith("enter 6-", StringComparison.Ordinal));
        Assert.Equal(["enter 0-7", "enter 0-3", "enter 0-1", "enter 2-3"], events);
    }

    [Fact]
    public void Fold_SettledRoot_ReturnsWithoutEnteringAnything()
    {
        var events = new List<string>();

        Assert.Equal("[0-7]", Fold(Whole, cut: Whole, events));
        Assert.Empty(events);
    }

    [Fact]
    public void Fold_UnsettledLeaf_Throws()
        => Assert.Throws<InvalidOperationException>(
            () => BinaryCutFold.Fold<Span, Halving, NeverSettles, int>(Whole, default, default));

    // A query of the segment tree is this fold with an algebra that settles whatever lies outside the range with nothing.
    [Fact]
    public void Fold_SettlingWhatLiesOutsideARange_IsTheSegmentTreesQuery()
    {
        string[] words = [.. Enumerable.Range(0, 13).Select(place => $"{(char)('a' + place)}")];
        var tree = new SegmentTree<string, Concatenation>(words);

        for (var from = 0; from < words.Length; from++)
        {
            for (var to = from; to < words.Length; to++)
            {
                Assert.Equal(
                    BinaryCutFold.Fold<Span, Halving, WordsWithin, string>(new Span(0, words.Length - 1), default, new WordsWithin(words, new Span(from, to))),
                    tree.Query(from, to));
            }
        }
    }

    private static string Fold(Span root, Span? cut, List<string> events)
        => BinaryCutFold.Fold<Span, Halving, Recording, string>(root, default, new Recording(cut, events));

    private readonly record struct Span(int Lo, int Hi);

    private readonly struct Halving : IBinarySplit<Span>
    {
        public bool TrySplit(Span vertex, out Span left, out Span right)
        {
            var mid = (vertex.Lo + vertex.Hi) / 2;
            left = new Span(vertex.Lo, mid);
            right = new Span(mid + 1, vertex.Hi);

            return vertex.Lo < vertex.Hi;
        }
    }

    // Settles every leaf with its position, and the one cut vertex with its bracketed range.
    private readonly struct Recording(Span? cut, List<string> events) : IBinaryCutAlgebra<Span, string>
    {
        public bool TryCut(Span vertex, out string result)
        {
            if (vertex == cut)
            {
                result = $"[{vertex.Lo}-{vertex.Hi}]";
                return true;
            }

            result = vertex.Lo.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return vertex.Lo == vertex.Hi;
        }

        public void Enter(Span vertex) => events.Add($"enter {vertex.Lo}-{vertex.Hi}");

        public string Combine(Span vertex, string left, string right) => left + right;
    }

    private readonly struct WordsWithin(string[] words, Span range) : IBinaryCutAlgebra<Span, string>
    {
        public bool TryCut(Span vertex, out string result)
        {
            var isOutside = vertex.Hi < range.Lo || vertex.Lo > range.Hi;
            result = isOutside ? string.Empty : words[vertex.Lo];

            return isOutside || vertex.Lo == vertex.Hi;
        }

        public void Enter(Span vertex)
        {
        }

        public string Combine(Span vertex, string left, string right) => left + right;
    }

    private readonly struct NeverSettles : IBinaryCutAlgebra<Span, int>
    {
        public bool TryCut(Span vertex, out int result)
        {
            result = 0;
            return false;
        }

        public void Enter(Span vertex)
        {
        }

        public int Combine(Span vertex, int left, int right) => left + right;
    }
}
