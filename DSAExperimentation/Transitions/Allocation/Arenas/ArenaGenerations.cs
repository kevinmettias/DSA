namespace DSAExperimentation.Transitions.Allocation.Arenas;

// The wrapping generation rule the dedicated arenas keep, and WrappingGenerations exposes as a strategy (program S): a
// slot starts at generation 1, so the default handle, generation 0, never resolves, and each removal advances the slot's
// generation, wrapping from int.MaxValue back to 1 - the point past which a handle that old could in principle be
// mistaken for a new one. RetiringGenerations is the rule that never wraps.
internal static class ArenaGenerations
{
    internal const int First = 1;

    // Grows the generations to a length, starting every new slot at a first generation.
    internal static void Grow(ref int[] generations, int length, int first)
    {
        var start = generations.Length;
        Array.Resize(ref generations, length);
        Array.Fill(generations, first, start, length - start);
    }

    // The generation a slot moves to when its value is removed.
    internal static int After(int generation)
    {
        if (generation == int.MaxValue)
        {
            return First;
        }

        return generation + 1;
    }
}
