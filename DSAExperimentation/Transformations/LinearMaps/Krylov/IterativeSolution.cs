namespace DSAExperimentation.Transformations.LinearMaps.Krylov;

/// <summary>Where an iterative method stopped.</summary>
/// <param name="Values">The unknowns, the best found whether or not the method got as near as asked.</param>
/// <param name="Steps">How many times the map was applied to reach them.</param>
/// <param name="Residual">
/// How far the equations are from being met, as a part of the length of the right-hand side. It is measured from the
/// unknowns, not carried along by the method, whose own figure goes on shrinking when rounding has stopped the real one.
/// </param>
/// <param name="HasConverged">Whether that is as near as asked.</param>
public readonly record struct IterativeSolution(IReadOnlyList<double> Values, int Steps, double Residual, bool HasConverged);
