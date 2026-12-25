using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Clifford;

// Spin(2) is the unit elements a + b·e₁e₂ of the even part of the Clifford algebra of the plane. Since e₁e₂ squares to −1,
// multiplying by one is the matrix ((a, −b), (b, a)) with a² + b² = 1, a rotation. So Spin(2) is SO(2) as a group; what makes
// it the spin group is how it acts on vectors, x to s·x·s⁻¹, which turns them by twice the angle.
/// <summary>Spin(2) by the matrices of multiplying even elements.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TField">Their field, in which 2 is not 0.</typeparam>
public readonly struct Spin2MatrixLieGroup<TElement, TField> : IMatrixLieGroup<TElement, TField>
    where TField : struct, IField<TElement>
{
    /// <inheritdoc/>
    public static int MatrixSize => SpecialOrthogonalGroup<TElement, TField, Plane>.MatrixSize;

    /// <inheritdoc/>
    public static TElement[][] Basis => SpecialOrthogonalGroup<TElement, TField, Plane>.Basis;

    /// <inheritdoc/>
    public static bool Contains(TElement[] matrix) => SpecialOrthogonalGroup<TElement, TField, Plane>.Contains(matrix);

    private readonly struct Plane : IMatrixSize
    {
        public static int Size => 2;
    }
}
