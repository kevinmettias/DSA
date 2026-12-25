using DSAExperimentation.Relations.Constraints.Linear;

namespace DSAExperimentation.Relations.Spaces.Classes;

// The widest margin between two classes, found in the dual: one multiplier for each example, at most the penalty, and
// the multipliers of the two classes add up to the same. An example inside its class has the multiplier 0, so only the
// support vectors enter the score. The kernel takes the place of the inner product.
/// <summary>A two-class classifier with the widest margin, over any kernel.</summary>
public sealed class SupportVectorMachine
{
    private readonly Func<double[], double[], double> _kernel;
    private readonly IReadOnlyList<double[]> _features;
    private readonly IReadOnlyList<int> _labels;
    private readonly double[] _multipliers;

    private SupportVectorMachine(
        Func<double[], double[], double> kernel, IReadOnlyList<double[]> features, IReadOnlyList<int> labels,
        double[] multipliers, double offset)
    {
        _kernel = kernel;
        _features = features;
        _labels = labels;
        _multipliers = multipliers;
        Offset = offset;
    }

    /// <summary>The multiplier of each training example; it is 0 except for the support vectors.</summary>
    public IReadOnlyList<double> Multipliers => _multipliers;

    /// <summary>The constant term of the score.</summary>
    public double Offset { get; }

    /// <summary>Finds the classifier that maximizes the margin less the penalty for the examples inside it.</summary>
    /// <param name="features">The training vectors.</param>
    /// <param name="labels">Their labels, −1 or +1, with both present.</param>
    /// <param name="kernel">A symmetric positive semidefinite kernel.</param>
    /// <param name="penalty">The price of an example inside the margin; infinite when none may be there.</param>
    /// <returns>The trained classifier.</returns>
    public static SupportVectorMachine Train(
        IReadOnlyList<double[]> features, IReadOnlyList<int> labels, Func<double[], double[], double> kernel,
        double penalty = double.PositiveInfinity)
    {
        ArgumentNullException.ThrowIfNull(features);
        ArgumentNullException.ThrowIfNull(labels);
        ArgumentNullException.ThrowIfNull(kernel);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(penalty);
        if (features.Count != labels.Count || labels.Any(label => label is not (-1 or 1)) || !labels.Contains(-1) || !labels.Contains(1))
        {
            throw new ArgumentException("Every example needs a label of −1 or +1, and both must occur.", nameof(labels));
        }

        var size = features.Count;
        var quadratic = Enumerable.Range(0, size)
            .Select(row => Enumerable.Range(0, size)
                .Select(column => labels[row] * labels[column] * kernel(features[row], features[column])).ToArray())
            .ToArray();
        double[] linear = [.. Enumerable.Repeat(-1.0, size)];
        double[] normal = [.. labels.Select(label => (double)label)];
        double[] upper = [.. Enumerable.Repeat(penalty, size)];
        var multipliers = PairwiseQuadraticMinimizer.Minimize(quadratic, linear, normal, upper, new double[size]);
        var gradient = PairwiseQuadraticMinimizer.Gradient(quadratic, linear, multipliers);

        return new SupportVectorMachine(kernel, features, labels, multipliers, OffsetOf(gradient, labels, multipliers, penalty));
    }

    /// <summary>The signed score, which is ±1 on the edge of the margin and 0 on the boundary between the classes.</summary>
    /// <param name="feature">The vector to score.</param>
    /// <returns>The score.</returns>
    public double Score(double[] feature)
    {
        ArgumentNullException.ThrowIfNull(feature);
        var score = Offset;
        for (var index = 0; index < _multipliers.Length; index++)
        {
            if (_multipliers[index] > 0.0)
            {
                score += _multipliers[index] * _labels[index] * _kernel(_features[index], feature);
            }
        }

        return score;
    }

    /// <summary>The class a vector belongs to.</summary>
    /// <param name="feature">The vector to classify.</param>
    /// <returns>−1 or +1.</returns>
    public int Predict(double[] feature) => Score(feature) >= 0.0 ? 1 : -1;

    // Each example bounds the offset from one side or from both; at the minimum the two bounds meet or leave a gap.
    private static double OffsetOf(double[] gradient, IReadOnlyList<int> labels, double[] multipliers, double penalty)
    {
        var (lower, higher) = (double.NegativeInfinity, double.PositiveInfinity);
        for (var index = 0; index < multipliers.Length; index++)
        {
            var bound = -gradient[index] * labels[index];
            if (labels[index] > 0 ? multipliers[index] < penalty : multipliers[index] > 0.0)
            {
                lower = Math.Max(lower, bound);
            }

            if (labels[index] > 0 ? multipliers[index] > 0.0 : multipliers[index] < penalty)
            {
                higher = Math.Min(higher, bound);
            }
        }

        return double.IsInfinity(lower) ? higher : double.IsInfinity(higher) ? lower : (lower + higher) / 2.0;
    }
}
