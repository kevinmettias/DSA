namespace DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

// The architecture review's endpoint capabilities (2026-12-04; its sequences discussion): a stack is a sequence
// plus a last-in, first-out access constraint, so the capability is stated apart from DynamicArray,
// the representation the concrete Stack facade composes. The TryPeek/TryPop forms are the contract's
// absence form, never a throwing Peek/Pop: an empty stack is state a caller cannot always know in
// advance, so the return-value form is the only one that cannot be mistaken for a success.
/// <summary>A last-in, first-out access relation: insert, read and remove at one endpoint.</summary>
public interface IStack<Element>
{
    /// <summary>The number of elements on the stack.</summary>
    int Count { get; }

    /// <summary>Puts an element on top of the stack.</summary>
    /// <param name="item">The element to push.</param>
    void Push(Element item);

    /// <summary>Reads the top element without removing it.</summary>
    /// <param name="item">The top element when the stack is not empty; otherwise <c>default</c>.</param>
    /// <returns>True when there is a top element to read; false when the stack is empty.</returns>
    bool TryPeek(out Element item);

    /// <summary>Removes the top element and hands it back.</summary>
    /// <param name="item">The removed element when the stack was not empty; otherwise <c>default</c>.</param>
    /// <returns>True when an element was removed; false when the stack was empty.</returns>
    bool TryPop(out Element item);
}
