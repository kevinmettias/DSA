namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>One wave of a cosine, 0 at both ends: twice as wide as no window, and quiet from -31 dB down quickly.</summary>
public readonly struct HannWindow : IWindow
{
    /// <inheritdoc/>
    public double Weight(double place) => 0.5 + (0.5 * Math.Cos(Math.PI * place));
}
