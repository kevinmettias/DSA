using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// Planck's constant ties a wave to a particle: the energy to how often the wave repeats, and the momentum to its length.
/// <summary>What the waves of light and of matter say about energy and momentum.</summary>
public static class MatterWaves
{
    /// <summary>The energy of one particle of light.</summary>
    /// <param name="wavelength">The wavelength in empty space.</param>
    /// <returns>The energy.</returns>
    public static Quantity<Energy, double> PhotonEnergy(Quantity<Length, double> wavelength)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wavelength.Value, nameof(wavelength));

        return DefinedConstants.Planck * (DefinedConstants.SpeedOfLight / wavelength);
    }

    /// <summary>How often a light wave has to repeat for one of its particles to bring an energy, such as the work of freeing an electron.</summary>
    /// <param name="energy">The energy.</param>
    /// <returns>The frequency.</returns>
    public static Quantity<Rate, double> FrequencyOf(Quantity<Energy, double> energy)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(energy.Value, nameof(energy));

        return energy / DefinedConstants.Planck;
    }

    /// <summary>The wavelength of a moving particle.</summary>
    /// <param name="momentum">Its momentum.</param>
    /// <returns>The wavelength.</returns>
    public static Quantity<Length, double> WavelengthOf(Quantity<Momentum, double> momentum)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(momentum.Value, nameof(momentum));

        return DefinedConstants.Planck / momentum;
    }

    // Whole half-waves have to fit between the walls, which fixes the momentum and through it the energy.
    /// <summary>The energy of a particle between two walls that it cannot pass.</summary>
    /// <param name="level">How many half-waves fit between the walls.</param>
    /// <param name="mass">The mass of the particle.</param>
    /// <param name="width">The distance between the walls.</param>
    /// <returns>The energy.</returns>
    public static Quantity<Energy, double> ConfinedEnergy(int level, Quantity<Mass, double> mass, Quantity<Length, double> width)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(level);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mass.Value, nameof(mass));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width.Value, nameof(width));

        var momentum = DefinedConstants.Planck / (2.0 / level * width);
        return momentum * (momentum / mass) / 2.0;
    }

    /// <summary>The energy of the electron of a hydrogen atom, which is negative as the electron is held.</summary>
    /// <param name="level">The level, from 1.</param>
    /// <param name="binding">What it takes to free an electron from the lowest level.</param>
    /// <returns>The energy.</returns>
    public static Quantity<Energy, double> HydrogenEnergy(int level, Quantity<Energy, double> binding)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(level);

        return -binding / ((double)level * level);
    }

    /// <summary>The energy that a mass is.</summary>
    /// <param name="mass">The mass at rest.</param>
    /// <returns>The energy.</returns>
    public static Quantity<Energy, double> RestEnergy(Quantity<Mass, double> mass) =>
        mass * DefinedConstants.SpeedOfLight * DefinedConstants.SpeedOfLight;
}
