using DSAExperimentation.Relations.Maps.Probabilistic;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

public sealed partial class WindowTinyLfuEvictionPolicyTests
{
    private static readonly Func<int, WindowTinyLfuEvictionPolicy<int, LruEvictionPolicy<int>>> Create = capacity => new(capacity, new());

    [Fact]
    public void SelectVictim_OnAnyTrace_FollowsEinzigerFriedmanAndManes() => EvictionPolicyLaws.FollowsItsPaper(Create, capacity => new Paper(capacity));

    [Fact]
    public void OnRemove_AmongSetsAndReads_LeavesOnlyHeldKeysToName()
    {
        EvictionPolicyLaws.NamesOnlyHeldKeys(Create);
        EvictionPolicyLaws.NamesOnlyHeldKeys(capacity => new WindowTinyLfuEvictionPolicy<int, SegmentedLruEvictionPolicy<int>>(capacity, new(capacity / 2), window: 1 + (capacity / 3)));
    }

    [Fact]
    public void SelectVictim_OnAnyTrace_HitsNoMoreThanForesight() => EvictionPolicyLaws.HitsNoMoreThanForesight(Create);

    [Fact]
    public void OnAccess_AKeyUsedAgain_IsKeptThroughAScan() =>
        Assert.Equal(40, EvictionPolicyLaws.KeptThroughAScan(capacity => new WindowTinyLfuEvictionPolicy<int, SegmentedLruEvictionPolicy<int>>(capacity, new(capacity * 4 / 5))));

    [Fact]
    public void WindowTinyLfuEvictionPolicy_AWindowThatDoesNotFit_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new WindowTinyLfuEvictionPolicy<int, LruEvictionPolicy<int>>(0, new()));
        Assert.Throws<ArgumentOutOfRangeException>(() => new WindowTinyLfuEvictionPolicy<int, LruEvictionPolicy<int>>(4, new(), window: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new WindowTinyLfuEvictionPolicy<int, LruEvictionPolicy<int>>(4, new(), window: 5));
    }

    // One window entry before a main part by recency, the counts halved after ten uses for each entry the
    // cache has. It counts in a sketch of its own, since in a small one two keys may share a count.
    private sealed class Paper(int capacity) : EvictionPolicyLaws.IPaperRule
    {
        private readonly List<int> _main = [];
        private readonly FrequencySketch<int, LeastOfRows> _uses = new(8 * capacity, 4);
        private int? _window;
        private int _counted;

        public int? Request(int key)
        {
            if (key == _window || _main.Remove(key))
            {
                if (key != _window)
                {
                    _main.Add(key);
                }

                Count(key);
                return null;
            }

            int? victim = null;

            if (_main.Count + 1 == capacity && _window is { } candidate)
            {
                var isBetter = _main.Count > 0 && _uses.Estimate(candidate) > _uses.Estimate(_main[0]);
                victim = isBetter ? _main[0] : candidate;

                if (isBetter)
                {
                    _main.RemoveAt(0);
                    _main.Add(candidate);
                }
            }
            else if (_window is { } moved)
            {
                _main.Add(moved);
            }

            _window = key;
            Count(key);
            return victim;
        }

        private void Count(int key)
        {
            _uses.Add(key);
            _counted++;

            if (_counted < 10 * capacity)
            {
                return;
            }

            _counted /= 2;
            _uses.Halve();
        }
    }
}
