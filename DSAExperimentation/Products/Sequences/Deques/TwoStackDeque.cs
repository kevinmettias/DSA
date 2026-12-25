using DSAExperimentation.Values;

namespace DSAExperimentation.Products.Sequences.Deques;

// The deque as two stacks (program S; the composed arm of IDeque): the front half kept as one list whose last item is
// the front, the back half as another whose last item is the back, so a push or a pop at either end is the end of a
// list. When one side runs out, the other is split - its older half reversed onto the empty side - which moves each
// item O(1) times over any sequence of operations, so every operation is amortized O(1) with no wraparound arithmetic.
/// <summary>A double-ended queue kept as two stacks, the older half of one moved to the other when it runs out.</summary>
/// <typeparam name="Element">The item type.</typeparam>
public sealed class TwoStackDeque<Element> : IDeque<Element>
{
    // The front's items in reverse, so the front is the last; and the back's in order, so the back is the last.
    private readonly List<Element> _front = [];
    private readonly List<Element> _back = [];

    /// <inheritdoc/>
    public int Count => _front.Count + _back.Count;

    /// <inheritdoc/>
    public void PushFront(Element item) => _front.Add(item);

    /// <inheritdoc/>
    public void PushBack(Element item) => _back.Add(item);

    /// <inheritdoc/>
    public bool TryPeekFront(out Element item) => TryPeekEnd(_front, _back, out item);

    /// <inheritdoc/>
    public bool TryPeekBack(out Element item) => TryPeekEnd(_back, _front, out item);

    /// <inheritdoc/>
    public bool TryPopFront(out Element item) => TryPopEnd(_front, _back, out item);

    /// <inheritdoc/>
    public bool TryPopBack(out Element item) => TryPopEnd(_back, _front, out item);

    // One end's item: the last of its own side, or, when that side is empty, the first of the other.
    private static bool TryPeekEnd(List<Element> near, List<Element> far, out Element item)
    {
        if (near.Count > 0)
        {
            item = near[^1];

            return true;
        }

        if (far.Count > 0)
        {
            item = far[0];

            return true;
        }

        // presumption: allow -- item is only meaningful when this returns true, the TryGetValue out-parameter
        // contract every deque here mirrors.
        item = default!;

        return false;
    }

    // One end's item taken out, the far side's older half moved over first when the near side is empty.
    private static bool TryPopEnd(List<Element> near, List<Element> far, out Element item)
    {
        if (near.Count == 0)
        {
            MoveOlderHalf(far, near);
        }

        if (near.Count == 0)
        {
            // presumption: allow -- item is only meaningful when this returns true, the TryGetValue out-parameter
            // contract every deque here mirrors.
            item = default!;

            return false;
        }

        item = near[^1];
        near.RemoveAt(near.Count - 1);

        return true;
    }

    // The far side's older items - those nearest the empty end - reversed onto the empty side, the newer half staying.
    private static void MoveOlderHalf(List<Element> far, List<Element> empty)
    {
        var moved = (far.Count + 1) / AlgorithmConstants.HalvingFactor;

        for (var index = moved - 1; index >= 0; index--)
        {
            empty.Add(far[index]);
        }

        far.RemoveRange(0, moved);
    }
}
