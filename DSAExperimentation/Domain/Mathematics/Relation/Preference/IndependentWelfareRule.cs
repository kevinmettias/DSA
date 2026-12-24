namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>
/// A way to rank three alternatives where each pair is decided only by how the voters rank that pair. A set of voters
/// is a bit mask, and each table has a bit per set: whether the first of the pair wins when exactly that set prefers it.
/// </summary>
/// <param name="VoterCount">The number of voters.</param>
/// <param name="FirstOverSecond">The table that decides alternative 0 against alternative 1.</param>
/// <param name="SecondOverThird">The table that decides alternative 1 against alternative 2.</param>
/// <param name="FirstOverThird">The table that decides alternative 0 against alternative 2.</param>
public readonly record struct IndependentWelfareRule(
    int VoterCount, uint FirstOverSecond, uint SecondOverThird, uint FirstOverThird)
{
    private const int MaximumVoters = 3;

    // Whether each of the six strict rankings puts 0 over 1, 1 over 2, and 0 over 2.
    private static readonly (bool FirstOverSecond, bool SecondOverThird, bool FirstOverThird)[] Rankings =
    [
        (true, true, true), (true, false, true), (true, false, false),
        (false, true, true), (false, true, false), (false, false, false),
    ];

    /// <summary>The voter whose ranking the rule always returns, or null when there is none.</summary>
    public int? Dictator
    {
        get
        {
            for (var voter = 0; voter < VoterCount; voter++)
            {
                var follows = 0u;

                for (var supporters = 0; supporters < 1 << VoterCount; supporters++)
                {
                    follows |= (uint)((supporters >> voter) & 1) << supporters;
                }

                if (FirstOverSecond == follows && SecondOverThird == follows && FirstOverThird == follows)
                {
                    return voter;
                }
            }

            return null;
        }
    }

    // Arrow's theorem for three alternatives and a few voters, by trying everything. Independence of irrelevant
    // alternatives makes a rule three tables, one per pair, and unanimity fixes two entries of each. What is left is
    // small enough to list, and a rule survives when no profile of strict rankings gives it a cycle.
    /// <summary>Lists the rules that respect unanimity and rank every profile without a cycle.</summary>
    /// <param name="voterCount">The number of voters, from one to three.</param>
    /// <returns>The rules, which Arrow's theorem says are the dictatorships.</returns>
    public static IReadOnlyList<IndependentWelfareRule> UnanimousAndAcyclic(int voterCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(voterCount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(voterCount, MaximumVoters);
        var tables = UnanimousTables(voterCount);
        var profiles = Profiles(voterCount);

        return
        [
            .. from first in tables
               from second in tables
               from third in tables
               let rule = new IndependentWelfareRule(voterCount, first, second, third)
               where profiles.All(rule.IsAcyclicOn)
               select rule,
        ];
    }

    // Everyone's support wins the pair and nobody's loses it; the other entries are free.
    private static uint[] UnanimousTables(int voterCount)
    {
        var sets = 1 << voterCount;
        return [.. Enumerable.Range(0, 1 << (sets - 2)).Select(free => ((uint)free << 1) | (1u << (sets - 1)))];
    }

    // The set of voters behind the first of each pair, for every way the voters can rank the alternatives.
    private static (int First, int Second, int Third)[] Profiles(int voterCount)
    {
        (int First, int Second, int Third)[] profiles = [(0, 0, 0)];

        for (var voter = 0; voter < voterCount; voter++)
        {
            var bit = 1 << voter;
            profiles =
            [
                .. from profile in profiles
                   from ranking in Rankings
                   select (
                       profile.First | (ranking.FirstOverSecond ? bit : 0),
                       profile.Second | (ranking.SecondOverThird ? bit : 0),
                       profile.Third | (ranking.FirstOverThird ? bit : 0)),
            ];
        }

        return profiles;
    }

    private bool IsAcyclicOn((int First, int Second, int Third) profile)
    {
        var first = ((FirstOverSecond >> profile.First) & 1) == 1;
        var second = ((SecondOverThird >> profile.Second) & 1) == 1;
        var third = ((FirstOverThird >> profile.Third) & 1) == 1;
        return first != second || third == first;
    }
}
