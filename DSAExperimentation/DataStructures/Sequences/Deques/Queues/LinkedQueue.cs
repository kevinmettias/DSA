using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.DataStructures.Sequences.Deques.Queues;

// The queue relation over a linked representation (the architecture review of 2026-12-04, its
// sequences discussion): the same IQueue laws the circular-buffer-backed Queue facade satisfies,
// with head and tail pointers keeping both ends constant-time and growth copying nothing. This is
// the second witness the capability needs - an algorithm written against IQueue never learns which
// representation it was handed.
/// <summary>A first-in, first-out queue backed by a singly linked list, holding its head and tail.</summary>
public sealed class LinkedQueue<Element> : IQueue<Element>
{
    private SinglyLinkedListNode<Element>? _head;

    private SinglyLinkedListNode<Element>? _tail;

    /// <summary>The number of elements in the queue.</summary>
    public int Count { get; private set; }

    /// <summary>Adds an element at the back of the queue in constant time.</summary>
    /// <param name="item">The element to add.</param>
    public void Enqueue(Element item)
    {
        var node = new SinglyLinkedListNode<Element>(item);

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

    /// <summary>Reads the front element, the oldest one still queued, without removing it.</summary>
    /// <param name="item">The front element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when the queue holds an element; false when it is empty.</returns>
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

    /// <summary>Removes the front element, the oldest one still queued, in constant time.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when an element was removed; false when the queue is empty.</returns>
    public bool TryDequeue(out Element item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        _head = _head!.Next;
        if (_head is null)
        {
            _tail = null;
        }

        Count--;
        return true;
    }
}
