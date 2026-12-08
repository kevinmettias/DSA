using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// The bounded table (program S, R5) at its slots, with an identity under which every position hashes alike
// so that any two positions collide: a recall answers only for the position the slot holds, a collision is
// settled by the replacement policy, the same position's newer entry always takes its slot, and a size
// outside one to thirty slot bits is refused. The game-tree search tests hold it to plain negamax's values.
public sealed partial class BoundedTranspositionTableTests
{
    private const int SlotBits = 3;
    private const int First = 1;
    private const int Second = 2;
    private const int Shallow = 1;
    private const int Deep = 4;

    [Fact]
    public void TryRecall_ARememberedPosition_RecallsItsEntry()
    {
        var table = new BoundedTranspositionTable<int, int, StructuralIdentity<int>, AlwaysReplace>(SlotBits);
        table.Remember(First, Entry(Deep));

        Assert.True(table.TryRecall(First, out var entry));
        Assert.Equal(Deep, entry.Depth);
    }

    [Fact]
    public void TryRecall_AnotherPositionInTheSlot_RecallsNothing()
    {
        var table = new BoundedTranspositionTable<int, int, CollidingIdentity, AlwaysReplace>(SlotBits);
        table.Remember(First, Entry(Deep));

        Assert.False(table.TryRecall(Second, out _));
    }

    [Fact]
    public void Remember_ACollisionUnderDeeperReplaces_KeepsTheDeeperEntry()
    {
        var table = new BoundedTranspositionTable<int, int, CollidingIdentity, DeeperReplaces>(SlotBits);
        table.Remember(First, Entry(Deep));

        table.Remember(Second, Entry(Shallow));

        Assert.Equal((true, false), Held(table));
    }

    [Fact]
    public void Remember_ACollisionUnderAlwaysReplace_TakesTheSlot()
    {
        var table = new BoundedTranspositionTable<int, int, CollidingIdentity, AlwaysReplace>(SlotBits);
        table.Remember(First, Entry(Deep));

        table.Remember(Second, Entry(Shallow));

        Assert.Equal((false, true), Held(table));
    }

    [Fact]
    public void Remember_TheSamePosition_ReplacesItsEntryWhateverTheDepth()
    {
        var table = new BoundedTranspositionTable<int, int, CollidingIdentity, DeeperReplaces>(SlotBits);
        table.Remember(First, Entry(Deep));

        table.Remember(First, Entry(Shallow));

        Assert.True(table.TryRecall(First, out var entry));
        Assert.Equal(Shallow, entry.Depth);
    }

    [Fact]
    public void BoundedTranspositionTable_OutsideOneToThirtySlotBits_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedTranspositionTable<int, int, StructuralIdentity<int>, AlwaysReplace>(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedTranspositionTable<int, int, StructuralIdentity<int>, AlwaysReplace>(31));
    }

    private static TableEntry<int> Entry(int depth) => new(depth, 0, ScoreBound.Exact, 0);

    // Whether the table recalls the first position and the second, which collide.
    private static (bool First, bool Second) Held<TReplacement>(BoundedTranspositionTable<int, int, CollidingIdentity, TReplacement> table)
        where TReplacement : struct, ITableReplacement =>
        (table.TryRecall(First, out _), table.TryRecall(Second, out _));

    // Every position hashes alike, so every two positions want the same slot.
    private readonly struct CollidingIdentity : IVertexIdentity<int>
    {
        public static bool Same(int left, int right) => left == right;

        public static int HashOf(int vertex) => 0;
    }
}
