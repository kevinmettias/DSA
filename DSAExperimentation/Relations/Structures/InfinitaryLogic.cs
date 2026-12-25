using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

namespace DSAExperimentation.Relations.Structures;

/// <summary>Infinite conjunctions and disjunctions, by search and by proofs that use the omega-rule.</summary>
public static class InfinitaryLogic
{
    /// <summary>
    /// Evaluates a sentence from its first instances only. Search can refute a conjunction or confirm a disjunction, but
    /// it can never settle the opposite, because an instance it has not reached may decide it.
    /// </summary>
    /// <param name="formula">The sentence.</param>
    /// <param name="instances">How many instances to look at in each conjunction and disjunction.</param>
    /// <returns>The truth value, or null when the instances seen do not settle it.</returns>
    public static bool? Search(InfinitaryFormula formula, int instances)
    {
        ArgumentNullException.ThrowIfNull(formula);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(instances);
        var numbers = Enumerable.Range(0, instances);

        return formula switch
        {
            InfinitaryFormula.Atom atom => atom.Holds,
            InfinitaryFormula.Every every when numbers.Any(n => Search(every.Instance(n), instances) == false) => false,
            InfinitaryFormula.Some some when numbers.Any(n => Search(some.Instance(n), instances) == true) => true,
            _ => null,
        };
    }

    /// <summary>
    /// Checks a proof against a sentence. An application of the omega-rule has a premise for every natural number, and only
    /// the first ones can be inspected, so a proof that goes wrong later than that is accepted.
    /// </summary>
    /// <param name="derivation">The proof.</param>
    /// <param name="formula">The sentence it should prove.</param>
    /// <param name="premises">How many premises to inspect in each application of the omega-rule.</param>
    /// <returns>True when every inspected step is correct.</returns>
    public static bool Proves(InfinitaryDerivation derivation, InfinitaryFormula formula, int premises)
    {
        ArgumentNullException.ThrowIfNull(derivation);
        ArgumentNullException.ThrowIfNull(formula);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(premises);

        return (derivation, formula) switch
        {
            (InfinitaryDerivation.Evident, InfinitaryFormula.Atom atom) => atom.Holds,
            (InfinitaryDerivation.Omega omega, InfinitaryFormula.Every every) =>
                Enumerable.Range(0, premises).All(n => Proves(omega.Premise(n), every.Instance(n), premises)),
            (InfinitaryDerivation.Witness witness, InfinitaryFormula.Some some) =>
                Proves(witness.Premise, some.Instance(witness.Number), premises),
            _ => false,
        };
    }
}
