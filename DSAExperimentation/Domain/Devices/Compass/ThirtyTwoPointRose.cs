namespace DSAExperimentation.Domain.Devices.Compass;

// The mariner's thirty-two points, 11.25 degrees apart: the sixteen winds and the quarter-winds between them, N by E to N by W.
/// <summary>A compass rose of 32 points.</summary>
public readonly struct ThirtyTwoPointRose : ICompassPoints
{
    private const int Points = 32;

    /// <summary>Thirty-two.</summary>
    public static int Count => Points;
}
