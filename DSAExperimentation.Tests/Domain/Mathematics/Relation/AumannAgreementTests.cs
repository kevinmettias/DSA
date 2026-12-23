using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class AumannAgreementTests
{
    [Fact]
    public void Aumann_PosteriorsAreCommonKnowledgeAndAgreeInTheCommonComponent()
    {
        double[] prior = [0.5, 0.5];
        int[][] partitions = [[0, 0], [0, 0]];
        bool[] eventWorlds = [true, false];

        var posteriors = AumannAgreement.Posteriors(prior, partitions, eventWorlds);

        Assert.True(AumannAgreement.PosteriorsAreCommonKnowledge(posteriors, partitions, 0));
        Assert.True(AumannAgreement.PosteriorIsKnown(posteriors[0], partitions[0], 0));
        Assert.Equal(0.5, posteriors[0][0], 12);
        Assert.Equal(posteriors[0][0], posteriors[1][0], 12);
        Assert.Equal([0, 1], AumannAgreement.CommonKnowledgeComponent(partitions, 0));
    }
}
