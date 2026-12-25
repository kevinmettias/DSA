using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

public sealed class DefaultLogicTests
{
    private const int Seed = 20261223;
    private static readonly string[] Atoms = ["a", "b", "c", "d"];

    [Fact]
    public void DefaultLogic_ExtendsByBlockedFixedPoint()
    {

        var defaults = new[] { new DefaultRule("bird", "penguin", "flies") };
        Assert.Contains("flies", DefaultLogic.Extension(["bird"], defaults)!);
        Assert.DoesNotContain("flies", DefaultLogic.Extension(["bird", "penguin"], defaults)!);
    }

    [Fact]
    public void Extension_ALaterRuleConcludesWhatBlockedAnEarlierOne_WithdrawsTheEarlierConclusion()
    {
        DefaultRule[] defaults = [new("a", "c", "b"), new("a", "z", "c")];

        Assert.Equal(["a", "c"], DefaultLogic.Extension(["a"], defaults)!.Order());
    }

    [Fact]
    public void Extension_TwoRulesBlockEachOther_KeepsTheEarlierRulesConclusion()
    {
        DefaultRule[] defaults = [new("a", "c", "b"), new("a", "b", "c")];

        Assert.Equal(["a", "b"], DefaultLogic.Extension(["a"], defaults)!.Order());
    }

    [Fact]
    public void Extension_ARuleBlocksItself_HasNone()
    {
        Assert.Null(DefaultLogic.Extension(["a"], [new DefaultRule("a", "b", "b")]));
    }

    // Reiter's definition, checked on every set of atoms: E is an extension when the facts closed under the rules E
    // does not block are E itself.
    [Fact]
    public void Extension_RandomTheories_IsAFixedPointExactlyWhenOneExists()
    {
        var random = new Random(Seed);
        for (var round = 0; round < 2_000; round++)
        {
            string[] facts = [.. Atoms.Where(_ => random.Next(3) == 0)];
            var defaults = Enumerable.Range(0, random.Next(1, 6))
                .Select(_ => new DefaultRule(Pick(random), Pick(random), Pick(random)))
                .ToArray();
            string[] expected =
            [
                .. from mask in Enumerable.Range(0, 1 << Atoms.Length)
                   let candidate = Atoms.Where((_, index) => ((mask >> index) & 1) == 1).ToHashSet()
                   where Closure(facts, defaults.Where(rule => !candidate.Contains(rule.BlockedBy))).SetEquals(candidate)
                   select string.Join(",", candidate.Order()),
            ];

            var extension = DefaultLogic.Extension(facts, defaults);

            if (expected.Length == 0)
            {
                Assert.Null(extension);
            }
            else
            {
                Assert.Contains(string.Join(",", extension!.Order()), expected);
            }
        }
    }

    private static string Pick(Random random) => Atoms[random.Next(Atoms.Length)];

    private static HashSet<string> Closure(string[] facts, IEnumerable<DefaultRule> rules)
    {
        var closed = facts.ToHashSet();
        var applicable = rules.ToArray();
        while (applicable.Any(rule => closed.Contains(rule.Prerequisite) && closed.Add(rule.Conclusion)))
        {
        }

        return closed;
    }
}
