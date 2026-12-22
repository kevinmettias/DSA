using DSAExperimentation.Domain.Mathematics.Relation.Provability;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Provability;

// GL's Kripke decision procedure accepts Löb's axiom and the transitivity axiom □p→□□p, rejects
// reflexivity □p→p on irreflexive frames, and the diagonal lemma has a finite ascending fixed point.
public sealed class ProvabilityLogicTests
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

    [Fact]
    public void DiagonalLemma_HasFiniteFixedPoint()
    {
        var fixedPoint = GlDecision.DiagonalFixedPoint();
        Assert.Equal(1, fixedPoint);
    }
}
