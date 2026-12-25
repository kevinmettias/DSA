using DSAExperimentation.Transitions.VectorFields;

namespace DSAExperimentation.Tests.Transitions.VectorFields;

public sealed class MassActionFieldTests
{
    private static double[] VelocityOf(MassActionField field, params double[] state)
    {
        var velocity = new double[field.Dimension];
        Array.Fill(velocity, double.NaN);
        field.Velocity(0.0, state, velocity);
        return velocity;
    }

    // Two of the first and one of the second make one of the third, at a rate of 3 times the square of the first times the second.
    [Fact]
    public void Velocity_OfAReactionThatTakesTwo_HasTheSquareOfTheAmount() =>
        Assert.Equal([-120.0, -60.0, 60.0], VelocityOf(new(3, [([0, 0, 1], [2], 3.0)]), 2.0, 5.0, 7.0));

    [Fact]
    public void Velocity_OfSomethingThatOnlyHelps_LeavesItAsItIs() =>
        Assert.Equal([0.0, -6.0, 6.0], VelocityOf(new(3, [([0, 1], [0, 2], 1.0)]), 2.0, 3.0, 0.0));

    [Fact]
    public void Velocity_OfSeveralReactions_AddsThemUp() =>
        Assert.Equal([4.0 - 6.0], VelocityOf(new(1, [([], [0], 4.0), ([0], [], 2.0)]), 3.0));

    [Fact]
    public void Construct_ANegativeRate_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new MassActionField(1, [([0], [], -1.0)]));
}
