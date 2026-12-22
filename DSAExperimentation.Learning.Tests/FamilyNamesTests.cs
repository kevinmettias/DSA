using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// A family's file-name element (ARCHITECTURE 21.7, P1.6): its ConceptFamily name in kebab-case, one
// spelling shared by the definition's source and Markdown and by every generated study page.
public sealed partial class FamilyNamesTests
{
    [Fact]
    public void KebabCase_NamesEveryFamilyInLowerCaseWordsJoinedByHyphens() =>
        Assert.Equal(
            [
                "frontier-exploration",
                "dependency-evaluation",
                "boundary-maintenance",
                "incremental-aggregation",
                "candidate-dominance",
                "equivalence-relations",
                "constraint-satisfaction",
                "prefix-and-suffix-indexing",
                "recursive-decomposition",
                "state-space-optimization",
                "adversarial-search",
                "sequence-scanning",
                "ordering-and-selection",
                "structured-data-manipulation",
                "numeric-and-randomized-computation",
                "simulation-and-text",
            ],
            Enum.GetValues<ConceptFamily>().Select(FamilyNames.KebabCase));
}
