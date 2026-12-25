namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The two positions of a binary node, named (AR2.3): what IBinaryChildSlots' name promises, given values
// every implementer and consumer uses instead of spelling 0 and 1. They sit on a class of their own
// because a generic interface's constants can be named only with its type arguments.
//
// Internal for now: a public constant is §17.5's one source for its value, and these three would be
// the source of eighteen constants in the LeetCode tier and its benchmarks - a few the same fact (a
// binary node's two children in heap-index arithmetic), most a different one that shares a word (a
// game's left move, an interval's left end). Publishing them waits on that tier's migration, which the
// owner has deferred; every implementer and consumer today is in the library or its tests.
/// <summary>The two child positions of a binary node and their count.</summary>
internal static class BinaryChildSlot
{
    /// <summary>The left child's position.</summary>
    public const int Left = 0;

    /// <summary>The right child's position.</summary>
    public const int Right = 1;

    /// <summary>How many positions a binary node has.</summary>
    public const int Count = 2;
}
