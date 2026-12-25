using DSAExperimentation.Operations.Measures.Hypotheses;

namespace DSAExperimentation.Tests.Operations.Measures.Hypotheses;

public sealed class FiniteIdentificationTests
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
}
