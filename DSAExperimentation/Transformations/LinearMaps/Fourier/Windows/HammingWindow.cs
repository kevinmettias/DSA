namespace DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

/// <summary>Hann's window raised a little so that the loudest of its side lobes cancels: -43 dB, but it stays there.</summary>
public readonly struct HammingWindow : IWindow
{
    /// <inheritdoc/>
    public double Weight(double place) => 0.54 + (0.46 * Math.Cos(Math.PI * place));
}
