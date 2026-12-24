namespace DSAExperimentation.Domain.Mathematics.Topology;

// A finite incidence structure is a projective plane when every two points share exactly one line, every two lines share
// exactly one point, and there are four points of which no three are on a line. Without the last axiom a triangle, or all
// points but one on a single line, would count as a plane; with it every line has at least three points.
/// <summary>The projective-plane incidence axioms on a finite structure.</summary>
public static class ProjectivePlaneAxioms
{
    /// <summary>Checks the projective plane incidence axioms on a finite structure.</summary>
    /// <typeparam name="TPoint">The point type.</typeparam>
    /// <typeparam name="TLine">The line type.</typeparam>
    /// <param name="structure">The incidence structure.</param>
    /// <returns>True when every point pair and line pair meets uniquely and four points are in general position.</returns>
    public static bool IsProjectivePlane<TPoint, TLine>(IIncidenceStructure<TPoint, TLine> structure)
    {
        ArgumentNullException.ThrowIfNull(structure);

        // Each line as the set of its points, so that the checks do not ask for the same incidence again.
        var pointCount = structure.Points.Count;
        var lines = structure.Lines.Select(line =>
            Enumerable.Range(0, pointCount).Where(point => structure.IsIncident(structure.Points[point], line)).ToHashSet()).ToArray();

        return EachPairIsOnOneLine(pointCount, lines)
            && Pairs(lines.Length).All(pair => lines[pair.First].Count(lines[pair.Second].Contains) == 1)
            && HasQuadrangle(pointCount, lines);
    }

    /// <summary>Says whether every two of a number of points are together on exactly one line.</summary>
    /// <param name="pointCount">The number of points.</param>
    /// <param name="lines">The points of each line.</param>
    /// <returns>True when every pair of points has one line.</returns>
    internal static bool EachPairIsOnOneLine(int pointCount, IReadOnlyList<HashSet<int>> lines) =>
        Pairs(pointCount).All(pair => lines.Count(line => line.Contains(pair.First) && line.Contains(pair.Second)) == 1);

    private static bool HasQuadrangle(int pointCount, HashSet<int>[] lines)
    {
        bool IsOnALine(int first, int second, int third) =>
            lines.Any(line => line.Contains(first) && line.Contains(second) && line.Contains(third));

        return Pairs(pointCount).Any(pair => Enumerable.Range(pair.Second + 1, pointCount - pair.Second - 1)
            .Where(third => !IsOnALine(pair.First, pair.Second, third))
            .Any(third => Enumerable.Range(third + 1, pointCount - third - 1).Any(fourth =>
                !IsOnALine(pair.First, pair.Second, fourth)
                && !IsOnALine(pair.First, third, fourth)
                && !IsOnALine(pair.Second, third, fourth))));
    }

    private static IEnumerable<(int First, int Second)> Pairs(int count) =>
        from first in Enumerable.Range(0, count)
        from second in Enumerable.Range(first + 1, count - first - 1)
        select (first, second);
}
