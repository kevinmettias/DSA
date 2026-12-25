using System.Numerics;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Relations.Graphs.Laplacian;

// What flows along a branch is its conductance times the difference of the potentials at its ends, and at every vertex as
// much leaves as comes in. Steady currents and heat, slow water in pipes, springs at rest and linked vertices that pull
// each other together are all this, and the equations of the vertices are the rows of the weighted Laplacian.
//
// Each vertex has one equation, its balance. A held vertex gets from outside whatever flow keeps it at its potential, so
// its balance says nothing, and its potential is no unknown. An ideal amplifier makes the same trade: its output vertex
// gets whatever flow keeps two other vertices equal, so that equality stands in place of its balance. The matrix is then
// no Laplacian any more, and it is singular when the output has no way to act on the two.
/// <summary>The potentials at the vertices of a graph whose branches conduct.</summary>
/// <typeparam name="TNumber">The numbers that the potentials, the conductances and the flows are given in.</typeparam>
/// <typeparam name="TElimination">How the equations are solved.</typeparam>
public sealed class PotentialNetwork<TNumber, TElimination>
    where TNumber : IAdditionOperators<TNumber, TNumber, TNumber>, ISubtractionOperators<TNumber, TNumber, TNumber>,
        IMultiplyOperators<TNumber, TNumber, TNumber>, IAdditiveIdentity<TNumber, TNumber>, IMultiplicativeIdentity<TNumber, TNumber>
    where TElimination : struct, IElimination<TNumber>
{
    private readonly int _vertexCount;
    private readonly (int From, int To, TNumber Conductance)[] _branches;

    /// <summary>A network.</summary>
    /// <param name="vertexCount">How many vertices there are, each named by its index.</param>
    /// <param name="branches">The two ends of each branch and what it conducts. Several may join the same two vertices.</param>
    public PotentialNetwork(int vertexCount, IEnumerable<(int From, int To, TNumber Conductance)> branches)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(branches);
        _vertexCount = vertexCount;
        _branches = [.. branches];
        if (_branches.Any(branch => !IsVertex(branch.From) || !IsVertex(branch.To)))
        {
            throw new ArgumentException("A branch must join two vertices of the network.", nameof(branches));
        }
    }

    /// <summary>Finds the potentials at which every balance holds.</summary>
    /// <param name="held">The vertices that are kept at a potential from outside.</param>
    /// <param name="sources">What flows in from outside at other vertices; nothing where none is given.</param>
    /// <param name="equalities">Pairs of vertices kept at one potential, by what flows in from outside at a third.</param>
    /// <returns>The potential of every vertex, or <see langword="null"/> when they are not determined.</returns>
    /// <exception cref="ArgumentException">Two equalities use the same third vertex, or it is held.</exception>
    public TNumber[]? Potentials(
        IReadOnlyDictionary<int, TNumber> held, IReadOnlyDictionary<int, TNumber>? sources = null,
        IReadOnlyCollection<(int First, int Second, int Supplied)>? equalities = null)
    {
        ArgumentNullException.ThrowIfNull(held);
        equalities ??= [];
        var supplied = equalities.Select(equality => equality.Supplied).ToHashSet();
        if (supplied.Count != equalities.Count || supplied.Any(held.ContainsKey))
        {
            throw new ArgumentException("A vertex can be supplied for one equality only, and is then not held.", nameof(equalities));
        }

        int[] free = [.. Enumerable.Range(0, _vertexCount).Where(vertex => !held.ContainsKey(vertex))];
        var equations = new Equations(free, held);
        foreach (var (from, to, conductance) in _branches.Where(branch => branch.From != branch.To))
        {
            AddBalance(from, to, conductance);
            AddBalance(to, from, conductance);
        }

        foreach (var (first, second, vertex) in equalities)
        {
            equations.Add(vertex, first, TNumber.MultiplicativeIdentity);
            equations.Subtract(vertex, second, TNumber.MultiplicativeIdentity);
        }

        foreach (var (vertex, source) in sources?.Where(source => !supplied.Contains(source.Key)) ?? [])
        {
            equations.AddKnown(vertex, source);
        }

        return equations.Solve(_vertexCount);

        void AddBalance(int vertex, int other, TNumber conductance)
        {
            if (!supplied.Contains(vertex))
            {
                equations.Add(vertex, vertex, conductance);
                equations.Subtract(vertex, other, conductance);
            }
        }
    }

    /// <summary>What flows along each branch.</summary>
    /// <param name="potentials">The potential of every vertex.</param>
    /// <returns>The flow of each branch from its first end to its second, negative when it goes the other way.</returns>
    public TNumber[] Flows(IReadOnlyList<TNumber> potentials)
    {
        ArgumentNullException.ThrowIfNull(potentials);
        return [.. _branches.Select(branch => branch.Conductance * (potentials[branch.From] - potentials[branch.To]))];
    }

    /// <summary>What each vertex must be given from outside to stay at its potential.</summary>
    /// <param name="potentials">The potential of every vertex.</param>
    /// <returns>What leaves it along its branches less what comes in, which is 0 at a vertex left to itself.</returns>
    public TNumber[] Supplies(IReadOnlyList<TNumber> potentials)
    {
        var supplies = Enumerable.Repeat(TNumber.AdditiveIdentity, _vertexCount).ToArray();
        foreach (var ((from, to, _), flow) in _branches.Zip(Flows(potentials)))
        {
            supplies[from] += flow;
            supplies[to] -= flow;
        }

        return supplies;
    }

    private bool IsVertex(int index) => index >= 0 && index < _vertexCount;

    // One equation for each free vertex, with the potentials of the free vertices as unknowns. A term with a held vertex is
    // known, so it goes to the right side.
    private sealed class Equations
    {
        private readonly Dictionary<int, int> _rows;
        private readonly IReadOnlyDictionary<int, TNumber> _held;
        private readonly TNumber[,] _matrix;
        private readonly TNumber[] _right;

        public Equations(int[] free, IReadOnlyDictionary<int, TNumber> held)
        {
            _rows = free.Select((vertex, row) => (vertex, row)).ToDictionary(pair => pair.vertex, pair => pair.row);
            _held = held;
            _right = [.. free.Select(_ => TNumber.AdditiveIdentity)];
            _matrix = new TNumber[free.Length, free.Length];
            for (var row = 0; row < free.Length; row++)
            {
                for (var column = 0; column < free.Length; column++)
                {
                    _matrix[row, column] = TNumber.AdditiveIdentity;
                }
            }
        }

        public void Add(int vertex, int other, TNumber coefficient)
        {
            if (!_rows.TryGetValue(vertex, out var row))
            {
                return;
            }

            if (_rows.TryGetValue(other, out var column))
            {
                _matrix[row, column] += coefficient;
                return;
            }

            _right[row] -= coefficient * _held[other];
        }

        public void Subtract(int vertex, int other, TNumber coefficient) =>
            Add(vertex, other, TNumber.AdditiveIdentity - coefficient);

        public void AddKnown(int vertex, TNumber value)
        {
            if (_rows.TryGetValue(vertex, out var row))
            {
                _right[row] += value;
            }
        }

        public TNumber[]? Solve(int vertexCount)
        {
            var solution = TElimination.Solve(_matrix, _right);

            return solution is null
                ? null
                : [.. Enumerable.Range(0, vertexCount).Select(vertex => _rows.TryGetValue(vertex, out var row) ? solution[row] : _held[vertex])];
        }
    }
}
