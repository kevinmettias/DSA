using DSAExperimentation.DataStructures.Sequences.Cursors;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Cursors;

// The cursor sequence's configurations, each running CursorSequenceLawTests (program S): the two stacks, the indexed
// store and the gap buffer.
public static partial class CursorSequenceLaws
{
    /// <summary>The two stacks.</summary>
    public sealed class TwoStacks : CursorSequenceLawTests<CursorSequence<int>>
    {
        protected override CursorSequence<int> Create() => new();
    }

    /// <summary>The indexed store.</summary>
    public sealed class Indexed : CursorSequenceLawTests<ArrayCursorSequence<int>>
    {
        protected override ArrayCursorSequence<int> Create() => new();
    }

    /// <summary>The gap buffer.</summary>
    public sealed class GapBuffer : CursorSequenceLawTests<GapBufferCursorSequence<int>>
    {
        protected override GapBufferCursorSequence<int> Create() => new();
    }
}
