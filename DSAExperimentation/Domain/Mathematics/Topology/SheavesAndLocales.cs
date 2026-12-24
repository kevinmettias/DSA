using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// Sheaves: a presheaf gives sections over opens and restriction maps; a sheaf adds a covering family
// and overlap for each open. The local-to-global law says every matching family of sections on a cover
// glues to a unique section over the open. Locales are the pointless-topology side: a frame is a
// complete lattice (U9) whose finite meet distributes over arbitrary join, and a point is a frame map
// from the frame to the two-element frame {0,1}, equivalently a completely prime filter. The contracts
// state no points, topology or metric beyond what the laws need.
/// <summary>A presheaf: sections over opens and restriction along inclusion.</summary>
/// <typeparam name="TOpen">The open-set type.</typeparam>
/// <typeparam name="TValue">The section type.</typeparam>
public interface IPresheaf<TOpen, TValue>
{
    /// <summary>The sections available over an open.</summary>
    /// <param name="open">The open set.</param>
    /// <returns>The finite list of sections over <paramref name="open"/>.</returns>
    IReadOnlyList<TValue> Sections(TOpen open);

    /// <summary>Restricts a section along an inclusion of opens.</summary>
    /// <param name="from">The containing open.</param>
    /// <param name="to">The smaller open.</param>
    /// <param name="section">A section over <paramref name="from"/>.</param>
    /// <returns>The restricted section over <paramref name="to"/>.</returns>
    TValue Restrict(TOpen from, TOpen to, TValue section);
}

/// <summary>A sheaf: a presheaf with a covering family and overlap operation for each open.</summary>
/// <typeparam name="TOpen">The open-set type.</typeparam>
/// <typeparam name="TValue">The section type.</typeparam>
public interface ISheaf<TOpen, TValue> : IPresheaf<TOpen, TValue>
{
    /// <summary>The chosen finite covering family of an open.</summary>
    /// <param name="open">The open set.</param>
    /// <returns>Its cover.</returns>
    IReadOnlyList<TOpen> Cover(TOpen open);

    /// <summary>The overlap of two opens in the cover.</summary>
    /// <param name="left">The first open.</param>
    /// <param name="right">The second open.</param>
    /// <returns>Their intersection open.</returns>
    TOpen Overlap(TOpen left, TOpen right);
}

/// <summary>The sheaf gluing law and the locale/frame laws.</summary>
public static class SheafAndLocaleLaws
{
    /// <summary>Checks that every matching family on the cover glues to exactly one section.</summary>
    /// <typeparam name="TOpen">The open-set type.</typeparam>
    /// <typeparam name="TValue">The section type.</typeparam>
    /// <param name="sheaf">The sheaf candidate.</param>
    /// <param name="open">The open whose cover is checked.</param>
    /// <param name="comparer">Optional equality for sections; default equality when omitted.</param>
    /// <returns>True when every matching family has a unique gluing section.</returns>
    public static bool HasUniqueGluing<TOpen, TValue>(
        ISheaf<TOpen, TValue> sheaf,
        TOpen open,
        IEqualityComparer<TValue>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(sheaf);
        comparer ??= EqualityComparer<TValue>.Default;
        var cover = sheaf.Cover(open);

        // An empty family covers the empty open. Its one matching family is the empty one, so exactly one section is due.
        var choices = cover.Select(sheaf.Sections).ToList();
        var selected = new TValue[cover.Count];
        return EnumerateGluing(sheaf, open, cover, choices, selected, 0, comparer);
    }

    /// <summary>Checks that a predicate is a frame map to {0,1}, a point of the locale.</summary>
    /// <typeparam name="TFrame">The frame witness.</typeparam>
    /// <typeparam name="T">The frame element type.</typeparam>
    /// <param name="predicate">The candidate point map.</param>
    /// <param name="samples">The finite lattice samples.</param>
    /// <returns>True when the predicate preserves top, bottom, finite meets and arbitrary finite joins.</returns>
    public static bool IsFramePoint<TFrame, T>(Func<T, bool> predicate, IReadOnlyList<T> samples)
        where TFrame : struct, IFrame<T>
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentNullException.ThrowIfNull(samples);

        if (!predicate(TFrame.Top) || predicate(TFrame.Bottom))
        {
            return false;
        }

        foreach (var left in samples)
        {
            foreach (var right in samples)
            {
                if (predicate(TFrame.Meet(left, right)) != (predicate(left) && predicate(right)))
                {
                    return false;
                }
            }
        }

        var subsets = Subsets(samples);

        foreach (var subset in subsets)
        {
            if (predicate(TFrame.JoinAll(subset)) != subset.Any(predicate))
            {
                return false;
            }
        }

        return true;
    }

    private static bool EnumerateGluing<TOpen, TValue>(
        ISheaf<TOpen, TValue> sheaf,
        TOpen open,
        IReadOnlyList<TOpen> cover,
        IReadOnlyList<IReadOnlyList<TValue>> choices,
        TValue[] selected,
        int depth,
        IEqualityComparer<TValue> comparer)
    {
        if (depth == cover.Count)
        {
            for (var left = 0; left < cover.Count; left++)
            {
                for (var right = left + 1; right < cover.Count; right++)
                {
                    var overlap = sheaf.Overlap(cover[left], cover[right]);

                    if (!comparer.Equals(
                        sheaf.Restrict(cover[left], overlap, selected[left]),
                        sheaf.Restrict(cover[right], overlap, selected[right])))
                    {
                        return true;
                    }
                }
            }

            var gluings = 0;

            foreach (var section in sheaf.Sections(open))
            {
                var restricts = true;

                for (var index = 0; index < cover.Count; index++)
                {
                    if (!comparer.Equals(sheaf.Restrict(open, cover[index], section), selected[index]))
                    {
                        restricts = false;
                        break;
                    }
                }

                if (restricts)
                {
                    gluings++;
                }
            }

            return gluings == 1;
        }

        foreach (var choice in choices[depth])
        {
            selected[depth] = choice;

            if (!EnumerateGluing(sheaf, open, cover, choices, selected, depth + 1, comparer))
            {
                return false;
            }
        }

        return true;
    }

    private static IReadOnlyList<IReadOnlyList<T>> Subsets<T>(IReadOnlyList<T> samples)
    {
        var result = new List<IReadOnlyList<T>>(1 << samples.Count);

        for (var mask = 0; mask < (1 << samples.Count); mask++)
        {
            var subset = new List<T>();

            for (var index = 0; index < samples.Count; index++)
            {
                if ((mask & (1 << index)) != 0)
                {
                    subset.Add(samples[index]);
                }
            }

            result.Add(subset);
        }

        return result;
    }
}

/// <summary>A frame: a complete lattice where meet distributes over arbitrary joins.</summary>
/// <typeparam name="T">The frame element type.</typeparam>
public interface IFrame<T> : ICompleteLattice<T>
{
    /// <summary>The join of a finite family of elements; the empty join is Bottom.</summary>
    /// <param name="elements">The elements to join.</param>
    /// <returns>Their least upper bound.</returns>
    static abstract T JoinAll(IReadOnlyList<T> elements);
}

/// <summary>Law checks for frames and their points.</summary>
public static class FrameLaws
{
    /// <summary>Checks the lattice laws, that a family has the join of its members, and that meets distribute over it.</summary>
    /// <typeparam name="TFrame">The frame witness.</typeparam>
    /// <typeparam name="T">The frame element type.</typeparam>
    /// <param name="samples">The finite lattice samples.</param>
    /// <returns>True when the frame laws hold.</returns>
    public static bool SatisfiesFrameLaws<TFrame, T>(IReadOnlyList<T> samples)
        where TFrame : struct, IFrame<T>
    {
        ArgumentNullException.ThrowIfNull(samples);
        var comparer = EqualityComparer<T>.Default;
        var subsets = Subsets(samples);
        var empty = Array.Empty<T>();

        if (!comparer.Equals(TFrame.JoinAll(empty), TFrame.Bottom))
        {
            return false;
        }

        if (!comparer.Equals(TFrame.Meet(TFrame.Top, TFrame.Top), TFrame.Top)
            || !comparer.Equals(TFrame.Join(TFrame.Bottom, TFrame.Bottom), TFrame.Bottom))
        {
            return false;
        }

        foreach (var value in samples)
        {
            if (!comparer.Equals(TFrame.Meet(value, value), value)
                || !comparer.Equals(TFrame.Join(value, value), value)
                || !comparer.Equals(TFrame.Meet(value, TFrame.Top), value)
                || !comparer.Equals(TFrame.Join(value, TFrame.Bottom), value))
            {
                return false;
            }
        }

        foreach (var left in samples)
        {
            foreach (var right in samples)
            {
                if (!comparer.Equals(TFrame.Meet(left, right), TFrame.Meet(right, left))
                    || !comparer.Equals(TFrame.Join(left, right), TFrame.Join(right, left))
                    || !comparer.Equals(TFrame.Meet(left, TFrame.Join(left, right)), left)
                    || !comparer.Equals(TFrame.Join(left, TFrame.Meet(left, right)), left))
                {
                    return false;
                }
            }
        }

        foreach (var first in samples)
        {
            foreach (var second in samples)
            {
                foreach (var third in samples)
                {
                    if (!comparer.Equals(TFrame.Meet(TFrame.Meet(first, second), third), TFrame.Meet(first, TFrame.Meet(second, third)))
                        || !comparer.Equals(TFrame.Join(TFrame.Join(first, second), third), TFrame.Join(first, TFrame.Join(second, third))))
                    {
                        return false;
                    }
                }
            }
        }

        foreach (var subset in subsets)
        {
            var joinAll = TFrame.JoinAll(subset);

            if (!comparer.Equals(joinAll, subset.Aggregate(TFrame.Bottom, TFrame.Join)))
            {
                return false;
            }

            foreach (var value in samples)
            {
                if (!comparer.Equals(TFrame.Meet(value, joinAll), TFrame.JoinAll(subset.Select(item => TFrame.Meet(value, item)).ToList())))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static IReadOnlyList<IReadOnlyList<T>> Subsets<T>(IReadOnlyList<T> samples)
    {
        var result = new List<IReadOnlyList<T>>(1 << samples.Count);

        for (var mask = 0; mask < (1 << samples.Count); mask++)
        {
            var subset = new List<T>();

            for (var index = 0; index < samples.Count; index++)
            {
                if ((mask & (1 << index)) != 0)
                {
                    subset.Add(samples[index]);
                }
            }

            result.Add(subset);
        }

        return result;
    }
}

/// <summary>The frame of all subsets of a three-point universe: meet is intersection, join is union.</summary>
public readonly struct PowerSetFrame : IFrame<int>
{
    /// <inheritdoc/>
    public static int Top => 7;

    /// <inheritdoc/>
    public static int Bottom => 0;

    /// <inheritdoc/>
    public static int Meet(int left, int right) => left & right;

    /// <inheritdoc/>
    public static int Join(int left, int right) => left | right;

    /// <inheritdoc/>
    public static int JoinAll(IReadOnlyList<int> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);
        var result = 0;

        foreach (var element in elements)
        {
            result |= element;
        }

        return result;
    }
}

/// <summary>The finite-site sheaf of bit-valued assignments on subsets of a two-point discrete space.</summary>
public sealed class FiniteBitSheaf : ISheaf<int, int>
{
    /// <inheritdoc/>
    public IReadOnlyList<int> Sections(int open)
    {
        if (open < 0 || open > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(open));
        }

        var sections = new List<int>();

        for (var value = 0; value <= 3; value++)
        {
            if ((value & ~open) == 0 || open == 0 && value == 0)
            {
                sections.Add(value);
            }
        }

        return sections;
    }

    /// <inheritdoc/>
    public int Restrict(int from, int to, int section)
    {
        if (from < 0 || from > 3 || to < 0 || to > 3 || (to & ~from) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(to));
        }

        return section & to;
    }

    /// <inheritdoc/>
    public IReadOnlyList<int> Cover(int open) => open == 3 ? [1, 2] : [open];

    /// <inheritdoc/>
    public int Overlap(int left, int right) => left & right;
}
