using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// The file's kind column (P1.2): ARCHITECTURE 21.4 spells each of the twelve kinds as lowercase
// words, derived from the enum's member names rather than kept as a second table.
public sealed partial class RelationshipKindTextTests
{
    [Fact]
    public void Of_SpellsEveryKindAsSectionsWords() =>
        Assert.Equal(
            [
                "refines",
                "composes",
                "implements",
                "represents",
                "reduces to",
                "requires",
                "eliminates",
                "alternative to",
                "uses",
                "benchmarked against",
                "equivalent to",
                "dual of",
                "states",
            ],
            Enum.GetValues<RelationshipKind>().Select(RelationshipKindText.Of));
}
