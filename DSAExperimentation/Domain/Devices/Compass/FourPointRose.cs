namespace DSAExperimentation.Domain.Devices.Compass;

// The four cardinal points: north, east, south and west.
/// <summary>A compass rose of 4 points.</summary>
public readonly struct FourPointRose : ICompassPoints
{
    private const int Points = 4;

    /// <summary>Four.</summary>
    public static int Count => Points;
}
