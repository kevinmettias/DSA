namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Time value of money: discounting, compounding and annuities.</summary>
public static class TimeValue
{
    /// <summary>The present value of one future cash flow.</summary>
    /// <param name="futureValue">The future cash flow.</param>
    /// <param name="rate">The per-period rate.</param>
    /// <param name="periods">The number of periods.</param>
    /// <returns>The discounted value.</returns>
    public static double PresentValue(double futureValue, double rate, int periods) =>
        futureValue / Math.Pow(1.0 + rate, periods);

    /// <summary>The future value of one present cash flow.</summary>
    /// <param name="presentValue">The present cash flow.</param>
    /// <param name="rate">The per-period rate.</param>
    /// <param name="periods">The number of periods.</param>
    /// <returns>The compounded value.</returns>
    public static double FutureValue(double presentValue, double rate, int periods) =>
        presentValue * Math.Pow(1.0 + rate, periods);

    /// <summary>The present value of an ordinary annuity.</summary>
    /// <param name="payment">The per-period payment.</param>
    /// <param name="rate">The positive per-period rate.</param>
    /// <param name="periods">The number of periods.</param>
    /// <returns>The annuity present value.</returns>
    public static double AnnuityPresentValue(double payment, double rate, int periods)
    {
        if (rate <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(rate));
        }

        return payment * (1.0 - Math.Pow(1.0 + rate, -periods)) / rate;
    }
}
