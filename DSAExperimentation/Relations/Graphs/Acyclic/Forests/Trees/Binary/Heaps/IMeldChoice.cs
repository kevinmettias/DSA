namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// The two decisions a merge of two heap-ordered trees leaves open, and - the plan's claim, which proof D
// is the test of - the two that decide the tree when the priorities are distinct: which of the upper node's
// two children the rest of the merge goes into, and what that node needs doing to it once the merged child
// is back. The leftist heap descends right and swaps by rank, the skew heap descends right and swaps
// always, and the randomized heap tosses a coin and repairs nothing.
//
// A third difference is not here, because the contract leaves it open: the three dedicated heaps do not all
// pass the same tree first on a push, which is what decides two elements of equal priority, and IPriorityQueue
// says in its own words that the order within one priority is each implementation's to choose.
//
// Both are instance members, not static ones as a priority order's are, because a choice may keep state:
// the coin is one generator carried from merge to merge, and copying it would repeat its sequence. A heap
// therefore holds its choice and hands it to the merge by reference. A choice with no state is a struct
// with no fields, which costs nothing to hold or to pass.
/// <summary>Which child a merge descends into, and what it repairs on the way back up.</summary>
/// <typeparam name="TNode">The node type the merge walks.</typeparam>
public interface IMeldChoice<TNode>
    where TNode : class
{
    /// <summary>Chooses the child the rest of the merge goes into, for the node about to be descended.</summary>
    /// <returns>true to descend into the right child; false into the left.</returns>
    bool DescendsRight();

    /// <summary>Repairs a node once the merged child has been attached to it.</summary>
    /// <param name="node">The node, whose children are both final.</param>
    void Repair(TNode node);
}
