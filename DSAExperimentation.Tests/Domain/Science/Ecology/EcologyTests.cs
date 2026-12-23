using DSAExperimentation.Domain.Science.Ecology;

namespace DSAExperimentation.Tests.Domain.Science.Ecology;

// Ecology and evolution models: logistic growth, Lotka-Volterra and selection.
public sealed class EcologyTests
{
    [Fact]
    public void EcologyModels_ReachEquilibriaAndRespondToSelection()
    {
        Assert.Equal(100.0, EcologyModels.LogisticStep(100.0, 0.5, 100.0, 0.1), 12);
        Assert.True(EcologyModels.LogisticStep(10.0, 0.5, 100.0, 0.1) > 10.0);

        var (prey, predator) = EcologyModels.LotkaVolterraStep(1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 0.1);
        Assert.Equal(1.0, prey, 12);
        Assert.Equal(1.0, predator, 12);
        var grown = EcologyModels.LotkaVolterraStep(2.0, 0.5, 1.0, 0.5, 0.5, 0.2, 0.1);
        Assert.True(grown.Prey > 0.0 && grown.Predator > 0.0);

        Assert.Equal(0.5, EcologyModels.SelectionNextFrequency(0.5, 1.0, 1.0, 1.0), 12);
        Assert.True(EcologyModels.SelectionNextFrequency(0.5, 1.0, 1.0, 0.0) > 0.5);
    }
}
