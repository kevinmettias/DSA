namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Checks of the axioms of Arrow's theorem on finite sets of profiles, and Condorcet cycles.</summary>
public static class SocialChoiceAxioms
{
    /// <summary>Checks that majority rule satisfies unanimity on every pair of alternatives.</summary>
    /// <param name="voters">Each voter's ranking from most to least preferred.</param>
    /// <param name="alternativeCount">The number of alternatives.</param>
    /// <returns>True when unanimous strict preference is respected by the majority relation.</returns>
    public static bool MajorityRespectsUnanimity(IReadOnlyList<int[]> voters, int alternativeCount)
    {
        ArgumentNullException.ThrowIfNull(voters);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(alternativeCount);
        var majority = SocialChoice.MajorityRelation(voters, alternativeCount);
        for (var first = 0; first < alternativeCount; first++)
        {
            for (var second = 0; second < alternativeCount; second++)
            {
                if (first == second)
                {
                    continue;
                }

                var unanimous = voters.All(ranking =>
                    Array.IndexOf(ranking, first) >= 0
                    && Array.IndexOf(ranking, second) >= 0
                    && Array.IndexOf(ranking, first) < Array.IndexOf(ranking, second));
                if (unanimous && !majority[first, second])
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks whether the majority relation has a Condorcet cycle on the profile.</summary>
    /// <param name="voters">Each voter's ranking from most to least preferred.</param>
    /// <param name="alternativeCount">The number of alternatives.</param>
    /// <returns>True when pairwise majority contains a cycle.</returns>
    public static bool MajorityHasCycle(IReadOnlyList<int[]> voters, int alternativeCount) =>
        SocialChoice.HasCycle(SocialChoice.MajorityRelation(voters, alternativeCount));

    /// <summary>Returns the classic three-voter, three-alternative Condorcet-cycle profile.</summary>
    /// <returns>Three cyclic rankings.</returns>
    public static int[][] CondorcetProfile() =>
    [
        [0, 1, 2],
        [1, 2, 0],
        [2, 0, 1],
    ];

    /// <summary>Checks whether a social-welfare rule is dictatorial on a finite profile sample.</summary>
    /// <param name="rule">The social ranking rule from a voter profile to a social ranking.</param>
    /// <param name="profiles">The finite profile sample.</param>
    /// <returns>True when some voter's ranking matches the social ranking on every profile.</returns>
    public static bool IsDictatorialOnProfiles(
        Func<IReadOnlyList<int[]>, int[]> rule, IReadOnlyList<IReadOnlyList<int[]>> profiles)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(profiles);
        if (profiles.Count == 0 || profiles.Any(profile => profile.Count == 0))
        {
            throw new ArgumentException("At least one nonempty profile is required.", nameof(profiles));
        }

        var voterCount = profiles[0].Count;
        if (profiles.Any(profile => profile.Count != voterCount))
        {
            throw new ArgumentException("All profiles must have the same voter count.", nameof(profiles));
        }

        for (var voter = 0; voter < voterCount; voter++)
        {
            var matchesAll = true;
            foreach (var profile in profiles)
            {
                if (!rule(profile).SequenceEqual(profile[voter]))
                {
                    matchesAll = false;
                    break;
                }
            }

            if (matchesAll)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks pairwise unanimity for a social ranking rule on one profile.</summary>
    /// <param name="rule">The social ranking rule.</param>
    /// <param name="profile">The voter profile.</param>
    /// <returns>True when every unanimously preferred pair is socially preferred.</returns>
    public static bool RuleRespectsUnanimity(
        Func<IReadOnlyList<int[]>, int[]> rule, IReadOnlyList<int[]> profile)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(profile);
        if (profile.Count == 0 || profile.Select(ranking => ranking.Length).Distinct().Count() != 1)
        {
            throw new ArgumentException("Profile must be nonempty with equal-length rankings.", nameof(profile));
        }

        var alternatives = profile[0].Length;
        var social = rule(profile);
        for (var first = 0; first < alternatives; first++)
        {
            for (var second = 0; second < alternatives; second++)
            {
                if (first == second)
                {
                    continue;
                }

                var unanimous = profile.All(ranking =>
                    Array.IndexOf(ranking, first) < Array.IndexOf(ranking, second));
                if (unanimous && Array.IndexOf(social, first) > Array.IndexOf(social, second))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>
    /// Checks independence of irrelevant alternatives: when two profiles agree, voter by voter, on the order of two
    /// alternatives, the rule must put those two in the same order for both.
    /// </summary>
    /// <param name="rule">The social welfare rule returning a full ranking.</param>
    /// <param name="profiles">The profiles to compare, over the same voters and alternatives.</param>
    /// <returns>True when no pair of profiles contradicts independence.</returns>
    public static bool RespectsIndependence(
        Func<IReadOnlyList<int[]>, int[]> rule, IReadOnlyList<IReadOnlyList<int[]>> profiles)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(profiles);
        var decisions = new Dictionary<(int First, int Second, string Supporters), bool>();

        foreach (var profile in profiles)
        {
            var social = rule(profile);

            for (var first = 0; first < social.Length; first++)
            {
                for (var second = first + 1; second < social.Length; second++)
                {
                    var supporters = string.Concat(profile.Select(ranking => Precedes(ranking, first, second) ? '1' : '0'));
                    var decision = Precedes(social, first, second);

                    if (!decisions.TryAdd((first, second, supporters), decision)
                        && decisions[(first, second, supporters)] != decision)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private static bool Precedes(int[] ranking, int first, int second) =>
        Array.IndexOf(ranking, first) < Array.IndexOf(ranking, second);
}
