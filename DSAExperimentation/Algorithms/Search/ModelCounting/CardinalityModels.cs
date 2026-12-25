using System.Numerics;
using DSAExperimentation.Values.Numbers.Integers.Binomials;

namespace DSAExperimentation.Algorithms.Search.ModelCounting;

// The assignments CardinalityModelCounting found, answered with or without a total number of true
// variables. The search counted the constrained variables' assignments by how many they make true; the
// free variables, in no constraint, complete each one: with no total in any of 2^free ways, and to a
// total t an assignment making k true in C(free, t - k) ways, of which C(free - 1, t - k - 1) make a
// given free variable true. A total is what joins every part at once - Minesweeper's mine count - and
// it is answered here from the parts' convolved counts rather than searched as one more constraint.
//
// The counts are exact however large: 480 free variables with a total of 99 is C(480, 99), about
// 10^103. Two counts sharing a denominator compare their shares exactly, which is how a caller reads
// a variable's chance of being true when every model is equally likely.
/// <summary>The assignments meeting a set of cardinality constraints, counted in all and per variable, with or without a total.</summary>
public sealed class CardinalityModels
{
    // _holding[k]: the constrained variables' assignments making k of them true; _holdingWithTrue[v][k]:
    // those with variable v true, null for a free variable.
    private readonly BigInteger[] _holding;
    private readonly BigInteger[]?[] _holdingWithTrue;
    private readonly int _freeCount;
    private readonly BigInteger _constrained;
    private readonly BigInteger[] _completions;
    private readonly BigInteger[] _completionsWithOne;

    internal CardinalityModels(int freeCount, BigInteger[] holding, BigInteger[]?[] holdingWithTrue)
    {
        _freeCount = freeCount;
        _holding = holding;
        _holdingWithTrue = holdingWithTrue;
        _constrained = holding.Aggregate(BigInteger.Zero, BigInteger.Add);
        _completions = BinomialRow.Exact(freeCount);
        _completionsWithOne = freeCount == 0 ? [] : BinomialRow.Exact(freeCount - 1);
        Count = _constrained << freeCount;
    }

    /// <summary>Gets how many variables the constraints were counted over.</summary>
    public int VariableCount => _holdingWithTrue.Length;

    /// <summary>Gets how many assignments meet every constraint, whatever number of variables they make true; zero when none does.</summary>
    public BigInteger Count { get; }

    /// <summary>Counts the assignments meeting every constraint that make a variable true.</summary>
    /// <param name="variable">The variable, from 0.</param>
    /// <returns>How many of them make it true.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The variable is not one of those counted.</exception>
    public BigInteger CountWithTrue(int variable)
    {
        var row = RowOf(variable);

        return row is not null ? row.Aggregate(BigInteger.Zero, BigInteger.Add) << _freeCount
            : _constrained << (_freeCount - 1);
    }

    /// <summary>Counts the assignments meeting every constraint that make exactly a number of variables true.</summary>
    /// <param name="trueCount">The total number of variables true.</param>
    /// <returns>How many assignments meet every constraint with that many true; zero for a total none has.</returns>
    public BigInteger CountHolding(int trueCount) => Completed(_holding, _completions, trueCount);

    /// <summary>Counts the assignments meeting every constraint that make exactly a number of variables true, one of them a given variable.</summary>
    /// <param name="trueCount">The total number of variables true.</param>
    /// <param name="variable">The variable, from 0.</param>
    /// <returns>How many of them make the variable true.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The variable is not one of those counted.</exception>
    public BigInteger CountHoldingWithTrue(int trueCount, int variable)
    {
        var row = RowOf(variable);

        return row is not null ? Completed(row, _completions, trueCount)
            : Completed(_holding, _completionsWithOne, trueCount - 1);
    }

    // No assignment at all: every variable counted free over an empty set of constrained assignments.
    internal static CardinalityModels None(int variableCount) =>
        new(variableCount, [BigInteger.Zero], new BigInteger[]?[variableCount]);

    // C(n, chosen) read from row n, zero for a choice the row does not hold: fewer than none, or more
    // than the free variables.
    private static BigInteger Ways(BigInteger[] row, int chosen) => (uint)chosen < (uint)row.Length ? row[chosen] : BigInteger.Zero;

    // Each constrained assignment making k true, completed by the free variables to the total.
    private static BigInteger Completed(BigInteger[] holding, BigInteger[] completions, int trueCount)
    {
        var count = BigInteger.Zero;

        for (var constrainedTrue = 0; constrainedTrue < holding.Length; constrainedTrue++)
        {
            count += holding[constrainedTrue] * Ways(completions, trueCount - constrainedTrue);
        }

        return count;
    }

    private BigInteger[]? RowOf(int variable)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(variable);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(variable, VariableCount);

        return _holdingWithTrue[variable];
    }
}
