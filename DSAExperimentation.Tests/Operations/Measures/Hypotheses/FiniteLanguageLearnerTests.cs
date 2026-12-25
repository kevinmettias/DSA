using DSAExperimentation.Operations.Measures.Hypotheses;

namespace DSAExperimentation.Tests.Operations.Measures.Hypotheses;

public sealed class FiniteLanguageLearnerTests
{
    [Fact]
    public void FiniteLanguageLearner_ConvergesFromPositiveData()
    {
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
        Assert.Equal(1, IdentificationInTheLimit.MindChanges(learner.Guesses));
    }
}
