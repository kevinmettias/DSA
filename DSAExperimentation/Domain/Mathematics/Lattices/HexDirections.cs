using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Mathematics.Lattices;

// The hexagonal grid's neighbor table: a cell's six neighbors, clockwise from east, which is the east
// step's orbit under the lattice's sixth-turn rotation, so the table agrees with the lattice. The same
// six read as grid steps (HexStep.ToGridStep) are the neighborhood a parallelogram board laid out with
// GridRegion counts: Hex's rhombus, and a Life board on the hexagonal grid.
/// <summary>The hexagonal grid's six neighbors, as hexagonal steps and as the grid steps of a parallelogram board.</summary>
public static class HexDirections
{
    /// <summary>The six neighbors clockwise from east: east, southeast, southwest, west, northwest, northeast.</summary>
    public static readonly ImmutableArray<HexStep> Neighbors =
        [.. Enumerable.Range(0, HexStep.RotationOrder).Select(turns => LatticeSymmetry.Turn(HexStep.East, turns))];

    /// <summary>The six neighbors as grid steps on a parallelogram board's numbering, r as rows and q as columns, in the same order.</summary>
    public static readonly ImmutableArray<GridStep> AxialNeighbors = [.. Neighbors.Select(step => step.ToGridStep())];
}
