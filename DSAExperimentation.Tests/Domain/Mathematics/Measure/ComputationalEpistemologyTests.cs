using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class ComputationalEpistemologyTests
{
    [Fact]
    public void FiniteIdentification_ConvergesWithMindChangeCount()
    {
        var learner = new FiniteIdentification(
        [
            [true, true, true],
            [true, false, false],
        ]);

        learner.Observe(0, true);
        Assert.Equal(0, learner.CurrentGuess);
        Assert.Equal(2, learner.VersionSpaceSize);
        learner.Observe(1, false);
        Assert.Equal(1, learner.CurrentGuess);
        Assert.Equal(1, learner.MindChanges);
        Assert.True(learner.IdentifiedInTheLimit);
    }

    [Fact]
    public void SolomonoffPredictor_PrefersShortPeriodicPrograms()
    {
        var predictor = new FiniteSolomonoffPredictor(maxPeriod: 3);

        Assert.True(predictor.PredictNextBit([false, true, false, true, false]));
        Assert.False(predictor.PredictNextBit([false, false, false]));
        var posterior = predictor.Posterior([false, true, false, true]);
        Assert.True(posterior.Zero > 0.99);
    }

    [Fact]
    public void NoFreeLunch_EveryDeterministicLearnerAveragesHalfAccuracy()
    {
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(_ => true, 3), 12);
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(labels => labels[0], 3), 12);
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(labels => labels.Count > 1 && labels[1], 4), 12);
    }
}
