using System.Text;

namespace DSAExperimentation.Algorithms.Automata;

/// <summary>A production rule: a nonterminal rewriting to a sequence of grammar symbols.</summary>
/// <param name="Left">The left-hand nonterminal.</param>
/// <param name="Right">The right-hand symbol sequence; terminals are one-character symbols not in the nonterminal set.</param>
public sealed record GrammarRule(string Left, string Right);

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

/// <summary>The Cocke-Younger-Kasami parser for rules in binary or unit form.</summary>
public static class CykParser
{
    /// <summary>Decides whether a grammar in binary/terminal form generates the input.</summary>
    /// <param name="grammar">The grammar.</param>
    /// <param name="input">The input string.</param>
    /// <returns>True when the start symbol derives the input.</returns>
    public static bool Accepts(ContextFreeGrammar grammar, string input)
    {
        ArgumentNullException.ThrowIfNull(grammar);
        ArgumentNullException.ThrowIfNull(input);
        if (input.Length == 0)
        {
            return false;
        }

        var count = input.Length;
        var table = new HashSet<string>[count, count];

        for (var length = 1; length <= count; length++)
        {
            for (var start = 0; start + length <= count; start++)
            {
                var end = start + length - 1;
                table[start, end] = [];
                if (length == 1)
                {
                    foreach (var rule in grammar.Rules)
                    {
                        if (rule.Right == input[start].ToString())
                        {
                            table[start, end].Add(rule.Left);
                        }
                    }

                    continue;
                }

                for (var split = start; split < end; split++)
                {
                    foreach (var rule in grammar.Rules)
                    {
                        if (rule.Right.Length != 2)
                        {
                            continue;
                        }

                        var first = rule.Right[0].ToString();
                        var second = rule.Right[1].ToString();
                        if (table[start, split].Contains(first) && table[split + 1, end].Contains(second))
                        {
                            table[start, end].Add(rule.Left);
                        }
                    }
                }
            }
        }

        return table[0, count - 1].Contains(grammar.Start);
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
        var start = $"__START__";
        rules.Add(new GrammarRule(start, grammar.Start));

        var chart = new List<HashSet<(int Rule, int Dot, int Origin)>>();
        for (var index = 0; index <= input.Length; index++)
        {
            chart.Add([]);
        }

        chart[0].Add((rules.Count - 1, 0, 0));

        for (var position = 0; position <= input.Length; position++)
        {
            var pending = new Queue<(int Rule, int Dot, int Origin)>(chart[position]);

            while (pending.Count > 0)
            {
                var item = pending.Dequeue();
                var (ruleIndex, dot, origin) = item;
                var rule = rules[ruleIndex];
                if (dot == rule.Right.Length)
                {
                    foreach (var predicate in chart[origin].ToArray())
                    {
                        var predicateRule = rules[predicate.Rule];
                        if (predicate.Dot >= predicateRule.Right.Length)
                        {
                            continue;
                        }

                        var symbol = predicateRule.Right[predicate.Dot].ToString();
                        if (grammar.Nonterminals.Contains(symbol) && symbol == rule.Left
                            && chart[position].Add((predicate.Rule, predicate.Dot + 1, predicate.Origin)))
                        {
                            pending.Enqueue((predicate.Rule, predicate.Dot + 1, predicate.Origin));
                        }
                    }

                    continue;
                }

                var next = rule.Right[dot].ToString();
                if (grammar.Nonterminals.Contains(next))
                {
                    foreach (var (candidateIndex, candidate) in rules.Select((candidate, index) => (index, candidate)))
                    {
                        if (candidate.Left == next && chart[position].Add((candidateIndex, 0, position)))
                        {
                            pending.Enqueue((candidateIndex, 0, position));
                        }
                    }
                }
                else if (position < input.Length && next == input[position].ToString())
                {
                    if (chart[position + 1].Add((ruleIndex, dot + 1, origin)))
                    {
                        if (position + 1 < chart.Count)
                        {
                            // Chart[position + 1] will be drained by its own loop iteration.
                        }
                    }
                }
            }
        }

        return chart[input.Length].Contains((rules.Count - 1, 1, 0));
    }
}
