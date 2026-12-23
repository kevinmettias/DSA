using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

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
}
