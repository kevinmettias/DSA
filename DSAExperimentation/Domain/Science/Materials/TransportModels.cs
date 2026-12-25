using DSAExperimentation.Relations.Graphs.Laplacian;
using DSAExperimentation.Transitions.VectorFields;

namespace DSAExperimentation.Domain.Science.Materials;

/// <summary>Explicit finite-difference step for one-dimensional Fick diffusion.</summary>
public static class FickDiffusion
{
    /// <summary>Advances a concentration profile by one explicit diffusion step.</summary>
    /// <param name="concentration">The concentration samples.</param>
    /// <param name="dx">The positive grid spacing.</param>
    /// <param name="dt">The positive time step.</param>
    /// <param name="diffusivity">The nonnegative diffusion coefficient.</param>
    /// <returns>The next concentration profile with fixed zero boundary values.</returns>
    public static double[] ExplicitStep(
        IReadOnlyList<double> concentration, double dx, double dt, double diffusivity)
    {
        ArgumentNullException.ThrowIfNull(concentration);
        if (concentration.Count < 3)
        {
            throw new ArgumentException("At least three grid points are required.", nameof(concentration));
        }

        if (dx <= 0 || dt <= 0 || diffusivity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dx));
        }

        var factor = diffusivity * dt / (dx * dx);
        if (factor > 0.5)
        {
            throw new ArgumentException("The explicit diffusion step violates the stability bound D·dt/dx² ≤ 1/2.");
        }

        // Diffusion is the heat equation, and the two walls hold their concentration at zero.
        var next = DifferentialModels.HeatStep(new PathLaplacian(diffusivity / (dx * dx)), [.. concentration], dt);
        (next[0], next[^1]) = (0, 0);
        return next;
    }
}

/// <summary>The binary phase lever rule for liquid and solid fractions.</summary>
public static class LeverRule
{
    /// <summary>Computes liquid and solid phase fractions from the tie-line compositions.</summary>
    /// <param name="alloyComposition">The bulk composition.</param>
    /// <param name="liquidComposition">The liquidus composition.</param>
    /// <param name="solidComposition">The solidus composition.</param>
    /// <returns>The liquid and solid fractions.</returns>
    public static (double LiquidFraction, double SolidFraction) Fractions(
        double alloyComposition, double liquidComposition, double solidComposition)
    {
        var span = solidComposition - liquidComposition;
        if (Math.Abs(span) < 1e-12)
        {
            throw new ArgumentException("Tie-line compositions must differ.");
        }

        var liquid = (solidComposition - alloyComposition) / span;
        var solid = (alloyComposition - liquidComposition) / span;
        if (liquid < -1e-9 || liquid > 1.0 + 1e-9 || solid < -1e-9 || solid > 1.0 + 1e-9)
        {
            throw new ArgumentOutOfRangeException(nameof(alloyComposition));
        }

        return (Math.Clamp(liquid, 0, 1), Math.Clamp(solid, 0, 1));
    }
}
