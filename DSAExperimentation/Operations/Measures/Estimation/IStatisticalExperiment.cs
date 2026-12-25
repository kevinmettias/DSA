namespace DSAExperimentation.Operations.Measures.Estimation;

// A finite statistical experiment: a finite parameter family with one finite outcome distribution per
// parameter and an integer loss for comparing an estimate with the truth. Inference engines consume
// this contract for maximum likelihood, sufficiency, likelihood-ratio tests and decision risk.
/// <summary>A finite family of outcome distributions over a finite parameter set, with a loss.</summary>
/// <typeparam name="TParameter">The parameter type.</typeparam>
public interface IStatisticalExperiment<TParameter>
{
    /// <summary>The finite parameter family.</summary>
    IReadOnlyList<TParameter> Parameters { get; }

    /// <summary>The distribution of one observation under a parameter.</summary>
    /// <param name="parameter">The true parameter.</param>
    /// <returns>The observation distribution.</returns>
    IDistribution<int> DistributionAt(TParameter parameter);

    /// <summary>The loss of estimating <paramref name="estimate"/> when the truth is <paramref name="truth"/>.</summary>
    /// <param name="estimate">The reported estimate.</param>
    /// <param name="truth">The true parameter.</param>
    /// <returns>The nonnegative integer loss.</returns>
    int Loss(TParameter estimate, TParameter truth);
}

// A decision rule maps a finite sample of observations to a parameter estimate. Admissibility compares
// the expected losses of rules over the truth parameters through the Pareto dominance order.
/// <summary>An estimator from finite observation samples to parameters.</summary>
/// <typeparam name="TParameter">The parameter type.</typeparam>
public interface IDecisionRule<TParameter>
{
    /// <summary>Estimates the parameter from an observation sample.</summary>
    /// <param name="sample">The observed outcomes.</param>
    /// <returns>The estimate.</returns>
    TParameter Estimate(IReadOnlyList<int> sample);
}
