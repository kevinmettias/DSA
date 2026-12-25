namespace DSAExperimentation.Relations.Spaces;

/// <summary>Kernel functions over real feature vectors.</summary>
public static class Kernels
{
    /// <summary>The linear kernel, the inner product.</summary>
    /// <param name="left">One vector.</param>
    /// <param name="right">The other vector.</param>
    /// <returns>Their dot product.</returns>
    public static double Linear(double[] left, double[] right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var sum = 0.0;
        for (var index = 0; index < left.Length; index++)
        {
            sum += left[index] * right[index];
        }

        return sum;
    }

    /// <summary>The polynomial kernel (x·y + c)^degree.</summary>
    /// <param name="left">One vector.</param>
    /// <param name="right">The other vector.</param>
    /// <param name="degree">The polynomial degree.</param>
    /// <param name="constant">The additive constant c.</param>
    /// <returns>The kernel value.</returns>
    public static double Polynomial(double[] left, double[] right, int degree, double constant) =>
        Math.Pow(Linear(left, right) + constant, degree);

    /// <summary>The Gaussian RBF kernel exp(−γ‖x − y‖²).</summary>
    /// <param name="left">One vector.</param>
    /// <param name="right">The other vector.</param>
    /// <param name="gamma">The positive scale γ.</param>
    /// <returns>The kernel value.</returns>
    public static double GaussianRbf(double[] left, double[] right, double gamma)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (gamma <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(gamma));
        }

        var squaredDistance = 0.0;
        for (var index = 0; index < left.Length; index++)
        {
            var difference = left[index] - right[index];
            squaredDistance += difference * difference;
        }

        return Math.Exp(-gamma * squaredDistance);
    }
}
