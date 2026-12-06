using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.SubstringIndexes;

public sealed partial class SubstringOccurrenceTests
{
    [Fact]
    public void Empty_IsNoCharactersAtTheStart() =>
        Assert.Equal(new SubstringOccurrence(0, 0), SubstringOccurrence.Empty);
}
