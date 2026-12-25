namespace DSAExperimentation.Transitions.Allocation.Arenas;

// A stable identity for a value an arena holds: the slot it sits in and the slot's generation when the
// value was inserted. The index alone would be reused once the value is removed; the generation is what
// tells the value that replaced it apart from the one a stale handle still names. The default handle,
// generation 0, never names a value, because an arena starts every slot at generation 1.
//
// A handle is scoped to the arena that issued it (program B, B2): it carries that arena's scope id, and
// an arena refuses a handle with another's, so a handle from one arena never resolves in another, even
// one of the same type holding a value at that slot and generation. The default handle's scope, 0, is
// no arena's. "Never" here and "stale" above hold within the generation and scope bounds that
// IGenerationalArena states.
/// <summary>An arena slot and the generation it held when a value was inserted there.</summary>
/// <param name="Index">The slot the value occupies.</param>
/// <param name="Generation">The slot's generation at insertion; a later value in the slot has a later one.</param>
/// <param name="Scope">The issuing arena's scope id; no other arena resolves the handle.</param>
public readonly record struct ArenaHandle(int Index, int Generation, int Scope);
