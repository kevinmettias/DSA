using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// An L-infinity algebra weakens the Jacobi identity of a Lie algebra to one up to homotopy. Its brackets l_k, of arity k
// and degree 2 - k, are graded antisymmetric, and satisfy for each n
//
//     sum over i + j = n + 1 and over the (i, n - i) unshuffles of
//         (-1)^(i (j - 1)) chi l_j(l_i(x_s(1), ..., x_s(i)), x_s(i+1), ..., x_s(n)) = 0,
//
// where an unshuffle s picks which i inputs go into the inner bracket and keeps both groups in order, and chi is the sign
// of s times -1 for each pair of odd inputs it exchanges. For n = 3 and l1 = 0 this is the Jacobi identity.
/// <summary>A finite L-infinity algebra with brackets up to one arity, over a field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public interface ILInfinityAlgebra<TField> : IGradedOperations<TField>
    where TField : struct, IField<long>;

/// <summary>Checks the antisymmetry and the higher Jacobi relations of an L-infinity algebra on every tuple of basis elements.</summary>
public static class LInfinityLaws
{
    /// <summary>
    /// Checks the degrees and the antisymmetry of the brackets, and every relation on one through <paramref name="maxArity"/> inputs.
    /// </summary>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="algebra">The algebra candidate.</param>
    /// <param name="maxArity">
    /// The largest number of inputs whose relation is checked. The relations past twice the algebra's highest order less
    /// one hold whatever the brackets, because every composite in them has a zero bracket.
    /// </param>
    /// <returns>True when each bracket has its degree and its symmetry and every relation holds in the field.</returns>
    public static bool SatisfiesRelations<TField>(ILInfinityAlgebra<TField> algebra, int maxArity)
        where TField : struct, IField<long>
    {
        ArgumentNullException.ThrowIfNull(algebra);
        ArgumentOutOfRangeException.ThrowIfNegative(maxArity);

        return GradedOperations.AreHomogeneous(algebra)
            && AreAntisymmetric(algebra)
            && Enumerable.Range(1, maxArity).All(arity =>
                GradedOperations.BasisTuples(algebra.Dimension, arity).All(inputs => RelationHolds(algebra, inputs)));
    }

    // Exchanging neighbours is enough, since every permutation is a product of such exchanges.
    private static bool AreAntisymmetric<TField>(ILInfinityAlgebra<TField> algebra)
        where TField : struct, IField<long>
    {
        for (var order = 2; order <= algebra.MaxOrder; order++)
        {
            foreach (var inputs in GradedOperations.BasisTuples(algebra.Dimension, order))
            {
                for (var position = 0; position + 1 < order; position++)
                {
                    int[] exchanged = [.. inputs];
                    (exchanged[position], exchanged[position + 1]) = (inputs[position + 1], inputs[position]);
                    var isNegative = ExchangeIsNegative(algebra, inputs[position], inputs[position + 1]);

                    for (var output = 0; output < algebra.Dimension; output++)
                    {
                        var expected = algebra.Coefficient(order, exchanged, output);

                        if (algebra.Coefficient(order, inputs, output) != (isNegative ? TField.Invert(expected) : expected))
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }

    private static bool RelationHolds<TField>(ILInfinityAlgebra<TField> algebra, int[] inputs)
        where TField : struct, IField<long>
    {
        var sum = new long[algebra.Dimension];

        for (var chosen = 1u; chosen < 1u << inputs.Length; chosen++)
        {
            var innerOrder = BitOperations.PopCount(chosen);
            var outerOrder = inputs.Length + 1 - innerOrder;
            var (inner, rest) = (new List<int>(innerOrder), new List<int>(outerOrder));
            var isNegative = (innerOrder * (outerOrder - 1) & 1) != 0;

            for (var position = 0; position < inputs.Length; position++)
            {
                if ((chosen >> position & 1) == 0)
                {
                    rest.Add(inputs[position]);
                    continue;
                }

                inner.Add(inputs[position]);

                foreach (var passed in rest)
                {
                    isNegative ^= ExchangeIsNegative(algebra, passed, inputs[position]);
                }
            }

            GradedOperations.AddComposite(algebra, [], [.. inner], [.. rest], isNegative, sum);
        }

        return sum.All(coefficient => coefficient == TField.Identity);
    }

    // Two inputs change sign when they are exchanged, unless both are odd.
    private static bool ExchangeIsNegative<TField>(ILInfinityAlgebra<TField> algebra, int left, int right)
        where TField : struct, IField<long>
        => (algebra.BasisDegree(left) & algebra.BasisDegree(right) & 1) == 0;
}

// Three elements of degree 0 with the cross product as bracket, which is the Lie algebra so(3), and one element of
// degree -1 with l3(x, y, z) = level <x, [y, z]>. The invariance of the inner product makes that a 3-cocycle, which is
// the relation on four inputs, and it bounds nothing, so no level but 0 is equivalent to the plain Lie algebra.
/// <summary>The string Lie 2-algebra of so(3): its bracket, and the invariant 3-cocycle as a bracket of three.</summary>
/// <typeparam name="TModulus">The prime modulus of the coefficients.</typeparam>
/// <param name="level">The multiple of the cocycle, an integer.</param>
public sealed class StringLieTwoAlgebra<TModulus>(long level) : ILInfinityAlgebra<PrimeField<TModulus>>
    where TModulus : struct, IPrimeModulus
{
    private const int CentralElement = 3;

    /// <inheritdoc/>
    public int MaxOrder => 3;

    /// <inheritdoc/>
    public int Dimension => 4;

    /// <inheritdoc/>
    public int BasisDegree(int basis)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(basis);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(basis, CentralElement);

        return basis == CentralElement ? -1 : 0;
    }

    /// <inheritdoc/>
    public long Coefficient(int order, IReadOnlyList<int> inputs, int output)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        if (inputs.Contains(CentralElement))
        {
            return PrimeField<TModulus>.Identity;
        }

        return (order, output) switch
        {
            (2, < CentralElement) => PrimeField<TModulus>.Combine(OrientedVolume(inputs[0], inputs[1], output), PrimeField<TModulus>.Identity),
            (3, CentralElement) => PrimeField<TModulus>.Multiply(level % TModulus.Value, OrientedVolume(inputs[0], inputs[1], inputs[2])),
            _ => PrimeField<TModulus>.Identity,
        };
    }

    // The sign of (first, second, third) as an ordering of 0, 1 and 2, and 0 when two are equal.
    private static long OrientedVolume(int first, int second, int third)
        => (second - first) * (third - first) * (third - second) / 2;
}
