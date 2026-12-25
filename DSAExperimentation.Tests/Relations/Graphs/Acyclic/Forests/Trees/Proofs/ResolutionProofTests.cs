using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

public sealed class ResolutionProofTests
{
    [Fact]
    public void ResolutionProof_VerifiesUnsatRefutationAndRejectsBadStep()
    {
        int[][] clauses = [[1, 2], [-1], [-2]];
        ResolutionStep[] valid =
        [
            new ResolutionStep(0, 1, [2]),
            new ResolutionStep(3, 2, []),
        ];

        Assert.True(ResolutionProof.Verify(clauses, valid));
        Assert.False(ResolutionProof.Verify(clauses, [new ResolutionStep(0, 1, [1])]));
    }

    // Resolving {1, 2} with {-1, -2} on 1 gives {2, -2}: a clause that is always true, and a correct step.
    [Fact]
    public void Verify_AStepWhoseResolventIsATautology_IsAStep()
    {
        int[][] clauses = [[1], [-1], [1, 2], [-1, -2]];

        Assert.True(ResolutionProof.Verify(clauses, [new ResolutionStep(2, 3, [2, -2]), new ResolutionStep(0, 1, [])]));
    }

    [Fact]
    public void Verify_AZeroLiteral_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => ResolutionProof.Verify([[0]], [new ResolutionStep(0, 0, [])]));
        Assert.Throws<ArgumentException>(() => ResolutionProof.Verify([[1], [-1]], [new ResolutionStep(0, 1, [0])]));
    }
}
