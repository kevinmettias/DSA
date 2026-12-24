namespace DSAExperimentation.Domain.Devices.Scales;

// All a balance says is which pan is heavier, so a weighing has three answers and k of them 3^k, which
// is what bounds how much any plan of weighings can tell apart.
/// <summary>What a two-pan balance shows.</summary>
public enum WeighingOutcome
{
    /// <summary>The left pan goes down.</summary>
    LeftHeavier,

    /// <summary>The pans are level.</summary>
    Level,

    /// <summary>The right pan goes down.</summary>
    RightHeavier,
}
