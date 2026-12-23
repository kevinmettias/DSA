namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Finite Arrow/Condorcet social-choice witnesses.</summary>
public static class ArrowImpossibility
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
}
