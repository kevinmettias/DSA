using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Domain.Science.Time;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Quantities;

public sealed class QuantityKindsTests
{
    private const string Superscripts = "⁰¹²³⁴⁵⁶⁷⁸⁹";

    public static TheoryData<string> Kinds => [.. typeof(Length).Assembly.GetTypes()
        .Where(type => type.Namespace == typeof(Length).Namespace && type.IsAssignableTo(typeof(IQuantityKind))).Select(type => type.Name)];

    // The unit is worked out while the library is built and the dimension while it runs, each in its own way.
    [Theory]
    [MemberData(nameof(Kinds))]
    public void Unit_OfEveryKind_HasItsDimension(string name)
    {
        var kind = typeof(Length).Assembly.GetType($"{typeof(Length).Namespace}.{name}", throwOnError: true)!;
        var unit = (string)kind.GetProperty(nameof(IQuantityKind.Unit))!.GetValue(null)!;
        var dimension = (DimensionVector)kind.GetProperty(nameof(IQuantityKind.Dimension))!.GetValue(null)!;

        Assert.Equal(unit.Split('·').Select(DimensionOf).Aggregate(DimensionVector.Combine), dimension);
    }

    [Fact]
    public void Unit_OfAForce_IsWrittenAsItIsUsually() =>
        Assert.Equal(("kg·m·s⁻²", "rad·s⁻¹", "s⁻¹"), (UnitOf<Force>(), UnitOf<AngularVelocity>(), UnitOf<Rate>()));

    // The SI cannot tell these apart. The kinds can, by the angle.
    [Fact]
    public void EnergyAndTorque_WithOneDimension_AreTwoKinds()
    {
        Assert.Equal(DimensionOf<Energy>(), DimensionOf<Torque>());
        Assert.NotEqual(UnitOf<Energy>(), UnitOf<Torque>());

        Quantity<Torque, double> torque = 2.0 * Units.Newton * (3.0 * Units.Metre / Units.Radian);
        Quantity<Energy, double> turned = torque * Units.Turn;
        Assert.Equal(12.0 * Math.PI, turned / Units.Joule, 12);
    }

    // What was a formula with a name of its own is now what two kinds make.
    [Fact]
    public void Products_OfTwoKinds_AreTheirDefinitions()
    {
        Assert.Equal(343.0, 343.0 * Units.Hertz * Units.Metre / Units.MetrePerSecond, 12);
        Assert.Equal(2.0, 10.0 * Units.CubicMetre / (5.0 * (Units.CubicMetre / Units.Second)) / Units.Second, 12);
        Assert.Equal(10.0, 2.0 * Units.Hertz * (5.0 * Units.Litre) / (Units.Litre / Units.Second), 12);
        Assert.Equal(500.0, 5.0 * (Units.Litre / Units.Minute) * ((200.0 - 100.0) * Units.Millimolar) / (0.001 * Units.Mole / Units.Minute), 9);

        // Seventy kilometres a second for each megaparsec, at ten megaparsecs.
        var expansion = 70.0 * (Units.Kilometre / Units.Second) / (1e6 * Units.Parsec);
        Assert.Equal(700.0, expansion * (1e7 * Units.Parsec) / (Units.Kilometre / Units.Second), 9);
    }

    [Fact]
    public void TimeUnits_HaveTheLengthsOfTheClock()
    {
        Assert.Equal(TimeUnit.Hour.Ticks / TimeUnit.Minute.Ticks, Units.Hour / Units.Minute);
        Assert.Equal(31_557_600.0, Units.JulianYear / Units.Second);
    }

    [Fact]
    public void Constants_ThatFollowFromOthers_AreTheKnownOnes()
    {
        Assert.Equal(8.314462618, DefinedConstants.MolarGas / (Units.Joule / Units.Kelvin / Units.Mole), 9);
        Assert.Equal(1.602176634, 1e19 * Units.ElectronVolt / Units.Joule, 12);
        Assert.Equal(3.0856775814913673e16, Units.Parsec / Units.Metre, 0);
    }

    // The energy that holds the electron follows from its mass, which was measured in another way, by Bohr's formula:
    // half of the mass times the square of the speed of light times the square of the fine-structure constant.
    [Fact]
    public void MeasuredConstants_OfTheElectron_AgreeWithOneAnother()
    {
        const double fineStructure = 7.2973525643e-3;
        var mass = MeasuredConstants.ElectronMass.Quantity;

        var binding = fineStructure * fineStructure / 2.0 * (mass * DefinedConstants.SpeedOfLight * DefinedConstants.SpeedOfLight);

        Assert.True(new Measured<Energy>(MeasuredConstants.RydbergEnergy.Quantity, 1e-9).Allows(binding));
    }

    private static string UnitOf<TKind>()
        where TKind : IQuantityKind => TKind.Unit;

    private static DimensionVector DimensionOf<TKind>()
        where TKind : IQuantityKind => TKind.Dimension;

    private static DimensionVector DimensionOf(string factor)
    {
        var symbol = factor.TrimEnd([.. Superscripts, '⁻']);
        var digits = string.Concat(factor[symbol.Length..].Select(digit => digit == '⁻' ? '-' : (char)('0' + Superscripts.IndexOf(digit))));
        var unit = symbol switch
        {
            "m" => DimensionVector.LengthUnit,
            "kg" => DimensionVector.MassUnit,
            "s" => DimensionVector.TimeUnit,
            "A" => DimensionVector.CurrentUnit,
            "K" => DimensionVector.TemperatureUnit,
            "mol" => DimensionVector.AmountUnit,
            "rad" => DimensionVector.Identity,
            _ => throw new ArgumentException($"No base quantity has the unit {symbol}.", nameof(factor)),
        };

        return DimensionVector.Scale(unit, digits.Length == 0 ? 1 : long.Parse(digits, System.Globalization.CultureInfo.InvariantCulture));
    }
}
