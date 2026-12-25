using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.ComplexNumbers;
using DSAExperimentation.Values.Quantities;
using static DSAExperimentation.Domain.Science.Quantities.Units;
using Circuit = DSAExperimentation.Domain.Science.Laws.FlowNetwork<
    DSAExperimentation.Domain.Science.Quantities.Voltage, DSAExperimentation.Domain.Science.Quantities.Conductance,
    DSAExperimentation.Domain.Science.Quantities.Current, DSAExperimentation.Values.Numbers.ComplexNumbers.Complex,
    DSAExperimentation.Transformations.LinearMaps.Elimination.ComplexElimination>;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

// One network as a wall, as pipes, as springs and as circuits. Each expected value is what the textbooks derive by hand.
public sealed class FlowNetworkTests
{
    private const int Ground = 0;
    private const int Input = 1;

    // 10 m² of brick, 20 cm thick, behind 10 cm of wool. The brick conducts 30 W for each kelvin and the wool 4.
    [Fact]
    public void AWall_BetweenAWarmRoomAndColdAir_IsWarmBehindTheWool()
    {
        var area = 10.0 * SquareMetre;
        var perMetre = Watt / Kelvin / Metre;
        var wall = new FlowNetwork<Temperature, ThermalConductance, Power, double, RealElimination>(
            3, [(0, 1, 0.6 * perMetre * (area / (0.2 * Metre))), (1, 2, 0.04 * perMetre * (area / (0.1 * Metre)))]);
        var temperatures = wall.Potentials(new Dictionary<int, Quantity<Temperature, double>> { [0] = Celsius.At(20.0), [2] = Celsius.At(-5.0) });
        var loss = 25.0 / ((1.0 / 30.0) + (1.0 / 4.0));

        Assert.Equal(20.0 - (loss / 30.0), Celsius.Read(temperatures[1]), 9);
        Assert.All(wall.Flows(temperatures), flow => Assert.Equal(loss, flow / Watt, 9));
    }

    // Two equal pipes side by side and then a third let through two thirds of what one does.
    [Fact]
    public void Pipes_SideBySideAndThenOne_ShareThePressure()
    {
        var pipe = MovingFluids.PipeConductance(Centimetre, 10.0 * Metre, 1e-3 * (Pascal * Second));
        var pipes = new FlowNetwork<Pressure, HydraulicConductance, VolumeFlow, double, RealElimination>(3, [(0, 1, pipe), (0, 1, pipe), (1, 2, pipe)]);
        var pressures = pipes.Potentials(new Dictionary<int, Quantity<Pressure, double>> { [0] = 300.0 * Pascal, [2] = 0.0 * Pascal });

        Assert.Equal(200.0, pressures[1] / Pascal, 9);
        Assert.Equal(2.0 / 3.0, pipes.Supplies(pressures)[0] / (pipe * (300.0 * Pascal)), 12);
    }

    // The force passes through both rods, so their stretches add up as the inverses of their stiffnesses do.
    [Fact]
    public void Rods_OneAfterAnother_StretchByTheSum()
    {
        var thick = ElasticBodies.RodStiffness(2e11 * Pascal, 4e-4 * SquareMetre, Metre);
        var thin = ElasticBodies.RodStiffness(2e11 * Pascal, 1e-4 * SquareMetre, Metre);
        var load = 1e4 * Newton;
        var rods = new FlowNetwork<Length, Stiffness, Force, double, RealElimination>(3, [(0, 1, thick), (1, 2, thin)]);
        var places = rods.Potentials(
            new Dictionary<int, Quantity<Length, double>> { [0] = 0.0 * Metre }, new Dictionary<int, Quantity<Force, double>> { [2] = load });

        Assert.Equal(1.0, places[2] / ((load / thick) + (load / thin)), 12);
        Assert.Equal(-1.0, rods.Supplies(places)[0] / load, 12);
    }

    // The instrument is between the middles of two dividers, and shows nothing when both divide alike.
    [Theory]
    [InlineData(6.0, true)]
    [InlineData(7.0, false)]
    public void TheWheatstoneBridge_WithEqualRatios_CarriesNothingAcross(double last, bool balanced)
    {
        var bridge = new FlowNetwork<Voltage, Conductance, Current, double, RealElimination>(
            4, [(Input, 2, 1.0 / Ohm), (2, Ground, 1.0 / (2.0 * Ohm)), (Input, 3, 1.0 / (3.0 * Ohm)), (3, Ground, 1.0 / (last * Ohm)), (2, 3, 1.0 / Ohm)]);
        var voltages = bridge.Potentials(new Dictionary<int, Quantity<Voltage, double>> { [Ground] = 0.0 * Volt, [Input] = 9.0 * Volt });

        Assert.Equal(balanced, Math.Abs(bridge.Flows(voltages)[4] / Ampere) < 1e-12);
    }

    [Fact]
    public void ANetwork_WhoseFlowIsNotTheProduct_IsNoType() => Assert.Throws<ArgumentException>(() =>
        typeof(FlowNetwork<,,,,>).MakeGenericType(typeof(Voltage), typeof(ThermalConductance), typeof(Current), typeof(double), typeof(RealElimination)));

    [Fact]
    public void TheInvertingAmplifier_HasTheRatioOfItsResistors()
    {
        var voltages = Voltages(4, [(Input, 2, 1.0 / 1000.0), (2, 3, 1.0 / 4700.0)], 0.5, [(Ground, 2, 3)]);

        AssertClose(-4.7 * 0.5, voltages[3]);
        AssertClose(0.0, voltages[2]);
    }

    [Fact]
    public void TheAmplifierThatDoesNotInvert_AddsOneToTheRatio() => AssertClose(
        (1.0 + (4700.0 / 1000.0)) * 0.5, Voltages(4, [(Ground, 2, 1.0 / 1000.0), (2, 3, 1.0 / 4700.0)], 0.5, [(Input, 2, 3)])[3]);

    // A divider that is loaded sags; behind a follower it does not.
    [Fact]
    public void AFollower_CarriesTheLoad()
    {
        (int, int, Complex)[] divider = [(Input, 2, 1.0), (2, Ground, 1.0)];

        AssertClose(1.0 / 3.0, Voltages(3, [.. divider, (2, Ground, 1.0)], 1.0, [])[2]);
        AssertClose(0.5, Voltages(4, [.. divider, (3, Ground, 1.0)], 1.0, [(2, 3, 3)])[3]);
    }

    [Fact]
    public void TheDifferenceAmplifier_IgnoresWhatBothInputsShare()
    {
        var circuit = new Circuit(6, Siemens([(1, 3, 1.0), (3, 5, 0.1), (2, 4, 1.0), (4, Ground, 0.1)]));
        var voltages = circuit.Potentials(
            new Dictionary<int, Quantity<Voltage, Complex>> { [Ground] = new(0.0), [1] = new(5.0), [2] = new(5.25) }, amplifiers: [(4, 3, 5)]);

        AssertClose(10.0 * 0.25, voltages[5].Value);
    }

    // At the rate 1/(RC) the capacitor passes as much as the resistor, and the voltage is down by √2.
    [Fact]
    public void TheLowPass_AtItsCorner_IsDownByTheRootOfTwo()
    {
        var (resistance, capacitance) = (1000.0 * Ohm, 1e-6 * Farad);
        var corner = 1.0 / resistance / capacitance;
        var voltages = Voltages(
            3, [(Input, 2, (1.0 / resistance).Value), (2, Ground, new Complex(0.0, (capacitance * corner).Value))], 1.0, []);

        Assert.Equal(1.0 / Math.Sqrt(2.0), voltages[2].Magnitude, 12);
    }

    [Fact]
    public void ACapacitorAsFeedback_Integrates()
    {
        const double Rate = 300.0;
        var voltages = Voltages(4, [(Input, 2, 1.0 / 1e4), (2, 3, new Complex(0.0, Rate * 1e-7))], 1.0, [(Ground, 2, 3)]);

        // −1/(iωRC) = i/(ωRC)
        AssertClose(new Complex(0.0, 1.0 / (Rate * 1e4 * 1e-7)), voltages[3]);
    }

    // The Sallen-Key low-pass filter with a follower: 1/(1 + s·C2·(R1 + R2) + s²·R1·R2·C1·C2).
    [Theory]
    [InlineData(100.0)]
    [InlineData(1000.0)]
    [InlineData(20000.0)]
    public void TheSallenKeyFilter_HasItsTransferFunction(double rate)
    {
        const double FirstResistor = 8200.0;
        const double SecondResistor = 12000.0;
        const double FirstCapacitor = 2.2e-8;
        const double SecondCapacitor = 4.7e-9;
        var s = new Complex(0.0, rate);
        var voltages = Voltages(
            5,
            [
                (Input, 2, 1.0 / FirstResistor), (2, 3, 1.0 / SecondResistor),
                (2, 4, s * FirstCapacitor), (3, Ground, s * SecondCapacitor),
            ],
            1.0, [(3, 4, 4)]);
        var linear = s * (SecondCapacitor * (FirstResistor + SecondResistor));
        var square = s * s * (FirstResistor * SecondResistor * FirstCapacitor * SecondCapacitor);

        AssertClose(1.0 / (1.0 + linear + square), voltages[4]);
    }

    // Two amplifiers in a row: a gain of −3, then one of −2.
    [Fact]
    public void TwoStages_MultiplyTheirGains() => AssertClose(
        6.0, Voltages(6, [(Input, 2, 3.0), (2, 3, 1.0), (3, 4, 2.0), (4, 5, 1.0)], 1.0, [(Ground, 2, 3), (Ground, 4, 5)])[5]);

    [Fact]
    public void WithoutFeedback_TheVoltagesAreNotDetermined()
    {
        Assert.Throws<InvalidOperationException>(() => Voltages(4, [(Input, 2, 1.0), (2, Ground, 1.0)], 1.0, [(Ground, 2, 3)]));
        Assert.Throws<ArgumentException>(() => Voltages(4, [(Input, 2, 1.0), (2, 3, 1.0)], 1.0, [(Ground, 2, 3), (2, Ground, 3)]));
    }

    // A circuit with a ground and one input, in ohms, farads and volts.
    private static Complex[] Voltages(
        int nodeCount, IReadOnlyList<(int From, int To, Complex Admittance)> branches, double input, IReadOnlyList<(int Plus, int Minus, int Output)> amplifiers) =>
        [.. new Circuit(nodeCount, Siemens(branches))
            .Potentials(new Dictionary<int, Quantity<Voltage, Complex>> { [Ground] = new(0.0), [Input] = new(input) }, amplifiers: amplifiers)
            .Select(voltage => voltage.Value)];

    private static IEnumerable<(int From, int To, Quantity<Conductance, Complex> Admittance)> Siemens(
        IReadOnlyList<(int From, int To, Complex Admittance)> branches) =>
        branches.Select(branch => (branch.From, branch.To, new Quantity<Conductance, Complex>(branch.Admittance)));

    private static void AssertClose(Complex expected, Complex actual) =>
        Assert.True((expected - actual).Magnitude <= 1e-9 * Math.Max(1.0, expected.Magnitude), $"{actual} is not {expected}");
}
