namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A rule that lets one list of symbols be replaced by another.</summary>
/// <param name="Left">The symbols that are replaced, at least one of them a nonterminal.</param>
/// <param name="Right">What takes their place.</param>
public sealed record RewritingRule(string Left, string Right);

// Chomsky's four types ("Three Models for the Description of Language", 1956) are conditions on the form of the rules, so a grammar
// is placed by looking at it. The class of its language is another matter: a grammar of a wide type can generate a regular language,
// and whether it does is undecidable already for context-free grammars.
/// <summary>A grammar whose rules may replace any list of symbols. Every symbol is one character.</summary>
public sealed class RewritingGrammar
{
    private readonly char _start;
    private readonly HashSet<char> _nonterminals;
    private readonly RewritingRule[] _rules;

    /// <summary>Creates a grammar.</summary>
    /// <param name="start">The nonterminal that every derivation starts from.</param>
    /// <param name="nonterminals">The symbols that no word of the language contains.</param>
    /// <param name="rules">The rules.</param>
    /// <exception cref="ArgumentException">The start is no nonterminal, or a rule replaces none.</exception>
    public RewritingGrammar(char start, IReadOnlyCollection<char> nonterminals, params IReadOnlyList<RewritingRule> rules)
    {
        ArgumentNullException.ThrowIfNull(nonterminals);
        ArgumentNullException.ThrowIfNull(rules);

        if (!nonterminals.Contains(start) || rules.Any(rule => !rule.Left.Any(nonterminals.Contains)))
        {
            throw new ArgumentException("The start must be a nonterminal, and every rule must replace one.");
        }

        (_start, _nonterminals, _rules) = (start, [.. nonterminals], [.. rules]);
    }

    /// <summary>The narrowest class whose rules have the form of these.</summary>
    /// <returns>The class. The language of the grammar lies in it, and may lie in a narrower one.</returns>
    public ChomskyClass Classify()
    {
        if (!_rules.All(rule => rule.Left.Length == 1))
        {
            return IsNoncontracting ? ChomskyClass.ContextSensitive : ChomskyClass.RecursivelyEnumerable;
        }

        // A single nonterminal, always at the same end: a finite automaton reads the word in one direction. With both ends allowed
        // the grammar S -> aT, T -> Sb would count.
        var isRightLinear = _rules.All(rule => !rule.Right.SkipLast(1).Any(_nonterminals.Contains));
        var isLeftLinear = _rules.All(rule => !rule.Right.Skip(1).Any(_nonterminals.Contains));
        return isRightLinear || isLeftLinear ? ChomskyClass.Regular : ChomskyClass.ContextFree;
    }

    // When no rule makes a list of symbols shorter, only lists no longer than the word can lead to it, and there are finitely many.
    /// <summary>Decides whether a word can be derived.</summary>
    /// <param name="word">The word.</param>
    /// <returns>True when the grammar generates it.</returns>
    /// <exception cref="InvalidOperationException">Some rule shortens what it replaces. No procedure decides that for every such grammar.</exception>
    public bool Generates(string word)
    {
        ArgumentNullException.ThrowIfNull(word);

        if (!IsNoncontracting)
        {
            throw new InvalidOperationException("Words can only be decided when no rule shortens what it replaces.");
        }

        if (word.Length == 0)
        {
            return _rules.Any(IsEmptyWordRule);
        }

        var seen = new HashSet<string> { _start.ToString() };
        var waiting = new Queue<string>(seen);

        while (waiting.TryDequeue(out var form))
        {
            if (form == word)
            {
                return true;
            }

            foreach (var next in _rules.SelectMany(rule => Rewritings(form, rule)).Where(next => next.Length <= word.Length && seen.Add(next)))
            {
                waiting.Enqueue(next);
            }
        }

        return false;
    }

    // The empty word needs a rule that shortens. It does no harm when it is for the start alone and the start never comes back.
    private bool IsNoncontracting => _rules.All(rule => rule.Left.Length <= rule.Right.Length || IsEmptyWordRule(rule));

    private bool IsEmptyWordRule(RewritingRule rule) =>
        rule.Left == _start.ToString() && rule.Right.Length == 0 && !_rules.Any(other => other.Right.Contains(_start));

    private static IEnumerable<string> Rewritings(string form, RewritingRule rule)
    {
        for (var at = form.IndexOf(rule.Left, StringComparison.Ordinal); at >= 0; at = form.IndexOf(rule.Left, at + 1, StringComparison.Ordinal))
        {
            yield return form[..at] + rule.Right + form[(at + rule.Left.Length)..];
        }
    }
}
