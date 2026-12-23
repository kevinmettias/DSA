namespace DSAExperimentation.Domain.Science.Medicine;

/// <summary>Finite diagnostic-test and clinical-trial metrics.</summary>
public static class ClinicalMetrics
{
    /// <summary>Diagnostic sensitivity TP/(TP+FN).</summary>
    /// <param name="truePositives">True positive count.</param>
    /// <param name="falseNegatives">False negative count.</param>
    /// <returns>The sensitivity.</returns>
    public static double Sensitivity(double truePositives, double falseNegatives)
    {
        var denominator = truePositives + falseNegatives;
        if (denominator <= 0)
        {
            throw new ArgumentException("Diseased group must be nonempty.");
        }

        return truePositives / denominator;
    }

    /// <summary>Diagnostic specificity TN/(TN+FP).</summary>
    /// <param name="trueNegatives">True negative count.</param>
    /// <param name="falsePositives">False positive count.</param>
    /// <returns>The specificity.</returns>
    public static double Specificity(double trueNegatives, double falsePositives)
    {
        var denominator = trueNegatives + falsePositives;
        if (denominator <= 0)
        {
            throw new ArgumentException("Healthy group must be nonempty.");
        }

        return trueNegatives / denominator;
    }

    /// <summary>Positive predictive value TP/(TP+FP).</summary>
    /// <param name="truePositives">True positive count.</param>
    /// <param name="falsePositives">False positive count.</param>
    /// <returns>The positive predictive value.</returns>
    public static double PositivePredictiveValue(double truePositives, double falsePositives)
    {
        var denominator = truePositives + falsePositives;
        if (denominator <= 0)
        {
            throw new ArgumentException("Positive tests must be nonempty.");
        }

        return truePositives / denominator;
    }

    /// <summary>Number needed to treat as 1/ARR.</summary>
    /// <param name="controlRisk">The control-event risk.</param>
    /// <param name="treatmentRisk">The treatment-event risk.</param>
    /// <returns>The number needed to treat.</returns>
    public static double NumberNeededToTreat(double controlRisk, double treatmentRisk)
    {
        var absoluteRiskReduction = controlRisk - treatmentRisk;
        if (absoluteRiskReduction <= 0)
        {
            throw new ArgumentException("Treatment must reduce absolute risk.");
        }

        return 1.0 / absoluteRiskReduction;
    }
}
