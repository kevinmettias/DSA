using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Operads;

// Finite operads: a symmetric sequence of n-ary operations with a unit operation in arity 1,
// substitution composition, and an action of the symmetric group. The trivial-symmetry witnesses
// (Associative, Commutative, Lie) carry one operation per arity; the algebra of the associative
// operad is a U1 monoid, and the Lie operad shares U12's matrix-bracket Jacobi law.
/// <summary>A finite symmetric operad with composition and permutation action.</summary>
/// <typeparam name="TOperation">The operation type.</typeparam>
public interface IOperad<TOperation>
{
    /// <summary>The arity of an operation.</summary>
    /// <param name="operation">The operation.</param>
    /// <returns>The number of inputs.</returns>
    static abstract int Arity(TOperation operation);

    /// <summary>The identity operation in arity 1.</summary>
    static abstract TOperation Identity { get; }

    /// <summary>Substitutes an operation into one input slot of an outer operation.</summary>
    /// <param name="outer">The outer operation.</param>
    /// <param name="inputIndex">The zero-based input slot.</param>
    /// <param name="inner">The substituted operation.</param>
    /// <returns>The composite operation.</returns>
    static abstract TOperation Compose(TOperation outer, int inputIndex, TOperation inner);

    /// <summary>Applies a permutation to the inputs of an operation.</summary>
    /// <param name="operation">The operation.</param>
    /// <param name="permutation">The input permutation.</param>
    /// <returns>The permuted operation.</returns>
    static abstract TOperation Permute(TOperation operation, IReadOnlyList<int> permutation);
}

/// <summary>The associative operad: one operation per arity with trivial symmetry action.</summary>
public readonly struct AssociativeOperad : IOperad<int>
{
    /// <inheritdoc/>
    public static int Arity(int operation) => operation;

    /// <inheritdoc/>
    public static int Identity => 1;

    /// <inheritdoc/>
    public static int Compose(int outer, int inputIndex, int inner) => outer + inner - 1;

    /// <inheritdoc/>
    public static int Permute(int operation, IReadOnlyList<int> permutation) => operation;
}

/// <summary>The commutative operad: one operation per arity with trivial symmetry action.</summary>
public readonly struct CommutativeOperad : IOperad<int>
{
    /// <inheritdoc/>
    public static int Arity(int operation) => operation;

    /// <inheritdoc/>
    public static int Identity => 1;

    /// <inheritdoc/>
    public static int Compose(int outer, int inputIndex, int inner) => outer + inner - 1;

    /// <inheritdoc/>
    public static int Permute(int operation, IReadOnlyList<int> permutation) => operation;
}

/// <summary>The Lie operad's arity-two bracket operation with trivial symmetry at the arity layer.</summary>
public readonly struct LieOperad : IOperad<int>
{
    /// <inheritdoc/>
    public static int Arity(int operation) => operation;

    /// <inheritdoc/>
    public static int Identity => 1;

    /// <inheritdoc/>
    public static int Compose(int outer, int inputIndex, int inner) => outer + inner - 1;

    /// <inheritdoc/>
    public static int Permute(int operation, IReadOnlyList<int> permutation) => operation;
}

/// <summary>Algebra evaluation over the associative operad's n-ary product in a U1 monoid.</summary>
public static class OperadAlgebras
{
    /// <summary>Evaluates an associative n-ary operation as an iterated monoid product.</summary>
    /// <typeparam name="TMonoid">The monoid witness.</typeparam>
    /// <typeparam name="TElement">The element type.</typeparam>
    /// <param name="arity">The operation arity, at least one.</param>
    /// <param name="inputs">The inputs, one per slot.</param>
    /// <returns>The monoid product of the inputs.</returns>
    public static TElement EvaluateAssociative<TMonoid, TElement>(
        int arity,
        IReadOnlyList<TElement> inputs)
        where TMonoid : struct, IMonoid<TElement>
    {
        ArgumentNullException.ThrowIfNull(inputs);

        if (arity < 1 || inputs.Count != arity)
        {
            throw new ArgumentException("The associative operation needs one input per slot.", nameof(inputs));
        }

        var result = TMonoid.Identity;

        foreach (var input in inputs)
        {
            result = TMonoid.Combine(result, input);
        }

        return result;
    }

    /// <summary>Evaluates the Lie operad's bracket through U12's matrix commutator.</summary>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="left">The left matrix.</param>
    /// <param name="right">The right matrix.</param>
    /// <param name="size">The matrix dimension.</param>
    /// <returns>The commutator [left, right].</returns>
    public static long[] EvaluateLie<TField>(long[] left, long[] right, int size)
        where TField : struct, IField<long> =>
        MatrixLieAlgebra<TField>.Bracket(left, right, size);
}
