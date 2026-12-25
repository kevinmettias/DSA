namespace DSAExperimentation.Operations.Semirings;

/// <summary>A law that arithmetic may keep, and that a formula can be rewritten by where it does.</summary>
public enum ArithmeticLaw
{
    /// <summary>a + b = b + a.</summary>
    SumsCommute,

    /// <summary>(a + b) + c = a + (b + c), and the same with differences.</summary>
    SumsRegroup,

    /// <summary>a · b = b · a.</summary>
    ProductsCommute,

    /// <summary>(a · b) · c = a · (b · c).</summary>
    ProductsRegroup,

    /// <summary>a · (b + c) = a · b + a · c, and the same with a difference.</summary>
    ProductsDistribute,

    /// <summary>a + 0, a − 0, a · 1 and a / 1 are a.</summary>
    NeutralElements,

    /// <summary>a · 0 = 0.</summary>
    ZeroAnnihilates,

    /// <summary>a − a = 0, and a / a = 1 where a is not 0.</summary>
    EqualPartsCancel,

    /// <summary>(a · b) / b = a where b is not 0.</summary>
    QuotientUndoesProduct,

    /// <summary>a / b is the number whose product with b is a, so quotients move in and out of sums and products.</summary>
    QuotientIsExact,
}
