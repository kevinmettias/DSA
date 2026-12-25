using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Domain.Science.Medicine;

/// <summary>Finite diagnostic-test and clinical-trial metrics.</summary>
public static class ClinicalMetrics
{
    /// <summary>Diagnostic sensitivity TP/(TP+FN).</summary>
    /// <param name="truePositives">True positive count.</param>
    /// <param name="falseNegatives">False negative count.</param>
    /// <returns>The sensitivity.</returns>
    public static UnitInterval Sensitivity(double truePositives, double falseNegatives) =>
        UnitInterval.Share(truePositives, truePositives + falseNegatives);

    /// <summary>Diagnostic specificity TN/(TN+FP).</summary>
    /// <param name="trueNegatives">True negative count.</param>
    /// <param name="falsePositives">False positive count.</param>
    /// <returns>The specificity.</returns>
    public static UnitInterval Specificity(double trueNegatives, double falsePositives) =>
        UnitInterval.Share(trueNegatives, trueNegatives + falsePositives);

    /// <summary>Positive predictive value TP/(TP+FP).</summary>
    /// <param name="truePositives">True positive count.</param>
    /// <param name="falsePositives">False positive count.</param>
    /// <returns>The positive predictive value.</returns>
    public static UnitInterval PositivePredictiveValue(double truePositives, double falsePositives) =>
        UnitInterval.Share(truePositives, truePositives + falsePositives);

    /// <summary>Number needed to treat as 1/ARR.</summary>
    /// <param name="controlRisk">The control-event risk.</param>
    /// <param name="treatmentRisk">The treatment-event risk.</param>
    /// <returns>The number needed to treat.</returns>
    public static double NumberNeededToTreat(UnitInterval controlRisk, UnitInterval treatmentRisk)
    {
        var absoluteRiskReduction = controlRisk - treatmentRisk;
        if (absoluteRiskReduction <= 0)
        {
            throw new ArgumentException("Treatment must reduce absolute risk.");
        }

        return 1.0 / absoluteRiskReduction;
    }
}
