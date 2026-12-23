using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class InductiveInferenceTests
{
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
}
