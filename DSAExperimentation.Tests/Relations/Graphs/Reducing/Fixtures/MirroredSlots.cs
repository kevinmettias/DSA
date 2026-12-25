using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

// A slot view with its two slots swapped: the mirror of the tree beneath it, node for node. The suite
// uses it for the mirror properties, and the negative tests use it as the witness that returns the
// right slot before the left.
internal readonly struct MirroredSlots<TVertex, TSlots>(TSlots inner) : IBinaryChildSlots<TVertex>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    public bool HasChildIn(int slot) => inner.HasChildIn(1 - slot);

    public TVertex? ChildIn(int slot) => inner.ChildIn(1 - slot);
}
