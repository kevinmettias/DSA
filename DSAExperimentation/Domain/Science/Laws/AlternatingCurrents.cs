using System.Numerics;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

/// <summary>Voltages and waves that go back and forth.</summary>
public static class AlternatingCurrents
{
    // A coil answers to how fast the current changes and a capacitor to its sum. For a current that changes at one rate
    // both are a resistance. The rate is a real number for a current that grows, and an imaginary one, a complex number
    // without a real part, for a current that goes back and forth.
    /// <summary>The resistance of a resistor, a coil and a capacitor one after another.</summary>
    /// <typeparam name="TNumber">The numbers.</typeparam>
    /// <param name="resistance">The resistance of the resistor.</param>
    /// <param name="inductance">The size of the coil.</param>
    /// <param name="capacitance">The size of the capacitor.</param>
    /// <param name="rate">The rate at which the current changes.</param>
    /// <returns>The resistance of all three.</returns>
    public static Quantity<Resistance, TNumber> SeriesImpedance<TNumber>(
        Quantity<Resistance, TNumber> resistance, Quantity<Inductance, TNumber> inductance,
        Quantity<Capacitance, TNumber> capacitance, Quantity<Rate, TNumber> rate)
        where TNumber : IAdditionOperators<TNumber, TNumber, TNumber>, IMultiplyOperators<TNumber, TNumber, TNumber>,
            IDivisionOperators<TNumber, TNumber, TNumber>, IAdditiveIdentity<TNumber, TNumber>, IMultiplicativeIdentity<TNumber, TNumber>
    {
        if (IsZero(capacitance.Value) || IsZero(rate.Value))
        {
            throw new ArgumentOutOfRangeException(nameof(rate), "Nothing passes a capacitor of no size, nor any capacitor without a change.");
        }

        return resistance + (inductance * rate) + (TNumber.MultiplicativeIdentity / (capacitance * rate));

        static bool IsZero(TNumber value) => EqualityComparer<TNumber>.Default.Equals(value, TNumber.AdditiveIdentity);
    }

    /// <summary>The power that goes from one end of a line to the other because the voltage there lags behind.</summary>
    /// <param name="sending">The voltage at the end that sends.</param>
    /// <param name="receiving">The voltage at the other end.</param>
    /// <param name="reactance">How much the line resists a current that goes back and forth.</param>
    /// <param name="lag">How far the second voltage is behind the first.</param>
    /// <returns>The power.</returns>
    public static Quantity<Power, double> PowerTransfer(
        Quantity<Voltage, double> sending, Quantity<Voltage, double> receiving, Quantity<Resistance, double> reactance, Quantity<Angle, double> lag)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(reactance.Value, nameof(reactance));

        return Math.Sin(lag / Units.Radian) * (sending * (receiving / reactance));
    }

    /// <summary>How much weaker a radio signal is after some distance, because it spreads over a sphere.</summary>
    /// <param name="distance">The distance between the antennas.</param>
    /// <param name="frequency">The frequency of the signal.</param>
    /// <returns>The loss in decibels.</returns>
    public static double PathLossInDecibels(Quantity<Length, double> distance, Quantity<Rate, double> frequency)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(distance.Value, nameof(distance));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(frequency.Value, nameof(frequency));

        return 20.0 * Math.Log10(4.0 * Math.PI * (distance / (DefinedConstants.SpeedOfLight / frequency)));
    }
}
