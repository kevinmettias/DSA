using DSAExperimentation.Operations.Measures.Estimation;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

public sealed class SolomonoffPredictionTests
{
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
    public void FiniteUniversalSemimeasure_SumsFiniteProgramPackageBelowOne()
    {
        Assert.Equal(0.5, FiniteUniversalSemimeasure.ProgramWeight(string.Empty), 12);
        Assert.Equal(0.125, FiniteUniversalSemimeasure.ProgramWeight("0"), 12);
        Assert.Equal(31.0 / 32.0, FiniteUniversalSemimeasure.SumUpToLength(4), 12);
        Assert.Throws<ArgumentException>(() => FiniteUniversalSemimeasure.ProgramWeight("012"));
    }
}
