using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// Everything about a semisimple Lie algebra over the complex numbers that is not a choice of basis follows from its Cartan
// matrix. The positive roots grow from the simple ones: the roots β, β − α, β − 2α, ... have no gaps, and how many there are
// below β minus how many there are above it is 2(β, α)/(α, α), so whether β + α is a root shows from the roots below. The
// numbers of roots of each height, read as a partition, have the exponents as their conjugate, and these give the order of the
// Weyl group. A representation is named by its highest weight, by the numbers 2(λ, α_i)/(α_i, α_i), and Weyl and Freudenthal
// give its dimension and the dimension of each of its weight spaces.
/// <summary>The roots, the Weyl group and the representations that belong to a Cartan matrix.</summary>
public sealed class RootSystem
{
    private readonly CartanMatrix _cartan;

    /// <summary>Finds the roots.</summary>
    /// <param name="cartan">The Cartan matrix.</param>
    public RootSystem(CartanMatrix cartan)
    {
        ArgumentNullException.ThrowIfNull(cartan);
        _cartan = cartan;
        PositiveRoots = Grow();
    }

    /// <summary>The number of simple roots.</summary>
    public int Rank => _cartan.Rank;

    /// <summary>The positive roots, each by how often it holds every simple root, in the order of the sums of those.</summary>
    public IReadOnlyList<int[]> PositiveRoots { get; }

    /// <summary>The dimension of the Lie algebra: its rank and one for each root, positive or negative.</summary>
    public int AlgebraDimension => Rank + (2 * PositiveRoots.Count);

    /// <summary>The root that no positive root can be added to.</summary>
    /// <exception cref="InvalidOperationException">The system falls into parts at right angles, which have one each.</exception>
    public int[] HighestRoot => _cartan.IsConnected
        ? [.. PositiveRoots[^1]]
        : throw new InvalidOperationException("Each connected part has a highest root of its own.");

    /// <summary>The exponents, in ascending order.</summary>
    /// <returns>As many numbers as there are simple roots; how many are at least k is the number of roots of height k.</returns>
    public IReadOnlyList<int> Exponents()
    {
        var ofHeight = PositiveRoots.CountBy(root => root.Sum()).Select(height => height.Value).ToArray();
        return [.. Enumerable.Range(0, Rank).Select(index => ofHeight.Count(count => count > index)).Order()];
    }

    /// <summary>The order of the Weyl group, which the reflections in the roots generate.</summary>
    /// <returns>The product of the exponents, each raised by 1.</returns>
    public BigInteger WeylGroupOrder() => Exponents().Aggregate(BigInteger.One, (product, exponent) => product * (exponent + 1));

    /// <summary>The images of a weight under the Weyl group.</summary>
    /// <param name="weight">The numbers 2(λ, α_i)/(α_i, α_i) of the weight λ.</param>
    /// <returns>The distinct images.</returns>
    public IReadOnlyList<int[]> Orbit(IReadOnlyList<int> weight)
    {
        RequireWeight(weight);
        var found = new Dictionary<string, int[]> { [Key(weight)] = [.. weight] };
        var waiting = new Queue<int[]>(found.Values);

        while (waiting.TryDequeue(out var current))
        {
            for (var simple = 0; simple < Rank; simple++)
            {
                int[] image = [.. current.Select((value, index) => value - (current[simple] * _cartan[index, simple]))];

                if (found.TryAdd(Key(image), image))
                {
                    waiting.Enqueue(image);
                }
            }
        }

        return [.. found.Values];
    }

    /// <summary>The weight of a root: the numbers 2(β, α_i)/(α_i, α_i).</summary>
    /// <param name="root">How often the root holds every simple root.</param>
    /// <returns>One number for each simple root.</returns>
    public int[] Weight(IReadOnlyList<int> root) => [.. Enumerable.Range(0, Rank).Select(simple => Pairing(root, simple))];

    // Weyl: the product over the positive roots β of (λ + ρ, β)/(ρ, β), where ρ has all numbers 1.
    /// <summary>The dimension of the irreducible representation with a highest weight.</summary>
    /// <param name="highest">The numbers 2(λ, α_i)/(α_i, α_i) of the highest weight, none negative.</param>
    /// <returns>The dimension.</returns>
    public BigInteger RepresentationDimension(IReadOnlyList<int> highest)
    {
        RequireDominant(highest);
        var (above, below) = (BigInteger.One, BigInteger.One);

        foreach (var root in PositiveRoots)
        {
            above *= Product(root, simple => highest[simple] + 1);
            below *= Product(root, _ => 1);
        }

        return above / below;
    }

    // Freudenthal: ((λ + ρ, λ + ρ) − (μ + ρ, μ + ρ))·m(μ) = 2·Σ (μ + kβ, β)·m(μ + kβ) over the positive roots β and k ≥ 1. Every weight but
    // the highest has a simple root that leads to another weight, so going down one simple root at a time meets them all.
    /// <summary>The weights of the irreducible representation with a highest weight.</summary>
    /// <param name="highest">The numbers 2(λ, α_i)/(α_i, α_i) of the highest weight, none negative.</param>
    /// <returns>Each weight with the dimension of its space.</returns>
    public IReadOnlyList<(int[] Weight, long Multiplicity)> WeightMultiplicities(IReadOnlyList<int> highest)
    {
        RequireDominant(highest);
        var found = new Dictionary<string, (int[] Weight, long Multiplicity)> { [Key(highest)] = ([.. highest], 1) };
        var level = new List<(int[] Weight, int[] Down)> { ([.. highest], new int[Rank]) };
        var weightsOfRoots = PositiveRoots.Select(root => Weight(root)).ToArray();

        for (var depth = 1; level.Count > 0; depth++)
        {
            var next = new Dictionary<string, (int[] Weight, int[] Down)>();

            foreach (var (weight, down) in level)
            {
                for (var simple = 0; simple < Rank; simple++)
                {
                    int[] lower = [.. weight.Select((value, index) => value - _cartan[index, simple])];
                    next.TryAdd(Key(lower), (lower, [.. down.Select((count, index) => index == simple ? count + 1 : count)]));
                }
            }

            level = [];

            foreach (var (key, (weight, down)) in next)
            {
                var factor = Product(down, simple => highest[simple] + weight[simple] + 2);
                var sum = 0L;

                for (var index = 0; index < PositiveRoots.Count; index++)
                {
                    var root = PositiveRoots[index];

                    for (var times = 1; times * root.Sum() <= depth; times++)
                    {
                        int[] upper = [.. weight.Zip(weightsOfRoots[index], (value, step) => value + (times * step))];

                        if (found.TryGetValue(Key(upper), out var held))
                        {
                            sum = checked(sum + (2 * held.Multiplicity * Product(root, simple => upper[simple])));
                        }
                    }
                }

                if (sum != 0)
                {
                    found[key] = (weight, sum / factor);
                    level.Add((weight, down));
                }
            }
        }

        return [.. found.Values];
    }

    private List<int[]> Grow()
    {
        var level = Enumerable.Range(0, Rank).Select(simple => Enumerable.Range(0, Rank).Select(index => index == simple ? 1 : 0).ToArray()).ToList();
        var roots = new List<int[]>();
        var known = new HashSet<string>();

        while (level.Count > 0)
        {
            roots.AddRange(level);
            known.UnionWith(level.Select(Key));
            var next = new Dictionary<string, int[]>();

            foreach (var root in level)
            {
                for (var simple = 0; simple < Rank; simple++)
                {
                    var below = 0;

                    while (known.Contains(Key(Moved(root, simple, -(below + 1)))))
                    {
                        below++;
                    }

                    if (below > Pairing(root, simple))
                    {
                        var above = Moved(root, simple, 1);
                        next.TryAdd(Key(above), above);
                    }
                }
            }

            level = [.. next.Values];
        }

        return roots;
    }

    private static int[] Moved(int[] root, int simple, int by) => [.. root.Select((count, index) => index == simple ? count + by : count)];

    private int Pairing(IReadOnlyList<int> root, int simple) => root.Select((count, index) => count * _cartan[simple, index]).Sum();

    // Twice the product of a root, by its simple roots, with a weight, by its numbers.
    private long Product(IReadOnlyList<int> root, Func<int, int> weight) =>
        root.Select((count, simple) => (long)count * _cartan.SquaredLength(simple) * weight(simple)).Sum();

    private void RequireDominant(IReadOnlyList<int> weight)
    {
        RequireWeight(weight);

        if (weight.Any(value => value < 0))
        {
            throw new ArgumentException("A highest weight has no negative number.", nameof(weight));
        }
    }

    private void RequireWeight(IReadOnlyList<int> weight)
    {
        ArgumentNullException.ThrowIfNull(weight);

        if (weight.Count != Rank)
        {
            throw new ArgumentException("A weight has a number for each simple root.", nameof(weight));
        }
    }

    private static string Key(IReadOnlyList<int> numbers) => string.Join(',', numbers);
}
