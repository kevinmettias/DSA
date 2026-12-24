namespace DSAExperimentation.Domain.Science.Materials;

/// <summary>Where a cell has lattice points besides its corners.</summary>
public enum LatticeCentering
{
    /// <summary>Nowhere.</summary>
    Primitive,

    /// <summary>In the middle of the two faces that edges a and b span.</summary>
    BaseCentered,

    /// <summary>In the middle of the cell.</summary>
    BodyCentered,

    /// <summary>In the middle of every face.</summary>
    FaceCentered,
}
