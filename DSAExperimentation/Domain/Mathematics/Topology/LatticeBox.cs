using System.Collections.Immutable;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// A box of Z^n, a side's worth of points along each axis, its cells numbered from 0 with the last axis
// fastest, so a two-dimensional box numbers its cells row by row as GridRegion does, and what a step
// from one of its cells reaches. A bounded box ends at its faces, so a step off it reaches nothing; a
// wrapping one is the n-torus, Z^n taken modulo each side, so a step off one face comes back on the
// opposite one. On a torus narrower than a step, two steps can reach one cell; each step still counts
// once, as GridRegion counts them. It is GridRegion in any number of dimensions.
/// <summary>A box of the integer lattice Z^n, bounded or wrapped into a torus, and where steps from its cells land.</summary>
public readonly struct LatticeBox
{
    private readonly ImmutableArray<int> _sides;

    /// <summary>Initializes a box.</summary>
    /// <param name="sides">How many cells along each axis, the first axis first; at least one axis, each side at least one.</param>
    /// <param name="wraps">Whether a step off one face comes back on the opposite one.</param>
    public LatticeBox(ImmutableArray<int> sides, bool wraps)
    {
        ArgumentOutOfRangeException.ThrowIfZero(sides.Length, nameof(sides));

        foreach (var side in sides)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(side, 1, nameof(sides));
        }

        _sides = sides;
        Wraps = wraps;
        CellCount = sides.Aggregate(1, (count, side) => count * side);
    }

    /// <summary>Gets how many axes the box has.</summary>
    public int Dimensions => _sides.Length;

    /// <summary>Gets how many cells the box holds: the product of its sides.</summary>
    public int CellCount { get; }

    /// <summary>Gets whether the box wraps into a torus.</summary>
    public bool Wraps { get; }

    /// <summary>Gets how many cells lie along an axis.</summary>
    /// <param name="axis">The axis, from 0.</param>
    /// <returns>The box's side along it.</returns>
    public int Side(int axis) => _sides[axis];

    /// <summary>Finds a cell's coordinates.</summary>
    /// <param name="cell">The cell, numbered with the last axis fastest.</param>
    /// <returns>Its point, each coordinate from 0 below the side.</returns>
    public LatticeVector PointOf(int cell)
    {
        var coordinates = new int[Dimensions];

        for (var axis = Dimensions - 1; axis >= 0; axis--)
        {
            coordinates[axis] = cell % _sides[axis];
            cell /= _sides[axis];
        }

        return new LatticeVector(coordinates);
    }

    /// <summary>Finds the cell a step from a cell reaches, when it reaches one.</summary>
    /// <param name="cell">The cell stepped from.</param>
    /// <param name="step">The step, as many axes as the box.</param>
    /// <param name="reached">The cell reached; -1 when the step leaves a bounded box.</param>
    /// <returns>Whether the step reaches a cell: always on a torus, and in a bounded box when it stays inside.</returns>
    public bool TryStep(int cell, LatticeVector step, out int reached)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(step.Dimensions, Dimensions, nameof(step));

        var rest = cell;
        var stride = 1;
        reached = 0;

        for (var axis = Dimensions - 1; axis >= 0; axis--)
        {
            var side = _sides[axis];
            var moved = (rest % side) + step.Coordinate(axis);
            rest /= side;

            if (Wraps)
            {
                moved = LeastResidue.Of(moved, side);
            }
            else if ((uint)moved >= (uint)side)
            {
                reached = -1;
                return false;
            }

            reached += moved * stride;
            stride *= side;
        }

        return true;
    }
}
