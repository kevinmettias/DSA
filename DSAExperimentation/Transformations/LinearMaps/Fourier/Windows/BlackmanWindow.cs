namespace DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

/// <summary>Two waves of cosines: three times as wide as no window, and quiet from -58 dB down.</summary>
public readonly struct BlackmanWindow : IWindow
{
    /// <inheritdoc/>
    public double Weight(double place) => 0.42 + (0.5 * Math.Cos(Math.PI * place)) + (0.08 * Math.Cos(2 * Math.PI * place));
}
