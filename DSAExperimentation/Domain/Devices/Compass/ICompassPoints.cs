namespace DSAExperimentation.Domain.Devices.Compass;

// How many points a compass rose divides the circle into, evenly, clockwise from north. The four
// cardinal points, the eight principal winds, the sixteen-wind rose and the mariner's thirty-two
// points are the roses in common use (FourPointRose to ThirtyTwoPointRose); any count of one or more
// is a rose, the twelve-wind rose of classical antiquity among them.
/// <summary>A compass rose's number of points, evenly spaced clockwise from north.</summary>
public interface ICompassPoints
{
    /// <summary>How many points the rose has; one or more.</summary>
    static abstract int Count { get; }
}
