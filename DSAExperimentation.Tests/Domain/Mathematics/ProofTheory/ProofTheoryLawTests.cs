using DSAExperimentation.Domain.Mathematics.ProofTheory;

namespace DSAExperimentation.Tests.Domain.Mathematics.ProofTheory;

// The implication-identity system accepts a valid cut proof and rejects a malformed one; cut
// elimination turns A⊢A and A,B⊢B into a cut-free A,B⊢B proof; and the checker rejects an identity
// with a mismatched antecedent.
public sealed class ProofTheoryLawTests
{
    private static readonly ImplicationProofSystem System = new();

    [Fact]
    public void ValidProofTree_IsAccepted_AndInvalidProofRejected()
    {
        var valid = ValidCutProof();
        Assert.True(ProofChecker.Check(System, valid));

        var invalid = new ProofNode(
            "identity",
            new Sequent(["A"], "B"),
            []);
        Assert.False(ProofChecker.Check(System, invalid));

        var malformedCut = new ProofNode(
            "cut",
            new Sequent(["A", "B"], "B"),
            [
                new ProofNode("identity", new Sequent(["A"], "A"), []),
                new ProofNode("identity", new Sequent(["B"], "B"), []),
            ]);
        Assert.False(ProofChecker.Check(System, malformedCut));
    }

    [Fact]
    public void CutElimination_ProducesCutFreeProofOfSameSequent()
    {
        var withCut = ValidCutProof();
        Assert.True(ProofChecker.ContainsCut(withCut));

        var cutFree = ProofChecker.EliminateCuts(withCut);
        Assert.False(ProofChecker.ContainsCut(cutFree));
        Assert.True(ProofChecker.Check(System, cutFree));
        Assert.True(((Sequent)withCut.Conclusion).SameAs(cutFree.Conclusion));
        Assert.Equal(["A", "B"], cutFree.Conclusion.Antecedents);
        Assert.Equal("B", cutFree.Conclusion.Consequent);
    }

    private static IProof ValidCutProof()
    {
        var left = new ProofNode("identity", new Sequent(["A"], "A"), []);
        var right = new ProofNode(
            "weakening",
            new Sequent(["A", "B"], "B"),
            [new ProofNode("identity", new Sequent(["B"], "B"), [])]);
        return new ProofNode(
            "cut",
            new Sequent(["A", "B"], "B"),
            [left, right]);
    }
}
