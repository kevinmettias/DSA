using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// No cutoff: every move of every position within the depth is searched, which is plain negamax.
/// <summary>Plain negamax: never stop early; every move is tried.</summary>
/// <typeparam name="TScore">The score type.</typeparam>
public readonly struct NoCutoff<TScore> : ICutoffRule<TScore>
    where TScore : INumber<TScore>
{
    /// <inheritdoc/>
    public static bool IsCutoff(TScore alpha, TScore beta) => false;
}
