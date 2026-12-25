using DSAExperimentation.Domain.Science.Neuroscience;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Neuroscience;

public sealed class LeakyIntegrateAndFireTests
{
    [Fact]
    public void Step_WithoutInput_LetsTheVoltageLeakAway()
    {
        var (voltage, fired) = LeakyIntegrateAndFire.Step(Units.Volt, default, 2.0 * Units.Second, 10.0 * Units.Volt, 0.1 * Units.Second);

        Assert.Equal(Math.Exp(-0.05), voltage / Units.Volt, 12);
        Assert.False(fired);
    }

    [Fact]
    public void Step_OverTheThreshold_FiresAndStartsAgain()
    {
        var (voltage, fired) = LeakyIntegrateAndFire.Step(
            0.95 * Units.Volt, 10.0 * (Units.Volt / Units.Second), Units.Second, Units.Volt, 0.1 * Units.Second);

        Assert.True(fired);
        Assert.Equal(0.0, voltage / Units.Volt);
    }

    // A step that is exact does not depend on how it is cut up.
    [Fact]
    public void Step_InTwoHalves_IsTheWholeStep()
    {
        var (input, leak, never) = (0.3 * (Units.Volt / Units.Second), 2.0 * Units.Second, 100.0 * Units.Volt);

        var whole = LeakyIntegrateAndFire.Step(Units.Volt, input, leak, never, 3.0 * Units.Second).Voltage;
        var half = LeakyIntegrateAndFire.Step(Units.Volt, input, leak, never, 1.5 * Units.Second).Voltage;

        Assert.Equal(whole / Units.Volt, LeakyIntegrateAndFire.Step(half, input, leak, never, 1.5 * Units.Second).Voltage / Units.Volt, 12);
    }
}
