using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.LeetCode.Solutions.CountWaysToBuildRoomsInAnAntColony;

// The ways to run the building orders of a room's children side by side: with subtrees of
// sizes s1, s2, ... it is (s1 + s2 + ...)! / (s1! * s2! * ...).
//
// Factorial and modular inverse are recomputed per node, which is O(subtree size) each time.
// InterleavingsFromTable reads them from a table, O(1) each, and that is what the two trade.
internal readonly struct InterleavingsFromScratch : IVertexShare<RootedTreeNode, int, long>
{
    public long Of(RootedTreeNode vertex, int help, ReadOnlySpan<int> childHelps)
    {
        var ways = Factorial(help - 1);

        foreach (var size in childHelps)
        {
            ways = ways * ModularInverse.ByFermat<LeetCodeModulus>(Factorial(size)) % LeetCodeModulus.Value;
        }

        return ways;
    }

    private static long Factorial(int value)
    {
        var result = 1L;

        for (var i = 2; i <= value; i++)
        {
            result = result * i % LeetCodeModulus.Value;
        }

        return result;
    }
}
