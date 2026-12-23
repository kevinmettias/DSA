namespace DSAExperimentation.Domain.Science.Physics;

/// <summary>Optics facts: geometric imaging, diffraction and photon energy.</summary>
public static class Optics
{
    private const double PlanckConstant = 6.62607015e-34;
    private const double SpeedOfLight = 299_792_458.0;

    /// <summary>The critical angle asin(n2/n1) for total internal reflection.</summary>
    /// <param name="denserIndex">The denser medium index n1.</param>
    /// <param name="rarerIndex">The rarer medium index n2.</param>
    /// <returns>The critical angle in radians.</returns>
    public static double CriticalAngle(double denserIndex, double rarerIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(denserIndex);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rarerIndex);
        if (rarerIndex > denserIndex)
        {
            throw new ArgumentException("The rarer index cannot exceed the denser index.", nameof(rarerIndex));
        }

        return Math.Asin(rarerIndex / denserIndex);
    }

    /// <summary>The spherical mirror equation image distance 1/(1/f − 1/d_o).</summary>
    /// <param name="focalLength">The focal length f.</param>
    /// <param name="objectDistance">The object distance d_o.</param>
    /// <returns>The image distance d_i.</returns>
    public static double MirrorImageDistance(double focalLength, double objectDistance)
    {
        ArgumentOutOfRangeException.ThrowIfZero(focalLength);
        ArgumentOutOfRangeException.ThrowIfZero(objectDistance);
        return 1.0 / ((1.0 / focalLength) - (1.0 / objectDistance));
    }

    /// <summary>The magnification ratio −d_i/d_o from image and object distances.</summary>
    /// <param name="imageDistance">The image distance d_i.</param>
    /// <param name="objectDistance">The object distance d_o.</param>
    /// <returns>The signed magnification.</returns>
    public static double Magnification(double imageDistance, double objectDistance)
    {
        ArgumentOutOfRangeException.ThrowIfZero(objectDistance);
        return -imageDistance / objectDistance;
    }

    /// <summary>The double-slit fringe spacing λL/d.</summary>
    /// <param name="wavelength">The wavelength λ.</param>
    /// <param name="screenDistance">The screen distance L.</param>
    /// <param name="slitSeparation">The slit separation d.</param>
    /// <returns>The fringe spacing.</returns>
    public static double DoubleSlitFringeSpacing(double wavelength, double screenDistance, double slitSeparation)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wavelength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(screenDistance);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(slitSeparation);
        return wavelength * screenDistance / slitSeparation;
    }

    /// <summary>The first single-slit diffraction minimum sin θ = λ/a.</summary>
    /// <param name="wavelength">The wavelength λ.</param>
    /// <param name="slitWidth">The slit width a.</param>
    /// <returns>The angle in radians.</returns>
    public static double SingleSlitFirstMinimum(double wavelength, double slitWidth)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wavelength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(slitWidth);
        var ratio = wavelength / slitWidth;
        if (ratio > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(wavelength));
        }

        return Math.Asin(ratio);
    }

    /// <summary>The grating angle asin(mλ/d) for order m.</summary>
    /// <param name="wavelength">The wavelength λ.</param>
    /// <param name="spacing">The grating spacing d.</param>
    /// <param name="order">The diffraction order m.</param>
    /// <returns>The angle in radians.</returns>
    public static double GratingAngle(double wavelength, double spacing, int order)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wavelength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spacing);
        ArgumentOutOfRangeException.ThrowIfNegative(order);
        var ratio = order * wavelength / spacing;
        if (ratio > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(wavelength));
        }

        return Math.Asin(ratio);
    }

    /// <summary>The Rayleigh resolution angle 1.22 λ/D.</summary>
    /// <param name="wavelength">The wavelength λ.</param>
    /// <param name="apertureDiameter">The aperture diameter D.</param>
    /// <returns>The angular resolution in radians.</returns>
    public static double RayleighAngle(double wavelength, double apertureDiameter)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wavelength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(apertureDiameter);
        return 1.22 * wavelength / apertureDiameter;
    }

    /// <summary>The photon energy hc/λ.</summary>
    /// <param name="wavelength">The wavelength λ in metres.</param>
    /// <returns>The photon energy in joules.</returns>
    public static double PhotonEnergy(double wavelength)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wavelength);
        return PlanckConstant * SpeedOfLight / wavelength;
    }
}

/// <summary>Quantum mechanical model facts: box energies, hydrogen levels and de Broglie waves.</summary>
public static class QuantumModels
{
    private const double PlanckConstant = 6.62607015e-34;
    private const double ElectronVolt = 1.602176634e-19;

    /// <summary>The infinite-square-well energy E_n = n²h²/(8mL²).</summary>
    /// <param name="level">The positive quantum number n.</param>
    /// <param name="mass">The particle mass m.</param>
    /// <param name="wellWidth">The well width L.</param>
    /// <returns>The energy in joules.</returns>
    public static double InfiniteWellEnergy(int level, double mass, double wellWidth)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(level);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mass);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wellWidth);
        var numerator = level * level * PlanckConstant * PlanckConstant;
        var denominator = 8.0 * mass * wellWidth * wellWidth;
        return numerator / denominator;
    }

    /// <summary>The hydrogen energy level −13.6 eV / n².</summary>
    /// <param name="level">The positive principal quantum number n.</param>
    /// <returns>The energy in electron volts.</returns>
    public static double HydrogenEnergyEv(int level)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(level);
        return -13.6 / (level * level);
    }

    /// <summary>The de Broglie wavelength h/p.</summary>
    /// <param name="momentum">The momentum p.</param>
    /// <returns>The wavelength in metres.</returns>
    public static double DeBroglieWavelength(double momentum)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(momentum);
        return PlanckConstant / momentum;
    }

    /// <summary>The photoelectric cut-off frequency φ/h from a work function in electron volts.</summary>
    /// <param name="workFunctionEv">The work function in electron volts.</param>
    /// <returns>The threshold frequency in hertz.</returns>
    public static double ThresholdFrequency(double workFunctionEv)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(workFunctionEv);
        return workFunctionEv * ElectronVolt / PlanckConstant;
    }
}
