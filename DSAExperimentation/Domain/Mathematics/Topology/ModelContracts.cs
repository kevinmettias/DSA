using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// Model contracts for continuous and discrete evolution: a vector field supplies the ODE
// derivative, a differential operator acts on a field (the graph Laplacian is the finite PDE
// witness), and a Markov generator supplies the transition rates of an SDE/Markov semigroup.
// The discrete engines reuse U14's HeatStep and U6's MarkovChains; continuous existence and smooth
// solution theory stay documented laws.
/// <summary>A vector field x ↦ V(x) for the ODE x' = V(x).</summary>
/// <typeparam name="TState">The state type.</typeparam>
public interface IVectorField<TState>
{
    /// <summary>The velocity at a state.</summary>
    /// <param name="state">The state.</param>
    /// <returns>The time derivative.</returns>
    TState Velocity(TState state);
}

/// <summary>A differential operator acting on a finite field.</summary>
/// <typeparam name="TState">The field representation.</typeparam>
public interface IDifferentialOperator<TState>
{
    /// <summary>Applies the operator to a field.</summary>
    /// <param name="field">The input field.</param>
    /// <returns>The operator output.</returns>
    TState Apply(TState field);
}

/// <summary>A finite-state Markov generator Q with transition rates and zero row sums.</summary>
public interface IGenerator
{
    /// <summary>The number of states.</summary>
    int StateCount { get; }

    /// <summary>The rate from one state to another.</summary>
    /// <param name="from">The source state.</param>
    /// <param name="to">The target state.</param>
    /// <returns>The transition rate Q[from,to].</returns>
    double Rate(int from, int to);
}

/// <summary>The scalar ODE x' = x vector field.</summary>
public readonly struct ExponentialGrowthField : IVectorField<double>
{
    /// <inheritdoc/>
    public double Velocity(double state) => state;
}

/// <summary>A linear differential operator represented by a square matrix.</summary>
/// <param name="matrix">The operator matrix.</param>
public sealed class MatrixDifferentialOperator(double[][] matrix) : IDifferentialOperator<double[]>
{
    /// <inheritdoc/>
    /// <exception cref="ArgumentException">A row of the matrix is not as long as the field.</exception>
    public double[] Apply(double[] field)
    {
        ArgumentNullException.ThrowIfNull(field);

        // One weighted step read backwards over the matrix as a relation from its rows to its columns
        // (WeightedStep, Program Y proof B). Reading the rows as a relation is what checks that each is
        // as long as the field, which this loop used to leave to whichever index ran past its row.
        return WeightedStep.BackOverEveryPair<PlusTimes<double>, double, JaggedWeights<double>>(
            new(matrix, field.Length), field);
    }
}

/// <summary>A finite Markov generator from an explicit rate function.</summary>
/// <param name="stateCount">The number of states.</param>
/// <param name="rate">The rate function by (from,to).</param>
public sealed class FiniteMarkovGenerator(int stateCount, Func<int, int, double> rate) : IGenerator
{
    /// <inheritdoc/>
    public int StateCount { get; } = stateCount;

    /// <inheritdoc/>
    public double Rate(int from, int to) => rate(from, to);
}

/// <summary>Explicit Euler, heat and generator semigroup steps.</summary>
public static class DifferentialModels
{
    /// <summary>One explicit Euler step for a scalar ODE.</summary>
    /// <param name="field">The vector field.</param>
    /// <param name="state">The current state.</param>
    /// <param name="deltaTime">The time step.</param>
    /// <returns>state + deltaTime * Velocity(state).</returns>
    public static double EulerStep(IVectorField<double> field, double state, double deltaTime)
    {
        ArgumentNullException.ThrowIfNull(field);
        return state + (deltaTime * field.Velocity(state));
    }

    /// <summary>One explicit heat step T' = T - dt L T for a differential operator L.</summary>
    /// <param name="laplacian">The spatial operator.</param>
    /// <param name="temperatures">The current field.</param>
    /// <param name="deltaTime">The time step.</param>
    /// <returns>The updated field.</returns>
    public static double[] HeatStep(
        IDifferentialOperator<double[]> laplacian,
        double[] temperatures,
        double deltaTime)
    {
        ArgumentNullException.ThrowIfNull(laplacian);
        ArgumentNullException.ThrowIfNull(temperatures);
        var flux = laplacian.Apply(temperatures);
        var result = new double[temperatures.Length];

        for (var index = 0; index < temperatures.Length; index++)
        {
            result[index] = temperatures[index] - (deltaTime * flux[index]);
        }

        return result;
    }

    /// <summary>One explicit Euler step of the forward Kolmogorov equation p' = p Q.</summary>
    /// <param name="generator">The Markov generator Q.</param>
    /// <param name="distribution">The current distribution p.</param>
    /// <param name="deltaTime">The time step.</param>
    /// <returns>The distribution after one step.</returns>
    public static double[] GeneratorStep(IGenerator generator, double[] distribution, double deltaTime)
    {
        ArgumentNullException.ThrowIfNull(generator);
        ArgumentNullException.ThrowIfNull(distribution);
        var result = new double[generator.StateCount];

        for (var to = 0; to < result.Length; to++)
        {
            var flux = 0.0;

            for (var from = 0; from < result.Length; from++)
            {
                flux += distribution[from] * generator.Rate(from, to);
            }

            result[to] = distribution[to] + (deltaTime * flux);
        }

        return result;
    }
}
