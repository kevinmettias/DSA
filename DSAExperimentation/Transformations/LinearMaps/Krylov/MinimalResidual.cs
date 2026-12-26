using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Transformations.LinearMaps.Krylov;

// GMRES (Saad and Schultz, 1986). For a map that is not symmetric no short recurrence finds the best point of
// the space b, Ab, ... spans, so the whole basis is kept and the point is the least squares answer in it.
// Its small matrix has one row below the diagonal, which a rotation for each step clears, and what the
// rotations leave of the right-hand side is the residual, known before the unknowns are. To bound the memory
// the basis is thrown away after so many steps and begun again from the point reached; for some maps, those
// that turn, a restart can then gain nothing at all, which the result says.
/// <summary>Solves any regular square equations by applying their map only.</summary>
public static class MinimalResidual
{
    private const double UsualTolerance = 1e-10;
    private const int UsualRestart = 50;

    /// <summary>Solves without a preconditioner.</summary>
    /// <typeparam name="TMap">The map.</typeparam>
    /// <param name="map">The square map.</param>
    /// <param name="right">The right-hand sides.</param>
    /// <param name="tolerance">How near to come, as a part of the length of the right-hand side.</param>
    /// <param name="restart">After how many steps to begin a new basis.</param>
    /// <param name="mostSteps">The most steps, or null for ten times the number of unknowns.</param>
    /// <returns>Where the method stopped.</returns>
    public static IterativeSolution Solve<TMap>(
        TMap map, ReadOnlySpan<double> right, double tolerance = UsualTolerance, int restart = UsualRestart, int? mostSteps = null)
        where TMap : ILinearMap =>
        Solve(map, new IdentitySolver(right.Length), right, tolerance, restart, mostSteps);

    /// <summary>Solves with a preconditioner.</summary>
    /// <typeparam name="TMap">The map.</typeparam>
    /// <typeparam name="TPreconditioner">The preconditioner.</typeparam>
    /// <param name="map">The square map.</param>
    /// <param name="preconditioner">Solves roughly what is asked.</param>
    /// <param name="right">The right-hand sides.</param>
    /// <param name="tolerance">How near to come, as a part of the length of the right-hand side.</param>
    /// <param name="restart">After how many steps to begin a new basis.</param>
    /// <param name="mostSteps">The most steps, or null for ten times the number of unknowns.</param>
    /// <returns>Where the method stopped.</returns>
    public static IterativeSolution Solve<TMap, TPreconditioner>(
        TMap map, TPreconditioner preconditioner, ReadOnlySpan<double> right,
        double tolerance = UsualTolerance, int restart = UsualRestart, int? mostSteps = null)
        where TMap : ILinearMap
        where TPreconditioner : ILinearSolver
    {
        Residuals.RequireFit(map, preconditioner, right);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(restart);
        var values = new double[right.Length];
        var enough = tolerance * Vectors.Length(right);
        var left = mostSteps ?? (10 * right.Length);
        var steps = 0;
        var residual = right.ToArray();
        var length = Vectors.Length(residual);

        while (left > 0 && length > enough)
        {
            var cycle = new Cycle<PreconditionedMap<TMap, TPreconditioner>>(new(map, preconditioner), residual, length);

            while (cycle.Steps < Math.Min(restart, left) && cycle.Residual > enough && cycle.TryStep())
            {
            }

            steps += cycle.Steps;
            left -= cycle.Steps;
            var correction = cycle.Solution();
            preconditioner.Solve(correction, correction);
            Vectors.AddMultiple(values, 1, correction);
            residual = Residuals.Of(map, right, values);
            var before = length;
            length = Vectors.Length(residual);

            // A cycle that gained nothing would be followed by the same cycle again.
            if (!(length < before))
            {
                break;
            }
        }

        return Residuals.Report(map, right, values, steps, tolerance);
    }

    // The preconditioner is undone first, so the residual stays that of the equations as given.
    private readonly struct PreconditionedMap<TMap, TPreconditioner>(TMap map, TPreconditioner preconditioner) : ILinearMap
        where TMap : ILinearMap
        where TPreconditioner : ILinearSolver
    {
        public int Rows => map.Rows;

        public int Columns => map.Columns;

        public void Apply(ReadOnlySpan<double> vector, Span<double> image)
        {
            var solved = new double[vector.Length];
            preconditioner.Solve(vector, solved);
            map.Apply(solved, image);
        }
    }

    // One basis, and the small least squares problem in it, triangular after each step.
    private sealed class Cycle<TMap>(TMap map, double[] start, double length)
        where TMap : ILinearMap
    {
        private readonly KrylovBasis<TMap> _basis = new(map, start);
        private readonly List<double[]> _triangle = [];
        private readonly List<(double Cosine, double Sine)> _turns = [];
        private readonly List<double> _right = [length];

        public int Steps => _triangle.Count;

        public double Residual => Math.Abs(_right[^1]);

        public bool TryStep()
        {
            if (!_basis.TryGrow())
            {
                return false;
            }

            var column = _basis.LastColumn().ToArray();

            for (var row = 0; row < _turns.Count; row++)
            {
                (column[row], column[row + 1]) = Turned(column[row], column[row + 1], _turns[row]);
            }

            // On an invariant space a singular map leaves a pivot of 0, or the rounding that stands for it. The
            // direction then gains nothing, and the turn keeps all of the residual.
            var pivot = double.Hypot(column[^2], column[^1]);
            var isUseless = _basis.IsInvariant && pivot <= map.Rows * Binary64.MachineEpsilon * Vectors.Length(column);
            _turns.Add(isUseless ? (0, 1) : (column[^2] / pivot, column[^1] / pivot));
            (column[^2], column[^1]) = (isUseless ? 0 : pivot, 0);
            _triangle.Add(column);
            var (kept, left) = Turned(_right[^1], 0, _turns[^1]);
            _right[^1] = kept;
            _right.Add(left);

            return true;
        }

        public double[] Solution()
        {
            var shares = _right.Take(Steps).ToArray();
            var triangle = new Triangle(_triangle);
            TriangularSystem<double, RoundedArithmetic<double>>.SolveUpper(triangle, triangle, shares);

            return _basis.Combine(shares);
        }

        private static (double First, double Second) Turned(double first, double second, (double Cosine, double Sine) turn) =>
            ((turn.Cosine * first) + (turn.Sine * second), (turn.Cosine * second) - (turn.Sine * first));
    }

    // Kept as columns, one for each step. A pivot of 0 is a direction that gains nothing, so none of it is taken.
    private readonly struct Triangle(List<double[]> columns) : IWeightMatrix<double>, IDiagonal<double>
    {
        public int SourceCount => columns.Count;

        public int TargetCount => columns.Count;

        public double Weight(int from, int to) => columns[to][from];

        public double Undo(double value, int row) => columns[row][row] > 0 ? value / columns[row][row] : 0;
    }
}
