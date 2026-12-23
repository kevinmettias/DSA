namespace DSAExperimentation.Domain.Computing.Circuits;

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
    /// <summary>Finds a minimal sum-of-products cover of the given minterms.</summary>
    /// <param name="variableCount">The number of Boolean variables.</param>
    /// <param name="minterms">The on-set minterms.</param>
    /// <returns>The chosen prime implicants forming a minimal cover.</returns>
    public static IReadOnlyList<Implicant> Minimize(int variableCount, IReadOnlyList<int> minterms)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(variableCount);
        ArgumentNullException.ThrowIfNull(minterms);
        if (minterms.Count == 0)
        {
            return [];
        }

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

            foreach (var prime in current.Where(candidate => !used.Contains(candidate)))
            {
                primes.Add(prime);
            }

            current = merged;
        }

        var primeList = primes.OrderByDescending(prime => System.Numerics.BitOperations.PopCount((uint)prime.Mask)).ToList();
        var chosen = new List<Implicant>();
        var uncovered = new HashSet<int>(minterms);

        while (uncovered.Count > 0)
        {
            var best = primeList
                .OrderByDescending(prime => uncovered.Count(prime.Covers))
                .ThenByDescending(prime => System.Numerics.BitOperations.PopCount((uint)prime.Mask))
                .First();
            chosen.Add(best);

            foreach (var minterm in uncovered.Where(best.Covers).ToArray())
            {
                uncovered.Remove(minterm);
            }
        }

        return chosen;
    }
}
