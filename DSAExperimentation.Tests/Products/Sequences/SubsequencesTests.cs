using DSAExperimentation.Products.Sequences;

namespace DSAExperimentation.Tests.Products.Sequences;

public sealed class SubsequencesTests
{
    [Fact]
    public void Of_ThreeItems_ListsEveryChoiceInTheOrderOfItsBits() =>
        Assert.Equal(["", "a", "b", "ab", "c", "ac", "bc", "abc"], Subsequences.Of(["a", "b", "c"]).Select(chosen => string.Concat(chosen)));

    [Fact]
    public void Of_NoItems_IsTheEmptyChoiceAlone() => Assert.Empty(Assert.Single(Subsequences.Of(Array.Empty<int>())));

    [Fact]
    public void Of_MoreItemsThanANumberCanChoose_IsRefused() =>
        Assert.Throws<ArgumentException>(() => Subsequences.Of<int>([.. Enumerable.Range(0, 31)]));
}
