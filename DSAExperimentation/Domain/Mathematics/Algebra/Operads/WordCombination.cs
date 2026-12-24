using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Operads;

/// <summary>A combination, with whole coefficients, of products in which each of some inputs occurs once.</summary>
public sealed class WordCombination : IEquatable<WordCombination>
{
    private readonly Dictionary<Permutation, long> _terms;

    private WordCombination(int arity, Dictionary<Permutation, long> terms) => (Arity, _terms) = (arity, terms);

    /// <summary>The number of inputs.</summary>
    public int Arity { get; }

    /// <summary>The words with a coefficient other than 0. A word sends each position to the input there.</summary>
    public IReadOnlyDictionary<Permutation, long> Terms => _terms;

    /// <summary>One word with the coefficient 1.</summary>
    /// <param name="word">The input at each position.</param>
    /// <returns>The combination.</returns>
    public static WordCombination Word(Permutation word) => new(word.Degree, new() { [word] = 1 });

    /// <summary>Adds words up.</summary>
    /// <param name="arity">The number of inputs.</param>
    /// <param name="terms">Words of all the inputs with their coefficients; a word may come more than once.</param>
    /// <returns>The combination.</returns>
    public static WordCombination Sum(int arity, IEnumerable<(Permutation Word, long Coefficient)> terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        var sums = new Dictionary<Permutation, long>();

        foreach (var (word, coefficient) in terms)
        {
            if (word.Degree != arity)
            {
                throw new ArgumentException("A word has another number of inputs.", nameof(terms));
            }

            sums[word] = checked(sums.GetValueOrDefault(word) + coefficient);
        }

        foreach (var word in sums.Where(term => term.Value == 0).Select(term => term.Key).ToArray())
        {
            sums.Remove(word);
        }

        return new(arity, sums);
    }

    /// <summary>Adds two combinations of the same inputs.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>Their sum.</returns>
    public static WordCombination operator +(WordCombination left, WordCombination right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return Sum(left.Arity, left._terms.Concat(right._terms).Select(term => (term.Key, term.Value)));
    }

    /// <summary>Subtracts a combination from one of the same inputs.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>Their difference.</returns>
    public static WordCombination operator -(WordCombination left, WordCombination right) => left + (-1 * right);

    /// <summary>Multiplies all coefficients.</summary>
    /// <param name="factor">The factor.</param>
    /// <param name="combination">The combination.</param>
    /// <returns>The multiple.</returns>
    public static WordCombination operator *(long factor, WordCombination combination)
    {
        ArgumentNullException.ThrowIfNull(combination);
        return Sum(combination.Arity, combination._terms.Select(term => (term.Key, checked(factor * term.Value))));
    }

    /// <inheritdoc/>
    public bool Equals(WordCombination? other) => other is not null && Arity == other.Arity && _terms.Count == other._terms.Count
        && _terms.All(term => other._terms.GetValueOrDefault(term.Key) == term.Value);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as WordCombination);

    // The terms have no order, so what they add to the code must not depend on one.
    /// <inheritdoc/>
    public override int GetHashCode() =>
        _terms.Aggregate(Arity, (code, term) => code ^ HashCode.Combine(term.Key, term.Value));
}
