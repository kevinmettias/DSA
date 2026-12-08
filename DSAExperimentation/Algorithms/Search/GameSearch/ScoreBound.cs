namespace DSAExperimentation.Algorithms.Search.GameSearch;

// What a value a fail-soft search returned says about the position's true value at that depth:
// exactly it, when it fell inside the window; at least it, when it reached beta and the search cut
// off; at most it, when it stayed at or below alpha and every move failed low.
/// <summary>What a remembered value says about a position's true value.</summary>
public enum ScoreBound : byte
{
    /// <summary>The value is exact: it fell inside the window.</summary>
    Exact,

    /// <summary>The true value is at least this one: it reached beta and the search cut off.</summary>
    AtLeast,

    /// <summary>The true value is at most this one: every move failed low.</summary>
    AtMost,
}
