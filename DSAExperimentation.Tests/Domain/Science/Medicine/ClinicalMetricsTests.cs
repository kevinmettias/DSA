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
        Assert.Equal(10, ClinicalMetrics.NumberNeededToTreat(0.2, 0.1), 12);
        Assert.Throws<ArgumentException>(() => ClinicalMetrics.NumberNeededToTreat(0.1, 0.2));
    }
}
