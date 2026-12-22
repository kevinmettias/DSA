using DSAExperimentation.Domain.Mathematics.Relation;
using DSAExperimentation.Domain.Mathematics.Relation.Institution;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Institution;

// The atomic propositional institution satisfies the satisfaction condition for every morphism,
// sentence and model: translating "A" along A↦B then reducing a model equals reducing then
// checking "A"; composition of signature morphisms composes translations.
public sealed class InstitutionTests
{
    [Fact]
    public void SatisfactionCondition_HoldsOnSmallModel()
    {
        var source = new PropositionalSignature(["A", "C"]);
        var target = new PropositionalSignature(["B", "C"]);
        var morphism = new PropositionalMorphism(
            source,
            target,
            new Dictionary<string, string> { ["A"] = "B", ["C"] = "C" });
        var targetModel = new PropositionalModel(new HashSet<string> { "B" });
        var reduced = PropositionalInstitution.Reduce(morphism, targetModel);
        var translated = PropositionalInstitution.Translate(morphism, "A");

        Assert.Equal("B", translated);
        Assert.True(PropositionalInstitution.Satisfies(target, targetModel, translated));
        Assert.True(PropositionalInstitution.Satisfies(source, reduced, "A"));
        Assert.False(PropositionalInstitution.Satisfies(source, reduced, "C"));
        Assert.Equal(
            PropositionalInstitution.Satisfies(target, targetModel, PropositionalInstitution.Translate(morphism, "A")),
            PropositionalInstitution.Satisfies(source, PropositionalInstitution.Reduce(morphism, targetModel), "A"));
    }

    [Fact]
    public void SignatureMorphisms_ComposeTranslations()
    {
        var first = new PropositionalSignature(["A"]);
        var middle = new PropositionalSignature(["B"]);
        var last = new PropositionalSignature(["C"]);
        var left = new PropositionalMorphism(first, middle, new Dictionary<string, string> { ["A"] = "B" });
        var right = new PropositionalMorphism(middle, last, new Dictionary<string, string> { ["B"] = "C" });
        var composite = PropositionalSignatureCategory.Compose(right, left);

        Assert.Equal("C", PropositionalInstitution.Translate(composite, "A"));
        Assert.Equal(
            PropositionalInstitution.Translate(composite, "A"),
            PropositionalInstitution.Translate(right, PropositionalInstitution.Translate(left, "A")));
    }
}
