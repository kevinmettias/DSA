using DSAExperimentation.Transitions.VectorFields;

namespace DSAExperimentation.Relations.Graphs.Laplacian;

// The Laplacian of a path whose two ends are joined to a wall held at zero (Dirichlet ends): how far a point
// stands above each of its two neighbors, a missing neighbor reading zero. It is the second difference with its sign
// turned, so DifferentialModels.HeatStep subtracts it. MatrixDifferentialOperator over the tridiagonal
// matrix is the same operator; this one stores no matrix and applies in O(n) rather than O(n^2).
// GraphLaplacian builds a graph's Laplacian matrix, whose rows sum to zero; a wall's do not at the ends.
/// <summary>The weighted Laplacian of a path between two walls held at zero.</summary>
/// <param name="weight">The weight of every link, such as a diffusivity over a squared spacing.</param>
public sealed class PathLaplacian(double weight) : IDifferentialOperator<double[]>
{
    /// <inheritdoc/>
    public double[] Apply(double[] field)
    {
        ArgumentNullException.ThrowIfNull(field);
        var result = new double[field.Length];

        for (var index = 0; index < field.Length; index++)
        {
            var here = field[index];
            var before = ValueAt(field, index - 1);
            var after = ValueAt(field, index + 1);
            result[index] = weight * ((here - before) + (here - after));
        }

        return result;
    }

    // Past either end is the wall.
    private static double ValueAt(double[] field, int index)
    {
        if (index < 0 || index >= field.Length)
        {
            return 0.0;
        }

        return field[index];
    }
}
