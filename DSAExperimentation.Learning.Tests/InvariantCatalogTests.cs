using DSAExperimentation.Domain.Computing.Circuits;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;
using DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;
using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// The math problem corpus: each recorded invariant is held against the engine that computes it, as a
// LeetCode harness holds a solution to the judge's answer.
public sealed class InvariantCatalogTests
{
    private const double Tolerance = 1e-12;

    // The seven vertices of Möbius's torus are joined two by two, which gives fourteen triangles.
    private static readonly int[][] Torus =
    [
        .. Enumerable.Range(0, 7).Select(i => new[] { i, (i + 1) % 7, (i + 3) % 7 }),
        .. Enumerable.Range(0, 7).Select(i => new[] { i, (i + 2) % 7, (i + 3) % 7 }),
    ];

    public static TheoryData<string, string> Recorded
    {
        get
        {
            var data = new TheoryData<string, string>();

            foreach (var entry in InvariantCatalog.Entries)
            {
                data.Add(entry.Object, entry.Invariant);
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Recorded))]
    public void EveryRecordedValue_IsWhatTheEngineComputes(string name, string invariant)
    {
        var entry = Assert.Single(InvariantCatalog.ForObject(name), candidate => candidate.Invariant == invariant);

        Assert.Equal(entry.Value, Compute(name, invariant));
    }

    // An entry without a line here has no engine behind it, and fails.
    private static string Compute(string name, string invariant) => (name, invariant) switch
    {
        ("S3", "class sizes by cycle type") => ClassSizes(),
        ("S3", "character table") => SymmetricGroupCharacters(),
        ("F5 curve y^2 = x^3 - x", "point count") => $"{new EllipticCurve(5, -1, 0).Order()} including infinity",
        ("2-simplex", "rational Betti numbers") => BettiNumbers([[0, 1, 2]]),
        ("triangle boundary", "rational Betti numbers") => BettiNumbers([[0, 1], [1, 2], [0, 2]]),
        ("7-vertex torus", "rational Betti numbers") => BettiNumbers(Torus),
        ("C3", "character table") => CyclicGroupCharacters(),
        _ => throw new InvalidOperationException($"No engine computes the {invariant} of {name}."),
    };

    private static string ClassSizes() =>
        string.Join("; ", ClassesOfS3().Select(type => $"{type.Key}: {type.Value}"));

    private static KeyValuePair<string, int>[] ClassesOfS3() =>
        [.. CycleIndex.SymmetricGroup(3).TermCounts.OrderBy(type => type.Key, StringComparer.Ordinal)];

    // The trivial character, the sign, and the number of points left in place less one.
    private static string SymmetricGroupCharacters()
    {
        var cycles = ClassesOfS3().Select(type => type.Key.Split(',')).ToArray();
        int[][] rows =
        [
            [.. cycles.Select(_ => 1)],
            [.. cycles.Select(lengths => (3 - lengths.Length) % 2 == 0 ? 1 : -1)],
            [.. cycles.Select(lengths => lengths.Count(length => length == "1") - 1)],
        ];

        Assert.Equal(rows, StandardModel.Irreps.Select(irrep => irrep.Values.ToArray()));
        return string.Join(", ", rows.Select(Row));
    }

    // The transform's component j of a phase that is 1 at k alone is a third of character j at element k.
    private static string CyclicGroupCharacters()
    {
        var columns = Enumerable.Range(0, 3)
            .Select(k => SymmetricalComponents.Transform([.. Enumerable.Range(0, 3).Select(i => i == k ? Complex.One : Complex.Zero)]))
            .ToArray();

        return string.Join(", ", Enumerable.Range(0, 3).Select(j => Row(columns.Select(column => PowerOfW(column[j])))));
    }

    private static string PowerOfW(Complex third)
    {
        string[] names = ["1", "w", "w^2"];
        return names[Array.FindIndex(
            [0.0, 1.0, 2.0],
            power => Math.Abs((3 * third.Real) - Math.Cos(2 * Math.PI * power / 3)) < Tolerance
                && Math.Abs((3 * third.Imaginary) - Math.Sin(2 * Math.PI * power / 3)) < Tolerance)];
    }

    // Over a field where the homology has no torsion the Betti numbers are the rational ones; the two
    // primes would differ if it had some at either.
    private static string BettiNumbers(int[][] maximalFaces)
    {
        var complex = FiniteSimplicialComplex.FromMaximalFaces(maximalFaces);
        var numbers = SimplicialHomology.BettiNumbers<ModuloTwo>(complex);

        Assert.Equal(numbers, SimplicialHomology.BettiNumbers<ModuloSeven>(complex));
        return Row(numbers);
    }

    private static string Row<TValue>(IEnumerable<TValue> values) => $"[{string.Join(", ", values)}]";

    private readonly struct ModuloTwo : IPrimeModulus
    {
        public static long Value => 2;
    }

    private readonly struct ModuloSeven : IPrimeModulus
    {
        public static long Value => 7;
    }
}
