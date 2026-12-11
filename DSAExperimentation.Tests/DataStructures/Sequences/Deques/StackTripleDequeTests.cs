using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The deque over any stacks beyond its contract suite (program S, R8): it refuses a null stack, a stack that already
// holds elements and one stack passed twice; and over a seeded script at both ends every element moves a bounded number
// of times in total - the split's amortized O(1), observed through stacks that count their pushes.
// StackTripleDequePopTests checks the pops a peek has not prepared.
public sealed partial class StackTripleDequeTests
{
    private const int Seed = 2026;
    private const int Operations = 20_000;
    private const int Kinds = 4;
    private const int PushesPerOperation = 5;

    [Fact]
    public void StackTripleDeque_RefusesNullHeldAndSharedStacks()
    {
        var held = new ArrayStack();
        held.Push(1);
        var shared = new ArrayStack();

        Assert.Throws<ArgumentNullException>(() => new StackTripleDeque<int, ArrayStack>(null!, new(), new()));
        Assert.Throws<ArgumentException>(() => new StackTripleDeque<int, ArrayStack>(new(), held, new()));
        Assert.Throws<ArgumentException>(() => new StackTripleDeque<int, ArrayStack>(shared, new(), shared));
    }

    [Fact]
    public void StackTripleDeque_OverAScript_MovesEachElementABoundedNumberOfTimes()
    {
        var stacks = (Front: new CountingStack(), Back: new CountingStack(), Spare: new CountingStack());
        var deque = new StackTripleDeque<int, CountingStack>(stacks.Front, stacks.Back, stacks.Spare);
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            Apply(deque, random.Next(Kinds), operation);
        }

        var pushes = stacks.Front.Pushes + stacks.Back.Pushes + stacks.Spare.Pushes;
        Assert.True(pushes <= PushesPerOperation * Operations, $"{pushes} pushes over {Operations} operations");
    }

    // One step of the script: a push or a pop at either end, drawn at random, so one side runs out again and again.
    private static void Apply(StackTripleDeque<int, CountingStack> deque, int kind, int value)
    {
        switch (kind)
        {
            case 0:
                deque.PushFront(value);
                break;
            case 1:
                deque.PushBack(value);
                break;
            case 2:
                deque.TryPopFront(out _);
                break;
            default:
                deque.TryPopBack(out _);
                break;
        }
    }

    // An array stack that counts the pushes it receives - the deque's own and every split's.
    private sealed class CountingStack : IStack<int>
    {
        private readonly ArrayStack _stack = new();

        public int Pushes { get; private set; }

        public int Count => _stack.Count;

        public void Push(int item)
        {
            Pushes++;
            _stack.Push(item);
        }

        public bool TryPeek(out int item) => _stack.TryPeek(out item);

        public bool TryPop(out int item) => _stack.TryPop(out item);
    }
}
