using DSAExperimentation.DataStructures.Sequences.Cursors;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Cursors;

// The cursor laws (ICursorSequence; program S), held by every implementation - the two stacks, the indexed store and
// the gap buffer - over seeded edit scripts against a list model with a cursor index: after every insert, removal,
// move and clear, the counts on each side and every element before the cursor agree with the model, and each
// removal or move reports how far it actually went.
public abstract class CursorSequenceLawTests<TSequence>
    where TSequence : ICursorSequence<int>
{
    private const int Seed = 2296;
    private const int Scripts = 30;
    private const int Steps = 200;
    private const int Edits = 5;
    private const int LongestReach = 6;

    [Fact]
    public void EveryEdit_OfASeededScript_AgreesWithTheModel()
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var sequence = Create();
            var model = new CursorModel();

            for (var step = 0; step < Steps; step++)
            {
                ApplyEdit(random, sequence, model, step);
                ClearAfterEverySixthStep(sequence, model, step);
                Assert.Equal(model.Items.Count - model.Cursor, sequence.CountAfterCursor);
                Assert.Equal(model.Items.Take(model.Cursor), Before(sequence));
            }
        }
    }

    // The implementation under test, empty.
    protected abstract TSequence Create();

    // One seeded edit on both the sequence and the model; each removal and move must report the model's reach.
    private static void ApplyEdit(Random random, TSequence sequence, CursorModel model, int step)
    {
        var reach = random.Next(LongestReach);

        switch (random.Next(Edits))
        {
            case 0:
            case 1:
                sequence.InsertBeforeCursor(step);
                model.Insert(step);
                break;
            case 2:
                Assert.Equal(model.Remove(reach), sequence.RemoveBeforeCursor(reach));
                break;
            case 3:
                Assert.Equal(model.Move(-reach), sequence.MoveLeft(reach));
                break;
            default:
                Assert.Equal(model.Move(reach), sequence.MoveRight(reach));
                break;
        }
    }

    // Every sixth step drops what follows the cursor, on both.
    private static void ClearAfterEverySixthStep(TSequence sequence, CursorModel model, int step)
    {
        if (step % LongestReach == 0)
        {
            sequence.ClearAfterCursor();
            model.ClearAfter();
        }
    }

    private static List<int> Before(TSequence sequence) => [.. Enumerable.Range(0, sequence.CountBeforeCursor).Select(sequence.GetBeforeCursor)];

    // The sequence as a list and the cursor as an index into it.
    private sealed class CursorModel
    {
        public List<int> Items { get; } = [];

        public int Cursor { get; private set; }

        public void Insert(int item)
        {
            Items.Insert(Cursor, item);
            Cursor++;
        }

        public int Remove(int count)
        {
            var removed = Math.Min(count, Cursor);
            Items.RemoveRange(Cursor - removed, removed);
            Cursor -= removed;

            return removed;
        }

        public int Move(int steps)
        {
            var target = Math.Clamp(Cursor + steps, 0, Items.Count);
            var moved = Math.Abs(target - Cursor);
            Cursor = target;

            return moved;
        }

        public void ClearAfter() => Items.RemoveRange(Cursor, Items.Count - Cursor);
    }
}
