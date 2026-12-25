using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// n complex equations are 2n real ones, those of the matrix's real form.
/// <summary>Elimination over complex numbers, through twice as many real equations.</summary>
public readonly struct ComplexElimination : IElimination<Complex>
{
    /// <inheritdoc/>
    public static Complex[]? Solve(Complex[,] matrix, IReadOnlyList<Complex> right)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(right);
        var size = right.Count;
        if (matrix.GetLength(0) != size || matrix.GetLength(1) != size)
        {
            throw new ArgumentException("There must be as many equations as unknowns and right-hand sides.", nameof(matrix));
        }

        var solution = LinearSystem.Solve(
            WrittenWeights.AsTable<double, RealForm<ArrayWeights<Complex>>>(new(new(matrix))),
            [.. right.Select(value => value.Real), .. right.Select(value => value.Imaginary)]);

        return solution is null
            ? null
            : [.. Enumerable.Range(0, size).Select(index => new Complex(solution[index], solution[index + size]))];
    }
}
