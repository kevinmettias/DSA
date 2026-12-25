using DSAExperimentation.Relations.Maps;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Transitions.Scheduling;

// Spaced repetition over a deadline queue: an item handed out for review stays in hand until its answer
// is graded, and the rule then names the day it comes back. Days are passed in and never read, as in the
// deadline queues.
//
// A rule may ask for a weak answer to be repeated on the same day. Only the first answer of such a day
// changes what is known of the item and when it is due; the repeats decide only when it stops coming
// back that day. An item that was not repeated by then is reviewed afresh on the next day it is taken.
/// <summary>Items to review, each handed out again on the day a review rule names from the answers so far.</summary>
/// <typeparam name="TItem">The items to review.</typeparam>
/// <typeparam name="TMemory">What the rule keeps about one item.</typeparam>
/// <typeparam name="TGrade">How an answer is judged.</typeparam>
/// <typeparam name="TRule">The rule that names the next day.</typeparam>
/// <typeparam name="TQueue">The deadline queue the items wait in.</typeparam>
public sealed class ReviewQueue<TItem, TMemory, TGrade, TRule, TQueue>
    where TItem : notnull
    where TRule : IReviewRule<TMemory, TGrade>
    where TQueue : class, IDeadlineQueue<TItem>
{
    private const string NotEmptyMessage = "The deadline queue must start empty.";
    private const string AlreadyHeldMessage = "The item is already in the queue.";
    private const string NotHeldMessage = "The queue does not hold the item.";
    private const string NotInHandMessage = "The item was not handed out for review.";

    private readonly TRule _rule;
    private readonly TQueue _waiting;
    private readonly HashMap<TItem, Card> _cards = new();

    /// <summary>Creates a queue without items.</summary>
    /// <param name="rule">The rule that names the next day.</param>
    /// <param name="waiting">The deadline queue the items wait in, empty.</param>
    /// <exception cref="ArgumentException"><paramref name="waiting"/> is not empty.</exception>
    public ReviewQueue(TRule rule, TQueue waiting)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(waiting);

        if (waiting.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(waiting));
        }

        _rule = rule;
        _waiting = waiting;
    }

    /// <summary>The number of items held, waiting or in hand.</summary>
    public int Count => _cards.Count;

    /// <summary>Adds an item that was never reviewed; it is due at once.</summary>
    /// <param name="item">The item.</param>
    /// <param name="now">Today, no earlier than any day named before.</param>
    /// <exception cref="ArgumentException">The queue holds the item already.</exception>
    public void Add(TItem item, int now)
    {
        if (_cards.HasKey(item))
        {
            throw new ArgumentException(AlreadyHeldMessage, nameof(item));
        }

        _waiting.Schedule(item, now, now);
        _cards.Set(item, new(_rule.Fresh, InHand: false, Weak: null));
    }

    /// <summary>Hands out the item that has been due the longest.</summary>
    /// <param name="now">Today, no earlier than any day named before.</param>
    /// <param name="item">The item to review, when one is due.</param>
    /// <returns><c>true</c> when an item was due; it stays in hand until it is graded.</returns>
    public bool TryTake(int now, out TItem item)
    {
        if (!_waiting.TryTake(now, out item))
        {
            return false;
        }

        _cards.Set(item, CardOf(item) with { InHand = true });
        return true;
    }

    /// <summary>Records the answer for an item in hand and puts the item back.</summary>
    /// <param name="item">The item that was reviewed.</param>
    /// <param name="grade">How good the answer was.</param>
    /// <param name="now">Today, no earlier than any day named before.</param>
    /// <returns>The day the item comes back, which is today for one that is asked again.</returns>
    /// <exception cref="KeyNotFoundException">The queue does not hold the item.</exception>
    /// <exception cref="InvalidOperationException">The item was not handed out.</exception>
    public int Grade(TItem item, TGrade grade, int now)
    {
        var card = CardOf(item);

        if (!card.InHand)
        {
            throw new InvalidOperationException(NotInHandMessage);
        }

        var isRepeat = card.Weak?.Day == now;
        var memory = isRepeat ? card.Memory : _rule.After(card.Memory, grade);
        var due = isRepeat ? card.Weak!.Value.Due : checked(now + _rule.IntervalOf(memory));
        var asksAgain = _rule.AsksAgain(grade);
        var next = asksAgain ? now : due;

        _waiting.Schedule(item, next, now);
        _cards.Set(item, new(memory, InHand: false, asksAgain ? new WeakAnswer(now, due) : null));
        return next;
    }

    /// <summary>What the rule knows of an item.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The rule's memory of it.</returns>
    /// <exception cref="KeyNotFoundException">The queue does not hold the item.</exception>
    public TMemory MemoryOf(TItem item) => CardOf(item).Memory;

    private Card CardOf(TItem item) =>
        _cards.TryGetValue(item, out var card) ? card : throw new KeyNotFoundException(NotHeldMessage);

    // Weak is there while the item is still asked again.
    private readonly record struct Card(TMemory Memory, bool InHand, WeakAnswer? Weak);

    // The day of the first answer, and the day that answer named.
    private readonly record struct WeakAnswer(int Day, int Due);
}
