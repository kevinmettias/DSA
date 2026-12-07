namespace DSAExperimentation.Domain.Devices.Compass;

// The eight principal winds: the cardinal points and the four between them, NE, SE, SW and NW.
/// <summary>A compass rose of 8 points.</summary>
public readonly struct EightPointRose : ICompassPoints
{
    private const int Points = 8;

    /// <summary>Eight.</summary>
    public static int Count => Points;
}
