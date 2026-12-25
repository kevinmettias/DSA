namespace DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

// A piece cut out of a signal starts and stops, and a transform takes the piece to repeat: the jump where the end
// meets the beginning spreads every frequency over all the others. A window lets the piece fade in and out. What
// it gains in quiet far from a frequency it pays for in width near it, and the windows differ in that bargain.
/// <summary>How much each part of a piece of signal counts for.</summary>
public interface IWindow
{
    /// <summary>Reads the window.</summary>
    /// <param name="place">Where, from -1 at the beginning of the piece over 0 in its middle to 1 at its end.</param>
    /// <returns>The weight, 1 in the middle.</returns>
    double Weight(double place);
}
