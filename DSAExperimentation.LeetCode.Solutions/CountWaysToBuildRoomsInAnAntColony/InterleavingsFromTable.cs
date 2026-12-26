using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Values.Numbers.Integers.Binomials;

namespace DSAExperimentation.LeetCode.Solutions.CountWaysToBuildRoomsInAnAntColony;

// The same count as InterleavingsFromScratch, with the factorials prepared once: the table
// takes O(n) with a single modular inverse, and every room then O(children).
internal readonly struct InterleavingsFromTable(FactorialTable<LeetCodeModulus> table) : IVertexShare<RootedTreeNode, int, long>
{
    public long Of(RootedTreeNode vertex, int help, ReadOnlySpan<int> childHelps) => table.Multinomial(childHelps);
}
