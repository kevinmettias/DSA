namespace DSAExperimentation.Mechanisms.Allocation.Arenas;

// A stable identity for a value an arena holds: the slot it sits in and the slot's generation when the
// value was inserted. The index alone would be reused once the value is removed; the generation is what
// tells the value that replaced it apart from the one a stale handle still names. The default handle,
// generation 0, never names a value, because an arena starts every slot at generation 1.
/// <summary>An arena slot and the generation it held when a value was inserted there.</summary>
/// <param name="Index">The slot the value occupies.</param>
/// <param name="Generation">The slot's generation at insertion; a later value in the slot has a later one.</param>
public readonly record struct ArenaHandle(int Index, int Generation);
