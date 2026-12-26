using System.Numerics;
using DSAExperimentation.Operations.Modules.Algebras;
using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

// Each number x of the list gets a generator e of degree 1 with d(e) = x, and the products of generators are those of the
// exterior algebra. That d is a derivation leaves no choice for the products: taking the generators out one at a time, with
// signs that take turns, gives d(e₁e₂) = x₁e₂ − x₂e₁. Over a field the homology is 0 as soon as one number is not 0, and
// everything when all are.
//
// The elements of one degree are coordinates over the sets of that many generators, in ascending order of the sets as bit
// patterns.
/// <summary>The Koszul complex of a list of numbers: an exterior algebra whose differential takes generators to them.</summary>
/// <typeparam name="TField">The coefficient field.</typeparam>
public sealed class KoszulComplex<TField> : IDifferentialGradedAlgebra<TField>
    where TField : struct, IField<long>
{
    // Every set of generators is listed.
    private const int MostGenerators = 20;

    private readonly long[] _values;
    private readonly uint[][] _blades;
    private readonly CliffordAlgebra<long, TField> _products;

    /// <summary>Makes the complex of some numbers.</summary>
    /// <param name="values">The image of each generator under the differential, at most 20 of them.</param>
    public KoszulComplex(params IEnumerable<long> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        _values = [.. values];
        ArgumentOutOfRangeException.ThrowIfGreaterThan(_values.Length, MostGenerators, nameof(values));
        _products = new(_values.Select(_ => TField.Identity));

        var sets = Enumerable.Range(0, 1 << _values.Length).ToLookup(set => BitOperations.PopCount((uint)set), set => (uint)set);
        _blades = [.. Enumerable.Range(0, _values.Length + 1).Select(degree => sets[degree].ToArray())];
    }

    /// <inheritdoc/>
    public int DegreeCount => _blades.Length;

    /// <inheritdoc/>
    public int RankAt(int degree) => Blades(degree).Length;

    /// <inheritdoc/>
    public long[][] BoundaryAt(int degree)
    {
        var columns = Blades(degree);

        return degree == 0 ? [] : [.. _blades[degree - 1].Select(row => columns.Select(column => Entry(row, column)).ToArray())];
    }

    /// <inheritdoc/>
    public long[] Multiply(int leftDegree, long[] left, int rightDegree, long[] right)
    {
        var product = _products.Multiply(Element(leftDegree, left), Element(rightDegree, right)).Terms;

        return leftDegree + rightDegree < DegreeCount
            ? [.. _blades[leftDegree + rightDegree].Select(blade => product.TryGetValue(blade, out var coefficient) ? coefficient : TField.Identity)]
            : [];
    }

    // What taking one generator out of the column leaves in the row, with a sign for each generator that it has to pass.
    private long Entry(uint row, uint column)
    {
        var removed = column ^ row;

        if ((row & column) != row)
        {
            return TField.Identity;
        }

        var value = _values[BitOperations.TrailingZeroCount(removed)];
        return int.IsOddInteger(BitOperations.PopCount(row & (removed - 1))) ? TField.Invert(value) : value;
    }

    private FormalSum<uint, long> Element(int degree, long[] coordinates)
    {
        ArgumentNullException.ThrowIfNull(coordinates);
        var blades = Blades(degree);
        ArgumentOutOfRangeException.ThrowIfNotEqual(coordinates.Length, blades.Length, nameof(coordinates));

        return FreeModule<uint, long, TField>.Sum(coordinates.Zip(blades));
    }

    private uint[] Blades(int degree)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(degree);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(degree, DegreeCount);
        return _blades[degree];
    }
}
