namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>A finite point-line incidence structure.</summary>
/// <typeparam name="TPoint">The point type.</typeparam>
/// <typeparam name="TLine">The line type.</typeparam>
public interface IIncidenceStructure<TPoint, TLine>
{
    /// <summary>All points of the structure.</summary>
    IReadOnlyList<TPoint> Points { get; }

    /// <summary>All lines of the structure.</summary>
    IReadOnlyList<TLine> Lines { get; }

    /// <summary>Says whether a point lies on a line.</summary>
    /// <param name="point">The point.</param>
    /// <param name="line">The line.</param>
    /// <returns>True when incident.</returns>
    bool IsIncident(TPoint point, TLine line);
}
