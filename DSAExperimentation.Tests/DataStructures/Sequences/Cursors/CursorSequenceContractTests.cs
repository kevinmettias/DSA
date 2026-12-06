using DSAExperimentation.DataStructures.Sequences.Cursors;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Cursors;

// The review's cursor capability: two strategies - two stacks and one indexed store - must answer the
// same observable sequence for the same edit script, while their costs differ. The tests hold them to
// the identical script and compare every observable after every step.
public sealed partial class CursorSequenceContractTests
{
    [Fact]
    public void EditScript_AnswersTheSameObservableSequenceOnBothStrategies()
    {
        ICursorSequence<int>[] strategies = [new CursorSequence<int>(), new ArrayCursorSequence<int>()];

        foreach (var sequence in strategies)
        {
            sequence.InsertBeforeCursor(1);
            sequence.InsertBeforeCursor(2);
            sequence.InsertBeforeCursor(3);

            Assert.Equal(3, sequence.CountBeforeCursor);
            Assert.Equal(0, sequence.CountAfterCursor);

            Assert.Equal(2, sequence.MoveLeft(2));
            sequence.InsertBeforeCursor(0);

            Assert.Equal(2, sequence.CountBeforeCursor);
            Assert.Equal(2, sequence.CountAfterCursor);
            Assert.Equal([1, 0], Before(sequence));

            Assert.Equal(2, sequence.RemoveBeforeCursor(5));
            sequence.InsertBeforeCursor(5);
            sequence.InsertBeforeCursor(6);
            sequence.ClearAfterCursor();

            Assert.Equal([5, 6], Before(sequence));
            Assert.Equal(0, sequence.CountAfterCursor);
        }
    }

    [Fact]
    public void Moves_ClampAtTheEndsOnBothStrategies()
    {
        ICursorSequence<int>[] strategies = [new CursorSequence<int>(), new ArrayCursorSequence<int>()];

        foreach (var sequence in strategies)
        {
            sequence.InsertBeforeCursor(1);
            sequence.InsertBeforeCursor(2);
            sequence.InsertBeforeCursor(3);

            Assert.Equal(3, sequence.MoveLeft(100));
            Assert.Equal(0, sequence.MoveLeft(1));
            Assert.Equal(3, sequence.MoveRight(100));
            Assert.Equal(0, sequence.MoveRight(1));
        }
    }

    [Fact]
    public void NegativeSteps_ThrowOnBothStrategies()
    {
        ICursorSequence<int>[] strategies = [new CursorSequence<int>(), new ArrayCursorSequence<int>()];

        foreach (var sequence in strategies)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => sequence.MoveLeft(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => sequence.MoveRight(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => sequence.RemoveBeforeCursor(-1));
        }
    }

    private static int[] Before(ICursorSequence<int> sequence)
    {
        var values = new int[sequence.CountBeforeCursor];

        for (var index = 0; index < values.Length; index++)
        {
            values[index] = sequence.GetBeforeCursor(index);
        }

        return values;
    }
}
