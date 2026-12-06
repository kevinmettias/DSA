using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

// The review's endpoint capability over a linked representation (the architecture review of
// 2026-12-04, its sequences discussion): the same IStack relation the array-backed Stack facade
// satisfies, with every operation constant-time and no amortized growth or copying. This is the
// second witness the capability needs - an algorithm written against IStack never learns which
// representation it was handed.
/// <summary>A last-in, first-out stack backed by a singly linked list, so growth copies no elements.</summary>
public sealed class LinkedStack<Element> : IStack<Element>
{
    private SinglyLinkedListNode<Element>? _head;

    /// <summary>The number of elements on the stack.</summary>
    public int Count { get; private set; }

    /// <summary>Puts an element on top of the stack in constant time.</summary>
    /// <param name="item">The element to push.</param>
    public void Push(Element item)
    {
        _head = new SinglyLinkedListNode<Element>(item) { Next = _head };
        Count++;
    }

    /// <summary>Reads the top element without removing it.</summary>
    /// <param name="item">The top element when the stack is not empty; otherwise <c>default</c>.</param>
    /// <returns>True when there is a top element to read; false when the stack is empty.</returns>
    public bool TryPeek(out Element item)
    {
        if (_head is null)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = _head.Value;
        return true;
    }

    /// <summary>Removes the top element and hands it back in constant time.</summary>
    /// <param name="item">The removed element when the stack was not empty; otherwise <c>default</c>.</param>
    /// <returns>True when an element was removed; false when the stack was empty.</returns>
    public bool TryPop(out Element item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        _head = _head!.Next;
        Count--;
        return true;
    }
}
