namespace DSAExperimentation.Domain.Mathematics.Lattices;

// A step on the hexagonal grid in axial coordinates (q, r): q across, r down, and the third cube
// coordinate -q - r. A hexagonal grid's cells sit on the triangular lattice A2, whose smallest
// rotation is a sixth of a turn: in cube coordinates (x, y, z) goes to (-z, -x, -y), which in axial
// coordinates takes (q, r) to (-r, q + r), and swapping two cube coordinates mirrors it. A step's
// distance is how many cells it crosses, half its cube coordinates' absolute sum. A cell's six
// neighbors are one step's orbit under the rotation (HexDirections). Read with q as a column and r as
// a row, the cells of a parallelogram of the hexagonal grid are a rectangle of the square lattice's
// numbering (ToGridStep), so a board laid out with GridRegion only needs the hexagonal neighborhood.
/// <summary>A step on the hexagonal grid in axial coordinates, with the lattice's sixth-turn rotation and mirror.</summary>
/// <param name="DeltaQ">How far the step goes across, along the axial q axis.</param>
/// <param name="DeltaR">How far the step goes down, along the axial r axis.</param>
public readonly record struct HexStep(int DeltaQ, int DeltaR) : IPlanarLatticeStep<HexStep>
{
    private const int SixthTurnsPerTurn = 6;
    private const int CubeHalves = 2;

    /// <summary>Six: the lattice turns in sixths.</summary>
    public static int RotationOrder => SixthTurnsPerTurn;

    /// <summary>The step that goes nowhere.</summary>
    public static HexStep AdditiveIdentity { get; } = new(0, 0);

    /// <summary>One cell east: (1, 0).</summary>
    public static HexStep East { get; } = new(1, 0);

    /// <summary>How many cells away the step lands: half the cube coordinates' absolute sum.</summary>
    public int Distance => (Math.Abs(DeltaQ) + Math.Abs(DeltaR) + Math.Abs(DeltaQ + DeltaR)) / CubeHalves;

    /// <summary>Adds two steps, coordinate by coordinate.</summary>
    /// <param name="left">The first step.</param>
    /// <param name="right">The second step.</param>
    /// <returns>The step that goes as far as both together.</returns>
    public static HexStep operator +(HexStep left, HexStep right) =>
        new(left.DeltaQ + right.DeltaQ, left.DeltaR + right.DeltaR);

    /// <summary>Negates a step.</summary>
    /// <param name="step">The step.</param>
    /// <returns>The step going the opposite way.</returns>
    public static HexStep operator -(HexStep step) => new(-step.DeltaQ, -step.DeltaR);

    /// <summary>Turns a step a sixth of a turn clockwise, as the grid is drawn with r growing down.</summary>
    /// <param name="step">The step to turn.</param>
    /// <returns>The step turned: (q, r) becomes (-r, q + r).</returns>
    public static HexStep Rotate(HexStep step) => new(-step.DeltaR, step.DeltaQ + step.DeltaR);

    /// <summary>Mirrors a step by swapping its axial coordinates, a line of the lattice's symmetry.</summary>
    /// <param name="step">The step to mirror.</param>
    /// <returns>The step's mirror image.</returns>
    public static HexStep Reflect(HexStep step) => new(step.DeltaR, step.DeltaQ);

    /// <summary>Reads the step on the square lattice's numbering of a parallelogram board: r as rows, q as columns.</summary>
    /// <returns>The grid step down DeltaR rows and across DeltaQ columns.</returns>
    public GridStep ToGridStep() => new(DeltaR, DeltaQ);
}
