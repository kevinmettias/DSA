using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

// A codebreaker that looks one guess ahead: it tries every code, splits the candidates by the answer
// each would give, and guesses the code whose split an objective likes best. Among codes that tie it
// takes a consistent one, since it might be the secret, and then the smallest. Knuth's, Irving's,
// Neuwirth's and Kooi's strategies are this with four objectives (Kooi, "Yet another Mastermind
// strategy", 2005, compares them). Each guess scores every code against every candidate.
/// <summary>Guesses the code that splits the candidates best by an objective.</summary>
/// <typeparam name="TObjective">What makes one split better than another.</typeparam>
public readonly struct PartitionGuess<TObjective> : IGuessStrategy
    where TObjective : struct, IPartitionObjective
{
    /// <summary>Chooses the code whose split costs least.</summary>
    /// <typeparam name="TSpace">The code space.</typeparam>
    /// <typeparam name="TRule">How guesses are answered.</typeparam>
    /// <param name="candidates">The secrets still consistent, smallest first; at least one.</param>
    /// <param name="codes">Every code the space allows, smallest first.</param>
    /// <returns>The best guess, a consistent one and then the smallest on a tie; the candidate itself when one is left.</returns>
    public static int NextGuess<TSpace, TRule>(List<int> candidates, List<int> codes)
        where TSpace : struct, ICodeSpace
        where TRule : struct, IFeedbackRule
    {
        if (candidates.Count == 1)
        {
            return candidates[0];
        }

        var classSizes = new int[(TSpace.Positions + 1) * (TSpace.Positions + 1)];
        var consistent = new HashSet<int>(candidates);
        var best = codes[0];
        var leastCost = double.PositiveInfinity;
        var bestIsConsistent = false;

        foreach (var guess in codes)
        {
            Array.Clear(classSizes);

            foreach (var secret in candidates)
            {
                classSizes[TRule.Score<TSpace>(guess, secret).Index<TSpace>()]++;
            }

            var cost = TObjective.Cost(classSizes);
            var isConsistent = consistent.Contains(guess);
            var tiesButMightWin = cost == leastCost && isConsistent && !bestIsConsistent;

            if (cost < leastCost || tiesButMightWin)
            {
                (best, leastCost, bestIsConsistent) = (guess, cost, isConsistent);
            }
        }

        return best;
    }
}
