using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

// Kripke modal semantics: box/diamond forcing, validity of the distribution axiom and failure of
// transitivity on a non-transitive frame.
public sealed class KripkeSemanticsTests
{
    [Fact]
    public void ModalOperators_ForceBoxAndDiamondOnASmallFrame()
    {
        var model = new KripkeModel(
            [[1], []],
            (state, name) => name == "p" && state == 1);

        var box = new ModalBox(new ModalAtom("p"));
        var diamond = new ModalDiamond(new ModalAtom("p"));

        Assert.True(model.Forces(0, box));
        Assert.True(model.Forces(1, box));
        Assert.True(model.Forces(0, diamond));
        Assert.False(model.Forces(1, diamond));
        Assert.True(model.IsValid(KripkeSemantics.DistributionAxiom()));
    }

    [Fact]
    public void NonTransitiveFrame_FalsifiesFour()
    {
        var model = new KripkeModel(
            [[1, 2], [3], [4], [], []],
            (state, name) => name == "p" && state is 1 or 2 or 3);
        var p = new ModalAtom("p");
        var four = new ModalImplies(new ModalBox(p), new ModalBox(new ModalBox(p)));

        Assert.False(model.IsValid(four));
        Assert.False(model.Forces(0, four));
    }

    [Fact]
    public void KripkeValidity_EnumeratesSmallFramesAndRejectsNonReflexiveT()
    {
        Assert.True(KripkeValidity.IsValidOnAllSmallFrames(KripkeSemantics.DistributionAxiom(), 2));
        var p = new ModalAtom("p");
        Assert.False(KripkeValidity.IsValidOnAllSmallFrames(
            new ModalImplies(new ModalBox(p), p), 1));
    }

    // A frame with two successors where p differs refutes the first conjunct; the others are tautologies that
    // only add atoms, and with 16 of them the valuations no longer fit an int.
    [Fact]
    public void IsValidOnAllSmallFrames_WithSixteenAtoms_StillFindsTheCountermodel()
    {
        var first = new ModalAtom("p0");
        ModalFormula formula = new ModalImplies(new ModalDiamond(first), new ModalBox(first));

        for (var index = 1; index < 16; index++)
        {
            var atom = new ModalAtom($"p{index}");
            formula = new ModalAnd(formula, new ModalImplies(atom, atom));
        }

        Assert.False(KripkeValidity.IsValidOnAllSmallFrames(formula));
    }
}
