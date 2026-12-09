using DSAExperimentation.DataStructures.Sequences.Cursors;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Cursors;

// GapBufferCursorSequence over a short edit: each member once, and the array grown past its first capacity; the cursor
// law suite holds the laws over seeded scripts.
public sealed partial class GapBufferCursorSequenceTests
{
    private const int ManyItems = 100;

    [Fact]
    public void CountBeforeCursor_IsTheItemsInsertedBeforeIt() => Assert.Equal(2, Typed().CountBeforeCursor);

    [Fact]
    public void CountAfterCursor_IsTheItemsMovedPast()
    {
        var sequence = Typed();
        sequence.MoveLeft(1);

        Assert.Equal(1, sequence.CountAfterCursor);
    }

    [Fact]
    public void InsertBeforeCursor_PastTheFirstCapacity_KeepsEveryItem()
    {
        var sequence = new GapBufferCursorSequence<int>();

        for (var item = 0; item < ManyItems; item++)
        {
            sequence.InsertBeforeCursor(item);
        }

        Assert.Equal(Enumerable.Range(0, ManyItems), Enumerable.Range(0, sequence.CountBeforeCursor).Select(sequence.GetBeforeCursor));
    }

    [Fact]
    public void RemoveBeforeCursor_MoreThanThere_RemovesWhatThereIs() => Assert.Equal(2, Typed().RemoveBeforeCursor(5));

    [Fact]
    public void MoveLeft_PastTheStart_StopsThere() => Assert.Equal(2, Typed().MoveLeft(9));

    [Fact]
    public void MoveRight_AfterMovingLeft_ComesBack()
    {
        var sequence = Typed();
        sequence.MoveLeft(2);

        Assert.Equal((2, 2), (sequence.MoveRight(5), sequence.CountBeforeCursor));
    }

    [Fact]
    public void ClearAfterCursor_DropsWhatFollowsIt()
    {
        var sequence = Typed();
        sequence.MoveLeft(1);
        sequence.ClearAfterCursor();

        Assert.Equal((1, 0), (sequence.CountBeforeCursor, sequence.CountAfterCursor));
    }

    [Fact]
    public void GetBeforeCursor_ReadsFromTheStart() => Assert.Equal(7, Typed().GetBeforeCursor(0));

    private static GapBufferCursorSequence<int> Typed()
    {
        var sequence = new GapBufferCursorSequence<int>();
        sequence.InsertBeforeCursor(7);
        sequence.InsertBeforeCursor(8);

        return sequence;
    }
}
