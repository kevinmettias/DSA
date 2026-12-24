namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

// Every integer has a degree, though only finitely many are named: the rest share one, 0 for a set as it is built and 4
// for its complement. Without it a complement could not say that an element nobody named belongs to it.
/// <summary>A fuzzy subset of the integers valued in the five-element truth lattice.</summary>
public sealed class FuzzySet5
{
    private const int Full = 4;

    private readonly Dictionary<int, int> _truthValues;
    private readonly int _elsewhere;

    /// <summary>Builds a fuzzy set from membership degrees.</summary>
    /// <param name="truthValues">Element-to-degree map, degrees in 0..4; an element it leaves out has degree 0.</param>
    /// <exception cref="ArgumentOutOfRangeException">A degree is outside 0..4.</exception>
    public FuzzySet5(IReadOnlyDictionary<int, int> truthValues)
        : this(truthValues, 0)
    {
    }

    private FuzzySet5(IReadOnlyDictionary<int, int> truthValues, int elsewhere)
    {
        ArgumentNullException.ThrowIfNull(truthValues);

        if (truthValues.Values.Any(degree => degree is < 0 or > Full))
        {
            throw new ArgumentOutOfRangeException(nameof(truthValues), "A membership degree is between 0 and 4.");
        }

        _truthValues = new Dictionary<int, int>(truthValues);
        _elsewhere = elsewhere;
    }

    /// <summary>The membership degree of an element.</summary>
    /// <param name="element">The universe element.</param>
    /// <returns>The degree in 0..4.</returns>
    public int Membership(int element) => _truthValues.GetValueOrDefault(element, _elsewhere);

    /// <summary>The fuzzy complement with degree 4 - μ(x).</summary>
    /// <returns>The complement fuzzy set.</returns>
    public FuzzySet5 Complement() =>
        new(_truthValues.ToDictionary(pair => pair.Key, pair => Full - pair.Value), Full - _elsewhere);
}
