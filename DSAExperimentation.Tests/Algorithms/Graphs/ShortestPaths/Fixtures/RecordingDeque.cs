using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures;

// A deque witness that records every entry popped from the front, so a test can read the order a
// frontier-driven search drained its candidates in - the invariant 0-1 BFS rests on, which the final
// distances alone cannot show (a search that re-relaxes reaches them in any order).
internal sealed class RecordingDeque<Element> : IDeque<Element>
{
    private readonly Deque<Element> _inner = new();

    public List<Element> PoppedFromFront { get; } = [];

    public int Count => _inner.Count;

    public void PushFront(Element item) => _inner.PushFront(item);

    public void PushBack(Element item) => _inner.PushBack(item);

    public bool TryPeekFront(out Element item) => _inner.TryPeekFront(out item);

    public bool TryPeekBack(out Element item) => _inner.TryPeekBack(out item);

    public bool TryPopFront(out Element item)
    {
        if (!_inner.TryPopFront(out item))
        {
            return false;
        }

        PoppedFromFront.Add(item);
        return true;
    }

    public bool TryPopBack(out Element item) => _inner.TryPopBack(out item);
}
