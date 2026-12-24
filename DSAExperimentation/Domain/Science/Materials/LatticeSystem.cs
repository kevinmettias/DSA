namespace DSAExperimentation.Domain.Science.Materials;

// The seven ways a lattice can be symmetric about a point, which is how crystals' lattices are sorted.
// They are often called the seven crystal systems, and differ from those in one place: a trigonal crystal
// may sit on a rhombohedral lattice or on a hexagonal one, and it is the lattice that is sorted here.
/// <summary>The symmetry of a lattice in space, by the shape of the cell that shows it.</summary>
public enum LatticeSystem
{
    /// <summary>No edges equal and no angle right: only the inversion.</summary>
    Triclinic,

    /// <summary>One edge, b, square to the other two.</summary>
    Monoclinic,

    /// <summary>Three edges square to one another, a brick.</summary>
    Orthorhombic,

    /// <summary>A brick with a square base.</summary>
    Tetragonal,

    /// <summary>Equal edges at equal angles, a cube pulled along its diagonal.</summary>
    Rhombohedral,

    /// <summary>Two equal edges at 120 degrees and the third square to them.</summary>
    Hexagonal,

    /// <summary>A cube.</summary>
    Cubic,
}
