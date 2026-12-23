namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>Law checks for finite projective and affine planes.</summary>
public static class IncidenceGeometryLaws
{
    /// <summary>Checks the finite projective-plane axioms.</summary>
    /// <typeparam name="TPoint">The point type.</typeparam>
    /// <typeparam name="TLine">The line type.</typeparam>
    /// <param name="plane">The incidence structure.</param>
    /// <returns>True when every pair of points lies on a unique line, every pair of lines meets in a unique point, and a quadrangle exists.</returns>
    public static bool SatisfiesProjectivePlane<TPoint, TLine>(IProjectiveSpace<TPoint, TLine> plane)
    {
        ArgumentNullException.ThrowIfNull(plane);

        if (plane.Points.Count < 4 || plane.Lines.Count < 4)
        {
            return false;
        }

        foreach (var line in plane.Lines)
        {
            if (plane.Points.Count(point => plane.IsIncident(point, line)) < 3)
            {
                return false;
            }
        }

        foreach (var point in plane.Points)
        {
            if (plane.Lines.Count(line => plane.IsIncident(point, line)) < 3)
            {
                return false;
            }
        }

        for (var first = 0; first < plane.Points.Count; first++)
        {
            for (var second = first + 1; second < plane.Points.Count; second++)
            {
                var through = plane.Lines.Where(line =>
                    plane.IsIncident(plane.Points[first], line) && plane.IsIncident(plane.Points[second], line)).ToList();

                if (through.Count != 1)
                {
                    return false;
                }
            }
        }

        for (var first = 0; first < plane.Lines.Count; first++)
        {
            for (var second = first + 1; second < plane.Lines.Count; second++)
            {
                var common = plane.Points.Count(point =>
                    plane.IsIncident(point, plane.Lines[first]) && plane.IsIncident(point, plane.Lines[second]));

                if (common != 1)
                {
                    return false;
                }
            }
        }

        for (var first = 0; first < plane.Points.Count; first++)
        {
            for (var second = first + 1; second < plane.Points.Count; second++)
            {
                for (var third = second + 1; third < plane.Points.Count; third++)
                {
                    if (Collinear(plane, plane.Points[first], plane.Points[second], plane.Points[third]))
                    {
                        continue;
                    }

                    for (var fourth = third + 1; fourth < plane.Points.Count; fourth++)
                    {
                        var p0 = plane.Points[first];
                        var p1 = plane.Points[second];
                        var p2 = plane.Points[third];
                        var p3 = plane.Points[fourth];

                        if (!Collinear(plane, p0, p1, p3)
                            && !Collinear(plane, p0, p2, p3)
                            && !Collinear(plane, p1, p2, p3))
                        {
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>Checks the finite affine-plane axioms, including Playfair's axiom.</summary>
    /// <typeparam name="TPoint">The point type.</typeparam>
    /// <typeparam name="TLine">The line type.</typeparam>
    /// <param name="plane">The affine plane.</param>
    /// <returns>True when every pair of points lies on a unique line and there is a unique parallel through each off-line point.</returns>
    public static bool SatisfiesAffinePlane<TPoint, TLine>(IAffinePlane<TPoint, TLine> plane)
    {
        ArgumentNullException.ThrowIfNull(plane);

        if (plane.Points.Count < 4 || plane.Lines.Count < 6)
        {
            return false;
        }

        foreach (var line in plane.Lines)
        {
            if (plane.Points.Count(point => plane.IsIncident(point, line)) < 3)
            {
                return false;
            }
        }

        for (var first = 0; first < plane.Points.Count; first++)
        {
            for (var second = first + 1; second < plane.Points.Count; second++)
            {
                var through = plane.Lines.Where(line =>
                    plane.IsIncident(plane.Points[first], line) && plane.IsIncident(plane.Points[second], line)).ToList();

                if (through.Count != 1)
                {
                    return false;
                }
            }
        }

        foreach (var point in plane.Points)
        {
            foreach (var line in plane.Lines)
            {
                if (plane.IsIncident(point, line))
                {
                    continue;
                }

                var parallels = plane.Lines.Where(other =>
                    plane.IsIncident(point, other)
                    && !plane.Points.Any(candidate => plane.IsIncident(candidate, other) && plane.IsIncident(candidate, line))).ToList();

                if (parallels.Count != 1)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static bool Collinear<TPoint, TLine>(IProjectiveSpace<TPoint, TLine> plane, TPoint first, TPoint second, TPoint third) =>
        plane.Lines.Any(line =>
            plane.IsIncident(first, line)
            && plane.IsIncident(second, line)
            && plane.IsIncident(third, line));
}
