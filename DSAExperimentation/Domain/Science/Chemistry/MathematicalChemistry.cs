namespace DSAExperimentation.Domain.Science.Chemistry;

/// <summary>The crystallographic restriction on allowed lattice rotation orders.</summary>
public static class CrystallographicRestriction
{
    /// <summary>The allowed lattice rotation orders 1, 2, 3, 4 and 6.</summary>
    public static IReadOnlyList<int> AllowedRotationOrders { get; } = [1, 2, 3, 4, 6];

    /// <summary>Whether a rotation order is permitted in a lattice.</summary>
    /// <param name="order">The rotation order.</param>
    /// <returns>True for 1, 2, 3, 4 or 6.</returns>
    public static bool IsAllowed(int order) => AllowedRotationOrders.Contains(order);

    /// <summary>The trace 2 cos(2π/order) of a rotation by 2π/order.</summary>
    /// <param name="order">The positive rotation order.</param>
    /// <returns>The rotation trace.</returns>
    public static double RotationTrace(int order)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);
        return 2.0 * Math.Cos(2.0 * Math.PI / order);
    }
}

/// <summary>Chemical reaction-network deficiency and equilibrium-obstruction laws.</summary>
public static class ReactionNetworkCrownLaws
{
    /// <summary>The deficiency δ = complexes − linkage classes − rank of the stoichiometric matrix.</summary>
    /// <param name="complexCount">The number of reaction complexes.</param>
    /// <param name="linkageClassCount">The number of linkage classes.</param>
    /// <param name="stoichiometricRank">The stoichiometric matrix rank.</param>
    /// <returns>The nonnegative network deficiency.</returns>
    public static int Deficiency(int complexCount, int linkageClassCount, int stoichiometricRank)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(complexCount);
        ArgumentOutOfRangeException.ThrowIfNegative(linkageClassCount);
        ArgumentOutOfRangeException.ThrowIfNegative(stoichiometricRank);
        if (linkageClassCount > complexCount)
        {
            throw new ArgumentException("Linkage classes cannot exceed complexes.", nameof(linkageClassCount));
        }

        return complexCount - linkageClassCount - stoichiometricRank;
    }

    /// <summary>Whether deficiency zero plus weak reversibility forces a unique stable equilibrium.</summary>
    /// <param name="deficiency">The network deficiency.</param>
    /// <param name="weaklyReversible">Whether every reaction has a directed path back.</param>
    /// <returns>True for deficiency zero and weak reversibility.</returns>
    public static bool HasUniqueStableEquilibrium(int deficiency, bool weaklyReversible) =>
        deficiency == 0 && weaklyReversible;
}

/// <summary>Jahn-Teller symmetry-breaking criterion for nonlinear molecules.</summary>
public static class JahnTeller
{
    /// <summary>Whether a degenerate electronic state is predicted to distort.</summary>
    /// <param name="degenerateElectronicState">Whether the electronic state is degenerate.</param>
    /// <param name="isLinear">Whether the molecule is linear.</param>
    /// <returns>True for a nonlinear molecule in a degenerate state.</returns>
    public static bool PredictsDistortion(bool degenerateElectronicState, bool isLinear) =>
        degenerateElectronicState && !isLinear;
}

/// <summary>Gibbs phase-rule and Hess's-law finite relations.</summary>
public static class ThermodynamicCrownLaws
{
    /// <summary>The Gibbs phase-rule degrees of freedom F = C − P + 2.</summary>
    /// <param name="components">The number of components, positive.</param>
    /// <param name="phases">The number of phases, positive.</param>
    /// <returns>The degrees of freedom.</returns>
    public static int PhaseRuleDegreesOfFreedom(int components, int phases)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(components);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(phases);
        return components - phases + 2;
    }

    /// <summary>Hess's-law enthalpy as the sum of a reaction path's edge changes.</summary>
    /// <param name="pathEnthalpies">The step enthalpies along a reaction path.</param>
    /// <returns>The total path enthalpy.</returns>
    public static double PathEnthalpy(IReadOnlyList<double> pathEnthalpies)
    {
        ArgumentNullException.ThrowIfNull(pathEnthalpies);
        return pathEnthalpies.Sum();
    }
}
