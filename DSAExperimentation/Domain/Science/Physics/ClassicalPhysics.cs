namespace DSAExperimentation.Domain.Science.Physics;

/// <summary>Thermodynamics, optics, waves and classical mechanics relations.</summary>
public static class ClassicalPhysics
{
    /// <summary>The ideal-gas pressure P = nRT/V.</summary>
    /// <param name="moles">The amount n in moles.</param>
    /// <param name="temperatureKelvin">The absolute temperature T.</param>
    /// <param name="volume">The volume V.</param>
    /// <returns>The pressure, using the SI gas constant.</returns>
    public static double IdealGasPressure(double moles, double temperatureKelvin, double volume)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(moles);
        ArgumentOutOfRangeException.ThrowIfNegative(temperatureKelvin);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(volume);
        return moles * 8.314462618 * temperatureKelvin / volume;
    }

    /// <summary>The Carnot efficiency 1 − T_cold/T_hot.</summary>
    /// <param name="hotTemperature">The hot reservoir temperature in kelvin.</param>
    /// <param name="coldTemperature">The cold reservoir temperature in kelvin.</param>
    /// <returns>The thermodynamic efficiency.</returns>
    public static double CarnotEfficiency(double hotTemperature, double coldTemperature)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hotTemperature);
        if (coldTemperature < 0.0 || coldTemperature > hotTemperature)
        {
            throw new ArgumentOutOfRangeException(nameof(coldTemperature));
        }

        return 1.0 - (coldTemperature / hotTemperature);
    }

    /// <summary>Snell refraction: the transmitted angle asin(n1 sin θ1 / n2).</summary>
    /// <param name="firstIndex">The incident refractive index n1.</param>
    /// <param name="incidentAngle">The incident angle in radians.</param>
    /// <param name="secondIndex">The transmitted refractive index n2.</param>
    /// <returns>The transmitted angle in radians.</returns>
    public static double SnellTransmittedAngle(double firstIndex, double incidentAngle, double secondIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(firstIndex);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(secondIndex);
        var sine = firstIndex * Math.Sin(incidentAngle) / secondIndex;
        if (Math.Abs(sine) > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(secondIndex), "Total internal reflection.");
        }

        return Math.Asin(sine);
    }

    /// <summary>The thin-lens image distance from 1/f = 1/d_o + 1/d_i.</summary>
    /// <param name="focalLength">The focal length f.</param>
    /// <param name="objectDistance">The object distance d_o.</param>
    /// <returns>The image distance d_i.</returns>
    public static double ThinLensImageDistance(double focalLength, double objectDistance)
    {
        ArgumentOutOfRangeException.ThrowIfZero(focalLength);
        ArgumentOutOfRangeException.ThrowIfZero(objectDistance);
        return 1.0 / ((1.0 / focalLength) - (1.0 / objectDistance));
    }

    /// <summary>The wave speed v = fλ from frequency and wavelength.</summary>
    /// <param name="frequency">The frequency f.</param>
    /// <param name="wavelength">The wavelength λ.</param>
    /// <returns>The wave speed.</returns>
    public static double WaveSpeed(double frequency, double wavelength)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(frequency);
        ArgumentOutOfRangeException.ThrowIfNegative(wavelength);
        return frequency * wavelength;
    }

    /// <summary>The simple-harmonic period 2π√(m/k).</summary>
    /// <param name="mass">The oscillating mass m.</param>
    /// <param name="stiffness">The spring stiffness k.</param>
    /// <returns>The period.</returns>
    public static double HarmonicPeriod(double mass, double stiffness)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mass);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stiffness);
        return 2.0 * Math.PI * Math.Sqrt(mass / stiffness);
    }
}
