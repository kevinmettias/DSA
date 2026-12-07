namespace DSAExperimentation.Domain.Devices.Compass;

// The sixteen-wind rose: the principal winds and the half-winds between them, NNE to NNW.
/// <summary>A compass rose of 16 points.</summary>
public readonly struct SixteenPointRose : ICompassPoints
{
    private const int Points = 16;

    /// <summary>Sixteen.</summary>
    public static int Count => Points;
}
