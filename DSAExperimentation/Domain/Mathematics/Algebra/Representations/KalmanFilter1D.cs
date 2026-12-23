namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A scalar Kalman filter with a predict/update cycle.</summary>
public sealed class KalmanFilter1D
{
    /// <summary>Creates a scalar Kalman filter from its initial belief and noise variances.</summary>
    /// <param name="initialEstimate">The initial state estimate.</param>
    /// <param name="initialVariance">The initial estimate variance, positive.</param>
    /// <param name="processNoise">The process-noise variance, nonnegative.</param>
    /// <param name="measurementNoise">The measurement-noise variance, positive.</param>
    public KalmanFilter1D(
        double initialEstimate,
        double initialVariance,
        double processNoise,
        double measurementNoise)
    {
        if (double.IsNaN(initialVariance) || initialVariance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialVariance));
        }

        if (double.IsNaN(processNoise) || processNoise < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(processNoise));
        }

        if (double.IsNaN(measurementNoise) || measurementNoise <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(measurementNoise));
        }

        Estimate = initialEstimate;
        Variance = initialVariance;
        ProcessNoise = processNoise;
        MeasurementNoise = measurementNoise;
    }

    /// <summary>The current state estimate.</summary>
    public double Estimate { get; private set; }

    /// <summary>The current estimate variance.</summary>
    public double Variance { get; private set; }

    /// <summary>The process-noise variance.</summary>
    public double ProcessNoise { get; }

    /// <summary>The measurement-noise variance.</summary>
    public double MeasurementNoise { get; }

    /// <summary>Predicts the next state under a scalar linear transition.</summary>
    /// <param name="transition">The state transition coefficient.</param>
    /// <param name="control">The control input.</param>
    /// <param name="controlGain">The control gain.</param>
    public void Predict(double transition = 1, double control = 0, double controlGain = 0)
    {
        Estimate = (transition * Estimate) + (controlGain * control);
        Variance = (transition * transition * Variance) + ProcessNoise;
    }

    /// <summary>Updates the estimate with a scalar measurement and returns the Kalman gain.</summary>
    /// <param name="measurement">The measured value.</param>
    /// <param name="observation">The observation coefficient.</param>
    /// <returns>The Kalman gain.</returns>
    public double Update(double measurement, double observation = 1)
    {
        if (Math.Abs(observation) < 1e-15)
        {
            throw new ArgumentException("The observation coefficient must be nonzero.", nameof(observation));
        }

        var innovationVariance = (observation * observation * Variance) + MeasurementNoise;
        var gain = (Variance * observation) / innovationVariance;
        Estimate += gain * (measurement - (observation * Estimate));
        Variance = Math.Max(0, Variance * (1 - (gain * observation)));
        return gain;
    }
}
