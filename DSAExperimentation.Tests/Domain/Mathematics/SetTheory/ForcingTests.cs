using DSAExperimentation.Domain.Mathematics.SetTheory;

namespace DSAExperimentation.Tests.Domain.Mathematics.SetTheory;

// In a Boolean-valued model over two assignments, p ∧ ¬p denotes 0 and p ∨ ¬p denotes Top.
// On the two-condition forcing poset where q strengthens p and only q forces A, p forces ¬¬A,
// neither p nor q forces ¬A, and every condition forces A → A.
public sealed class ForcingTests
{
    private static readonly BooleanFormula P = BooleanFormula.Atom("p");
    private static readonly BooleanFormula A = BooleanFormula.Atom("A");

    [Fact]
    public void BooleanValuedSemantics_MatchesKnownDenotations()
    {
        var model = new BooleanValuedModel(0b11, new Dictionary<string, int> { ["p"] = 0b01 });

        Assert.Equal(0, BooleanValuedSemantics.Evaluate(BooleanFormula.And(P, BooleanFormula.Not(P)), model));
        Assert.Equal(0b11, BooleanValuedSemantics.Evaluate(BooleanFormula.Or(P, BooleanFormula.Not(P)), model));
        Assert.Equal(0b01, BooleanValuedSemantics.Evaluate(P, model));
    }

    [Fact]
    public void ForcingRelation_HoldsOnSmallPoset()
    {
        var poset = new ForcingPoset(2, (1, 0));
        Dictionary<string, Func<int, bool>> atomic = new()
        {
            ["A"] = condition => condition == 1,
        };

        Assert.True(poset.IsPartialOrder());
        Assert.False(ForcingRelation.Forces(A, 0, poset, atomic));
        Assert.True(ForcingRelation.Forces(A, 1, poset, atomic));
        Assert.True(ForcingRelation.Forces(BooleanFormula.Not(BooleanFormula.Not(A)), 0, poset, atomic));
        Assert.False(ForcingRelation.Forces(BooleanFormula.Not(A), 0, poset, atomic));
        Assert.False(ForcingRelation.Forces(BooleanFormula.Not(A), 1, poset, atomic));
        Assert.True(ForcingRelation.Forces(BooleanFormula.Imply(A, A), 0, poset, atomic));
        Assert.True(ForcingRelation.Forces(BooleanFormula.Imply(A, A), 1, poset, atomic));
    }
}
