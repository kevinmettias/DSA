namespace DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

// Any deque restricted to a stack (program S; the general arm of IStack): push, peek and pop all use the back, so
// the front is never reached. It removes capability and keeps the representation open, the deque's circular
// buffer or its links, against Stack's dynamic array and LinkedStack's nodes.
/// <summary>A deque used only at its back.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TDeque">The deque.</typeparam>
/// <param name="deque">The deque, which this stack owns.</param>
public sealed class DequeAsStack<Element, TDeque>(TDeque deque) : IStack<Element>
    where TDeque : class, IDeque<Element>
{
    /// <inheritdoc/>
    public int Count => deque.Count;

    /// <inheritdoc/>
    public void Push(Element item) => deque.PushBack(item);

    /// <inheritdoc/>
    public bool TryPeek(out Element item) => deque.TryPeekBack(out item);

    /// <inheritdoc/>
    public bool TryPop(out Element item) => deque.TryPopBack(out item);
}
