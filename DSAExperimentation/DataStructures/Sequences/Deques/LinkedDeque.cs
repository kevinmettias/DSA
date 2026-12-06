using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.DataStructures.Sequences.Deques;

// The review's endpoint capabilities over a linked representation (the architecture review of
// 2026-12-04, its sequences discussion): the same IDeque relation the circular-buffer Deque satisfies,
// with pointer splicing at both ends and no wraparound array. It is the capability's second witness,
// so an algorithm written against IDeque never learns which representation it was handed - the same
// role LinkedStack and LinkedQueue play for their relations.
//
// A doubly linked node carries both links, so a push or pop at either end is constant-time and touches
// no other node; growth copies nothing.
/// <summary>A double-ended queue backed by doubly linked nodes, splicing both ends in constant time.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public sealed class LinkedDeque<Element> : IDeque<Element>
{
    private DoublyLinkedListNode<Element>? _head;
    private DoublyLinkedListNode<Element>? _tail;

    /// <summary>The number of elements in the deque.</summary>
    public int Count { get; private set; }

    /// <summary>Adds an element at the front.</summary>
    /// <param name="item">The element to add.</param>
    public void PushFront(Element item)
    {
        var node = new DoublyLinkedListNode<Element> { Value = item, Next = _head };

        if (_head is null)
        {
            _tail = node;
        }
        else
        {
            _head.Previous = node;
        }

        _head = node;
        Count++;
    }

    /// <summary>Adds an element at the back.</summary>
    /// <param name="item">The element to add.</param>
    public void PushBack(Element item)
    {
        var node = new DoublyLinkedListNode<Element> { Value = item, Previous = _tail };

        if (_tail is null)
        {
            _head = node;
        }
        else
        {
            _tail.Next = node;
        }

        _tail = node;
        Count++;
    }

    /// <summary>Reads the front element without removing it.</summary>
    /// <param name="item">The front element, or <c>default</c> when the deque is empty.</param>
    /// <returns>true when the deque holds an element; false when it is empty.</returns>
    public bool TryPeekFront(out Element item)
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

    /// <summary>Reads the back element without removing it.</summary>
    /// <param name="item">The back element, or <c>default</c> when the deque is empty.</param>
    /// <returns>true when the deque holds an element; false when it is empty.</returns>
    public bool TryPeekBack(out Element item)
    {
        if (_tail is null)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = _tail.Value;
        return true;
    }

    /// <summary>Removes the front element.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the deque is empty.</param>
    /// <returns>true when an element was removed; false when the deque is empty.</returns>
    public bool TryPopFront(out Element item)
    {
        if (!TryPeekFront(out item))
        {
            return false;
        }

        _head = _head!.Next;

        if (_head is null)
        {
            _tail = null;
        }
        else
        {
            _head.Previous = null;
        }

        Count--;
        return true;
    }

    /// <summary>Removes the back element.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the deque is empty.</param>
    /// <returns>true when an element was removed; false when the deque is empty.</returns>
    public bool TryPopBack(out Element item)
    {
        if (!TryPeekBack(out item))
        {
            return false;
        }

        _tail = _tail!.Previous;

        if (_tail is null)
        {
            _head = null;
        }
        else
        {
            _tail.Next = null;
        }

        Count--;
        return true;
    }
}
