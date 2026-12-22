namespace DSAExperimentation.Domain.Mathematics.Relation;

// A Galois connection between two ordered types: maps Left: T -> U and Right: U -> T such that
// Left(left) ≤_U right exactly when left ≤_T Right(right). The two order witnesses and the law are
// supplied to the law suite; this contract states the two adjoint maps.
/// <summary>The two adjoint maps of a Galois connection.</summary>
/// <typeparam name="T">The first ordered type.</typeparam>
/// <typeparam name="U">The second ordered type.</typeparam>
public interface IGaloisConnection<T, U>
{
    /// <summary>The left adjoint, from T to U.</summary>
    /// <param name="value">The value in T.</param>
    /// <returns>The image in U.</returns>
    static abstract U Left(T value);

    /// <summary>The right adjoint, from U to T.</summary>
    /// <param name="value">The value in U.</param>
    /// <returns>The image in T.</returns>
    static abstract T Right(U value);
}
