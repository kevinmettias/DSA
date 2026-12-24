using DSAExperimentation.Learning.Corpus.Grading;

namespace DSAExperimentation.Learning.Tests.Corpus.Grading;

public sealed class StatedLawTests
{
    private static readonly Dictionary<string, long> Values = new(StringComparer.Ordinal) { ["a"] = 2, ["b"] = 3, ["c1"] = 7 };

    [Theory]
    [InlineData("c1 = 1 + a*b", true)]
    [InlineData("c1=(1+a)*b", false)]
    [InlineData("b - a - 1 = 0", true)]
    [InlineData("b - (a - 1) = 2", true)]
    [InlineData("-a * -b = c1 - 1", true)]
    [InlineData("a - b = -(1)", true)]
    [InlineData("4000000000 * 4000000000 * a = 32000000000000000000", true)]
    public void ALaw_IsTriedOnQuantities(string law, bool isTrue) => Assert.Equal(isTrue, StatedLaw.Parse(law).HoldsFor(Values));

    [Theory]
    [InlineData("")]
    [InlineData("a + b")]
    [InlineData("a = b = c1")]
    [InlineData("a = ")]
    [InlineData("a = (b")]
    [InlineData("a = b)")]
    [InlineData("a = 2 b")]
    [InlineData("a = b / 2")]
    [InlineData("a * = b")]
    public void WhatIsNoEquation_IsRefused(string text) => Assert.Throws<FormatException>(() => StatedLaw.Parse(text));

    [Fact]
    public void ALaw_NamesItsQuantities() => Assert.Equal(["a", "c1"], StatedLaw.Parse("a*a + c1 = 3").Names.Order(StringComparer.Ordinal));

    [Theory]
    [InlineData("c1 = 1 + a*b", true)]
    [InlineData("c1 = c1", false)]
    [InlineData("a + 1 = b", false)]
    [InlineData("(c1 - 7) * (c1 - 8) = 0", false)]
    [InlineData("(c1 - 7) * (c1 - 6) = 0", false)]
    [InlineData("(c1 - 7) * (c1 - 10) = 0", false)]
    [InlineData("c1 = 8", false)]
    public void ALaw_SettlesAQuantityWhenNoOtherValueFits(string law, bool settles) =>
        Assert.Equal(settles, StatedLaw.Parse(law).Settles("c1", Values));
}
