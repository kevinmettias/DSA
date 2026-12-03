namespace DSAExperimentation.Benchmarks.Tests;

// The hash a workload fingerprint is stated in (ARCHITECTURE 21.5): FNV-1a written out, so two
// processes agree on it, and every token length-prefixed, so a text is never confused with the same
// characters split across two.
public sealed partial class WorkloadHashTests
{
    private const string OffsetBasis = "cbf29ce484222325";

    [Fact]
    public void Text_AFreshHash_IsTheFnvOffsetBasis() => Assert.Equal(OffsetBasis, new WorkloadHash().Text);

    [Fact]
    public void Text_TheSameTokens_IsEqual()
    {
        var first = new WorkloadHash();
        var second = new WorkloadHash();
        first.Add("ab");
        first.Add(1);
        second.Add("ab");
        second.Add(1);

        Assert.Equal(first.Text, second.Text);
    }

    [Fact]
    public void Text_TokenBoundariesMatter()
    {
        var joined = new WorkloadHash();
        var split = new WorkloadHash();
        joined.Add("ab");
        split.Add("a");
        split.Add('b');

        Assert.NotEqual(joined.Text, split.Text);
    }

    [Fact]
    public void Add_AnyToken_ChangesTheText()
    {
        var hash = new WorkloadHash();
        var before = hash.Text;
        hash.Add('c');

        Assert.NotEqual(before, hash.Text);
    }
}
