using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// The newest search always takes the slot: the table remembers what the search touched last, which favours
// the positions near the current line of play.
/// <summary>A replacement policy under which the incoming entry always displaces the resident one.</summary>
public readonly struct AlwaysReplace : ITableReplacement
{
    /// <inheritdoc/>
    public static bool ShouldReplace<TScore>(TableEntry<TScore> resident, TableEntry<TScore> incoming)
        where TScore : INumber<TScore>, IMinMaxValue<TScore> => true;
}
