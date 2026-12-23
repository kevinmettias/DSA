namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite non-abelian SU(2) Yang-Mills curvature F = dA + A∧A witness.</summary>
public static class YangMills
{
    /// <summary>Computes SU(2) curvature from two Pauli-generator components and derivative terms.</summary>
    /// <param name="firstField">Coefficient of A_0 along Pauli X.</param>
    /// <param name="secondField">Coefficient of A_1 along Pauli Y.</param>
    /// <param name="derivative0A1">The ∂_0 A_1 derivative coefficient.</param>
    /// <param name="derivative1A0">The ∂_1 A_0 derivative coefficient.</param>
    /// <returns>The 2×2 field-strength matrix.</returns>
    public static ComplexMatrix2 Su2Curvature(
        double firstField, double secondField, double derivative0A1 = 0.0, double derivative1A0 = 0.0)
    {
        var x = QubitOperations.PauliX;
        var y = QubitOperations.PauliY;
        var a0 = Scale(x, firstField);
        var a1 = Scale(y, secondField);
        var derivative = Add(Scale(y, derivative0A1), Scale(x, -derivative1A0));
        var commutator = Subtract(a0 * a1, a1 * a0);
        return Add(derivative, commutator);
    }

    /// <summary>Checks that the non-abelian commutator term is nonzero for orthogonal SU(2) fields.</summary>
    /// <param name="firstField">Coefficient of A_0 along Pauli X.</param>
    /// <param name="secondField">Coefficient of A_1 along Pauli Y.</param>
    /// <returns>True when F includes a nonzero A∧A commutator contribution.</returns>
    public static bool NonAbelianTermIsNonzero(double firstField, double secondField)
    {
        var curvature = Su2Curvature(firstField, secondField);
        return curvature.A.Magnitude + curvature.B.Magnitude
            + curvature.C.Magnitude + curvature.D.Magnitude > 1e-9;
    }

    /// <summary>Checks that commuting U(1) fields have zero commutator contribution.</summary>
    /// <param name="firstField">The first U(1) field value.</param>
    /// <param name="secondField">The second U(1) field value.</param>
    /// <returns>True when the matrix commutator vanishes.</returns>
    public static bool AbelianFieldsCommute(double firstField, double secondField)
    {
        var identity = ComplexMatrix2.Identity;
        var a0 = Scale(identity, firstField);
        var a1 = Scale(identity, secondField);
        var commutator = Subtract(a0 * a1, a1 * a0);
        return commutator.A.Magnitude + commutator.B.Magnitude
            + commutator.C.Magnitude + commutator.D.Magnitude <= 1e-9;
    }

    private static ComplexMatrix2 Scale(ComplexMatrix2 matrix, double scalar) =>
        new(matrix.A * scalar, matrix.B * scalar, matrix.C * scalar, matrix.D * scalar);

    private static ComplexMatrix2 Add(ComplexMatrix2 left, ComplexMatrix2 right) => left + right;

    private static ComplexMatrix2 Subtract(ComplexMatrix2 left, ComplexMatrix2 right) =>
        new(left.A - right.A, left.B - right.B, left.C - right.C, left.D - right.D);
}
