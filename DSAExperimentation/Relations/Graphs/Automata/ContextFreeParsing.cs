namespace DSAExperimentation.Relations.Graphs.Automata;

/// <summary>A production rule: a nonterminal rewriting to a sequence of grammar symbols.</summary>
/// <param name="Left">The left-hand nonterminal.</param>
/// <param name="Right">
/// The right-hand symbols. Each is the name of a nonterminal, or a terminal of one character that names none.
/// </param>
public sealed record GrammarRule(string Left, IReadOnlyList<string> Right)
{
    /// <summary>Builds a rule whose right-hand symbols are single characters.</summary>
    /// <param name="left">The left-hand nonterminal.</param>
    /// <param name="right">The right-hand symbols, one for each character.</param>
    public GrammarRule(string left, string right)
        : this(left, [.. right.Select(symbol => symbol.ToString())])
    {
    }
}

/// <summary>A context-free grammar whose nonterminals are named symbols and terminals are characters.</summary>
/// <param name="start">The start nonterminal.</param>
/// <param name="nonterminals">The nonterminal names.</param>
/// <param name="rules">The production rules.</param>
public sealed class ContextFreeGrammar(string start, IReadOnlySet<string> nonterminals, IReadOnlyList<GrammarRule> rules)
{
    /// <summary>The start nonterminal.</summary>
    public string Start => start;

    /// <summary>The nonterminal names.</summary>
    public IReadOnlySet<string> Nonterminals => nonterminals;

    /// <summary>The production rules.</summary>
    public IReadOnlyList<GrammarRule> Rules => rules;
}

/// <summary>The Cocke-Younger-Kasami parser for rules of one or two symbols.</summary>
public static class CykParser
{
    /// <summary>Decides whether a grammar whose rules have one or two symbols generates the input.</summary>
    /// <param name="grammar">The grammar.</param>
    /// <param name="input">The input string.</param>
    /// <returns>True when the start symbol derives the input. Such a grammar never derives the empty string.</returns>
    /// <exception cref="ArgumentException">A rule has no symbols, or more than two.</exception>
    public static bool Accepts(ContextFreeGrammar grammar, string input)
    {
        ArgumentNullException.ThrowIfNull(grammar);
        ArgumentNullException.ThrowIfNull(input);
        if (grammar.Rules.Any(rule => rule.Right.Count is not (1 or 2)))
        {
            throw new ArgumentException("Every rule needs one or two symbols on its right.", nameof(grammar));
        }

        if (input.Length == 0)
        {
            return false;
        }

        // Each cell holds the symbols that derive its span, a terminal deriving itself.
        var count = input.Length;
        var table = new HashSet<string>[count, count];
        for (var length = 1; length <= count; length++)
        {
            for (var start = 0; start + length <= count; start++)
            {
                var end = start + length - 1;
                var cell = new HashSet<string>();
                if (length == 1 && !grammar.Nonterminals.Contains(input[start].ToString()))
                {
                    cell.Add(input[start].ToString());
                }

                for (var split = start; split < end; split++)
                {
                    cell.UnionWith(grammar.Rules
                        .Where(rule => rule.Right.Count == 2
                            && table[start, split].Contains(rule.Right[0])
                            && table[split + 1, end].Contains(rule.Right[1]))
                        .Select(rule => rule.Left));
                }

                CloseUnderUnitRules(grammar, cell);
                table[start, end] = cell;
            }
        }

        return table[0, count - 1].Contains(grammar.Start);
    }

    private static void CloseUnderUnitRules(ContextFreeGrammar grammar, HashSet<string> cell)
    {
        var grew = true;
        while (grew)
        {
            grew = false;
            foreach (var rule in grammar.Rules.Where(rule => rule.Right.Count == 1))
            {
                grew |= cell.Contains(rule.Right[0]) && cell.Add(rule.Left);
            }
        }
    }
}

/// <summary>The Earley chart parser for arbitrary context-free grammars.</summary>
public static class EarleyParser
{
    /// <summary>Decides whether a grammar generates the input by chart parsing.</summary>
    /// <param name="grammar">The grammar.</param>
    /// <param name="input">The input string.</param>
    /// <returns>True when the start symbol derives the input.</returns>
    public static bool Accepts(ContextFreeGrammar grammar, string input)
    {
        ArgumentNullException.ThrowIfNull(grammar);
        ArgumentNullException.ThrowIfNull(input);
        var rules = grammar.Rules.ToList();
        var start = "__START__";
        rules.Add(new GrammarRule(start, [grammar.Start]));

        var chart = new List<HashSet<(int Rule, int Dot, int Origin)>>();
        for (var index = 0; index <= input.Length; index++)
        {
            chart.Add([]);
        }

        chart[0].Add((rules.Count - 1, 0, 0));
        var nullable = Nullable(rules);

        for (var position = 0; position <= input.Length; position++)
        {
            var pending = new Queue<(int Rule, int Dot, int Origin)>(chart[position]);

            while (pending.Count > 0)
            {
                var item = pending.Dequeue();
                var (ruleIndex, dot, origin) = item;
                var rule = rules[ruleIndex];
                if (dot == rule.Right.Count)
                {
                    foreach (var predicate in chart[origin].ToArray())
                    {
                        var predicateRule = rules[predicate.Rule];
                        if (predicate.Dot >= predicateRule.Right.Count)
                        {
                            continue;
                        }

                        var symbol = predicateRule.Right[predicate.Dot];
                        if (grammar.Nonterminals.Contains(symbol) && symbol == rule.Left
                            && chart[position].Add((predicate.Rule, predicate.Dot + 1, predicate.Origin)))
                        {
                            pending.Enqueue((predicate.Rule, predicate.Dot + 1, predicate.Origin));
                        }
                    }

                    continue;
                }

                var next = rule.Right[dot];
                if (grammar.Nonterminals.Contains(next))
                {
                    foreach (var (candidateIndex, candidate) in rules.Select((candidate, index) => (index, candidate)))
                    {
                        if (candidate.Left == next && chart[position].Add((candidateIndex, 0, position)))
                        {
                            pending.Enqueue((candidateIndex, 0, position));
                        }
                    }

                    // An empty completion can precede the items that wait for it, so prediction steps over a nullable
                    // symbol itself (Aycock and Horspool, "Practical Earley Parsing", 2002).
                    if (nullable.Contains(next) && chart[position].Add((ruleIndex, dot + 1, origin)))
                    {
                        pending.Enqueue((ruleIndex, dot + 1, origin));
                    }
                }
                else if (position < input.Length && next == input[position].ToString())
                {
                    chart[position + 1].Add((ruleIndex, dot + 1, origin));
                }
            }
        }

        return chart[input.Length].Contains((rules.Count - 1, 1, 0));
    }

    // The nonterminals that derive the empty string: every symbol of one of their rules does.
    private static HashSet<string> Nullable(List<GrammarRule> rules)
    {
        var nullable = new HashSet<string>();
        var grew = true;
        while (grew)
        {
            grew = false;
            foreach (var rule in rules)
            {
                grew |= rule.Right.All(symbol => nullable.Contains(symbol)) && nullable.Add(rule.Left);
            }
        }

        return nullable;
    }
}
