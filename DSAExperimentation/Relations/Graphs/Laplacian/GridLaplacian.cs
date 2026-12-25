using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Transformations.LinearMaps;

namespace DSAExperimentation.Relations.Graphs.Laplacian;

// How much a value on a grid lies above its neighbors' mean stands for -Δu, and on a grid of spacing h the two
// differ by about h²/12 times the fourth derivatives: halving the spacing quarters the error. The sign is the one
// that makes the map positive, so that conjugate gradients and stable time steps take it as it is.
//
// What lies past the edge decides the problem: a value held at 0 there, or one equal to the value at the edge, so
// that nothing flows across. With the second, or on a torus, a constant is sent to 0, and equations with the map
// have a solution only when the right-hand sides add up to 0.
/// <summary>Minus the Laplacian of a function on the cells of a box, by differences to the neighbors along each axis.</summary>
public sealed class GridLaplacian : ILinearMap
{
    private const int Outside = -1;

    // The neighbors of each cell, two for each axis, cell after cell.
    private readonly int[] _neighbors;
    private readonly double _scale;
    private readonly bool _heldAtTheEdge;

    /// <inheritdoc/>
    public int Rows { get; }

    /// <inheritdoc/>
    public int Columns => Rows;

    private int NeighborCount => _neighbors.Length / Rows;

    /// <summary>Creates the map of a box.</summary>
    /// <param name="box">The box, the cells of which number the coordinates.</param>
    /// <param name="spacing">The distance between neighbors.</param>
    /// <param name="heldAtTheEdge">Whether the function is 0 just outside a box that does not wrap, or is free there.</param>
    public GridLaplacian(LatticeBox box, double spacing, bool heldAtTheEdge = true)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spacing);
        (Rows, _scale, _heldAtTheEdge) = (box.CellCount, 1 / (spacing * spacing), heldAtTheEdge);
        LatticeVector[] steps = [.. Enumerable.Range(0, box.Dimensions).SelectMany(axis => new[] { StepAlong(box, axis, -1), StepAlong(box, axis, 1) })];
        _neighbors = [.. Enumerable.Range(0, Rows).SelectMany(cell => steps.Select(step => box.TryStep(cell, step, out var reached) ? reached : Outside))];
    }

    /// <inheritdoc/>
    public void Apply(ReadOnlySpan<double> vector, Span<double> image)
    {
        MapShape.Require(Rows, Columns, vector, image);
        var around = NeighborCount;

        for (var cell = 0; cell < Rows; cell++)
        {
            var sum = 0.0;

            foreach (var neighbor in _neighbors.AsSpan(cell * around, around))
            {
                if (neighbor != Outside)
                {
                    sum += vector[cell] - vector[neighbor];
                }
                else if (_heldAtTheEdge)
                {
                    sum += vector[cell];
                }
            }

            image[cell] = _scale * sum;
        }
    }

    private static LatticeVector StepAlong(LatticeBox box, int axis, int by)
    {
        var step = new int[box.Dimensions];
        step[axis] = by;

        return new([.. step]);
    }
}
