using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Relations.Spaces.Manifolds;

// Everything a metric determines at one point, each from the ones before it: the inverse, the connection Γ, the curvature
// of Riemann, Ricci's and the scalar curvature, Einstein's tensor and its divergence.
//
// The connection holds the first derivatives of the metric, the curvature those of the connection and the divergence those
// of the curvature. None of them is written out. Each is this same class over dual numbers, one infinitesimal deeper, so
// the divergence of Einstein's tensor asks the metric for third derivatives, and the metric needs not know.
//
// A tensor stands in one array, the last index running fastest. Summing over one shared index is then a product of matrices
// whose rows and columns are the other indices taken together.
/// <summary>A metric at one point, with all that it determines there.</summary>
/// <typeparam name="TNumber">The numbers of the coordinates, whose infinitesimals carry the derivatives.</typeparam>
/// <param name="metric">The metric.</param>
/// <param name="point">The coordinates of the point.</param>
internal sealed class MetricAtPoint<TNumber>(IRiemannianMetric metric, TNumber[] point)
    where TNumber : struct, ISmoothNumber<TNumber>
{
    private readonly int _size = metric.Dimension;
    private readonly int[] _indices = [.. Enumerable.Range(0, metric.Dimension)];
    private TNumber[]? _components;
    private TNumber[]? _inverse;
    private TNumber[]? _christoffel;
    private TNumber[]? _mixedRiemann;
    private TNumber[]? _ricci;
    private TNumber? _scalar;

    /// <summary>g_ij.</summary>
    public TNumber[] Components => _components ??= ComponentsAt(point);

    /// <summary>g^ij.</summary>
    public TNumber[] Inverse => _inverse ??= Inverted();

    /// <summary>Γ^k_ij at [k, i, j].</summary>
    public TNumber[] Christoffel => _christoffel ??= LeviCivita();

    /// <summary>R^ρ_σμν at [ρ, σ, μ, ν].</summary>
    public TNumber[] MixedRiemann => _mixedRiemann ??= CurvatureOfTheConnection();

    /// <summary>R_ρσμν at [ρ, σ, μ, ν].</summary>
    public TNumber[] Riemann => Contracted(Components, MixedRiemann);

    /// <summary>R_ij, the sum of R^k_ikj over k.</summary>
    public TNumber[] Ricci => _ricci ??= Entries(2, place =>
        Sum(upper => MixedRiemann[Place(upper, place[0], upper, place[1])]));

    /// <summary>The trace of g^ik R_kj.</summary>
    public TNumber Scalar => _scalar ??= TraceOf(Contracted(Inverse, Ricci));

    /// <summary>G_ij = R_ij − ½ S g_ij.</summary>
    public TNumber[] Einstein => Entries(2, place => Ricci[Place(place)] - (0.5 * Scalar * Components[Place(place)]));

    /// <summary>G^i_j, whose entries do not depend on the units of the coordinates i and j when these are equal.</summary>
    public TNumber[] MixedEinstein => Contracted(Inverse, Einstein);

    /// <summary>G^ij.</summary>
    public TNumber[] RaisedEinstein => Contracted(MixedEinstein, Inverse);

    // ∇_i G^ij = ∂_i G^ij + Γ^i_im G^mj + Γ^j_im G^im.
    /// <summary>The divergence ∇_i G^ij of Einstein's tensor.</summary>
    public TNumber[] EinsteinDivergence
    {
        get
        {
            var raised = RaisedEinstein;
            var changes = Along(moved => moved.RaisedEinstein);

            return Entries(1, place => Sum(row => changes[row][Place(row, place[0])] + Sum(middle =>
                (Christoffel[Place(row, row, middle)] * raised[Place(middle, place[0])])
                + (Christoffel[Place(place[0], row, middle)] * raised[Place(row, middle)]))));
        }
    }

    // What is left of the curvature when the part that Ricci's tensor determines is taken out:
    // W = R − P ∧ g with P = (Ric − S g / 2(n − 1)) / (n − 2), and (P ∧ g)_ijkl = P_ik g_jl + P_jl g_ik − P_il g_jk − P_jk g_il.
    /// <summary>The conformal curvature W_ijkl, which is 0 in fewer than three dimensions.</summary>
    public TNumber[] Weyl
    {
        get
        {
            if (_size < 3)
            {
                return Entries(4, _ => TNumber.Zero);
            }

            var riemann = Riemann;
            var share = Entries(2, place =>
                (Ricci[Place(place)] - (Scalar * Components[Place(place)] / (2.0 * (_size - 1)))) / (_size - 2.0));
            TNumber Pair(int first, int second, int third, int fourth) =>
                (share[Place(first, second)] * Components[Place(third, fourth)])
                + (share[Place(third, fourth)] * Components[Place(first, second)]);

            return Entries(4, place => riemann[Place(place)]
                - Pair(place[0], place[2], place[1], place[3]) + Pair(place[0], place[3], place[1], place[2]));
        }
    }

    /// <summary>How the metric changes along each coordinate.</summary>
    /// <returns>∂_c g_ij at [c][i, j].</returns>
    public TNumber[][] MetricChanges() => Along(moved => moved.Components);

    // Γ^k_ij = g^kl (∂_i g_jl + ∂_j g_il − ∂_l g_ij) / 2.
    private TNumber[] LeviCivita()
    {
        var changes = MetricChanges();

        return Contracted(Inverse, Entries(3, place =>
        {
            var (lower, first, second) = (place[0], place[1], place[2]);

            return 0.5 * (changes[first][Place(second, lower)] + changes[second][Place(first, lower)]
                - changes[lower][Place(first, second)]);
        }));
    }

    // R^ρ_σμν = ∂_μ Γ^ρ_νσ + Γ^ρ_μλ Γ^λ_νσ, less the same with μ and ν exchanged.
    private TNumber[] CurvatureOfTheConnection()
    {
        var changes = Along(moved => moved.Christoffel);
        var turned = Contracted(Christoffel, Christoffel);
        TNumber Half(int upper, int sigma, int mu, int nu) =>
            changes[mu][Place(upper, nu, sigma)] + turned[Place(upper, mu, nu, sigma)];

        return Entries(4, place =>
            Half(place[0], place[1], place[2], place[3]) - Half(place[0], place[1], place[3], place[2]));
    }

    // Newton's step X(2 − AX) squares the error 1 − AX. The inverse of the real parts leaves an error without a real part.
    // A product of more infinitesimals than there are is 0, and with it the error after so many squarings.
    private TNumber[] Inverted()
    {
        var real = new double[_size, _size];

        foreach (var (row, column) in from row in _indices from column in _indices select (row, column))
        {
            real[row, column] = Components[Place(row, column)].Value;
        }

        real = LinearSystem.Inverse(real) ?? throw new InvalidOperationException("The metric is singular.");
        var inverse = Entries(2, place => (TNumber)real[place[0], place[1]]);

        for (var settled = 1; settled <= TNumber.Depth; settled *= 2)
        {
            var product = Contracted(Components, inverse);
            inverse = Contracted(inverse, Entries(2, place =>
                (place[0] == place[1] ? 2.0 : 0.0) - product[Place(place)]));
        }

        return inverse;
    }

    private TNumber[] ComponentsAt(TNumber[] at) => Entries(2, place => metric.Component<TNumber>(place[0], place[1], at));

    // The derivatives of a tensor along each coordinate, read off the metric an infinitesimal step away.
    private TNumber[][] Along(Func<MetricAtPoint<DualNumber<TNumber>>, DualNumber<TNumber>[]> tensor) =>
    [
        .. _indices.Select(direction => Array.ConvertAll(
            tensor(new(metric, DualNumber<TNumber>.Along(point, direction))), entry => entry.Infinitesimal)),
    ];

    // The sum over the last index of the left tensor and the first of the right one.
    private TNumber[] Contracted(TNumber[] left, TNumber[] right) => MatrixProduct.Of<TNumber, TNumber>(
        new StridedWeights<TNumber>(left, left.Length / _size, _size),
        new StridedWeights<TNumber>(right, _size, right.Length / _size));

    private TNumber TraceOf(TNumber[] matrix) => Sum(index => matrix[Place(index, index)]);

    private TNumber Sum(Func<int, TNumber> term) => _indices.Aggregate(TNumber.Zero, (sum, index) => sum + term(index));

    // A tensor with so many indices, each entry from the place it stands at.
    private TNumber[] Entries(int rank, Func<int[], TNumber> entry)
    {
        var entries = new TNumber[Enumerable.Repeat(_size, rank).Aggregate(1, (product, size) => product * size)];
        var place = new int[rank];

        for (var index = 0; index < entries.Length; index++)
        {
            for (var (rest, digit) = (index, rank - 1); digit >= 0; (rest, digit) = (rest / _size, digit - 1))
            {
                place[digit] = rest % _size;
            }

            entries[index] = entry(place);
        }

        return entries;
    }

    private int Place(params ReadOnlySpan<int> indices)
    {
        var place = 0;

        foreach (var index in indices)
        {
            place = (place * _size) + index;
        }

        return place;
    }
}
