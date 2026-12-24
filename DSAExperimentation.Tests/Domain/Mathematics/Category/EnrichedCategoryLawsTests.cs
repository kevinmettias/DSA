using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// Two functions of finite sets are the same when they take the same values, whoever wrote them, and a law check
// has to refuse an enriched category whose identity is no identity.
public sealed class EnrichedCategoryLawsTests
{
    [Fact]
    public void SatisfiesLaws_ForTheFiniteSetExample_HoldsWithTheDefaultEquality()
        => Assert.True(EnrichedCategoryLaws.SatisfiesLaws<FiniteSetEnrichedCategory, FiniteSetCategory, int, FiniteFunction, int>([0, 1]));

    // Composition is "and" on {0, 1}, so picking 0 as the identity sends every morphism to 0.
    [Fact]
    public void SatisfiesLaws_WithAnIdentityThatIsNotNeutral_Fails()
        => Assert.False(EnrichedCategoryLaws.SatisfiesLaws<WrongIdentity, FiniteSetCategory, int, FiniteFunction, int>([0, 1]));

    [Fact]
    public void FiniteFunctions_AreEqualWhenTheirValuesAre()
    {
        var doubled = new FiniteFunction(3, 6, value => 2 * value);
        var sum = new FiniteFunction(3, 6, value => value + value);

        Assert.Equal(doubled, sum);
        Assert.Equal(doubled.GetHashCode(), sum.GetHashCode());
        Assert.NotEqual(doubled, new FiniteFunction(3, 7, value => 2 * value));
        Assert.NotEqual(doubled, new FiniteFunction(3, 6, value => value));
    }

    private readonly struct WrongIdentity : IEnrichedCategory<FiniteSetCategory, int, FiniteFunction, int>
    {
        public static int Hom(int source, int target) => FiniteSetEnrichedCategory.Hom(source, target);

        public static FiniteFunction IdentityMorphism(int value) => new(1, 2, _ => 0);

        public static FiniteFunction ComposeMorphism(int source, int middle, int target) =>
            FiniteSetEnrichedCategory.ComposeMorphism(source, middle, target);
    }
}
