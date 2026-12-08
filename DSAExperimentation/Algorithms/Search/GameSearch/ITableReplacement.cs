using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// Which entry a bounded transposition table keeps when two positions want one slot (program S, R5): the
// replacement policy, the surface a table of fixed size opens that an unbounded one never meets. Only the
// collision of two different positions consults it - the same position's newer search always replaces its
// older one, as ITranspositionTable promises - and the search's values do not depend on it, since a table
// only saves work: a policy decides what is remembered, never what is answered.
/// <summary>Decides whether a new entry displaces the entry of a different position in a bounded table's slot.</summary>
public interface ITableReplacement
{
    /// <summary>Whether the incoming entry should displace the resident one.</summary>
    /// <typeparam name="TScore">The score type.</typeparam>
    /// <param name="resident">The entry the slot holds, for another position.</param>
    /// <param name="incoming">The entry a search wants to keep.</param>
    /// <returns>true to replace the resident entry; false to keep it and drop the incoming one.</returns>
    static abstract bool ShouldReplace<TScore>(TableEntry<TScore> resident, TableEntry<TScore> incoming)
        where TScore : INumber<TScore>, IMinMaxValue<TScore>;
}
