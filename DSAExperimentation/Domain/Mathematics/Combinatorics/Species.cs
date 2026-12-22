using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Combinatorics;

// Combinatorial species and cycle indices over the existing Permutation/PermutationCycles types:
// the cycle index of a finite permutation group collects the cycle types of its elements through
// PermutationCycles.Of, normalizes term counts by the group order, and evaluates a power-sum
// specialization for Burnside/Polya counting. Exponential generating functions encode labeled
// species counts as a_n / n!.
/// <summary>The cycle index of a finite permutation group.</summary>
public sealed class CycleIndex
{
    private readonly Dictionary<string, int> _termCounts;

    private CycleIndex(int degree, Dictionary<string, int> termCounts)
    {
        Degree = degree;
        _termCounts = termCounts;
    }

    /// <summary>The permutation degree.</summary>
    public int Degree { get; }

    /// <summary>The group order, the sum of all cycle-type multiplicities.</summary>
    public int Order => _termCounts.Values.Sum();

    /// <summary>The cycle-type multiplicities keyed by sorted cycle lengths ("1,2", etc.).</summary>
    public IReadOnlyDictionary<string, int> TermCounts => _termCounts;

    /// <summary>Builds the cycle index of a finite collection of permutations of one degree.</summary>
    /// <param name="permutations">The group elements.</param>
    /// <returns>The cycle index.</returns>
    public static CycleIndex OfPermutations(IEnumerable<Permutation> permutations)
    {
        ArgumentNullException.ThrowIfNull(permutations);
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var degree = 0;

        foreach (var permutation in permutations)
        {
            degree = permutation.Degree;
            var lengths = PermutationCycles.Of(permutation)
                .Select(cycle => cycle.Length)
                .Order()
                .ToArray();
            var key = string.Join(",", lengths);
            counts[key] = counts.TryGetValue(key, out var current) ? current + 1 : 1;
        }

        return new CycleIndex(degree, counts);
    }

    /// <summary>Builds the cycle index of the full symmetric group S_n.</summary>
    /// <param name="degree">The number of points.</param>
    /// <returns>The cycle index of S_n.</returns>
    public static CycleIndex SymmetricGroup(int degree)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(degree);
        var permutations = new List<Permutation>();
        var images = new int[degree];
        var used = new bool[degree];
        Generate(degree, 0, images, used, permutations);
        return OfPermutations(permutations);
    }

    /// <summary>The normalized coefficient of a cycle type, count / |G|.</summary>
    /// <param name="cycleType">The cycle-type key ("1,2", etc.).</param>
    /// <returns>The coefficient.</returns>
    public double Coefficient(string cycleType)
    {
        ArgumentNullException.ThrowIfNull(cycleType);
        return _termCounts.TryGetValue(cycleType, out var count) ? (double)count / Order : 0.0;
    }

    /// <summary>Evaluates the cycle index by substituting p_k = powerSums[k - 1].</summary>
    /// <param name="powerSums">Power-sum values p_1 through p_n.</param>
    /// <returns>The specialized value Z_G(p_1, ..., p_n).</returns>
    public double Evaluate(IReadOnlyList<double> powerSums)
    {
        ArgumentNullException.ThrowIfNull(powerSums);

        if (powerSums.Count < Degree)
        {
            throw new ArgumentException("One power sum is needed per cycle length.", nameof(powerSums));
        }

        var total = 0.0;

        foreach (var (cycleType, count) in _termCounts)
        {
            var product = 1.0;

            if (cycleType.Length > 0)
            {
                foreach (var part in cycleType.Split(','))
                {
                    var length = int.Parse(part, System.Globalization.CultureInfo.InvariantCulture);
                    product *= powerSums[length - 1];
                }
            }

            total += count * product;
        }

        return total / Order;
    }

    private static void Generate(
        int degree,
        int position,
        int[] images,
        bool[] used,
        List<Permutation> permutations)
    {
        if (position == degree)
        {
            permutations.Add(Permutation.FromImages(images));
            return;
        }

        for (var image = 0; image < degree; image++)
        {
            if (used[image])
            {
                continue;
            }

            used[image] = true;
            images[position] = image;
            Generate(degree, position + 1, images, used, permutations);
            used[image] = false;
        }
    }
}

/// <summary>Labeled-species exponential generating function coefficient helpers.</summary>
public static class SpeciesGeneratingFunctions
{
    /// <summary>The exponential generating function coefficients a_n / n!.</summary>
    /// <param name="labeledCounts">The labeled counts a_0, a_1, ..., a_k.</param>
    /// <returns>The coefficients a_n / n!.</returns>
    public static double[] ExponentialCoefficients(IReadOnlyList<int> labeledCounts)
    {
        ArgumentNullException.ThrowIfNull(labeledCounts);
        var coefficients = new double[labeledCounts.Count];
        var factorial = 1L;

        for (var degree = 0; degree < labeledCounts.Count; degree++)
        {
            if (degree > 0)
            {
                factorial *= degree;
            }

            coefficients[degree] = (double)labeledCounts[degree] / factorial;
        }

        return coefficients;
    }

    /// <summary>Labeled counts for linear orders: n!.</summary>
    /// <param name="maxDegree">The largest degree included.</param>
    /// <returns>The counts a_0 through a_maxDegree.</returns>
    public static int[] LinearOrders(int maxDegree)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxDegree);
        var counts = new int[maxDegree + 1];
        counts[0] = 1;

        for (var degree = 1; degree <= maxDegree; degree++)
        {
            counts[degree] = checked(counts[degree - 1] * degree);
        }

        return counts;
    }

    /// <summary>Labeled counts for sets: one set structure per finite label set (a_0 = 1, a_n = 1).</summary>
    /// <param name="maxDegree">The largest degree included.</param>
    /// <returns>All ones.</returns>
    public static int[] Sets(int maxDegree)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxDegree);
        var counts = new int[maxDegree + 1];

        for (var degree = 0; degree <= maxDegree; degree++)
        {
            counts[degree] = 1;
        }

        return counts;
    }
}
