using DSAExperimentation.Domain.Science.Time;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Quantities;

// A unit is a quantity. Multiplying by one says what a number means, and dividing by one reads a quantity in it.
/// <summary>The units that quantities are given and read in.</summary>
public static class Units
{
    /// <summary>The metre.</summary>
    public static Quantity<Length, double> Metre { get; } = new(1.0);

    /// <summary>A hundredth of a metre.</summary>
    public static Quantity<Length, double> Centimetre { get; } = 0.01 * Metre;

    /// <summary>A thousand-millionth of a metre.</summary>
    public static Quantity<Length, double> Nanometre { get; } = 1e-9 * Metre;

    /// <summary>A thousand metres.</summary>
    public static Quantity<Length, double> Kilometre { get; } = 1000.0 * Metre;

    /// <summary>About how far the Earth is from the Sun, and exact by definition.</summary>
    public static Quantity<Length, double> AstronomicalUnit { get; } = 149_597_870_700.0 * Metre;

    /// <summary>The distance from which an astronomical unit looks one second of arc wide.</summary>
    public static Quantity<Length, double> Parsec { get; } = 648_000.0 / Math.PI * AstronomicalUnit;

    /// <summary>The square metre.</summary>
    public static Quantity<Area, double> SquareMetre { get; } = Metre * Metre;

    /// <summary>The cubic metre.</summary>
    public static Quantity<Volume, double> CubicMetre { get; } = SquareMetre * Metre;

    /// <summary>The litre.</summary>
    public static Quantity<Volume, double> Litre { get; } = 0.001 * CubicMetre;

    /// <summary>The kilogram.</summary>
    public static Quantity<Mass, double> Kilogram { get; } = new(1.0);

    /// <summary>The second.</summary>
    public static Quantity<Duration, double> Second { get; } = new(1.0);

    /// <summary>A minute, an hour and a day have the lengths that <see cref="TimeUnit"/> gives them.</summary>
    public static Quantity<Duration, double> Minute { get; } = DurationOf(TimeUnit.Minute.Ticks);

    /// <summary>An hour.</summary>
    public static Quantity<Duration, double> Hour { get; } = DurationOf(TimeUnit.Hour.Ticks);

    /// <summary>A day of 24 hours.</summary>
    public static Quantity<Duration, double> Day { get; } = DurationOf(TimeUnit.Day.Ticks);

    /// <summary>The year of astronomy, 365.25 days. The years of a calendar differ in length.</summary>
    public static Quantity<Duration, double> JulianYear { get; } = 365.25 * Day;

    /// <summary>Once in a second.</summary>
    public static Quantity<Rate, double> Hertz { get; } = 1.0 / Second;

    /// <summary>The metre in a second.</summary>
    public static Quantity<Velocity, double> MetrePerSecond { get; } = Metre / Second;

    /// <summary>The ampere.</summary>
    public static Quantity<Current, double> Ampere { get; } = new(1.0);

    /// <summary>The coulomb.</summary>
    public static Quantity<Charge, double> Coulomb { get; } = Ampere * Second;

    /// <summary>The kelvin.</summary>
    public static Quantity<Temperature, double> Kelvin { get; } = new(1.0);

    /// <summary>Degrees Celsius, which start at the melting point of ice.</summary>
    public static UnitScale<Temperature, double> Celsius { get; } = new(273.15 * Kelvin, Kelvin);

    /// <summary>Degrees Fahrenheit.</summary>
    public static UnitScale<Temperature, double> Fahrenheit { get; } = new(459.67 * 5.0 / 9.0 * Kelvin, 5.0 / 9.0 * Kelvin);

    /// <summary>The mole.</summary>
    public static Quantity<Amount, double> Mole { get; } = new(1.0);

    /// <summary>A thousandth of a mole in a litre.</summary>
    public static Quantity<AmountConcentration, double> Millimolar { get; } = 0.001 * Mole / Litre;

    /// <summary>The radian, an arc as long as its radius.</summary>
    public static Quantity<Angle, double> Radian { get; } = new(1.0);

    /// <summary>The whole way round.</summary>
    public static Quantity<Angle, double> Turn { get; } = Math.Tau * Radian;

    /// <summary>The degree.</summary>
    public static Quantity<Angle, double> Degree { get; } = Turn / 360.0;

    /// <summary>The newton.</summary>
    public static Quantity<Force, double> Newton { get; } = Kilogram * (MetrePerSecond / Second);

    /// <summary>The pascal.</summary>
    public static Quantity<Pressure, double> Pascal { get; } = Newton / SquareMetre;

    /// <summary>The joule.</summary>
    public static Quantity<Energy, double> Joule { get; } = Newton * Metre;

    /// <summary>What an electron gains by crossing one volt.</summary>
    public static Quantity<Energy, double> ElectronVolt { get; } = DefinedConstants.ElementaryCharge * Volt;

    /// <summary>The watt.</summary>
    public static Quantity<Power, double> Watt { get; } = Joule / Second;

    /// <summary>The volt.</summary>
    public static Quantity<Voltage, double> Volt => Joule / Coulomb;

    /// <summary>A thousandth of a volt.</summary>
    public static Quantity<Voltage, double> Millivolt => 0.001 * Volt;

    /// <summary>The ohm.</summary>
    public static Quantity<Resistance, double> Ohm => Volt / Ampere;

    /// <summary>The henry.</summary>
    public static Quantity<Inductance, double> Henry => Ohm * Second;

    /// <summary>The farad.</summary>
    public static Quantity<Capacitance, double> Farad => Coulomb / Volt;

    private static Quantity<Duration, double> DurationOf(long ticks) => (double)ticks / TimeUnit.Second.Ticks * Second;
}
