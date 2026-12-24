using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Science.Materials;

// Seven cells and four centerings make twenty-eight pairs, of which fourteen are the different lattices
// (Bravais, 1850). The others are one of the fourteen in another cell, as a face-centered tetragonal
// lattice is a body-centered one turned by 45 degrees, or lose the symmetry their cell promises, as a cube
// with two centered faces does. The symbols are Pearson's, the first letter for the crystal's family and
// the second for the centering; a rhombohedral lattice is R, whose own cell is primitive.
/// <summary>One of the fourteen lattices in space that differ in symmetry.</summary>
/// <param name="System">The symmetry.</param>
/// <param name="Centering">Where the cell that shows it has points besides the corners.</param>
public readonly record struct BravaisLattice(LatticeSystem System, LatticeCentering Centering)
{
    /// <summary>The fourteen, from the least symmetric.</summary>
    public static ImmutableArray<BravaisLattice> All { get; } =
    [
        new(LatticeSystem.Triclinic, LatticeCentering.Primitive),
        new(LatticeSystem.Monoclinic, LatticeCentering.Primitive),
        new(LatticeSystem.Monoclinic, LatticeCentering.BaseCentered),
        new(LatticeSystem.Orthorhombic, LatticeCentering.Primitive),
        new(LatticeSystem.Orthorhombic, LatticeCentering.BaseCentered),
        new(LatticeSystem.Orthorhombic, LatticeCentering.BodyCentered),
        new(LatticeSystem.Orthorhombic, LatticeCentering.FaceCentered),
        new(LatticeSystem.Tetragonal, LatticeCentering.Primitive),
        new(LatticeSystem.Tetragonal, LatticeCentering.BodyCentered),
        new(LatticeSystem.Rhombohedral, LatticeCentering.Primitive),
        new(LatticeSystem.Hexagonal, LatticeCentering.Primitive),
        new(LatticeSystem.Cubic, LatticeCentering.Primitive),
        new(LatticeSystem.Cubic, LatticeCentering.BodyCentered),
        new(LatticeSystem.Cubic, LatticeCentering.FaceCentered),
    ];

    /// <summary>The Pearson symbol, such as "cF" for the face-centered cubic lattice.</summary>
    public string Symbol => System == LatticeSystem.Rhombohedral ? "hR" : $"{"amotRhc"[(int)System]}{"PSIF"[(int)Centering]}";

    /// <summary>How many lattice points the cell holds, its corners counting as one.</summary>
    public int PointsPerCell => Centering switch
    {
        LatticeCentering.Primitive => 1,
        LatticeCentering.FaceCentered => 4,
        _ => 2,
    };

    /// <summary>How many rotations and reflections about a point leave the lattice as it was.</summary>
    public int PointSymmetries => System switch
    {
        LatticeSystem.Triclinic => 2,
        LatticeSystem.Monoclinic => 4,
        LatticeSystem.Orthorhombic => 8,
        LatticeSystem.Tetragonal => 16,
        LatticeSystem.Rhombohedral => 12,
        LatticeSystem.Hexagonal => 24,
        _ => 48,
    };

    /// <inheritdoc/>
    public override string ToString() => Symbol;
}
