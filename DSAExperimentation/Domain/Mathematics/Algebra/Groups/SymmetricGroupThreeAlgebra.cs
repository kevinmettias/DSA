using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Transformations.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Groups;

// An element of the six-dimensional group algebra of S_3: coefficients of the six permutations in
// fixed basis order, compared by their coefficient sequences.
/// <summary>A finite combination of the six S_3 group elements.</summary>
public sealed class SymmetricGroupThreeElement : IEquatable<SymmetricGroupThreeElement>
{
    /// <summary>Builds an element from its six coefficients in basis order.</summary>
    /// <param name="coefficients">The six coefficients.</param>
    /// <exception cref="ArgumentException">The coefficient count is not six.</exception>
    public SymmetricGroupThreeElement(params long[] coefficients)
    {
        if (coefficients.Length != 6)
        {
            throw new ArgumentException("The S_3 group algebra has six basis coefficients.", nameof(coefficients));
        }

        Coefficients = [.. coefficients];
    }

    /// <summary>The six coefficients in SymmetricGroupThreeAlgebra's basis order.</summary>
    public IReadOnlyList<long> Coefficients { get; }

    /// <inheritdoc/>
    public bool Equals(SymmetricGroupThreeElement? other) =>
        other is not null && Coefficients.SequenceEqual(other.Coefficients);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is SymmetricGroupThreeElement other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var coefficient in Coefficients)
        {
            hash.Add(coefficient);
        }

        return hash.ToHashCode();
    }
}

// The group algebra of S_3 over a field witness as a noncommutative IRing: basis elements are the
// six permutations, multiplication is bilinear extension of permutation composition, and Identity is
// the zero combination while One is the identity permutation's basis element. S_3 over a field of
// characteristic not 2 or 3 is split semisimple and decomposes by Wedderburn into two one-dimensional
// matrix blocks (trivial and sign) and one two-dimensional matrix block (the standard representation).
/// <summary>The group algebra F[S_3] over a field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public readonly struct SymmetricGroupThreeAlgebra<TField>
    : IGroupAlgebra<TField, Permutation>, IRing<SymmetricGroupThreeElement>
    where TField : struct, IField<long>
{
    private const int GroupOrder = 6;

    private static readonly Permutation[] GroupElements =
    [
        Permutation.Identity(3),
        Permutation.FromCycles(3, [0, 1]),
        Permutation.FromCycles(3, [1, 2]),
        Permutation.FromCycles(3, [0, 2]),
        Permutation.FromCycles(3, [0, 1, 2]),
        Permutation.FromCycles(3, [0, 2, 1]),
    ];

    private static readonly int[,] Products = BuildProducts();

    /// <inheritdoc/>
    public static SymmetricGroupThreeElement Identity => new(new long[GroupOrder]);

    /// <inheritdoc/>
    public static SymmetricGroupThreeElement One
    {
        get
        {
            var coefficients = new long[GroupOrder];
            coefficients[0] = TField.One;
            return new(coefficients);
        }
    }

    /// <summary>The six basis permutations in coefficient order.</summary>
    public static IReadOnlyList<Permutation> Basis => GroupElements;

    /// <summary>The matrix-block dimensions of the Wedderburn decomposition: [1, 1, 2].</summary>
    public static IReadOnlyList<int> WedderburnBlockDimensions => [1, 1, 2];

    /// <inheritdoc/>
    public static SymmetricGroupThreeElement Combine(
        SymmetricGroupThreeElement left, SymmetricGroupThreeElement right)
    {
        var result = new long[GroupOrder];

        for (var index = 0; index < GroupOrder; index++)
        {
            result[index] = TField.Combine(left.Coefficients[index], right.Coefficients[index]);
        }

        return new(result);
    }

    /// <inheritdoc/>
    public static SymmetricGroupThreeElement Invert(SymmetricGroupThreeElement value) =>
        new([.. value.Coefficients.Select(TField.Invert)]);

    /// <inheritdoc/>
    public static SymmetricGroupThreeElement Multiply(
        SymmetricGroupThreeElement left, SymmetricGroupThreeElement right)
    {
        var result = new long[GroupOrder];

        for (var first = 0; first < GroupOrder; first++)
        {
            for (var second = 0; second < GroupOrder; second++)
            {
                var product = TField.Multiply(left.Coefficients[first], right.Coefficients[second]);
                var target = Products[first, second];
                result[target] = TField.Combine(result[target], product);
            }
        }

        return new(result);
    }

    /// <summary>Returns the basis element for a permutation of S_3.</summary>
    /// <param name="permutation">One of the six permutations.</param>
    /// <returns>The corresponding group-algebra basis element.</returns>
    public static SymmetricGroupThreeElement BasisOf(Permutation permutation)
    {
        var coefficients = new long[GroupOrder];

        for (var index = 0; index < GroupOrder; index++)
        {
            if (GroupElements[index].Equals(permutation))
            {
                coefficients[index] = TField.One;
                return new(coefficients);
            }
        }

        throw new ArgumentException("The permutation is not in S_3.", nameof(permutation));
    }

    private static int[,] BuildProducts()
    {
        var products = new int[GroupOrder, GroupOrder];

        for (var first = 0; first < GroupOrder; first++)
        {
            for (var second = 0; second < GroupOrder; second++)
            {
                var product = GroupElements[first].After(GroupElements[second]);

                for (var candidate = 0; candidate < GroupOrder; candidate++)
                {
                    if (GroupElements[candidate].Equals(product))
                    {
                        products[first, second] = candidate;
                        break;
                    }
                }
            }
        }

        return products;
    }
}
