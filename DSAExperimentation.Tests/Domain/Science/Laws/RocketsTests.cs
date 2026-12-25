using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class RocketsTests
{
    [Fact]
    public void SpeedGained_WithHalfOfTheMassAsFuel_IsTheExhaustSpeedTimesALogarithm()
    {
        var exhaust = Rockets.ExhaustSpeed(300.0 * Units.Second);

        Assert.InRange(Rockets.SpeedGained(exhaust, 2.0 * Units.Kilogram, Units.Kilogram) / Units.MetrePerSecond, 2038.0, 2040.0);
        Assert.Throws<ArgumentException>(() => Rockets.SpeedGained(exhaust, Units.Kilogram, Units.Kilogram));
    }

    // Two stages in a row gain what one gains that loses the same share at once.
    [Fact]
    public void SpeedGained_InTwoSteps_AddsUp()
    {
        var exhaust = Rockets.ExhaustSpeed(300.0 * Units.Second);
        var (full, half, empty) = (6.0 * Units.Kilogram, 3.0 * Units.Kilogram, Units.Kilogram);

        Assert.Equal(
            Rockets.SpeedGained(exhaust, full, empty) / Units.MetrePerSecond,
            (Rockets.SpeedGained(exhaust, full, half) + Rockets.SpeedGained(exhaust, half, empty)) / Units.MetrePerSecond,
            9);
    }

    [Fact]
    public void ThrustToWeight_OfAForceAsLargeAsTheWeight_IsOne() =>
        Assert.Equal(1.0, Rockets.ThrustToWeight(2.0 * 9.80665 * Units.Newton, 2.0 * Units.Kilogram), 12);
}
