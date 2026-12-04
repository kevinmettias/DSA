namespace DSAExperimentation.LeetCode;

// Names the input domain one strategy's implementation supports (ARCHITECTURE 21.5, 21.3's restricted
// role): a static class whose IsInDomain takes that strategy's inputs and answers whether the strategy
// can represent them, as a promise's IsKeptBy and a reach's IsWithin do for theirs. It sits on one
// overload of the strategy's name, the one the catalog binds, and at most one per strategy, so a second
// is refused at compile time by name. It names no prose: the bound is declared once in the code the
// domain and the strategy's own refusal both read, and the domain type's Reason states it for the
// exception message and the catalog's verdict alike. A strategy that carries a domain is restricted and
// never a complete solution; a wrong answer inside the problem's own constraints stays a defect.
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class LeetCodeDomainAttribute(Type domain) : Attribute
{
    // The type whose IsInDomain states the domain.
    public Type Domain { get; } = domain;
}
