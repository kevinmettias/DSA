namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Finite diagonalization and reduction witnesses behind undecidability arguments.</summary>
public static class UndecidabilityModels
{
    /// <summary>Constructs the diagonal row differing from every program table row.</summary>
    /// <param name="haltingTable">A square finite program/input table.</param>
    /// <returns>The flipped diagonal row.</returns>
    public static bool[] DiagonalRow(IReadOnlyList<bool[]> haltingTable) =>
        Diagonalization.CantorDiagonal(haltingTable);

    /// <summary>Checks that a Rice semantic-property reduction is nontrivial.</summary>
    /// <param name="propertyOnHalting">The property value when the inner program halts.</param>
    /// <param name="propertyOnDiverging">The property value when it diverges.</param>
    /// <returns>True when the property distinguishes the two behaviors.</returns>
    public static bool IsNontrivialRiceReduction(bool propertyOnHalting, bool propertyOnDiverging) =>
        new RiceReduction(propertyOnHalting, propertyOnDiverging).IsNontrivial;
}
