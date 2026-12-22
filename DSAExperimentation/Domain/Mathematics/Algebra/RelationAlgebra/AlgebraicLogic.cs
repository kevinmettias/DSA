using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

// Algebraic logic over finite carriers: a relation algebra with identity, composition, converse
// and Boolean operations; a cylindric algebra adding existential quantifiers to U2's Boolean
// algebra; and the finite Lindenbaum-Tarski truth-table quotient (a U16-style quotient of formulas
// by logical equivalence). Stone duality and first-order validity remain documented relationships.
/// <summary>A relation algebra on a finite carrier type.</summary>
/// <typeparam name="TRelation">The relation representation.</typeparam>
public interface IRelationAlgebra<TRelation>
{
    /// <summary>The identity (diagonal) relation.</summary>
    static abstract TRelation Identity { get; }

    /// <summary>Composes two relations.</summary>
    /// <param name="left">The first relation.</param>
    /// <param name="right">The second relation.</param>
    /// <returns>The relational composition.</returns>
    static abstract TRelation Compose(TRelation left, TRelation right);

    /// <summary>The converse relation.</summary>
    /// <param name="value">The relation.</param>
    /// <returns>The transpose relation.</returns>
    static abstract TRelation Converse(TRelation value);

    /// <summary>The relational union.</summary>
    /// <param name="left">One relation.</param>
    /// <param name="right">The other relation.</param>
    /// <returns>Their union.</returns>
    static abstract TRelation Union(TRelation left, TRelation right);

    /// <summary>The relational intersection.</summary>
    /// <param name="left">One relation.</param>
    /// <param name="right">The other relation.</param>
    /// <returns>Their intersection.</returns>
    static abstract TRelation Intersect(TRelation left, TRelation right);

    /// <summary>The relational complement.</summary>
    /// <param name="value">The relation.</param>
    /// <returns>The complement relation.</returns>
    static abstract TRelation Complement(TRelation value);
}

/// <summary>A cylindric algebra: a U2 Boolean algebra with existential quantifiers.</summary>
/// <typeparam name="TElement">The algebra element type.</typeparam>
public interface ICylindricAlgebra<TElement> : IBooleanAlgebra<TElement>
{
    /// <summary>Projects an element along the given variable/coordinate.</summary>
    /// <param name="variable">The coordinate index.</param>
    /// <param name="value">The element.</param>
    /// <returns>The existential projection.</returns>
    static abstract TElement Exists(int variable, TElement value);
}

/// <summary>The relation algebra on the three-element carrier {0,1,2} encoded as a nine-bit mask.</summary>
public readonly struct FiniteRelationAlgebra3 : IRelationAlgebra<uint>
{
    private const int CarrierSize = 3;
    private const uint FullMask = (1u << (CarrierSize * CarrierSize)) - 1u;

    /// <inheritdoc/>
    public static uint Identity => (1u << 0) | (1u << 4) | (1u << 8);

    /// <inheritdoc/>
    public static uint Compose(uint left, uint right)
    {
        uint result = 0;

        for (var x = 0; x < CarrierSize; x++)
        {
            for (var y = 0; y < CarrierSize; y++)
            {
                if ((left & Bit(x, y)) == 0)
                {
                    continue;
                }

                for (var z = 0; z < CarrierSize; z++)
                {
                    if ((right & Bit(y, z)) != 0)
                    {
                        result |= Bit(x, z);
                    }
                }
            }
        }

        return result;
    }

    /// <inheritdoc/>
    public static uint Converse(uint value)
    {
        uint result = 0;

        for (var x = 0; x < CarrierSize; x++)
        {
            for (var y = 0; y < CarrierSize; y++)
            {
                if ((value & Bit(x, y)) != 0)
                {
                    result |= Bit(y, x);
                }
            }
        }

        return result;
    }

    /// <inheritdoc/>
    public static uint Union(uint left, uint right) => left | right;

    /// <inheritdoc/>
    public static uint Intersect(uint left, uint right) => left & right;

    /// <inheritdoc/>
    public static uint Complement(uint value) => (~value) & FullMask;

    private static uint Bit(int x, int y) => 1u << ((x * CarrierSize) + y);
}

/// <summary>The two-variable cylindric Boolean algebra over the four assignments of two Booleans.</summary>
public readonly struct CylindricAlgebra2 : ICylindricAlgebra<int>
{
    /// <inheritdoc/>
    public static int Top => 0b1111;

    /// <inheritdoc/>
    public static int Bottom => 0;

    /// <inheritdoc/>
    public static int Meet(int left, int right) => left & right;

    /// <inheritdoc/>
    public static int Join(int left, int right) => left | right;

    /// <inheritdoc/>
    public static int Complement(int value) => (~value) & Top;

    /// <inheritdoc/>
    public static int Exists(int variable, int value)
    {
        var result = 0;

        for (var assignment = 0; assignment < 4; assignment++)
        {
            if ((value & (1 << assignment)) == 0)
            {
                continue;
            }

            var variableZero = assignment & 1;
            var variableOne = (assignment >> 1) & 1;

            for (var other = 0; other < 4; other++)
            {
                var otherZero = other & 1;
                var otherOne = (other >> 1) & 1;
                var same = variable == 0
                    ? variableOne == otherOne
                    : variableZero == otherZero;

                if (same)
                {
                    result |= 1 << other;
                }
            }
        }

        return result;
    }
}

/// <summary>Finite Lindenbaum-Tarski truth-table quotient of propositional formulas.</summary>
public static class LindenbaumTarski
{
    /// <summary>The number of equivalence classes of formulas over a fixed finite valuation set.</summary>
    /// <param name="assignments">The number of valuations.</param>
    /// <returns>2^assignments truth-table classes.</returns>
    public static int QuotientSize(int assignments) => assignments < 0 ? 0 : 1 << assignments;

    /// <summary>Encodes a formula's truth table as its equivalence-class mask.</summary>
    /// <param name="evaluations">The formula's truth values on the assignments.</param>
    /// <returns>The bit-mask class.</returns>
    public static int TruthTableMask(ReadOnlySpan<bool> evaluations)
    {
        var mask = 0;

        for (var index = 0; index < evaluations.Length; index++)
        {
            if (evaluations[index])
            {
                mask |= 1 << index;
            }
        }

        return mask;
    }

    /// <summary>Says whether two truth-table masks lie in the same quotient class.</summary>
    /// <param name="left">One class mask.</param>
    /// <param name="right">The other class mask.</param>
    /// <returns>True when equal.</returns>
    public static bool Equivalent(int left, int right) => left == right;
}
