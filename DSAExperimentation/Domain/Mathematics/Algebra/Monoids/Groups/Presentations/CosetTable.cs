using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Presentations;

/// <summary>What each generator of a group does to the cosets of a subgroup.</summary>
/// <param name="Count">The number of cosets: the index of the subgroup. Coset 0 is the subgroup itself.</param>
/// <param name="Generators">For each generator, where it sends every coset.</param>
public sealed record CosetTable(int Count, IReadOnlyList<Permutation> Generators);

// Todd and Coxeter (1936). Coset 0 is the subgroup H, and the table says which coset is reached from each by a generator or
// its inverse. A relator leads from every coset back to it, and a generator of H from H to H. Following such a word forwards
// from one end and backwards from the other fills the table: with one step missing in the middle, that step is known; with
// more, a new coset is numbered; and when the two ends meet in different cosets, these are one, which may make others equal
// too. When every coset has been followed along every relator the table is a group action, and as nothing was ever identified
// that need not be, its size is the index of H. It ends when the index is finite, but there is no bound on when.
internal sealed class CosetEnumeration
{
    private const int Unknown = -1;

    private readonly int _letters;
    private readonly int _limit;
    private readonly List<int[]> _table = [];
    private readonly List<int> _same = [];

    private CosetEnumeration(int letters, int limit) => (_letters, _limit) = (letters, limit);

    /// <summary>Numbers the cosets of a subgroup.</summary>
    /// <param name="group">The group.</param>
    /// <param name="subgroup">Words that generate the subgroup.</param>
    /// <param name="limit">The most cosets to number.</param>
    /// <returns>The table, or null when the limit was reached.</returns>
    public static CosetTable? Run(GroupPresentation group, IReadOnlyList<int[]> subgroup, int limit)
    {
        var run = new CosetEnumeration(2 * group.GeneratorCount, limit);
        run.Add();
        int[][] relators = [.. group.Relators.Select(Columns)];

        if (!subgroup.All(word => run.Follow(0, Columns(word))))
        {
            return null;
        }

        for (var coset = 0; coset < run._table.Count; coset++)
        {
            if (!relators.All(relator => run.Follow(coset, relator)) || !run.Complete(coset))
            {
                return null;
            }
        }

        return run.Result();
    }

    // Column 2k holds the steps by generator k and column 2k + 1 those by its inverse, so ^ 1 goes from one to the other.
    private static int[] Columns(int[] word) => [.. word.Select(letter => (2 * (Math.Abs(letter) - 1)) + (letter < 0 ? 1 : 0))];

    private bool IsLive(int coset) => _same[coset] == coset;

    private int Add()
    {
        _table.Add([.. Enumerable.Repeat(Unknown, _letters)]);
        _same.Add(_same.Count);
        return _same.Count - 1;
    }

    private bool TryDefine(int from, int letter)
    {
        if (_table.Count >= _limit)
        {
            return false;
        }

        Join(from, letter, Add());
        return true;
    }

    private void Join(int from, int letter, int to) => (_table[from][letter], _table[to][letter ^ 1]) = (to, from);

    private bool Complete(int coset) => Enumerable.Range(0, _letters)
        .All(letter => !IsLive(coset) || _table[coset][letter] != Unknown || TryDefine(coset, letter));

    // Returns false only when a coset would have to be numbered past the limit.
    private bool Follow(int coset, int[] word)
    {
        while (IsLive(coset))
        {
            var (front, start) = (coset, 0);
            var (back, end) = (coset, word.Length);

            while (start < end && _table[front][word[start]] != Unknown)
            {
                front = _table[front][word[start++]];
            }

            while (start < end && _table[back][word[end - 1] ^ 1] != Unknown)
            {
                back = _table[back][word[--end] ^ 1];
            }

            if (start == end)
            {
                Identify(front, back);
                return true;
            }

            if (start + 1 == end)
            {
                Join(front, word[start], back);
                return true;
            }

            if (!TryDefine(front, word[start]))
            {
                return false;
            }
        }

        return true;
    }

    // Moves every step of the coset that goes to the one that stays. Where both have a step by the same letter, the cosets
    // these lead to are the same as well.
    private void Identify(int first, int second)
    {
        var gone = new Queue<int>();
        Merge(first, second);

        while (gone.TryDequeue(out var coset))
        {
            for (var letter = 0; letter < _letters; letter++)
            {
                var target = _table[coset][letter];

                if (target == Unknown)
                {
                    continue;
                }

                _table[coset][letter] = Unknown;
                _table[target][letter ^ 1] = Unknown;
                var (from, to) = (Find(coset), Find(target));

                if (_table[from][letter] != Unknown)
                {
                    Merge(to, _table[from][letter]);
                }
                else if (_table[to][letter ^ 1] != Unknown)
                {
                    Merge(from, _table[to][letter ^ 1]);
                }
                else
                {
                    Join(from, letter, to);
                }
            }
        }

        void Merge(int one, int other)
        {
            var (low, high) = (Find(one), Find(other));

            if (low != high)
            {
                (low, high) = (Math.Min(low, high), Math.Max(low, high));
                _same[high] = low;
                gone.Enqueue(high);
            }
        }
    }

    private int Find(int coset)
    {
        while (!IsLive(coset))
        {
            coset = _same[coset] = _same[_same[coset]];
        }

        return coset;
    }

    private CosetTable Result()
    {
        int[] live = [.. Enumerable.Range(0, _table.Count).Where(IsLive)];
        var number = live.Index().ToDictionary(entry => entry.Item, entry => entry.Index);
        return new(live.Length, [.. Enumerable.Range(0, _letters / 2)
            .Select(generator => Permutation.FromImages([.. live.Select(coset => number[_table[coset][2 * generator]])]))]);
    }
}
