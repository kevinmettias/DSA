using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Makes a form node's slot view, so the binary tier walks the form by index. A benchmark-tier type
// that exists only for the representation experiment (P3.3-W1a): the library gives the form its slot
// view, BinaryTreeFormSlots, and this only constructs it per vertex, as BinaryTreeSlotsSource does
// for the dedicated node.
internal readonly struct BinaryTreeFormSlotsSource(BinaryTreeForm<int> form)
    : IChildSlotsSource<int, BinaryTreeFormSlots<int>>
{
    public BinaryTreeFormSlots<int> SlotsOf(int vertex) => new(form, vertex);
}
