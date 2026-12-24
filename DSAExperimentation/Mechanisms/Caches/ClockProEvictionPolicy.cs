using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.Mechanisms.Caches;

// CLOCK-Pro (Jiang, Chen and Zhang, 2005) is LIRS at a clock's price: a use only marks the key. Hot keys
// are those whose uses lie close together, and the rest are cold. A cold key is on trial from when it comes
// in; used again before the trial ends, it turns hot, and if it has to leave meanwhile its name stays until
// the trial is over. Three hands go round the one circle. The cold hand looks for a cold key not used, the
// victim. The hot hand cools hot keys not used when there are too many, and ends the trials it passes. The
// trial hand ends trials when too many names are kept. A trial won means cold keys were given too little
// time, so their share of the cache grows by one entry; one that runs out shrinks it.
//
// The circle is a list here with the hot hand at its back: what that hand passes goes to the front. Another hand it
// catches up with is not passed but pushed along, so a key is seen by the cold hand before the hot hand comes again.
//
// A struct whose state lives in the circle it references, so a copy shares one history. The default value
// has none and is not a usable policy.
/// <summary>An eviction policy that gives up unmarked cold keys, and learns from keys that come back too late.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public readonly struct ClockProEvictionPolicy<TKey> : IVictimSequence<TKey>
    where TKey : notnull
{
    private readonly Circle _circle;

    /// <summary>Creates a policy with no key recorded.</summary>
    /// <param name="capacity">How many entries the cache holds, at least 1.</param>
    public ClockProEvictionPolicy(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        _circle = new(capacity);
    }

    /// <inheritdoc/>
    public void OnAccess(TKey key) => _circle.Mark(key);

    /// <inheritdoc/>
    public void OnInsert(TKey key) => _circle.Enter(key);

    /// <inheritdoc/>
    public void OnRemove(TKey key) => _circle.Drop(key);

    /// <inheritdoc/>
    public TKey SelectVictim(TKey newcomer) => _circle.TakeCold();

    private sealed class Page(TKey key)
    {
        public TKey Key { get; } = key;

        public bool IsHeld { get; set; } = true;

        public bool IsHot { get; set; }

        public bool IsOnTrial { get; set; } = true;

        public bool IsUsed { get; set; }

        public bool IsHeldCold => IsHeld && !IsHot;
    }

    private sealed class Circle(int capacity)
    {
        private readonly HashMap<TKey, DoublyLinkedListNode<Page>> _nodes = new();
        private readonly DoublyLinkedList<Page> _pages = new();
        private readonly int _mostCold = Math.Max(1, capacity - 1);

        // Where the cold and the trial hand stopped; null for the back of the list.
        private DoublyLinkedListNode<Page>? _coldHand;
        private DoublyLinkedListNode<Page>? _trialHand;
        private int _coldShare = 1;
        private int _hot;
        private int _cold;

        private int Names => _nodes.Count - _hot - _cold;

        public void Mark(TKey key)
        {
            if (_nodes.TryGetValue(key, out var node) && node.Value.IsHeld)
            {
                node.Value.IsUsed = true;
            }
        }

        public void Enter(TKey key)
        {
            var page = new Page(key);

            if (_nodes.TryGetValue(key, out var name))
            {
                Unlink(name);
                WinTrial(page);
                _hot++;
            }
            else
            {
                _cold++;
            }

            Link(page);
            CoolHot();

            while (Names > capacity)
            {
                EndNextTrial();
            }
        }

        public void Drop(TKey key)
        {
            if (!_nodes.TryGetValue(key, out var node))
            {
                return;
            }

            Unlink(node);
            _hot -= node.Value.IsHot ? 1 : 0;
            _cold -= node.Value.IsHeldCold ? 1 : 0;
        }

        // Every step that finds no victim spends a mark or cools a hot key, so the search ends.
        public TKey TakeCold()
        {
            if (_hot + _cold == 0)
            {
                throw new InvalidOperationException(CacheConstants.NoVictimMessage);
            }

            while (true)
            {
                if (_cold == 0)
                {
                    TurnHotHand();
                }

                var node = FindFrom(_coldHand, page => page.IsHeldCold);
                var page = node.Value;
                _coldHand = After(node);

                if (!page.IsUsed)
                {
                    LetGo(node);
                    return page.Key;
                }

                page.IsUsed = false;
                Unlink(node);

                if (page.IsOnTrial)
                {
                    WinTrial(page);
                    (_cold, _hot) = (_cold - 1, _hot + 1);
                }
                else
                {
                    page.IsOnTrial = true;
                }

                Link(page);
                CoolHot();
            }
        }

        private void LetGo(DoublyLinkedListNode<Page> node)
        {
            _cold--;
            node.Value.IsHeld = false;

            if (!node.Value.IsOnTrial)
            {
                Unlink(node);
            }
        }

        private void WinTrial(Page page)
        {
            page.IsHot = true;
            page.IsOnTrial = false;
            _coldShare = Math.Min(_mostCold, _coldShare + 1);
        }

        // A trial that a use has already won, though no hand has seen it, is not held against the cold keys.
        private void EndTrial(DoublyLinkedListNode<Page> node)
        {
            node.Value.IsOnTrial = false;
            _coldShare = node.Value.IsUsed ? _coldShare : Math.Max(1, _coldShare - 1);

            if (!node.Value.IsHeld)
            {
                Unlink(node);
            }
        }

        private void EndNextTrial()
        {
            var node = FindFrom(_trialHand, page => page.IsOnTrial);
            _trialHand = After(node);
            EndTrial(node);
        }

        private void CoolHot()
        {
            while (_hot > capacity - _coldShare)
            {
                TurnHotHand();
            }
        }

        // Until one hot key turns cold.
        private void TurnHotHand()
        {
            var isCooled = false;

            while (!isCooled)
            {
                var node = _pages.Back;
                var page = node.Value;

                if (page.IsOnTrial)
                {
                    EndTrial(node);
                }

                if (!page.IsHeld)
                {
                    continue;
                }

                isCooled = page.IsHot && !page.IsUsed;
                page.IsUsed &= !page.IsHot;
                Unlink(node);
                Link(page);

                if (isCooled)
                {
                    page.IsHot = false;
                    (_hot, _cold) = (_hot - 1, _cold + 1);
                }
            }
        }

        private DoublyLinkedListNode<Page> FindFrom(DoublyLinkedListNode<Page>? hand, Predicate<Page> isWanted)
        {
            var node = hand ?? _pages.Back;

            while (!isWanted(node.Value))
            {
                node = After(node) ?? _pages.Back;
            }

            return node;
        }

        // The next page from the back towards the front, or null past the front.
        private DoublyLinkedListNode<Page>? After(DoublyLinkedListNode<Page> node) => node == _pages.Front ? null : node.Previous;

        private void Link(Page page)
        {
            var node = new DoublyLinkedListNode<Page> { Value = page };
            _pages.AddFront(node);
            _nodes.Set(page.Key, node);
        }

        // A hand on the page moves on first.
        private void Unlink(DoublyLinkedListNode<Page> node)
        {
            _coldHand = node == _coldHand ? After(node) : _coldHand;
            _trialHand = node == _trialHand ? After(node) : _trialHand;
            _pages.Remove(node);
            _nodes.TryRemove(node.Value.Key);
        }
    }
}
