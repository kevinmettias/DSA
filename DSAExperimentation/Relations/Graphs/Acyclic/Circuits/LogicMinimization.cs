using System.Numerics;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

/// <summary>An implicant: a cube over Boolean variables, with Mask marking the fixed bits.</summary>
/// <param name="Value">The values of the fixed bits.</param>
/// <param name="Mask">The bit positions that are fixed.</param>
public readonly record struct Implicant(int Value, int Mask)
{
    /// <summary>Whether the cube covers a minterm.</summary>
    /// <param name="minterm">The minterm.</param>
    /// <returns>True when the minterm lies in the cube.</returns>
    public bool Covers(int minterm) => (minterm & Mask) == Value;
}

/// <summary>Quine-McCluskey two-level Boolean minimization.</summary>
public static class QuineMcCluskey
{
    /// <summary>
    /// Finds a sum-of-products cover of the given minterms with the fewest products, and among those the fewest
    /// literals. Choosing the cover is a set-cover problem, so its time is exponential in the worst case.
    /// </summary>
    /// <param name="variableCount">The number of Boolean variables.</param>
    /// <param name="minterms">The on-set minterms.</param>
    /// <returns>The chosen prime implicants forming a minimal cover.</returns>
    public static IReadOnlyList<Implicant> Minimize(int variableCount, IReadOnlyList<int> minterms)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(variableCount);
        ArgumentNullException.ThrowIfNull(minterms);

        return new SmallestCover(PrimeImplicants(variableCount, minterms)).Of([.. minterms.Distinct()]);
    }

    private static Implicant[] PrimeImplicants(int variableCount, IReadOnlyList<int> minterms)
    {
        var fullMask = (1 << variableCount) - 1;
        var current = new HashSet<Implicant>(minterms.Select(minterm => new Implicant(minterm, fullMask)));
        var primes = new HashSet<Implicant>();

        while (current.Count > 0)
        {
            var merged = new HashSet<Implicant>();
            var used = new HashSet<Implicant>();

            foreach (var first in current)
            {
                foreach (var second in current)
                {
                    if (first.Mask != second.Mask)
                    {
                        continue;
                    }

                    var difference = (first.Value ^ second.Value) & fullMask;
                    if (difference != 0 && (difference & (difference - 1)) == 0 && (difference & first.Mask) != 0)
                    {
                        var mask = first.Mask & ~difference;
                        merged.Add(new Implicant(first.Value & mask, mask));
                        used.Add(first);
                        used.Add(second);
                    }
                }
            }

            primes.UnionWith(current.Where(candidate => !used.Contains(candidate)));
            current = merged;
        }

        return [.. primes];
    }

    // Some prime has to cover the uncovered minterm with the fewest choices, so the search branches on those choices.
    // An essential prime is the branch of a minterm that has only one. All the primes together are the cover to beat.
    private sealed class SmallestCover(Implicant[] candidates)
    {
        private readonly List<Implicant> _chosen = [];
        private readonly Implicant[] _primes = candidates;
        private Implicant[] _best = candidates;

        public Implicant[] Of(int[] minterms)
        {
            Search(minterms);
            return _best;
        }

        private void Search(int[] uncovered)
        {
            if (uncovered.Length == 0)
            {
                if (Cost(_chosen).CompareTo(Cost(_best)) < 0)
                {
                    _best = [.. _chosen];
                }

                return;
            }

            var widest = _primes.Max(prime => uncovered.Count(prime.Covers));
            var fewestMore = ((uncovered.Length - 1) / widest) + 1;
            if (_chosen.Count + fewestMore > _best.Length)
            {
                return;
            }

            var hardest = uncovered.MinBy(minterm => _primes.Count(prime => prime.Covers(minterm)));
            foreach (var prime in _primes.Where(prime => prime.Covers(hardest)).OrderByDescending(prime => uncovered.Count(prime.Covers)))
            {
                _chosen.Add(prime);
                Search([.. uncovered.Where(minterm => !prime.Covers(minterm))]);
                _chosen.RemoveAt(_chosen.Count - 1);
            }
        }

        private static (int Products, int Literals) Cost(IReadOnlyCollection<Implicant> cover) =>
            (cover.Count, cover.Sum(cube => BitOperations.PopCount((uint)cube.Mask)));
    }
}
