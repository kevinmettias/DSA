namespace DSAExperimentation.Operations.Measures.Hypotheses;

/// <summary>Least-consistent positive-data learner over a finite language class.</summary>
public sealed class FiniteLanguageLearner
{
    private readonly IReadOnlyList<IReadOnlySet<string>> _languages;
    private readonly List<string> _seen = [];
    private readonly List<int?> _guesses = [];

    /// <summary>Creates the learner from a nonempty finite class of languages.</summary>
    /// <param name="languages">The language sets.</param>
    public FiniteLanguageLearner(IReadOnlyList<IReadOnlySet<string>> languages)
    {
        ArgumentNullException.ThrowIfNull(languages);
        if (languages.Count == 0)
        {
            throw new ArgumentException("At least one language is required.", nameof(languages));
        }

        _languages = [.. languages];
    }

    /// <summary>The guesses emitted so far.</summary>
    public IReadOnlyList<int?> Guesses => _guesses;

    /// <summary>Feeds one positive string and records the least consistent guess.</summary>
    /// <param name="text">One observed positive string.</param>
    public void Observe(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        _seen.Add(text);
        var best = -1;
        for (var index = 0; index < _languages.Count; index++)
        {
            if (_seen.All(_languages[index].Contains)
                && (best < 0 || _languages[index].Count < _languages[best].Count))
            {
                best = index;
            }
        }

        _guesses.Add(best >= 0 ? best : null);
    }
}
