using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Relations.Graphs.Laplacian;
using DSAExperimentation.Transitions.VectorFields;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

/// <summary>How something spreads out from where there is more of it.</summary>
public static class Diffusion
{
    // Diffusion is the heat equation, and the two walls hold their concentration at zero.
    /// <summary>One step along a line of points between two walls that take up all that reaches them.</summary>
    /// <param name="concentration">How much there is at each point.</param>
    /// <param name="spacing">The distance between neighbouring points.</param>
    /// <param name="step">The length of the step.</param>
    /// <param name="diffusivity">How fast it spreads.</param>
    /// <returns>How much there is at each point after the step.</returns>
    /// <exception cref="ArgumentException">There is no point between the walls, or the step is so long that the errors grow.</exception>
    public static double[] Step(
        IReadOnlyList<double> concentration, Quantity<Length, double> spacing, Quantity<Duration, double> step, Quantity<Diffusivity, double> diffusivity)
    {
        ArgumentNullException.ThrowIfNull(concentration);
        ArgumentOutOfRangeException.ThrowIfLessThan(concentration.Count, 3, nameof(concentration));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spacing.Value, nameof(spacing));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step.Value, nameof(step));
        ArgumentOutOfRangeException.ThrowIfNegative(diffusivity.Value, nameof(diffusivity));

        var reach = diffusivity * step / (spacing * spacing);
        if (reach > 0.5)
        {
            throw new ArgumentException("A step spreads over no more than half the square of the spacing.", nameof(step));
        }

        var next = DifferentialModels.HeatStep(new PathLaplacian(reach), [.. concentration], 1.0);
        (next[0], next[^1]) = (0.0, 0.0);
        return next;
    }

    /// <summary>The first wave that fits between two walls, which is how neutrons are spread in a slab that keeps itself going.</summary>
    /// <param name="thickness">The distance between the walls.</param>
    /// <returns>How fast the wave turns along the slab, in radians for each length.</returns>
    public static Quantity<SpatialRate, double> SlabBuckling(Quantity<Length, double> thickness)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(thickness.Value, nameof(thickness));

        return Math.PI / thickness;
    }

    /// <summary>How many neutrons there are for each one of the generation before, when some of them leak out.</summary>
    /// <param name="neutronsPerFission">How many each fission sets free.</param>
    /// <param name="fission">How often a neutron splits a nucleus along its way.</param>
    /// <param name="absorption">How often it is taken up at all.</param>
    /// <param name="reach">How far the neutrons spread, as the length that Fick's law has for them.</param>
    /// <param name="buckling">How fast their wave turns.</param>
    /// <returns>Exactly 1 when the chain reaction neither grows nor dies out.</returns>
    /// <exception cref="ArgumentException">No neutron is lost.</exception>
    public static double NeutronMultiplication(
        double neutronsPerFission, Quantity<SpatialRate, double> fission, Quantity<SpatialRate, double> absorption,
        Quantity<Length, double> reach, Quantity<SpatialRate, double> buckling)
    {
        var lost = absorption + (reach * buckling * buckling);
        if (lost.Value <= 0.0)
        {
            throw new ArgumentException("Neutrons are taken up or leak out.", nameof(absorption));
        }

        return neutronsPerFission * (fission / lost);
    }
}
