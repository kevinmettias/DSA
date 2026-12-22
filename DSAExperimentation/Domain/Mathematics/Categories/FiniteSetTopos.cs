namespace DSAExperimentation.Domain.Mathematics.Categories;

// The finite topos of finite sets: terminal object 1, products, pullbacks and the two-element
// subobject classifier Ω={0,1} with truth morphism 1→Ω selecting 1. Every subset A ⊆ X has a
// characteristic morphism χ_A: X→Ω, and the pullback of truth along χ_A recovers A.
/// <summary>Finite-limit and subobject-classifier operations in the category of finite sets.</summary>
public static class FiniteSetTopos
{
    /// <summary>The terminal object, a one-element finite set.</summary>
    public const int TerminalObject = 1;

    /// <summary>The subobject classifier Ω = {0 (false), 1 (true)}.</summary>
    public const int SubobjectClassifier = 2;

    /// <summary>The truth morphism 1 → Ω selecting true.</summary>
    public static FiniteFunction TruthMorphism => new(TerminalObject, SubobjectClassifier, _ => 1);

    /// <summary>The binary product cardinality.</summary>
    /// <param name="left">The left object cardinality.</param>
    /// <param name="right">The right object cardinality.</param>
    /// <returns>The product cardinality.</returns>
    public static int Product(int left, int right) => left * right;

    /// <summary>Enumerates the pullback pairs (x,y) with left(x) = right(y).</summary>
    /// <param name="left">The left map.</param>
    /// <param name="right">The right map.</param>
    /// <returns>The pullback elements as source-index pairs.</returns>
    public static IReadOnlyList<(int X, int Y)> Pullback(FiniteFunction left, FiniteFunction right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var pairs = new List<(int X, int Y)>();

        for (var x = 0; x < left.SourceSize; x++)
        {
            for (var y = 0; y < right.SourceSize; y++)
            {
                if (left.Apply(x) == right.Apply(y))
                {
                    pairs.Add((x, y));
                }
            }
        }

        return pairs;
    }

    /// <summary>The characteristic morphism χ_A: X → Ω for a subset A of X.</summary>
    /// <param name="domainSize">The size of X.</param>
    /// <param name="subset">The elements of A.</param>
    /// <returns>The characteristic map.</returns>
    public static FiniteFunction CharacteristicMorphism(int domainSize, IReadOnlyList<int> subset)
    {
        ArgumentNullException.ThrowIfNull(subset);
        ArgumentOutOfRangeException.ThrowIfNegative(domainSize);
        var members = subset.ToHashSet();

        foreach (var element in members)
        {
            if (element < 0 || element >= domainSize)
            {
                throw new ArgumentOutOfRangeException(nameof(subset));
            }
        }

        return new FiniteFunction(domainSize, SubobjectClassifier, element => members.Contains(element) ? 1 : 0);
    }

    /// <summary>Recovers the subset A as the pullback of truth along its characteristic morphism.</summary>
    /// <param name="characteristic">The characteristic morphism X → Ω.</param>
    /// <returns>The elements of X classified as true.</returns>
    public static IReadOnlyList<int> SubobjectFromCharacteristic(FiniteFunction characteristic)
    {
        ArgumentNullException.ThrowIfNull(characteristic);
        var subset = new List<int>();

        for (var element = 0; element < characteristic.SourceSize; element++)
        {
            if (characteristic.Apply(element) == 1)
            {
                subset.Add(element);
            }
        }

        return subset;
    }
}
