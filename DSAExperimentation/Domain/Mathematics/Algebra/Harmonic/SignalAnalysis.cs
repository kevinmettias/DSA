using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>A radix-2 Cooley-Tukey fast Fourier transform over complex sequences.</summary>
public static class FastFourierTransform
{
    /// <summary>Applies the forward discrete Fourier transform to a power-of-two-length sequence.</summary>
    /// <param name="input">The complex input samples.</param>
    /// <returns>The transformed coefficients.</returns>
    public static Complex[] Forward(IReadOnlyList<Complex> input) => Transform(input, inverse: false);

    /// <summary>Applies the normalized inverse discrete Fourier transform.</summary>
    /// <param name="input">The frequency coefficients.</param>
    /// <returns>The reconstructed samples.</returns>
    public static Complex[] Inverse(IReadOnlyList<Complex> input) => Transform(input, inverse: true);

    /// <summary>Transforms a real sequence after lifting it to complex samples.</summary>
    /// <param name="input">The real input samples.</param>
    /// <returns>The forward transform.</returns>
    public static Complex[] ForwardReal(IReadOnlyList<double> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return Forward(input.Select(value => new Complex(value, 0)).ToArray());
    }

    /// <summary>Computes a linear convolution through zero-padded FFTs.</summary>
    /// <param name="left">The first real sequence.</param>
    /// <param name="right">The second real sequence.</param>
    /// <returns>The linear convolution of length left + right - 1.</returns>
    public static double[] Convolve(IReadOnlyList<double> left, IReadOnlyList<double> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (left.Count == 0 || right.Count == 0)
        {
            throw new ArgumentException("Convolution needs nonempty sequences.");
        }

        var resultLength = left.Count + right.Count - 1;
        var size = 1;
        while (size < resultLength)
        {
            size <<= 1;
        }

        var a = new Complex[size];
        var b = new Complex[size];
        for (var index = 0; index < left.Count; index++)
        {
            a[index] = new Complex(left[index], 0);
        }

        for (var index = 0; index < right.Count; index++)
        {
            b[index] = new Complex(right[index], 0);
        }

        var product = Transform(a, inverse: false);
        var rightTransform = Transform(b, inverse: false);
        for (var index = 0; index < size; index++)
        {
            product[index] *= rightTransform[index];
        }

        var convolution = Transform(product, inverse: true);
        var result = new double[resultLength];
        for (var index = 0; index < resultLength; index++)
        {
            result[index] = convolution[index].Real;
        }

        return result;
    }

    private static Complex[] Transform(IReadOnlyList<Complex> input, bool inverse)
    {
        ArgumentNullException.ThrowIfNull(input);
        var length = input.Count;
        if (length == 0)
        {
            return [];
        }

        if ((length & (length - 1)) != 0)
        {
            throw new ArgumentException("The FFT length must be a power of two.", nameof(input));
        }

        var values = input.ToArray();
        for (int index = 1, reversed = 0; index < length; index++)
        {
            var bit = length >> 1;
            while ((reversed & bit) != 0)
            {
                reversed ^= bit;
                bit >>= 1;
            }

            reversed ^= bit;
            if (index < reversed)
            {
                (values[index], values[reversed]) = (values[reversed], values[index]);
            }
        }

        for (var block = 2; block <= length; block <<= 1)
        {
            var angle = (inverse ? 2 : -2) * Math.PI / block;
            var twiddleStep = Complex.FromPolarCoordinates(1, angle);
            for (var start = 0; start < length; start += block)
            {
                var twiddle = Complex.One;
                var half = block / 2;
                for (var offset = 0; offset < half; offset++)
                {
                    var even = values[start + offset];
                    var odd = values[start + offset + half] * twiddle;
                    values[start + offset] = even + odd;
                    values[start + offset + half] = even - odd;
                    twiddle *= twiddleStep;
                }
            }
        }

        if (inverse)
        {
            for (var index = 0; index < length; index++)
            {
                values[index] /= length;
            }
        }

        return values;
    }
}

/// <summary>Nyquist sampling facts: rate requirement, aliasing and bin spacing.</summary>
public static class NyquistSampling
{
    /// <summary>The minimum sample rate for a band-limited signal of the given bandwidth.</summary>
    /// <param name="bandwidth">The one-sided bandwidth.</param>
    /// <returns>Twice the bandwidth.</returns>
    public static double NyquistRate(double bandwidth)
    {
        if (double.IsNaN(bandwidth) || bandwidth < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bandwidth));
        }

        return 2 * bandwidth;
    }

    /// <summary>Returns whether a sample rate determines a band-limited signal uniquely.</summary>
    /// <param name="bandwidth">The one-sided bandwidth.</param>
    /// <param name="sampleRate">The sampling rate, positive.</param>
    /// <returns>True when the sample rate is at least the Nyquist rate.</returns>
    public static bool IsDeterminedBySamples(double bandwidth, double sampleRate)
    {
        if (double.IsNaN(sampleRate) || sampleRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sampleRate));
        }

        return sampleRate >= NyquistRate(bandwidth);
    }

    /// <summary>Folds a frequency into the principal alias interval [0, sampleRate/2].</summary>
    /// <param name="frequency">The input frequency.</param>
    /// <param name="sampleRate">The sample rate, positive.</param>
    /// <returns>The nonnegative alias frequency.</returns>
    public static double AliasedFrequency(double frequency, double sampleRate)
    {
        if (double.IsNaN(frequency))
        {
            throw new ArgumentOutOfRangeException(nameof(frequency));
        }

        if (double.IsNaN(sampleRate) || sampleRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sampleRate));
        }

        var folded = Math.Abs(frequency) % sampleRate;
        return folded > sampleRate / 2 ? sampleRate - folded : folded;
    }

    /// <summary>The frequency spacing between DFT bins.</summary>
    /// <param name="sampleRate">The sample rate, positive.</param>
    /// <param name="sampleCount">The positive sample count.</param>
    /// <returns>The bin spacing in hertz.</returns>
    public static double BinSpacing(double sampleRate, int sampleCount)
    {
        if (double.IsNaN(sampleRate) || sampleRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sampleRate));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleCount);
        return sampleRate / sampleCount;
    }
}

/// <summary>The one-sided z-transform and its unit-circle frequency response.</summary>
public static class ZTransform
{
    /// <summary>Evaluates the finite sequence polynomial sum x[n] z^-n.</summary>
    /// <param name="sequence">The nonnegative-time sequence coefficients.</param>
    /// <param name="z">The evaluation point, nonzero.</param>
    /// <returns>The transform value.</returns>
    public static Complex Evaluate(IReadOnlyList<double> sequence, Complex z)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        if (z.Magnitude < 1e-15)
        {
            throw new ArgumentException("The z-transform point must be nonzero.", nameof(z));
        }

        var inverse = Complex.One / z;
        var power = Complex.One;
        var sum = Complex.Zero;
        foreach (var coefficient in sequence)
        {
            sum += coefficient * power;
            power *= inverse;
        }

        return sum;
    }

    /// <summary>Evaluates a rational transfer function in z^-1 on the unit circle.</summary>
    /// <param name="numerator">Numerator coefficients in z^-1.</param>
    /// <param name="denominator">Denominator coefficients in z^-1.</param>
    /// <param name="omega">The normalized angular frequency.</param>
    /// <returns>The complex frequency response.</returns>
    public static Complex FrequencyResponse(
        IReadOnlyList<double> numerator, IReadOnlyList<double> denominator, double omega)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(denominator);
        var z = Complex.FromPolarCoordinates(1, omega);
        var denominatorValue = Evaluate(denominator, z);
        if (denominatorValue.Magnitude < 1e-15)
        {
            throw new DivideByZeroException("The rational transform has a pole on the unit circle.");
        }

        return Evaluate(numerator, z) / denominatorValue;
    }
}

/// <summary>Discrete uncertainty facts relating time and frequency localization.</summary>
public static class UncertaintyPrinciple
{
    /// <summary>Computes the product of time and frequency support sizes.</summary>
    /// <param name="signal">The nonzero finite signal.</param>
    /// <param name="tolerance">The magnitude threshold below which an entry counts as zero.</param>
    /// <returns>The support product, at least the transform length.</returns>
    public static int SupportProduct(IReadOnlyList<Complex> signal, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(signal);
        if (signal.Count == 0)
        {
            throw new ArgumentException("The signal must be nonempty.", nameof(signal));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tolerance);
        var timeSupport = signal.Count(value => value.Magnitude > tolerance);
        var spectrum = FastFourierTransform.Forward(signal);
        var frequencySupport = spectrum.Count(value => value.Magnitude > tolerance);
        return timeSupport * frequencySupport;
    }

    /// <summary>Computes the sum of time and frequency Shannon entropies of the energy distribution.</summary>
    /// <param name="signal">The nonzero finite signal.</param>
    /// <returns>The entropy sum, at least log(n).</returns>
    public static double EntropicSum(IReadOnlyList<Complex> signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        if (signal.Count == 0)
        {
            throw new ArgumentException("The signal must be nonempty.", nameof(signal));
        }

        var timeEnergy = signal.Sum(value => value.Magnitude * value.Magnitude);
        if (timeEnergy <= 0)
        {
            throw new ArgumentException("The signal must have positive energy.", nameof(signal));
        }

        var spectrum = FastFourierTransform.Forward(signal);
        var frequencyEnergy = spectrum.Sum(value => value.Magnitude * value.Magnitude);
        var timeEntropy = Entropy(signal.Select(value => value.Magnitude * value.Magnitude / timeEnergy));
        var frequencyEntropy = Entropy(spectrum.Select(value => value.Magnitude * value.Magnitude / frequencyEnergy));
        return timeEntropy + frequencyEntropy;
    }

    private static double Entropy(IEnumerable<double> probabilities)
    {
        var sum = 0.0;
        foreach (var probability in probabilities)
        {
            if (probability > 0)
            {
                sum -= probability * Math.Log(probability);
            }
        }

        return sum;
    }
}

/// <summary>A tiny basis-pursuit solver minimizing the L1 norm over measurement constraints.</summary>
public static class BasisPursuit
{
    /// <summary>Solves min ||x||_1 subject to A x = y by enumerating basic solutions.</summary>
    /// <param name="matrix">The measurement rows A, with rows no more than columns.</param>
    /// <param name="measurements">The measurement vector y.</param>
    /// <returns>A minimum-L1 solution.</returns>
    public static double[] Solve(IReadOnlyList<double[]> matrix, IReadOnlyList<double> measurements)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(measurements);
        var rows = matrix.Count;
        if (rows == 0 || measurements.Count != rows)
        {
            throw new ArgumentException("The measurement matrix and vector have incompatible dimensions.");
        }

        var columns = matrix[0].Length;
        if (columns < rows || matrix.Any(row => row.Length != columns))
        {
            throw new ArgumentException("The matrix must have at least as many columns as rows.");
        }

        double[]? best = null;
        var bestNorm = double.PositiveInfinity;
        foreach (var subset in Combinations(columns, rows))
        {
            var square = new double[rows][];
            for (var row = 0; row < rows; row++)
            {
                square[row] = subset.Select(column => matrix[row][column]).ToArray();
            }

            var solution = SolveSquare(square, measurements);
            if (solution is null)
            {
                continue;
            }

            var candidate = new double[columns];
            for (var index = 0; index < rows; index++)
            {
                candidate[subset[index]] = solution[index];
            }

            var norm = candidate.Sum(Math.Abs);
            if (norm < bestNorm - 1e-12)
            {
                bestNorm = norm;
                best = candidate;
            }
        }

        return best ?? throw new InvalidOperationException("No basic solution satisfies the measurements.");
    }

    private static IEnumerable<int[]> Combinations(int total, int choose)
    {
        var current = new int[choose];
        return Enumerate(0, 0);

        IEnumerable<int[]> Enumerate(int start, int depth)
        {
            if (depth == choose)
            {
                yield return current.ToArray();
                yield break;
            }

            for (var index = start; index <= total - (choose - depth); index++)
            {
                current[depth] = index;
                foreach (var combination in Enumerate(index + 1, depth + 1))
                {
                    yield return combination;
                }
            }
        }
    }

    private static double[]? SolveSquare(double[][] matrix, IReadOnlyList<double> right)
    {
        var size = matrix.Length;
        var augmented = new double[size][];
        for (var row = 0; row < size; row++)
        {
            augmented[row] = new double[size + 1];
            Array.Copy(matrix[row], augmented[row], size);
            augmented[row][size] = right[row];
        }

        for (var column = 0; column < size; column++)
        {
            var pivotRow = column;
            var pivotMagnitude = Math.Abs(augmented[column][column]);
            for (var row = column + 1; row < size; row++)
            {
                var magnitude = Math.Abs(augmented[row][column]);
                if (magnitude > pivotMagnitude)
                {
                    pivotMagnitude = magnitude;
                    pivotRow = row;
                }
            }

            if (pivotMagnitude < 1e-12)
            {
                return null;
            }

            (augmented[column], augmented[pivotRow]) = (augmented[pivotRow], augmented[column]);
            var pivot = augmented[column][column];
            for (var inner = column; inner <= size; inner++)
            {
                augmented[column][inner] /= pivot;
            }

            for (var row = 0; row < size; row++)
            {
                if (row == column)
                {
                    continue;
                }

                var factor = augmented[row][column];
                for (var inner = column; inner <= size; inner++)
                {
                    augmented[row][inner] -= factor * augmented[column][inner];
                }
            }
        }

        var result = new double[size];
        for (var index = 0; index < size; index++)
        {
            result[index] = augmented[index][size];
        }

        return result;
    }
}

/// <summary>The orthonormal Haar multiresolution wavelet transform.</summary>
public static class HaarWavelet
{
    /// <summary>Applies the forward orthonormal Haar transform.</summary>
    /// <param name="signal">A sequence whose length is a power of two.</param>
    /// <returns>The approximation and detail coefficients, coarsest first.</returns>
    public static double[] Forward(IReadOnlyList<double> signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        ValidateLength(signal.Count);
        return ForwardRecursive(signal.ToArray());
    }

    /// <summary>Applies the inverse orthonormal Haar transform.</summary>
    /// <param name="coefficients">The Haar coefficients.</param>
    /// <returns>The reconstructed sequence.</returns>
    public static double[] Inverse(IReadOnlyList<double> coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        ValidateLength(coefficients.Count);
        return InverseRecursive(coefficients.ToArray());
    }

    private static double[] ForwardRecursive(double[] signal)
    {
        var length = signal.Length;
        if (length == 1)
        {
            return [signal[0]];
        }

        var half = length / 2;
        var averages = new double[half];
        var differences = new double[half];
        var scale = 1 / Math.Sqrt(2);
        for (var index = 0; index < half; index++)
        {
            var first = signal[2 * index];
            var second = signal[(2 * index) + 1];
            averages[index] = (first + second) * scale;
            differences[index] = (first - second) * scale;
        }

        var coarse = ForwardRecursive(averages);
        var result = new double[length];
        Array.Copy(coarse, result, half);
        Array.Copy(differences, 0, result, half, half);
        return result;
    }

    private static double[] InverseRecursive(double[] coefficients)
    {
        var length = coefficients.Length;
        if (length == 1)
        {
            return [coefficients[0]];
        }

        var half = length / 2;
        var coarse = new double[half];
        Array.Copy(coefficients, coarse, half);
        var averages = InverseRecursive(coarse);
        var result = new double[length];
        var scale = 1 / Math.Sqrt(2);
        for (var index = 0; index < half; index++)
        {
            var detail = coefficients[half + index];
            result[2 * index] = (averages[index] + detail) * scale;
            result[(2 * index) + 1] = (averages[index] - detail) * scale;
        }

        return result;
    }

    private static void ValidateLength(int length)
    {
        if (length == 0 || (length & (length - 1)) != 0)
        {
            throw new ArgumentException("The Haar transform length must be a positive power of two.");
        }
    }
}

/// <summary>The orthonormal Daubechies-4 multiresolution wavelet transform with periodic boundaries.</summary>
public static class Daubechies4Wavelet
{
    private static readonly double Scale = 1.0 / (4.0 * Math.Sqrt(2.0));
    private static readonly double[] LowPass =
    [
        (1.0 + Math.Sqrt(3.0)) * Scale,
        (3.0 + Math.Sqrt(3.0)) * Scale,
        (3.0 - Math.Sqrt(3.0)) * Scale,
        (1.0 - Math.Sqrt(3.0)) * Scale,
    ];
    private static readonly double[] HighPass =
    [
        LowPass[3], -LowPass[2], LowPass[1], -LowPass[0],
    ];

    /// <summary>Applies the forward D4 transform.</summary>
    /// <param name="signal">A power-of-two sequence of length at least four.</param>
    /// <returns>The approximation and detail coefficients, coarsest first.</returns>
    public static double[] Forward(IReadOnlyList<double> signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        ValidateLength(signal.Count);
        return ForwardRecursive(signal.ToArray());
    }

    /// <summary>Applies the inverse D4 transform.</summary>
    /// <param name="coefficients">The D4 coefficients.</param>
    /// <returns>The reconstructed signal.</returns>
    public static double[] Inverse(IReadOnlyList<double> coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        ValidateLength(coefficients.Count);
        return InverseRecursive(coefficients.ToArray());
    }

    private static double[] ForwardRecursive(double[] signal)
    {
        if (signal.Length == 4)
        {
            return LevelForward(signal);
        }

        var half = signal.Length / 2;
        var level = LevelForward(signal);
        var coarse = ForwardRecursive(level[..half]);
        var result = new double[signal.Length];
        Array.Copy(coarse, result, half);
        Array.Copy(level, half, result, half, half);
        return result;
    }

    private static double[] LevelForward(double[] signal)
    {
        var length = signal.Length;
        var half = length / 2;
        var result = new double[length];
        for (var k = 0; k < half; k++)
        {
            var approximation = 0.0;
            var detail = 0.0;
            for (var j = 0; j < 4; j++)
            {
                var sample = signal[(2 * k + j) % length];
                approximation += LowPass[j] * sample;
                detail += HighPass[j] * sample;
            }

            result[k] = approximation;
            result[half + k] = detail;
        }

        return result;
    }

    private static double[] InverseRecursive(double[] coefficients)
    {
        if (coefficients.Length == 4)
        {
            return LevelInverse(coefficients);
        }

        var half = coefficients.Length / 2;
        var approximation = InverseRecursive(coefficients[..half]);
        var details = coefficients[half..];
        var recombined = new double[coefficients.Length];
        Array.Copy(approximation, 0, recombined, 0, half);
        Array.Copy(details, 0, recombined, half, half);
        return LevelInverse(recombined);
    }

    private static double[] LevelInverse(double[] coefficients)
    {
        var half = coefficients.Length / 2;
        var result = new double[coefficients.Length];
        for (var k = 0; k < half; k++)
        {
            var approximation = coefficients[k];
            var detail = coefficients[half + k];
            for (var j = 0; j < 4; j++)
            {
                result[(2 * k + j) % coefficients.Length] += (LowPass[j] * approximation) + (HighPass[j] * detail);
            }
        }

        return result;
    }

    private static void ValidateLength(int length)
    {
        if (length < 4 || (length & (length - 1)) != 0)
        {
            throw new ArgumentException("The D4 transform length must be a power of two of at least four.");
        }
    }
}

/// <summary>Finite continuous-wavelet transform samples using the Mexican-hat wavelet.</summary>
public static class ContinuousWaveletTransform
{
    /// <summary>Evaluates the Mexican-hat wavelet at one translation and scale.</summary>
    /// <param name="signal">The signal samples.</param>
    /// <param name="translation">The translation center in sample coordinates.</param>
    /// <param name="scale">The positive scale.</param>
    /// <returns>The wavelet coefficient.</returns>
    public static double MexicanHat(IReadOnlyList<double> signal, double translation, double scale)
    {
        ArgumentNullException.ThrowIfNull(signal);
        if (signal.Count == 0)
        {
            throw new ArgumentException("The signal must be nonempty.", nameof(signal));
        }

        if (double.IsNaN(scale) || scale <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(scale));
        }

        var sum = 0.0;
        for (var index = 0; index < signal.Count; index++)
        {
            var x = (index - translation) / scale;
            var wavelet = (1.0 - (x * x)) * Math.Exp(-(x * x) / 2.0);
            sum += signal[index] * wavelet;
        }

        return sum / Math.Sqrt(scale);
    }
}

/// <summary>The analytic signal built from a real signal's one-sided spectrum.</summary>
public static class AnalyticSignal
{
    /// <summary>Computes the complex analytic signal whose real part is the input.</summary>
    /// <param name="signal">A nonempty real signal whose length is a power of two.</param>
    /// <returns>The analytic signal.</returns>
    public static Complex[] Of(IReadOnlyList<double> signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        if (signal.Count == 0)
        {
            throw new ArgumentException("The signal must be nonempty.", nameof(signal));
        }

        var length = signal.Count;
        var spectrum = FastFourierTransform.ForwardReal(signal);
        if (length > 1)
        {
            var positiveEnd = (length - 1) / 2;
            for (var frequency = 1; frequency <= positiveEnd; frequency++)
            {
                spectrum[frequency] *= 2;
            }

            var negativeStart = (length / 2) + 1;
            for (var frequency = negativeStart; frequency < length; frequency++)
            {
                spectrum[frequency] = Complex.Zero;
            }
        }

        return FastFourierTransform.Inverse(spectrum);
    }
}
