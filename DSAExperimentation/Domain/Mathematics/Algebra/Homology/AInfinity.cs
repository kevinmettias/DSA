using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Homology;

// An A-infinity algebra weakens the associativity of a differential graded algebra to associativity up to homotopy. Its
// operations m_k, of arity k and degree 2 - k, satisfy for each n
//
//     sum over r + s + t = n of (-1)^(r + s t) m_{r+1+t}(1^r, m_s, 1^t) = 0,
//
// and moving m_s past the first r inputs costs (-1)^(s (|a_1| + ... + |a_r|)), since m_s has the parity of s. For n = 1
// this says that m1 is a differential, for n = 2 that it is a derivation of m2, and for n = 3 that m2 is associative up
// to the homotopy m3.
/// <summary>A finite A-infinity algebra with operations up to one arity, over a field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public interface IAInfinityAlgebra<TField> : IGradedOperations<TField>
    where TField : struct, IField<long>;

/// <summary>Checks the Stasheff relations of an A-infinity algebra on every tuple of basis elements.</summary>
public static class AInfinityLaws
{
    /// <summary>Checks the degrees of the operations and every relation on one through <paramref name="maxArity"/> inputs.</summary>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="algebra">The algebra candidate.</param>
    /// <param name="maxArity">
    /// The largest number of inputs whose relation is checked. The relations past twice the algebra's highest order less
    /// one hold whatever the operations, because every composite in them has a zero operation.
    /// </param>
    /// <returns>True when each operation has its degree and every relation holds in the field.</returns>
    public static bool SatisfiesRelations<TField>(IAInfinityAlgebra<TField> algebra, int maxArity)
        where TField : struct, IField<long>
    {
        ArgumentNullException.ThrowIfNull(algebra);
        ArgumentOutOfRangeException.ThrowIfNegative(maxArity);

        return GradedOperations.AreHomogeneous(algebra)
            && Enumerable.Range(1, maxArity).All(arity =>
                GradedOperations.BasisTuples(algebra.Dimension, arity).All(inputs => RelationHolds(algebra, inputs)));
    }

    private static bool RelationHolds<TField>(IAInfinityAlgebra<TField> algebra, int[] inputs)
        where TField : struct, IField<long>
    {
        var sum = new long[algebra.Dimension];
        var degreeBefore = 0;

        for (var before = 0; before < inputs.Length; before++)
        {
            for (var length = 1; length <= inputs.Length - before; length++)
            {
                var after = inputs.Length - before - length;
                var isNegative = ((before + length * (after + degreeBefore)) & 1) != 0;
                GradedOperations.AddComposite(
                    algebra, inputs.AsSpan(0, before), inputs.AsSpan(before, length), inputs.AsSpan(before + length), isNegative, sum);
            }

            degreeBefore += algebra.BasisDegree(inputs[before]);
        }

        return sum.All(coefficient => coefficient == TField.Identity);
    }
}

// The basis runs through the chain complex degree by degree. The differential of a chain complex lowers degree and m1
// raises it, so an element of homological degree n has cohomological degree -n.
/// <summary>A differential graded algebra read as an A-infinity algebra: m1 its differential, m2 its product, nothing above.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public sealed class StrictAInfinityAlgebra<TField> : IAInfinityAlgebra<TField>
    where TField : struct, IField<long>
{
    private readonly IDifferentialGradedAlgebra<TField> _algebra;
    private readonly (int Degree, int Index)[] _basis;

    /// <summary>Reads a differential graded algebra on the union of its degrees' bases.</summary>
    /// <param name="algebra">The differential graded algebra.</param>
    public StrictAInfinityAlgebra(IDifferentialGradedAlgebra<TField> algebra)
    {
        ArgumentNullException.ThrowIfNull(algebra);
        _algebra = algebra;
        _basis =
        [
            .. Enumerable.Range(0, algebra.DegreeCount)
                .SelectMany(degree => Enumerable.Range(0, algebra.RankAt(degree)).Select(index => (degree, index))),
        ];
    }

    /// <inheritdoc/>
    public int MaxOrder => 2;

    /// <inheritdoc/>
    public int Dimension => _basis.Length;

    /// <inheritdoc/>
    public int BasisDegree(int basis) => -_basis[basis].Degree;

    /// <inheritdoc/>
    public long Coefficient(int order, IReadOnlyList<int> inputs, int output)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var (degree, index) = _basis[output];
        var left = _basis[inputs[0]];

        if (order == 1)
        {
            return left.Degree == degree + 1 ? _algebra.BoundaryAt(left.Degree)[index][left.Index] : TField.Identity;
        }

        if (order != 2 || left.Degree + _basis[inputs[1]].Degree != degree)
        {
            return TField.Identity;
        }

        var right = _basis[inputs[1]];

        return _algebra.Multiply(left.Degree, Unit(left), right.Degree, Unit(right))[index];
    }

    private long[] Unit((int Degree, int Index) element)
    {
        var unit = new long[_algebra.RankAt(element.Degree)];
        unit[element.Index] = TField.One;

        return unit;
    }
}

// Basis 1, u and v in degrees 0, 1 and 2, with 1 the unit, u u = 0 and m_n(u, ..., u) = v. It is the cohomology of
// k[x]/(x^n) as an algebra over itself, cut off above degree 2, where the operation m_n is what is left of the relation
// x^n = 0. No change of coordinates removes m_n, because u is the only class in its degree and u u = 0.
/// <summary>The unital A-infinity algebra on classes 1, u and v whose one higher operation multiplies n copies of u to v.</summary>
/// <typeparam name="TModulus">The prime modulus of the coefficients.</typeparam>
/// <param name="order">The arity n of the higher operation, at least 3.</param>
public sealed class MasseyAInfinityAlgebra<TModulus>(int order) : IAInfinityAlgebra<PrimeField<TModulus>>
    where TModulus : struct, IPrimeModulus
{
    private const int UnitClass = 0;
    private const int LoopClass = 1;
    private const int ProductClass = 2;

    /// <inheritdoc/>
    public int MaxOrder { get; } = order >= 3 ? order : throw new ArgumentOutOfRangeException(nameof(order));

    /// <inheritdoc/>
    public int Dimension => 3;

    /// <inheritdoc/>
    public int BasisDegree(int basis)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(basis);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(basis, ProductClass);

        return basis;
    }

    /// <inheritdoc/>
    public long Coefficient(int order, IReadOnlyList<int> inputs, int output)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var isNonzero = order == 2
            ? (inputs[0] == UnitClass && inputs[1] == output) || (inputs[1] == UnitClass && inputs[0] == output)
            : order == MaxOrder && output == ProductClass && inputs.All(input => input == LoopClass);

        return isNonzero ? PrimeField<TModulus>.One : PrimeField<TModulus>.Identity;
    }
}
