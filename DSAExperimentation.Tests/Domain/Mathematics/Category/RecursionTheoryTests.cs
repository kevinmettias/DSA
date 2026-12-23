using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// Arithmetical hierarchy order, Turing jump chain, Rice's documented law and finite Kolmogorov codes.
public sealed class RecursionTheoryTests
{
    [Fact]
    public void ArithmeticalHierarchy_OrdersTheKnownInclusions()
    {
        Assert.True(ArithmeticalClass.LessThanOrEqual(ArithmeticalClass.Decidable, ArithmeticalClass.Halting));
        Assert.True(ArithmeticalClass.LessThanOrEqual(ArithmeticalClass.Halting, new ArithmeticalClass(ArithmeticalKind.Delta, 2)));
        Assert.False(ArithmeticalClass.LessThanOrEqual(ArithmeticalClass.Halting, new ArithmeticalClass(ArithmeticalKind.Pi, 1)));
        Assert.True(ArithmeticalClass.LessThanOrEqual(ArithmeticalClass.Halting, new ArithmeticalClass(ArithmeticalKind.Pi, 2)));
    }

    [Fact]
    public void TuringDegrees_TheJumpIsMonotone()
    {
        var zero = TuringDegree.Zero;
        Assert.True(TuringDegree.LessThanOrEqual(zero, zero.Jump));
        Assert.True(TuringDegree.LessThanOrEqual(zero.Jump, zero.Jump.Jump));
        Assert.False(TuringDegree.LessThanOrEqual(zero.Jump, zero));
        Assert.Contains("undecidable", RecursionTheorems.Rice, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void KolmogorovComplexity_IsTheShortestProgramLength()
    {
        var machine = new FiniteDescriptionMachine([("0", "a"), ("00", "b"), ("1", "a")]);

        Assert.Equal(1, machine.MinimalDescriptionLength("a"));
        Assert.Equal(2, machine.MinimalDescriptionLength("b"));
        Assert.Null(machine.MinimalDescriptionLength("c"));
    }
}
