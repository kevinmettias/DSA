using Microsoft.CodeAnalysis.CSharp;

namespace DSAExperimentation.Tests.Architecture;

// A computation is in the library once. Where one is written out a second time on purpose, the two files are listed here
// with the reason.
public sealed class CopiedLoopsTests
{
    private const string Summing = "for (var place = from; place <= to; place++) { total = Add(total, values[place]); } ";

    private static readonly Dictionary<(string One, string Other), string> Intended = new()
    {
        [("RowPrefixSums", "RowRangeQueries")] = RowsReason,
        [("RowFenwickTrees", "RowRangeQueries")] = RowsReason,
        [("RowFenwickTrees", "RowPrefixSums")] = RowsReason,
        [("DancingLinks", "DancingLinks")] = "Cover and Uncover walk a column in opposite directions, each with its row's step written into it for speed.",
        [("PooledCountedBitTrie", "PooledCountedBitTrie")] = "One walk down a value's path only looks, the other takes one off every count on its way.",
    };

    private const string RowsReason = "The rows' type is fixed, so that a query calls it directly and not through a contract.";

    [Fact]
    public void TheLibrary_HasNoLoopTwice()
    {
        var copies = CopiedLoops.In(RepositoryCompilation.Framework.SyntaxTrees.Where(tree => File.Exists(tree.FilePath)));

        Assert.Equal(string.Empty, string.Join(Environment.NewLine, copies.Where(copy => !Intended.ContainsKey(copy.Files))));
        Assert.All(Intended.Keys, files => Assert.Contains(copies, copy => copy.Files == files));
    }

    [Fact]
    public void In_ALoopUnderOtherNames_IsACopy() =>
        AssertCopies(1, Summing, "for (var i = first; i <= last; i++) { sum = Plus(sum, items[i]); } ");

    [Fact]
    public void In_ALoopThatComparesTheOtherWay_IsNoCopy() =>
        AssertCopies(0, Summing, "for (var place = to; place >= from; place--) { if (values[place] > total) { total = values[place]; } } ");

    [Fact]
    public void In_AShortLoop_IsNoCopy() =>
        AssertCopies(0, "foreach (var value in values) { Take(value); } ", "foreach (var item in items) { Take(item); } ");

    // The outer loop has every token of the inner one, but is not a second copy of it.
    [Fact]
    public void In_ALoopAroundAnother_IsNoCopy() => AssertCopies(0, $"while (Next()) {{ {Summing} }} ");

    private static void AssertCopies(int count, params string[] loops)
    {
        var trees = loops.Select((loop, place) => CSharpSyntaxTree.ParseText($"class C{place} {{ void M() {{ {loop} }} }}", path: $"C{place}.cs"));

        Assert.Equal(count, CopiedLoops.In(trees).Count);
    }
}
