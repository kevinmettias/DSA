using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Belnap-Dunn four-valued paraconsistent values.</summary>
/// <param name="IsTrue">Whether the value has a truth marker.</param>
/// <param name="IsFalse">Whether the value has a falsity marker.</param>
public readonly record struct BelnapValue(bool IsTrue, bool IsFalse)
{
    /// <summary>True only.</summary>
    public static BelnapValue True => new(true, false);

    /// <summary>False only.</summary>
    public static BelnapValue False => new(false, true);

    /// <summary>Both true and false (paraconsistent contradiction).</summary>
    public static BelnapValue Both => new(true, true);

    /// <summary>Neither true nor false.</summary>
    public static BelnapValue Neither => new(false, false);

    /// <summary>Whether the value is designated (has a truth marker).</summary>
    public bool IsDesignated => IsTrue;

    /// <summary>Paraconsistent negation swaps the truth and falsity markers.</summary>
    /// <returns>The negated value.</returns>
    public BelnapValue Negate() => new(IsFalse, IsTrue);
}

/// <summary>Belnap-Dunn four-valued paraconsistent logic operations.</summary>
public static class ParaconsistentLogic
{
    /// <summary>Conjunction combines truth and falsity by minimum markers.</summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns>The conjunction value.</returns>
    public static BelnapValue Conjunction(BelnapValue left, BelnapValue right) =>
        new(left.IsTrue && right.IsTrue, left.IsFalse && right.IsFalse);

    /// <summary>Disjunction combines truth and falsity by maximum markers.</summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns>The disjunction value.</returns>
    public static BelnapValue Disjunction(BelnapValue left, BelnapValue right) =>
        new(left.IsTrue || right.IsTrue, left.IsFalse || right.IsFalse);

    /// <summary>Truth-preserving entailment between finite values.</summary>
    /// <param name="premise">The premise value.</param>
    /// <param name="conclusion">The conclusion value.</param>
    /// <returns>True when a designated premise forces a designated conclusion.</returns>
    public static bool Entails(BelnapValue premise, BelnapValue conclusion) =>
        !premise.IsDesignated || conclusion.IsDesignated;
}

/// <summary>Finite deontic and doxastic Kripke semantics.</summary>
public static class DeonticDoxasticLogic
{
    /// <summary>Checks that an obligation accessibility relation is serial.</summary>
    /// <param name="accessibility">The square accessibility matrix.</param>
    /// <returns>True when every world has an accessible world.</returns>
    public static bool IsSerial(bool[][] accessibility)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        return accessibility.Length > 0
            && accessibility.All(row => row.Any(value => value));
    }

    /// <summary>Obligatory φ: φ holds in every deontically accessible world.</summary>
    /// <param name="accessibility">The accessibility matrix.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when φ is obligatory at the world.</returns>
    public static bool Obligatory(bool[][] accessibility, IReadOnlyList<bool> valuation, int world) =>
        EpistemicLogic.Knows(accessibility, valuation, world);

    /// <summary>Permitted φ: φ holds in some deontically accessible world.</summary>
    /// <param name="accessibility">The accessibility matrix.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when φ is permitted at the world.</returns>
    public static bool Permitted(bool[][] accessibility, IReadOnlyList<bool> valuation, int world)
    {
        ValidateModal(accessibility, valuation, world);
        for (var other = 0; other < valuation.Count; other++)
        {
            if (accessibility[world][other] && valuation[other])
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Believes φ in a finite doxastic model.</summary>
    /// <param name="accessibility">The doxastic accessibility matrix.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when φ holds in every doxastically accessible world.</returns>
    public static bool Believes(bool[][] accessibility, IReadOnlyList<bool> valuation, int world) =>
        EpistemicLogic.Knows(accessibility, valuation, world);

    private static void ValidateModal(bool[][] accessibility, IReadOnlyList<bool> valuation, int world)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        ArgumentNullException.ThrowIfNull(valuation);
        if (accessibility.Length != valuation.Count || world < 0 || world >= valuation.Count
            || accessibility.Any(row => row.Length != valuation.Count))
        {
            throw new ArgumentException("Model dimensions are inconsistent.");
        }
    }
}

/// <summary>Dynamic logic over a finite program transition relation.</summary>
public static class DynamicLogic
{
    /// <summary>[program]φ: φ holds after every transition.</summary>
    /// <param name="transitions">The transition relation.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when every successor satisfies φ.</returns>
    public static bool Box(bool[][] transitions, IReadOnlyList<bool> valuation, int world) =>
        EpistemicLogic.Knows(transitions, valuation, world);

    /// <summary>&lt;program&gt;φ: some transition leads to φ.</summary>
    /// <param name="transitions">The transition relation.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when some successor satisfies φ.</returns>
    public static bool Diamond(bool[][] transitions, IReadOnlyList<bool> valuation, int world)
    {
        ArgumentNullException.ThrowIfNull(transitions);
        ArgumentNullException.ThrowIfNull(valuation);
        if (transitions.Length != valuation.Count || world < 0 || world >= valuation.Count)
        {
            throw new ArgumentException("Model dimensions are inconsistent.");
        }

        for (var next = 0; next < valuation.Count; next++)
        {
            if (transitions[world][next] && valuation[next])
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>Finite selection-function counterfactual/conditional logic.</summary>
public static class CounterfactualLogic
{
    /// <summary>Evaluates A &gt; B with a closest-antecedent selection function.</summary>
    /// <param name="antecedent">The antecedent valuation at worlds.</param>
    /// <param name="consequent">The consequent valuation at worlds.</param>
    /// <param name="closestAntecedent">For each world, the selected antecedent world or -1.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when the selected closest antecedent world satisfies B, or none is selected.</returns>
    public static bool Holds(
        IReadOnlyList<bool> antecedent,
        IReadOnlyList<bool> consequent,
        IReadOnlyList<int> closestAntecedent,
        int world)
    {
        ArgumentNullException.ThrowIfNull(antecedent);
        ArgumentNullException.ThrowIfNull(consequent);
        ArgumentNullException.ThrowIfNull(closestAntecedent);
        if (world < 0 || world >= antecedent.Count || antecedent.Count != consequent.Count
            || antecedent.Count != closestAntecedent.Count)
        {
            throw new ArgumentException("Counterfactual model dimensions are inconsistent.");
        }

        var selected = closestAntecedent[world];
        if (selected < 0)
        {
            return true;
        }

        if (selected >= antecedent.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(closestAntecedent));
        }

        return !antecedent[selected] || consequent[selected];
    }
}

/// <summary>A finite default-logic rule: prerequisite, blocking condition and conclusion.</summary>
/// <param name="Prerequisite">The required fact.</param>
/// <param name="BlockedBy">The fact whose presence blocks the default.</param>
/// <param name="Conclusion">The concluded fact.</param>
public sealed record DefaultRule(string Prerequisite, string BlockedBy, string Conclusion);

/// <summary>Finite default-logic forward fixed-point extension.</summary>
public static class DefaultLogic
{
    /// <summary>Computes the least default extension by the blocking fixed point.</summary>
    /// <param name="facts">The initial facts.</param>
    /// <param name="defaults">The default rules.</param>
    /// <returns>The extension facts.</returns>
    public static IReadOnlySet<string> Extension(
        IEnumerable<string> facts, IReadOnlyList<DefaultRule> defaults)
    {
        ArgumentNullException.ThrowIfNull(facts);
        ArgumentNullException.ThrowIfNull(defaults);
        var extension = new HashSet<string>(facts, StringComparer.Ordinal);
        var changed = true;
        while (changed)
        {
            changed = false;
            foreach (var rule in defaults)
            {
                if (extension.Contains(rule.Prerequisite)
                    && !extension.Contains(rule.BlockedBy)
                    && extension.Add(rule.Conclusion))
                {
                    changed = true;
                }
            }
        }

        return extension;
    }
}

/// <summary>Infinitary conjunction and the finite omega-rule witness.</summary>
public static class InfinitaryLogic
{
    /// <summary>Whether every premise in a countable conjunction is true.</summary>
    /// <param name="premises">The finitely presented premise truth values.</param>
    /// <returns>True when all premises hold.</returns>
    public static bool CountableConjunction(IEnumerable<bool> premises)
    {
        ArgumentNullException.ThrowIfNull(premises);
        return premises.All(value => value);
    }

    /// <summary>The finite omega-rule: all instances true entails the universal conclusion.</summary>
    /// <param name="instances">The finite list of instance truth values.</param>
    /// <param name="universal">The universal conclusion truth value.</param>
    /// <returns>True when the conclusion follows from the premises.</returns>
    public static bool OmegaRule(IReadOnlyList<bool> instances, bool universal)
    {
        ArgumentNullException.ThrowIfNull(instances);
        return !instances.All(value => value) || universal;
    }
}

/// <summary>Finite free logic with a possibly empty domain.</summary>
public static class FreeLogic
{
    /// <summary>Universal quantification over the existing domain.</summary>
    /// <param name="domainSize">The number of existing objects, nonnegative.</param>
    /// <param name="predicate">The predicate.</param>
    /// <returns>True when every existing object satisfies the predicate.</returns>
    public static bool Forall(int domainSize, Func<int, bool> predicate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(domainSize);
        ArgumentNullException.ThrowIfNull(predicate);
        return Enumerable.Range(0, domainSize).All(predicate);
    }

    /// <summary>Existential quantification over the existing domain.</summary>
    /// <param name="domainSize">The number of existing objects, nonnegative.</param>
    /// <param name="predicate">The predicate.</param>
    /// <returns>True when some existing object satisfies the predicate.</returns>
    public static bool Exists(int domainSize, Func<int, bool> predicate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(domainSize);
        ArgumentNullException.ThrowIfNull(predicate);
        return Enumerable.Range(0, domainSize).Any(predicate);
    }

    /// <summary>Whether ∀x F(x) → ∃x F(x) holds on the finite domain.</summary>
    /// <param name="domainSize">The number of existing objects, nonnegative.</param>
    /// <param name="predicate">The predicate.</param>
    /// <returns>True unless the domain is empty and the universal premise is vacuous.</returns>
    public static bool UniversalImpliesExistential(int domainSize, Func<int, bool> predicate) =>
        !Forall(domainSize, predicate) || Exists(domainSize, predicate);
}

/// <summary>Finite spatial logic over topological interior and closure operators.</summary>
public static class SpatialLogic
{
    /// <summary>Checks the finite-topology axioms over bitmask open sets.</summary>
    /// <param name="universeMask">The nonempty universe bitmask.</param>
    /// <param name="opens">The open-set bitmasks.</param>
    /// <returns>True when empty/universe are open and finite unions/intersections are open.</returns>
    public static bool IsTopology(int universeMask, IReadOnlyList<int> opens)
    {
        if (universeMask <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(universeMask));
        }

        ArgumentNullException.ThrowIfNull(opens);
        var openSet = opens.ToHashSet();
        if (!openSet.Contains(0) || !openSet.Contains(universeMask))
        {
            return false;
        }

        if (openSet.Any(mask => (mask & ~universeMask) != 0))
        {
            return false;
        }

        foreach (var first in openSet)
        {
            foreach (var second in openSet)
            {
                if (!openSet.Contains(first | second) || !openSet.Contains(first & second))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>The interior of a subset: the union of all open subsets of the subset.</summary>
    /// <param name="subsetMask">The subset bitmask.</param>
    /// <param name="opens">The open-set bitmasks.</param>
    /// <returns>The interior bitmask.</returns>
    public static int Interior(int subsetMask, IReadOnlyList<int> opens)
    {
        ArgumentNullException.ThrowIfNull(opens);
        var interior = 0;
        foreach (var openSet in opens)
        {
            if ((openSet & ~subsetMask) == 0)
            {
                interior |= openSet;
            }
        }

        return interior;
    }

    /// <summary>The closure of a subset in a finite universe.</summary>
    /// <param name="subsetMask">The subset bitmask.</param>
    /// <param name="universeMask">The universe bitmask.</param>
    /// <param name="opens">The open-set bitmasks.</param>
    /// <returns>The closure bitmask.</returns>
    public static int Closure(int subsetMask, int universeMask, IReadOnlyList<int> opens) =>
        universeMask & ~Interior(universeMask & ~subsetMask, opens);
}

/// <summary>Lukasiewicz fuzzy connectives and De Morgan checks.</summary>
public static class FuzzyLogic
{
    /// <summary>Lukasiewicz t-norm max(0, a + b − 1).</summary>
    /// <param name="left">The left truth degree in [0, 1].</param>
    /// <param name="right">The right truth degree in [0, 1].</param>
    /// <returns>The conjunction degree.</returns>
    public static double TNorm(double left, double right)
    {
        Validate(left);
        Validate(right);
        return Math.Max(0, (left + right) - 1);
    }

    /// <summary>Lukasiewicz t-conorm min(1, a + b).</summary>
    /// <param name="left">The left truth degree in [0, 1].</param>
    /// <param name="right">The right truth degree in [0, 1].</param>
    /// <returns>The disjunction degree.</returns>
    public static double TCoNorm(double left, double right)
    {
        Validate(left);
        Validate(right);
        return Math.Min(1, left + right);
    }

    /// <summary>Lukasiewicz negation 1 − a.</summary>
    /// <param name="value">The truth degree in [0, 1].</param>
    /// <returns>The negated degree.</returns>
    public static double Negation(double value)
    {
        Validate(value);
        return 1 - value;
    }

    private static void Validate(double value)
    {
        if (double.IsNaN(value) || value < 0 || value > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }
    }
}

/// <summary>Finite-trace linear temporal logic operations.</summary>
public static class TemporalLogic
{
    /// <summary>Next-time operator X φ.</summary>
    /// <param name="trace">The finite trace.</param>
    /// <param name="index">The current time index.</param>
    /// <returns>The truth of φ at index + 1.</returns>
    public static bool Next(IReadOnlyList<bool> trace, int index)
    {
        ValidateIndex(trace, index);
        if (index + 1 >= trace.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Next has no successor at the final trace position.");
        }

        return trace[index + 1];
    }

    /// <summary>Eventually operator F φ over the suffix from index.</summary>
    /// <param name="trace">The finite trace.</param>
    /// <param name="index">The current time index.</param>
    /// <returns>True when φ holds at some time at or after index.</returns>
    public static bool Eventually(IReadOnlyList<bool> trace, int index)
    {
        ValidateIndex(trace, index);
        for (var position = index; position < trace.Count; position++)
        {
            if (trace[position])
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Always operator G φ over the suffix from index.</summary>
    /// <param name="trace">The finite trace.</param>
    /// <param name="index">The current time index.</param>
    /// <returns>True when φ holds at every time at or after index.</returns>
    public static bool Always(IReadOnlyList<bool> trace, int index)
    {
        ValidateIndex(trace, index);
        for (var position = index; position < trace.Count; position++)
        {
            if (!trace[position])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Until operator φ U ψ over the finite trace.</summary>
    /// <param name="left">The φ valuation per time.</param>
    /// <param name="right">The ψ valuation per time.</param>
    /// <param name="index">The current time index.</param>
    /// <returns>True when ψ holds at some j ≥ index and φ holds throughout index..j−1.</returns>
    public static bool Until(IReadOnlyList<bool> left, IReadOnlyList<bool> right, int index)
    {
        ValidateIndex(left, index);
        if (left.Count != right.Count)
        {
            throw new ArgumentException("Until valuations must have equal length.");
        }

        for (var position = index; position < left.Count; position++)
        {
            if (right[position])
            {
                return true;
            }

            if (!left[position])
            {
                return false;
            }
        }

        return false;
    }

    private static void ValidateIndex(IReadOnlyList<bool> trace, int index)
    {
        ArgumentNullException.ThrowIfNull(trace);
        if (index < 0 || index >= trace.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }
}

/// <summary>Game-semantic independence-friendly quantification witness.</summary>
public static class IndependenceFriendlyLogic
{
    /// <summary>Evaluates ∀y∃x R(x,y) versus the IF form ∃x/∀y ∀y R(x,y).</summary>
    /// <param name="independent">True for the independence-friendly form.</param>
    /// <param name="matrix">The relation R(x,y).</param>
    /// <param name="domain">The finite domain size.</param>
    /// <returns>True when the formula holds.</returns>
    public static bool ExistsForall(bool independent, Func<int, int, bool> matrix, int domain)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(domain);
        if (independent)
        {
            return Enumerable.Range(0, domain).Any(x => Enumerable.Range(0, domain).All(y => matrix(x, y)));
        }

        return Enumerable.Range(0, domain).All(y => Enumerable.Range(0, domain).Any(x => matrix(x, y)));
    }
}
