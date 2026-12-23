using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class KolmogorovComplexityTests
{
    [Fact]
    public void KolmogorovComplexity_IsTheShortestProgramLength()
    {
        var machine = new FiniteDescriptionMachine([("0", "a"), ("00", "b"), ("1", "a")]);

        Assert.Equal(1, machine.MinimalDescriptionLength("a"));
        Assert.Equal(2, machine.MinimalDescriptionLength("b"));
        Assert.Null(machine.MinimalDescriptionLength("c"));
    }
}
