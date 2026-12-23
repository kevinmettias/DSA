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
    public void InductiveInferenceCriteria_DistinguishExBcFinAndLearnFromPositiveData()
    {
        Assert.True(InductiveInferenceCriteria.Satisfies(
            [0, 1, 1, 1], new HashSet<int> { 1 }, InferenceCriterion.Ex, stabilizationStart: 1));
        Assert.False(InductiveInferenceCriteria.Satisfies(
            [0, 1, 2, 1], new HashSet<int> { 1, 2 }, InferenceCriterion.Ex, stabilizationStart: 1));
        Assert.True(InductiveInferenceCriteria.Satisfies(
            [0, 1, 2, 1], new HashSet<int> { 1, 2 }, InferenceCriterion.Bc, stabilizationStart: 1));
        Assert.True(InductiveInferenceCriteria.Satisfies(
            [0, 1, 2, 1], new HashSet<int> { 1, 2 }, InferenceCriterion.Fin, maximumMindChanges: 3));
        Assert.Equal(3, InductiveInferenceCriteria.MindChanges([0, 1, 2, 1]));

        var learner = new FiniteLanguageLearner(
        [
            new HashSet<string> { "a", "b" },
            new HashSet<string> { "a", "b", "c" },
            new HashSet<string> { "b" },
        ]);
        learner.Observe("a");
        learner.Observe("b");
        learner.Observe("c");
        Assert.Equal([0, 0, 1], learner.Guesses);
        Assert.Equal(1, InductiveInferenceCriteria.MindChanges(learner.Guesses));
    }

    [Fact]
    public void FiniteUniversalSemimeasure_SumsFiniteProgramPackageBelowOne()
    {
        Assert.Equal(0.5, FiniteUniversalSemimeasure.ProgramWeight(string.Empty), 12);
        Assert.Equal(0.125, FiniteUniversalSemimeasure.ProgramWeight("0"), 12);
        Assert.Equal(31.0 / 32.0, FiniteUniversalSemimeasure.SumUpToLength(4), 12);
        Assert.Throws<ArgumentException>(() => FiniteUniversalSemimeasure.ProgramWeight("012"));
    }

    [Fact]
    public void NoFreeLunch_EveryDeterministicLearnerAveragesHalfAccuracy()
    {
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(_ => true, 3), 12);
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(labels => labels[0], 3), 12);
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(labels => labels.Count > 1 && labels[1], 4), 12);
    }
}
