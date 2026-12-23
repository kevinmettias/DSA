using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class FormalEpistemologyTests
{
    [Fact]
    public void BayesianConditioning_NormalizesLikelihoodWeightedPrior()
    {
        var posterior = BayesianEpistemology.Condition([0.4, 0.6], [0.5, 1.0]);

        Assert.Equal(0.2 / 0.8, posterior[0], 12);
        Assert.Equal(0.6 / 0.8, posterior[1], 12);
        Assert.Equal(1, posterior.Sum(), 12);
    }

    [Fact]
    public void AgmContraction_RemovesAnEntailedBelief()
    {
        int[] ranks = [0, 0, 1];
        bool[] formula = [true, true, false];
        Assert.True(AgmBeliefRevision.Entails(ranks, formula));

        var contracted = AgmBeliefRevision.Contract(ranks, formula);
        Assert.False(AgmBeliefRevision.Entails(contracted, formula));
        Assert.Contains(2, AgmBeliefRevision.BeliefWorlds(contracted));
    }

    [Fact]
    public void AgmLexicographicRevision_PlacesAllEvidenceWorldsFirst()
    {
        var revised = AgmBeliefRevision.LexicographicRevise([2, 0, 1], [true, false, true]);

        Assert.Equal([1, 2, 0], revised);
        Assert.Equal([2], AgmBeliefRevision.BeliefWorlds(revised));
    }

    [Fact]
    public void ModelSelection_PenalizesParametersAndRewardsLikelihood()
    {
        Assert.Equal(22, ModelSelection.Akaike(1, -10), 12);
        Assert.Equal(Math.Log(10) + 20, ModelSelection.Bayesian(1, 10, -10), 12);
        Assert.True(ModelSelection.Akaike(1, -10) < ModelSelection.Akaike(3, -10));
    }

    [Fact]
    public void ConfirmationMeasures_ComputePosteriorDifferenceAndLikelihoodRatio()
    {
        Assert.Equal(0.8, ConfirmationMeasures.Posterior(0.5, 0.8, 0.2), 12);
        Assert.Equal(0.3, ConfirmationMeasures.Difference(0.5, 0.8, 0.2), 12);
        Assert.Equal(Math.Log(4), ConfirmationMeasures.LogLikelihoodRatio(0.8, 0.2), 12);
    }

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

    [Fact]
    public void DutchBook_DetectsIncoherentComplementPricesAndAcceptsCoherent()
    {
        bool[][] events =
        [
            [true, false],
            [false, true],
        ];

        Assert.True(DutchBook.HasSureLoss(events, [0.6, 0.6]));
        Assert.False(DutchBook.HasSureLoss(events, [0.3, 0.7]));
    }

    [Fact]
    public void EpistemicLogic_EvaluatesS5KnowledgeAndCommonKnowledge()
    {
        bool[][] s5 =
        [
            [true, true, false],
            [true, true, false],
            [false, false, true],
        ];
        bool[] proposition = [true, true, false];

        Assert.True(EpistemicLogic.IsS5(s5));
        Assert.True(EpistemicLogic.Knows(s5, proposition, 0));
        Assert.True(EpistemicLogic.CommonKnowledge(s5, proposition, 0));
        Assert.False(EpistemicLogic.Knows(s5, proposition, 2));
        Assert.False(EpistemicLogic.CommonKnowledge(s5, proposition, 2));
    }
}
