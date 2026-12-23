using DSAExperimentation.Domain.Computing.Layout;

namespace DSAExperimentation.Tests.Domain.Computing.Layout;

// CSS specificity as a lexicographic total order over the four selector counts.
public sealed class CssSpecificityTests
{
    [Fact]
    public void Specificity_OrdersLexicographically()
    {
        var oneClass = new CssSpecificity(0, 0, 1, 0);
        var manyTypes = new CssSpecificity(0, 0, 0, 5);
        var oneId = new CssSpecificity(0, 1, 0, 0);
        var inline = CssSpecificity.InlineStyle;

        Assert.True(CssSpecificity.LessThanOrEqual(manyTypes, oneClass));
        Assert.False(CssSpecificity.LessThanOrEqual(oneClass, manyTypes));
        Assert.True(CssSpecificity.LessThanOrEqual(oneClass, oneId));
        Assert.False(CssSpecificity.LessThanOrEqual(oneId, oneClass));
        Assert.True(CssSpecificity.LessThanOrEqual(oneId, inline));
        Assert.False(CssSpecificity.LessThanOrEqual(inline, oneId));
        Assert.True(CssSpecificity.LessThanOrEqual(oneClass, oneClass));
        Assert.False(CssSpecificity.LessThanOrEqual(CssSpecificity.Class, CssSpecificity.Type));
        Assert.Equal(new CssSpecificity(0, 0, 0, 1), CssSpecificity.Type);
    }
}
