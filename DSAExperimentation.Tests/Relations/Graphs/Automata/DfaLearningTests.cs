using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Tests.Relations.Graphs.Automata;

// The L* learner over membership/equivalence oracles and finite candidate elimination.
public sealed class DfaLearningTests
{
    [Fact]
    public void LStar_LearnsContainsAtLeastOneA()
    {
        const string alphabet = "ab";
        Func<string, bool> membership = input => input.Contains('a');
        var learned = LStar.Learn(alphabet, membership, Candidate => FindCounterexample(Candidate, alphabet, membership));

        Assert.Equal(2, learned.StateCount);
        Assert.True(learned.Accepts("ba", alphabet));
        Assert.False(learned.Accepts("bbb", alphabet));
        Assert.True(learned.Accepts("bbba", alphabet));
    }

    [Fact]
    public void GoldCandidateElimination_IdentifiesWhenOneCandidateRemains()
    {
        Func<string, bool> even = input => input.Length % 2 == 0;
        Func<string, bool> contains = input => input.Contains('a');
        var learner = new GoldCandidateElimination([even, contains]);

        Assert.Equal(2, learner.Remaining);
        learner.Observe("aa", true);
        Assert.Equal(2, learner.Remaining);
        learner.Observe("a", true);
        Assert.Equal(1, learner.Remaining);
        Assert.NotNull(learner.Identified());
        Assert.True(learner.Identified()!("a"));
    }

    private static string? FindCounterexample(
        LearnedDfa candidate, string alphabet, Func<string, bool> membership)
    {
        foreach (var input in AllStrings(alphabet, 4))
        {
            if (candidate.Accepts(input, alphabet) != membership(input))
            {
                return input;
            }
        }

        return null;
    }

    private static IEnumerable<string> AllStrings(string alphabet, int maxLength)
    {
        var frontier = new List<string> { string.Empty };

        for (var length = 0; length <= maxLength; length++)
        {
            foreach (var value in frontier)
            {
                yield return value;
            }

            frontier = [.. frontier.SelectMany(prefix => alphabet.Select(symbol => prefix + symbol))];
        }
    }
}
