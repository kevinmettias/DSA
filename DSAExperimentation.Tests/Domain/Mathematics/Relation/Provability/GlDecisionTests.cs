using DSAExperimentation.Domain.Mathematics.Relation;
using DSAExperimentation.Domain.Mathematics.Relation.Provability;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Provability;

// GL's Kripke decision procedure accepts Löb's axiom and the transitivity axiom □p→□□p, and rejects
// reflexivity □p→p on irreflexive frames; its proof search agrees with it on every small formula.
public sealed class GlDecisionTests
{
    private static readonly ModalFormula P = ModalFormula.Atom("p");

    [Fact]
    public void LobAxiom_IsValidInFiniteGlFrames()
    {
        var lob = ModalFormula.Imply(
            ModalFormula.Box(ModalFormula.Imply(ModalFormula.Box(P), P)),
            ModalFormula.Box(P));

        Assert.True(GlDecision.IsValid(lob, 3));
    }

    [Fact]
    public void TransitivityAxiom_IsValid_ButReflexivityIsNot()
    {
        var transitivity = ModalFormula.Imply(P, P);
        var boxedTransitivity = ModalFormula.Imply(
            ModalFormula.Box(P),
            ModalFormula.Box(ModalFormula.Box(P)));
        var reflexivity = ModalFormula.Imply(ModalFormula.Box(P), P);

        Assert.True(GlDecision.IsValid(boxedTransitivity, 3));
        Assert.True(GlDecision.IsValid(transitivity, 1));
        Assert.False(GlDecision.IsValid(reflexivity, 3));
    }

    // With two boxes a failed search for a proof leaves a countermodel of at most five worlds: the first, one for
    // each boxed goal, and one more under each. So on such formulas the two procedures must agree exactly.
    [Fact]
    public void IsTheorem_OnRandomFormulasWithTwoBoxes_MatchesTheFramesOfFiveWorlds()
    {
        var random = new Random(20261224);
        var theorems = 0;

        for (var round = 0; round < 250; round++)
        {
            var boxes = 2;
            var formula = RandomFormula(random, 5, ref boxes);
            var expected = GlDecision.IsValid(formula, 5);

            Assert.Equal(expected, GlDecision.IsTheorem(formula));
            theorems += expected ? 1 : 0;
        }

        Assert.InRange(theorems, 10, 240);
    }

    // □□...□false needs a chain one world longer than its boxes to fail, past any fixed bound on the frame.
    [Fact]
    public void IsTheorem_OfAnIteratedInconsistencyStatement_IsFalseHoweverManyBoxes()
    {
        var formula = ModalFormula.False;

        for (var boxes = 0; boxes < 12; boxes++)
        {
            Assert.False(GlDecision.IsTheorem(formula));
            Assert.True(GlDecision.IsTheorem(ModalFormula.Imply(formula, ModalFormula.Box(formula))));
            formula = ModalFormula.Box(formula);
        }

        Assert.True(GlDecision.IsValid(formula, 3));
    }

    // Eleven atoms on six worlds have 2^66 valuations, a count that wraps round to 4 in a shift.
    [Fact]
    public void IsValid_WithMoreValuationsThanCanBeCounted_IsRefused()
    {
        var formula = Enumerable.Range(0, 11).Select(index => ModalFormula.Atom($"p{index}")).Aggregate(ModalFormula.And);

        Assert.Throws<ArgumentException>(() => GlDecision.IsValid(formula, 6));
    }

    private static ModalFormula RandomFormula(Random random, int depth, ref int boxes)
    {
        if (depth == 0 || random.Next(6) == 0)
        {
            return random.Next(5) == 0 ? ModalFormula.True : P;
        }

        switch (random.Next(boxes > 0 ? 6 : 4))
        {
            case 0:
            case 1:
                return ModalFormula.Not(RandomFormula(random, depth - 1, ref boxes));
            case 2:
                return ModalFormula.And(RandomFormula(random, depth - 1, ref boxes), RandomFormula(random, depth - 1, ref boxes));
            case 3:
                return ModalFormula.Imply(RandomFormula(random, depth - 1, ref boxes), RandomFormula(random, depth - 1, ref boxes));
            default:
                boxes--;
                return ModalFormula.Box(RandomFormula(random, depth - 1, ref boxes));
        }
    }
}
