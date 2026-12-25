using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// Heat gives every particle about the energy k·T. Whatever holds particles back is measured against it.
/// <summary>What the temperature alone decides about matter at rest.</summary>
public static class ThermalEquilibrium
{
    /// <summary>The share of particles with enough energy to pass a barrier, by which the rate of a reaction is less than that of its attempts.</summary>
    /// <param name="barrier">The energy that it takes, for a mole.</param>
    /// <param name="temperature">The temperature.</param>
    /// <returns>A share from 0 to 1.</returns>
    public static double ShareOver(Quantity<MolarEnergy, double> barrier, Quantity<Temperature, double> temperature)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(barrier.Value, nameof(barrier));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(temperature.Value, nameof(temperature));

        return Math.Exp(-(barrier / (DefinedConstants.MolarGas * temperature)));
    }

    /// <summary>The pressure of a gas whose particles only touch.</summary>
    /// <param name="amount">How much gas there is.</param>
    /// <param name="temperature">Its temperature.</param>
    /// <param name="volume">The space it fills.</param>
    /// <returns>The pressure.</returns>
    public static Quantity<Pressure, double> GasPressure(
        Quantity<Amount, double> amount, Quantity<Temperature, double> temperature, Quantity<Volume, double> volume)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount.Value, nameof(amount));
        ArgumentOutOfRangeException.ThrowIfNegative(temperature.Value, nameof(temperature));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(volume.Value, nameof(volume));

        return amount * (DefinedConstants.MolarGas * temperature) / volume;
    }

    /// <summary>The largest share of heat that any engine between two temperatures turns into work.</summary>
    /// <param name="hot">The temperature that the heat comes from.</param>
    /// <param name="cold">The temperature that the rest of it goes to.</param>
    /// <returns>A share from 0 to 1.</returns>
    public static double EngineEfficiency(Quantity<Temperature, double> hot, Quantity<Temperature, double> cold)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hot.Value, nameof(hot));
        ArgumentOutOfRangeException.ThrowIfNegative(cold.Value, nameof(cold));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(cold.Value, hot.Value, nameof(cold));

        return 1.0 - (cold / hot);
    }

    /// <summary>The voltage across a wall that stops one kind of ion from flowing, though there is more of it on one side.</summary>
    /// <param name="temperature">The temperature.</param>
    /// <param name="charges">How many charges of a proton the ion has. It may be negative.</param>
    /// <param name="outside">The concentration outside.</param>
    /// <param name="inside">The concentration inside.</param>
    /// <returns>The voltage of the inside against the outside.</returns>
    public static Quantity<Voltage, double> MembraneVoltage(
        Quantity<Temperature, double> temperature, int charges,
        Quantity<AmountConcentration, double> outside, Quantity<AmountConcentration, double> inside)
    {
        ArgumentOutOfRangeException.ThrowIfZero(charges);

        return ThermalVoltage(temperature) / charges * LogOfRatio(outside, inside);
    }

    // Only the ions with one charge have a formula. A negative ion pulls the voltage the other way, so its sides change places.
    /// <summary>The voltage across a wall that several kinds of ions with one charge pass, when their currents cancel.</summary>
    /// <param name="temperature">The temperature.</param>
    /// <param name="ions">The ions.</param>
    /// <returns>The voltage of the inside against the outside.</returns>
    public static Quantity<Voltage, double> MembraneVoltage(Quantity<Temperature, double> temperature, IReadOnlyList<MembraneIon> ions)
    {
        ArgumentNullException.ThrowIfNull(ions);
        var none = default(Quantity<AmountConcentration, double>);
        var outside = ions.Aggregate(none, (sum, ion) => sum + (ion.Permeability * (ion.IsNegative ? ion.Inside : ion.Outside)));
        var inside = ions.Aggregate(none, (sum, ion) => sum + (ion.Permeability * (ion.IsNegative ? ion.Outside : ion.Inside)));

        return ThermalVoltage(temperature) * LogOfRatio(outside, inside);
    }

    private static Quantity<Voltage, double> ThermalVoltage(Quantity<Temperature, double> temperature)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(temperature.Value, nameof(temperature));

        return DefinedConstants.Boltzmann * temperature / DefinedConstants.ElementaryCharge;
    }

    private static double LogOfRatio(Quantity<AmountConcentration, double> outside, Quantity<AmountConcentration, double> inside)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(outside.Value, nameof(outside));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inside.Value, nameof(inside));

        return Math.Log(outside / inside);
    }
}
