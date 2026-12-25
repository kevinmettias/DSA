using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

public sealed class ProofCheckerTests
{
    private static readonly BooleanFormula A = BooleanFormula.Atom("A");
    private static readonly BooleanFormula B = BooleanFormula.Atom("B");

    [Fact]
    public void Check_AProofOfTheExcludedMiddle_IsAccepted()
    {
        var either = BooleanFormula.Or(A, BooleanFormula.Not(A));
        var identity = new SequentProof(SequentRule.Identity, A, new([A], [A]));
        var negation = new SequentProof(SequentRule.RightNot, BooleanFormula.Not(A), new([], [A, BooleanFormula.Not(A)]), identity);

        Assert.True(ProofChecker.Check(new(SequentRule.RightOr, either, new([], [either]), negation)));
        Assert.False(ProofChecker.Check(new(SequentRule.RightOr, either, new([], [A]), negation)));
        Assert.False(ProofChecker.Check(new(SequentRule.LeftOr, either, new([], [either]), negation)));
    }

    [Fact]
    public void Check_ATreeWithAWrongStep_IsRejected()
    {
        var identity = new SequentProof(SequentRule.Identity, A, new([A], [A]));
        var both = BooleanFormula.And(A, B);

        Assert.True(ProofChecker.Check(identity));
        Assert.False(ProofChecker.Check(new(SequentRule.Identity, A, new([A], [B]))));
        Assert.False(ProofChecker.Check(new(SequentRule.Identity, A, new([A], [A]), identity)));

        // A conjunction needs a proof of each part, and both have to be right.
        var second = new SequentProof(SequentRule.Identity, B, new([B], [B]));
        Assert.True(ProofChecker.Check(new(SequentRule.RightAnd, both, new([A, B], [both]), identity, second)));
        Assert.False(ProofChecker.Check(new(SequentRule.RightAnd, both, new([A, B], [both]), identity)));
        Assert.False(ProofChecker.Check(new(SequentRule.RightAnd, both, new([A, B], [both]), second, identity)));
        Assert.False(ProofChecker.Check(new(SequentRule.RightAnd, both, new([A], [both]), identity, second)));
        Assert.False(ProofChecker.Check(new(SequentRule.LeftAnd, A, new([A], [A]), identity)));
    }

    [Fact]
    public void Check_ACut_NeedsTheFormulaOnBothSides()
    {
        var proving = new SequentProof(SequentRule.Identity, A, new([A], [A]));
        var using_ = new SequentProof(SequentRule.Identity, B, new([A, B], [B]));

        Assert.True(ProofChecker.Check(new(SequentRule.Cut, A, new([A, B], [B]), proving, using_)));
        Assert.False(ProofChecker.Check(new(SequentRule.Cut, B, new([A], [B]), proving, using_)));
        Assert.True(ProofChecker.ContainsCut(new(SequentRule.Cut, A, new([A, B], [B]), proving, using_)));
        Assert.False(ProofChecker.ContainsCut(using_));
    }
}
