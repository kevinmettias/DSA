namespace DSAExperimentation.Relations.Spaces.Incidences;

/// <summary>Law checks for finite projective and affine planes.</summary>
public static class IncidenceGeometryLaws
{
    /// <summary>Checks the finite projective-plane axioms.</summary>
    /// <typeparam name="TPoint">The point type.</typeparam>
    /// <typeparam name="TLine">The line type.</typeparam>
    /// <param name="plane">The incidence structure.</param>
    /// <returns>True when every pair of points lies on a unique line, every pair of lines meets in a unique point, and a quadrangle exists.</returns>
    public static bool SatisfiesProjectivePlane<TPoint, TLine>(IProjectiveSpace<TPoint, TLine> plane) =>
        ProjectivePlaneAxioms.IsProjectivePlane(plane);

    // The smallest affine plane has four points and only two on each line, so lines are not asked for more than two; three
    // points that are not on one line are what keeps a single line from being a plane.
    /// <summary>Checks the finite affine-plane axioms, including Playfair's axiom.</summary>
    /// <typeparam name="TPoint">The point type.</typeparam>
    /// <typeparam name="TLine">The line type.</typeparam>
    /// <param name="plane">The affine plane.</param>
    /// <returns>
    /// True when every pair of points lies on a unique line, there is a unique parallel through each off-line point, and not
    /// all points are on one line.
    /// </returns>
    public static bool SatisfiesAffinePlane<TPoint, TLine>(IAffinePlane<TPoint, TLine> plane)
    {
        ArgumentNullException.ThrowIfNull(plane);
        var points = Enumerable.Range(0, plane.Points.Count).ToArray();
        var lines = plane.Lines.Select(line =>
            points.Where(point => plane.IsIncident(plane.Points[point], line)).ToHashSet()).ToArray();

        return lines.Length > 0
            && lines.All(line => line.Count >= 2 && line.Count < points.Length)
            && ProjectivePlaneAxioms.EachPairIsOnOneLine(points.Length, lines)
            && points.All(point => lines.Where(line => !line.Contains(point)).All(line =>
                lines.Count(other => other.Contains(point) && !other.Overlaps(line)) == 1));
    }
}
