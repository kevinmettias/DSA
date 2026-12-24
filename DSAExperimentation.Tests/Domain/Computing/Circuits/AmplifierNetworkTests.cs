using DSAExperimentation.Domain.Computing.Circuits;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Computing.Circuits;

// Each expected value is the gain that the textbooks derive for the circuit by hand.
public sealed class AmplifierNetworkTests
{
    private const int Ground = 0;
    private const int Input = 1;

    [Fact]
    public void TheInvertingAmplifier_HasTheRatioOfItsResistors()
    {
        var voltages = AmplifierNetwork.Voltages(
            4, [(Input, 2, 1.0 / 1000.0), (2, 3, 1.0 / 4700.0)], Held(0.5), [(Ground, 2, 3)]);

        AssertClose(-4.7 * 0.5, voltages[3]);
        AssertClose(0.0, voltages[2]);
    }

    [Fact]
    public void TheAmplifierThatDoesNotInvert_AddsOneToTheRatio() => AssertClose(
        (1.0 + (4700.0 / 1000.0)) * 0.5,
        AmplifierNetwork.Voltages(4, [(Ground, 2, 1.0 / 1000.0), (2, 3, 1.0 / 4700.0)], Held(0.5), [(Input, 2, 3)])[3]);

    // A divider that is loaded sags; behind a follower it does not.
    [Fact]
    public void AFollower_CarriesTheLoad()
    {
        (int, int, Complex)[] divider = [(Input, 2, 1.0), (2, Ground, 1.0)];

        AssertClose(1.0 / 3.0, AmplifierNetwork.Voltages(3, [.. divider, (2, Ground, 1.0)], Held(1.0), [])[2]);
        AssertClose(0.5, AmplifierNetwork.Voltages(4, [.. divider, (3, Ground, 1.0)], Held(1.0), [(2, 3, 3)])[3]);
    }

    [Fact]
    public void TheDifferenceAmplifier_IgnoresWhatBothInputsShare()
    {
        var held = new Dictionary<int, Complex> { [Ground] = 0.0, [1] = 5.0, [2] = 5.25 };
        var voltages = AmplifierNetwork.Voltages(
            6, [(1, 3, 1.0), (3, 5, 0.1), (2, 4, 1.0), (4, Ground, 0.1)], held, [(4, 3, 5)]);

        AssertClose(10.0 * 0.25, voltages[5]);
    }

    [Fact]
    public void ACapacitorAsFeedback_Integrates()
    {
        const double Frequency = 300.0;
        var voltages = AmplifierNetwork.Voltages(
            4, [(Input, 2, 1.0 / 1e4), (2, 3, new Complex(0.0, Frequency * 1e-7))], Held(1.0), [(Ground, 2, 3)]);

        // −1/(iωRC) = i/(ωRC)
        AssertClose(new Complex(0.0, 1.0 / (Frequency * 1e4 * 1e-7)), voltages[3]);
    }

    // The Sallen-Key low-pass filter with a follower: 1/(1 + s·C2·(R1 + R2) + s²·R1·R2·C1·C2).
    [Theory]
    [InlineData(100.0)]
    [InlineData(1000.0)]
    [InlineData(20000.0)]
    public void TheSallenKeyFilter_HasItsTransferFunction(double frequency)
    {
        const double FirstResistor = 8200.0;
        const double SecondResistor = 12000.0;
        const double FirstCapacitor = 2.2e-8;
        const double SecondCapacitor = 4.7e-9;
        var s = new Complex(0.0, frequency);
        var voltages = AmplifierNetwork.Voltages(
            5,
            [
                (Input, 2, 1.0 / FirstResistor), (2, 3, 1.0 / SecondResistor),
                (2, 4, s * FirstCapacitor), (3, Ground, s * SecondCapacitor),
            ],
            Held(1.0), [(3, 4, 4)]);
        var linear = s * (SecondCapacitor * (FirstResistor + SecondResistor));
        var square = s * s * (FirstResistor * SecondResistor * FirstCapacitor * SecondCapacitor);

        AssertClose(1.0 / (1.0 + linear + square), voltages[4]);
    }

    // Two amplifiers in a row: a gain of −3, then one of −2.
    [Fact]
    public void TwoStages_MultiplyTheirGains() => AssertClose(
        6.0,
        AmplifierNetwork.Voltages(
            6, [(Input, 2, 3.0), (2, 3, 1.0), (3, 4, 2.0), (4, 5, 1.0)], Held(1.0), [(Ground, 2, 3), (Ground, 4, 5)])[5]);

    [Fact]
    public void WithoutFeedback_TheVoltagesAreNotDetermined()
    {
        Assert.Throws<InvalidOperationException>(
            () => AmplifierNetwork.Voltages(4, [(Input, 2, 1.0), (2, Ground, 1.0)], Held(1.0), [(Ground, 2, 3)]));
        Assert.Throws<ArgumentException>(
            () => AmplifierNetwork.Voltages(4, [(Input, 2, 1.0), (2, 3, 1.0)], Held(1.0), [(Ground, 2, 3), (2, Ground, 3)]));
    }

    private static Dictionary<int, Complex> Held(double voltage) => new() { [Ground] = 0.0, [Input] = voltage };

    private static void AssertClose(Complex expected, Complex actual) =>
        Assert.True((expected - actual).Magnitude <= 1e-9 * Math.Max(1.0, expected.Magnitude), $"{actual} is not {expected}");
}
