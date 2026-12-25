using DSAExperimentation.Products.Sequences.Substrings;

namespace DSAExperimentation.Tests.Products.Sequences.Substrings;

public sealed partial class SubstringOccurrenceTests
{
    [Fact]
    public void Empty_IsNoCharactersAtTheStart() =>
        Assert.Equal(new SubstringOccurrence(0, 0), SubstringOccurrence.Empty);
}
