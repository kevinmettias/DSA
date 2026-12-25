namespace DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

/// <summary>Everything the same, which is no window at all: the narrowest, and the loudest far away (-13 dB).</summary>
public readonly struct RectangularWindow : IWindow
{
    /// <inheritdoc/>
    public double Weight(double place) => 1;
}
