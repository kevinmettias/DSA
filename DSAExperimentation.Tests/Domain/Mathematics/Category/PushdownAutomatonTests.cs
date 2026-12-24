using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class PushdownAutomatonTests
{
    [Fact]
    public void PushdownAutomaton_AcceptsDyckAB()
    {
        var automaton = new PushdownAutomaton(
        [
            new PushdownTransition(0, 'a', 'Z', 0, "AZ"),
            new PushdownTransition(0, 'a', 'A', 0, "AA"),
            new PushdownTransition(0, 'b', 'A', 1, ""),
            new PushdownTransition(1, 'b', 'A', 1, ""),
            new PushdownTransition(1, null, 'Z', 2, "Z"),
            new PushdownTransition(0, null, 'Z', 2, "Z"),
        ], 0, new HashSet<int> { 2 });

        Assert.True(automaton.Accepts(""));
        Assert.True(automaton.Accepts("ab"));
        Assert.True(automaton.Accepts("aaabbb"));
        Assert.False(automaton.Accepts("a"));
        Assert.False(automaton.Accepts("ba"));
        Assert.False(automaton.Accepts("abb"));
    }

    // The epsilon rule Z -> ZZ can grow the stack for ever, so a search over whole stacks never rejects a word.
    [Fact]
    public void Accepts_DecidesWordsDespiteAnEpsilonLoopThatGrowsTheStack()
    {
        var automaton = new PushdownAutomaton(
        [
            new PushdownTransition(0, null, 'Z', 0, "ZZ"),
            new PushdownTransition(0, 'a', 'Z', 0, ""),
            new PushdownTransition(0, null, 'Z', 1, "Z"),
        ], 0, new HashSet<int> { 1 });

        Assert.True(automaton.Accepts(""));
        Assert.True(automaton.Accepts("aaaa"));
        Assert.False(automaton.Accepts("b"));
        Assert.False(automaton.Accepts("aab"));
    }

    // Random two-state automata against a search over configurations whose stacks hold at most 9 symbols.
    [Fact]
    public void Accepts_MatchesABoundedSearchOnRandomAutomata()
    {
        var random = new Random(20261223);
        string[] words = ["", "a", "b", "aa", "ab", "ba", "bb"];
        string[] pushes = ["", "", "Z", "A", "AZ", "ZA", "AA"];
        var accepted = 0;

        for (var sample = 0; sample < 600; sample++)
        {
            var transitions = Enumerable.Range(0, random.Next(2, 7))
                .Select(_ => new PushdownTransition(
                    random.Next(3),
                    random.Next(3) switch { 0 => null, 1 => 'a', _ => 'b' },
                    random.Next(2) == 0 ? 'Z' : 'A',
                    random.Next(3),
                    pushes[random.Next(pushes.Length)]))
                .ToArray();
            var automaton = new PushdownAutomaton(transitions, 0, new HashSet<int> { 2 });

            foreach (var word in words)
            {
                var expected = BoundedSearch(transitions, word);
                accepted += expected ? 1 : 0;
                Assert.Equal(expected, automaton.Accepts(word));
            }
        }

        Assert.InRange(accepted, 50, 1000);
    }

    private static bool BoundedSearch(PushdownTransition[] transitions, string word)
    {
        var seen = new HashSet<(int State, int Position, string Stack)> { (0, 0, "Z") };
        var pending = new Queue<(int State, int Position, string Stack)>(seen);

        while (pending.TryDequeue(out var current))
        {
            if (current.State == 2 && current.Position == word.Length)
            {
                return true;
            }

            foreach (var rule in transitions.Where(rule =>
                rule.State == current.State && current.Stack.StartsWith(rule.Top)))
            {
                var reads = rule.Input is null ? 0 : 1;
                if (reads == 1 && (current.Position == word.Length || word[current.Position] != rule.Input))
                {
                    continue;
                }

                var next = (rule.NextState, current.Position + reads, rule.Push + current.Stack[1..]);
                if (next.Item3.Length <= 9 && seen.Add(next))
                {
                    pending.Enqueue(next);
                }
            }
        }

        return false;
    }
}
