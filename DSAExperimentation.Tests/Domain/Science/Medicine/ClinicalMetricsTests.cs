using DSAExperimentation.Domain.Science.Medicine;

namespace DSAExperimentation.Tests.Domain.Science.Medicine;

public sealed class ClinicalMetricsTests
{
    [Fact]
    public void ClinicalMetrics_ComputeDiagnosticAndTreatmentMeasures()
    {
        Assert.Equal(0.9, ClinicalMetrics.Sensitivity(90, 10), 12);
        Assert.Equal(0.8, ClinicalMetrics.Specificity(80, 20), 12);
        Assert.Equal(90.0 / 110.0, ClinicalMetrics.PositivePredictiveValue(90, 20), 12);
        Assert.Equal(10, ClinicalMetrics.NumberNeededToTreat(new(0.2), new(0.1)), 12);
        Assert.Throws<ArgumentException>(() => ClinicalMetrics.NumberNeededToTreat(new(0.1), new(0.2)));
    }

    [Fact]
    public void ClinicalMetrics_OfAnEmptyGroupOrANegativeCount_AreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ClinicalMetrics.Sensitivity(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => ClinicalMetrics.Specificity(-1, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => ClinicalMetrics.PositivePredictiveValue(5, -1));
    }
}
