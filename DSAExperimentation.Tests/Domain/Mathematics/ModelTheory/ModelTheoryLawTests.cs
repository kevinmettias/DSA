using DSAExperimentation.Domain.Mathematics.ModelTheory;

namespace DSAExperimentation.Tests.Domain.Mathematics.ModelTheory;

// A two-element structure with R={(0,1)} satisfies ∃x∃y R(x,y) but not ∀x∃y R(x,y); a conjunction
// requires both conjuncts; and Presburger quantifier elimination decides ∃x 2x=4 true and 2x=3 false.
public sealed class ModelTheoryLawTests
{
    private static FiniteStructure EdgeStructure()
    {
        var structure = new FiniteStructure([0, 1]);
        structure.Add("R", 0, 1);
        return structure;
    }

    [Fact]
    public void FiniteStructure_SatisfiesKnownExistentialAndFailsUniversal()
    {
        var structure = EdgeStructure();
        ISatisfaction satisfaction = new FiniteModelSatisfaction();
        IFormula existsEdge = new ExistsFormula(
            "x",
            new ExistsFormula("y", new RelationFormula("R", "x", "y")));
        IFormula everyHasEdge = new ForAllFormula(
            "x",
            new ExistsFormula("y", new RelationFormula("R", "x", "y")));

        Assert.True(satisfaction.Satisfies(structure, existsEdge, new Dictionary<string, int>()));
        Assert.False(satisfaction.Satisfies(structure, everyHasEdge, new Dictionary<string, int>()));
    }

    [Fact]
    public void ConjunctionAndNegation_ComputeTruth()
    {
        var structure = EdgeStructure();
        ISatisfaction satisfaction = new FiniteModelSatisfaction();
        IFormula formula = new AndFormula(
            new ExistsFormula("x", new ExistsFormula("y", new RelationFormula("R", "x", "y"))),
            new NotFormula(new ExistsFormula("x", new RelationFormula("R", "x", "x"))));

        Assert.True(satisfaction.Satisfies(structure, formula, new Dictionary<string, int>()));
    }

    [Fact]
    public void PresburgerQuantifierElimination_DecidesSmallSentences()
    {
        Assert.True(PresburgerElimination.ExistsSolution(2, 4));
        Assert.False(PresburgerElimination.ExistsSolution(2, 3));
        Assert.True(PresburgerElimination.ExistsSolution(0, 0));
        Assert.False(PresburgerElimination.ExistsSolution(0, 1));
    }

    [Fact]
    public void FiniteSignature_NamesItsRelations()
    {
        ISignature signature = new FiniteSignature("R", "S");

        Assert.Equal(["R", "S"], signature.RelationNames);
    }
}
