namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

/// <summary>A fuzzy subset of a finite universe valued in the five-element truth lattice.</summary>
public sealed class FuzzySet5
{
    private readonly Dictionary<int, int> _truthValues;

    /// <summary>Builds a fuzzy set from membership degrees.</summary>
    /// <param name="truthValues">Element-to-degree map, degrees in 0..4.</param>
    public FuzzySet5(IReadOnlyDictionary<int, int> truthValues)
    {
        ArgumentNullException.ThrowIfNull(truthValues);
        _truthValues = new Dictionary<int, int>(truthValues);
    }

    /// <summary>The membership degree of an element (0 outside the support).</summary>
    /// <param name="element">The universe element.</param>
    /// <returns>The degree in 0..4.</returns>
    public int Membership(int element) => _truthValues.TryGetValue(element, out var value) ? value : 0;

    /// <summary>The fuzzy complement with degree 4 - μ(x).</summary>
    /// <returns>The complement fuzzy set.</returns>
    public FuzzySet5 Complement()
    {
        var result = new Dictionary<int, int>();

        foreach (var pair in _truthValues)
        {
            result[pair.Key] = 4 - pair.Value;
        }

        return new FuzzySet5(result);
    }
}
