using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

// Hilbert axiom schemas and a checkable A → A proof.
public sealed class HilbertSystemTests
{
    [Fact]
    public void HilbertSystem_ChecksIdentityProofAndRejectsInvalidLine()
    {
        var a = new PropositionalAtom("A");
        var implies = (PropositionalFormula left, PropositionalFormula right) => new PropositionalImplies(left, right);
        var line1 = implies(a, implies(implies(a, a), a));
        var line2 = implies(
            implies(a, implies(implies(a, a), a)),
            implies(implies(a, implies(a, a)), implies(a, a)));
        var line3 = implies(a, implies(a, a));
        var line4 = implies(implies(a, implies(a, a)), implies(a, a));
        var line5 = implies(a, a);

        Assert.True(HilbertSystem.IsAxiom(line1));
        Assert.True(HilbertSystem.IsAxiom(line2));
        Assert.True(HilbertSystem.IsAxiom(line3));

        HilbertLine[] proof =
        [
            new(line1, IsAxiom: true, []),
            new(line2, IsAxiom: true, []),
            new(line3, IsAxiom: true, []),
            new(line4, IsAxiom: false, [1, 0]),
            new(line5, IsAxiom: false, [3, 2]),
        ];
        Assert.True(HilbertSystem.Verify(proof));

        HilbertLine[] invalid =
        [
            new(line1, IsAxiom: true, []),
            new(line4, IsAxiom: false, [0]),
        ];
        Assert.False(HilbertSystem.Verify(invalid));
    }
}
