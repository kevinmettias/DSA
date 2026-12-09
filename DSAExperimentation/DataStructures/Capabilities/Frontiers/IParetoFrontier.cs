namespace DSAExperimentation.DataStructures.Capabilities.Frontiers;

// The Pareto frontier as a substitution boundary (program S): the candidates no other offered candidate dominates.
// ParetoFrontier answered it alone, a list scanned under any partial order; under the contract a dedicated staircase
// for two minimized objectives stands beside it.
//
// Laws: an offered candidate enters exactly when no held candidate dominates or equals it, and its entry drops every
// held candidate it dominates; the frontier then holds exactly the non-dominated distinct candidates offered so far.
// Removal is not part of the contract: a removed candidate's dominated ones are not restored.
/// <summary>The candidates no other offered candidate dominates.</summary>
/// <typeparam name="TCandidate">The candidate type.</typeparam>
public interface IParetoFrontier<TCandidate>
{
    /// <summary>The number of candidates no other held candidate dominates.</summary>
    int Count { get; }

    /// <summary>Offers a candidate, admitting it and dropping what it dominates unless a held candidate dominates or equals it.</summary>
    /// <param name="candidate">The candidate to offer.</param>
    /// <returns>true when the candidate entered the frontier.</returns>
    bool TryAdd(TCandidate candidate);

    /// <summary>Tells whether a candidate equal to the given one is held.</summary>
    /// <param name="candidate">The candidate to look for.</param>
    /// <returns>true when an equal candidate is in the frontier.</returns>
    bool HasCandidate(TCandidate candidate);
}
