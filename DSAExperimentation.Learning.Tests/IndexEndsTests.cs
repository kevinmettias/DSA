using DSAExperimentation.Learning.Index;

namespace DSAExperimentation.Learning.Tests;

// A row's two ends (P1.2): the identities it states, and the refusal of a blank one, so every row
// names both of its ends.
public sealed partial class IndexEndsTests
{
    [Fact]
    public void FromAndTo_AreTheEndsGiven()
    {
        var ends = new IndexEnds("A.B", "C.D");

        Assert.Equal("A.B", ends.From);
        Assert.Equal("C.D", ends.To);
    }

    [Fact]
    public void AnEmptyEnd_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new IndexEnds(" ", "C.D"));
}
