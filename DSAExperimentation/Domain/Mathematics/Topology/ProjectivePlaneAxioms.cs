namespace DSAExperimentation.Domain.Mathematics.Topology;

// A finite incidence structure is a projective plane when every two distinct points share exactly one line
// and every two distinct lines share exactly one point.
/// <summary>The projective-plane incidence axioms on a finite structure.</summary>
public static class ProjectivePlaneAxioms
{
    /// <summary>Checks the projective plane incidence axioms on a finite structure.</summary>
    /// <typeparam name="TPoint">The point type.</typeparam>
    /// <typeparam name="TLine">The line type.</typeparam>
    /// <param name="structure">The incidence structure.</param>
    /// <returns>True when every point pair and line pair meets uniquely.</returns>
    public static bool IsProjectivePlane<TPoint, TLine>(IIncidenceStructure<TPoint, TLine> structure)
    {
        ArgumentNullException.ThrowIfNull(structure);

        for (var first = 0; first < structure.Points.Count; first++)
        {
            for (var second = first + 1; second < structure.Points.Count; second++)
            {
                var commonLines = 0;

                foreach (var line in structure.Lines)
                {
                    if (structure.IsIncident(structure.Points[first], line)
                        && structure.IsIncident(structure.Points[second], line))
                    {
                        commonLines++;
                    }
                }

                if (commonLines != 1)
                {
                    return false;
                }
            }
        }

        for (var first = 0; first < structure.Lines.Count; first++)
        {
            for (var second = first + 1; second < structure.Lines.Count; second++)
            {
                var commonPoints = 0;

                foreach (var point in structure.Points)
                {
                    if (structure.IsIncident(point, structure.Lines[first])
                        && structure.IsIncident(point, structure.Lines[second]))
                    {
                        commonPoints++;
                    }
                }

                if (commonPoints != 1)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
